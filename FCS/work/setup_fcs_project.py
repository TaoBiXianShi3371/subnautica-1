"""Create the SN/BepInEx pilot projects from the upstream master source.

The GitHub sources are used as the compile baseline. They are copied into src/
with a small set of mechanical compatibility rewrites; all SMLHelper/QModManager
types are provided by the compatibility layer in FCS_AlterraHub/Compat.
"""
import re
import shutil
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
UP = ROOT / "work/fcs_github/FCStudios_SubnauticaMods-master"
SRC = ROOT / "src"
GAME = r"D:\game\steam\steamapps\common\Subnautica"

REWRITES = [
    (re.compile(r"Oculus\.Newtonsoft\.Json"), "Newtonsoft.Json"),
    (re.compile(r"using Sprite = Atlas\.Sprite;"), "using Sprite = UnityEngine.Sprite;"),
    (re.compile(r"Atlas\.Sprite"), "UnityEngine.Sprite"),
    (re.compile(r"\[QModCore\]"), ""),
    (re.compile(r"\[QModPatch\]"), ""),
    # The synchronous CraftData.GetPrefabForTechType was removed by the new game build.
    (re.compile(r"CraftData\.GetPrefabForTechType\("), "FCSCompat.GetPrefabForTechType("),
]

CSPROJ = """<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net472</TargetFramework>
    <AssemblyName>{name}</AssemblyName>
    <RootNamespace>{name}</RootNamespace>
    <LangVersion>11.0</LangVersion>
    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
    <GenerateAssemblyInfo>true</GenerateAssemblyInfo>
    <Version>{version}</Version>
    <AssemblyVersion>{version}</AssemblyVersion>
    <FileVersion>{version}</FileVersion>
    <AppendTargetFrameworkToOutputPath>false</AppendTargetFrameworkToOutputPath>
    <OutputPath>bin\\Build\\</OutputPath>
    <DebugType>none</DebugType>
    <DefineConstants>SUBNAUTICA;SUBNAUTICA_STABLE</DefineConstants>
    <NoWarn>CS0618;CS0108;CS0649;CS0169;CS0414;CS0472;CS0436;CS1998;CS4014</NoWarn>
    <GameDir>{game}</GameDir>
    <ManagedDir>$(GameDir)\\Subnautica_Data\\Managed</ManagedDir>
  </PropertyGroup>
  <ItemGroup>
    <Reference Include="Microsoft.CSharp" />
    <Reference Include="BepInEx"><HintPath>$(GameDir)\\BepInEx\\core\\BepInEx.dll</HintPath><Private>false</Private></Reference>
    <Reference Include="0Harmony"><HintPath>$(GameDir)\\BepInEx\\core\\0Harmony.dll</HintPath><Private>false</Private></Reference>
    <Reference Include="Nautilus"><HintPath>$(GameDir)\\BepInEx\\plugins\\Nautilus\\Nautilus.dll</HintPath><Private>false</Private></Reference>
{extra_refs}    <Reference Include="$(ManagedDir)\\Assembly-CSharp.dll"><Private>false</Private></Reference>
    <Reference Include="$(ManagedDir)\\Assembly-CSharp-firstpass.dll"><Private>false</Private></Reference>
    <Reference Include="$(ManagedDir)\\UnityEngine.dll"><Private>false</Private></Reference>
    <Reference Include="$(ManagedDir)\\UnityEngine.*.dll"><Private>false</Private></Reference>
    <Reference Include="$(ManagedDir)\\Unity.*.dll"><Private>false</Private></Reference>
    <Reference Include="$(ManagedDir)\\FMODUnity.dll"><Private>false</Private></Reference>
    <Reference Include="$(ManagedDir)\\Newtonsoft.Json.dll"><Private>false</Private></Reference>
    <Reference Include="$(ManagedDir)\\LitJson.dll"><Private>false</Private></Reference>
  </ItemGroup>
</Project>
"""


def rewrite(text):
    for pattern, replacement in REWRITES:
        text = pattern.sub(replacement, text)
    return text


def copy_sources(source_dir, dest_dir):
    """Copy only the files the original (non-SDK) csproj actually compiled."""
    import re
    csproj = source_dir / (source_dir.name + ".csproj")
    includes = re.findall(r'<Compile Include="([^"]+)"',
                          csproj.read_text(encoding="utf-8-sig", errors="replace"))
    count = 0
    for item in includes:
        rel = Path(item.replace("\\", "/"))
        path = source_dir / rel
        if not path.exists():
            print("  WARN missing source:", item)
            continue
        target = dest_dir / rel
        target.parent.mkdir(parents=True, exist_ok=True)
        text = path.read_text(encoding="utf-8-sig", errors="replace")
        target.write_text(rewrite(text), encoding="utf-8")
        count += 1
    return count


def copy_common(dest_dir):
    target_root = dest_dir / "FCSCommon" / "Utilities"
    target_root.mkdir(parents=True, exist_ok=True)
    for name in ("QuickLogger.cs", "CouroutineManager.cs"):
        text = (UP / "FCSCommon" / "Utilities" / name).read_text(encoding="utf-8-sig", errors="replace")
        (target_root / name).write_text(
            rewrite(text).replace("QModServices.Main.GetMyMod().DisplayName", '"FCS"'),
            encoding="utf-8")


def inject(dest_dir):
    source = ROOT / "work" / "inject" / dest_dir.name
    if not source.exists():
        return
    for path in source.rglob("*"):
        if not path.is_file():
            continue
        target = dest_dir / path.relative_to(source)
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(path, target)


def main():
    hub = SRC / "FCS_AlterraHub"
    home = SRC / "FCS_HomeSolutions"
    for d in (hub, home):
        if d.exists():
            shutil.rmtree(d)
        d.mkdir(parents=True)
        inject(d)

    n_hub = copy_sources(UP / "FCS_AlterraHub", hub)
    n_home = copy_sources(UP / "FCS_HomeSolutions", home)
    copy_common(hub)
    copy_common(home)

    (hub / "FCS_AlterraHub.csproj").write_text(CSPROJ.format(
        name="FCS_AlterraHub", version="1.0.1.91", game=GAME,
        extra_refs=""), encoding="utf-8")
    (home / "FCS_HomeSolutions.csproj").write_text(CSPROJ.format(
        name="FCS_HomeSolutions", version="1.1.1.96", game=GAME,
        extra_refs=(
            '    <Reference Include="FCS_AlterraHub"><HintPath>..\\FCS_AlterraHub\\bin\\Build\\FCS_AlterraHub.dll</HintPath><Private>false</Private></Reference>\n'
            '    <Reference Include="NAudio"><HintPath>..\\..\\work\\fcs_release\\FCS_HomeSolutions\\NAudio.dll</HintPath><Private>false</Private></Reference>\n'
        )), encoding="utf-8")

    for d in (hub, home):
        (d / "language").mkdir(exist_ok=True)
    print("copied:", n_hub, "Hub .cs,", n_home, "Home .cs")


if __name__ == "__main__":
    main()
