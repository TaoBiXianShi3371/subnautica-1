"""Create the FCS_ProductionSolutions Nautilus/BepInEx project from upstream.

GitHub sources are the compile baseline, copied into src/FCS_ProductionSolutions
with mechanical compatibility rewrites; SMLHelper/QModManager/FCSCommon types
come from FCS_AlterraHub.

Two upstream files are deliberately excluded:
  - Builder_CheckAsSubModule_Patch.cs : patches Builder.CheckAsSubModule by name,
    which no longer exists. Harmony would fail the whole PatchAll and the plugin
    would not start at all.
  - OSubmarinHelper.cs : the only real caller of Builder.CheckAsSubModule, and
    unreferenced elsewhere. Losing it only disables placing the heavy-duty drill
    on a sub-module surface.

Idempotent: only touches src/FCS_ProductionSolutions.
"""
import re
import shutil
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
UP = ROOT / "work/fcs_github/FCStudios_SubnauticaMods-master"
SRC = ROOT / "src"
DEST = SRC / "FCS_ProductionSolutions"
GAME = r"D:\game\steam\steamapps\common\Subnautica"
VERSION = "1.0.1.117"

EXCLUDE = {
    "Mods/DeepDriller/HeavyDuty/Patchers/OSubmarinHelper.cs",
    "Mods/DeepDriller/HeavyDuty/Patchers/Builder_CheckAsSubModule_Patch.cs",
}

REWRITES = [
    (re.compile(r"Oculus\.Newtonsoft\.Json"), "Newtonsoft.Json"),
    (re.compile(r"using Sprite = Atlas\.Sprite;"), "using Sprite = UnityEngine.Sprite;"),
    (re.compile(r"Atlas\.Sprite"), "UnityEngine.Sprite"),
    (re.compile(r"\[QModCore\]"), ""),
    (re.compile(r"\[QModPatch\]"), ""),
    (re.compile(r"^[ \t]*using SMLHelper\.V2\.Json\.ExtensionMethods;[ \t]*\r?\n", re.M), ""),
    (re.compile(r"QuickLogger\.Error\(e\.Message\);"), "QuickLogger.Error(e.ToString());"),

    # Prefab lookup route used by the Nautilus-based build.
    (re.compile(r"CraftData\.GetPrefabForTechType\("), "FCSCompat.GetPrefabForTechType("),

    # CraftData.GetItemSize was removed; TechData carries it now.
    (re.compile(r"CraftData\.GetItemSize\("), "TechData.GetItemSize("),

    # Depth query moved to the static Ocean API (Ocean.main still exists but the
    # instance call is what the old code used).
    (re.compile(r"Ocean\.main\.GetDepthOf\("), "Ocean.GetDepthOf("),

    # HandReticle.SetInteractText overloads are gone. The 5-arg form carried a
    # secondary line (subscript), the 3-arg form only a primary line.
    (re.compile(r"HandReticle\.main\.SetInteractText\((.+?),\s*(.+?),\s*false,\s*false,\s*HandReticle\.Hand\.None\);"),
     r"FcsLegacy.ShowHandText(\1, \2);"),
    (re.compile(r"\bmain\.SetInteractText\((.+?),\s*false,\s*HandReticle\.Hand\.None\);"),
     r"FcsLegacy.ShowHandText(\1);"),

    # CraftData.GetEquipmentType moved onto the global TechData class.
    (re.compile(r"CraftData\.GetEquipmentType\("), "TechData.GetEquipmentType("),

    # GameInput.GetBindingName is gone; FormatButton gives the same display text
    # for the primary binding.
    (re.compile(r"GameInput\.GetBindingName\(([^,]+),\s*GameInput\.BindingSet\.Primary\)"),
     r"GameInput.FormatButton(\1)"),

    # UnityEngine.UI.Toggle has no Set(bool); it is the isOn property.
    (re.compile(r"_isRecursiveToggle\.Set\(_isRecursive\);"),
     "_isRecursiveToggle.isOn = _isRecursive;"),

    # InstantiateFromPrefab now needs the TechType alongside the prefab.
    (re.compile(r"CraftData\.InstantiateFromPrefab\(TechType\.Glass\)"),
     "CraftData.InstantiateFromPrefab(FCSCompat.GetPrefabForTechType(TechType.Glass), TechType.Glass, false)"),

    # Upstream routed ~140 debug lines to the on-screen message feed. The user only
    # wants them in the log file.
    (re.compile(r"(QuickLogger\.(?:Debug|Message|Info)\([^;]*?),\s*true\)"), r"\1, false)"),

    # The game added a static global TechData; recipe declarations must be fully
    # qualified so they keep resolving to the SMLHelper type.
    (re.compile(r"internal static TechData (\w+Ingredients) => new TechData"),
     r"internal static SMLHelper.V2.Crafting.TechData \1 => new SMLHelper.V2.Crafting.TechData"),
]

FILE_REWRITES = {
    # Only these two classes derive from the game's uGUI_InputGroup, whose
    # Awake/Update are protected. A global rule would also hit the mod's own
    # DeepDrillerGUIPage hierarchy, where the bases are public.
    "Mods/AutoCrafter/Patches/PowerIndicatorPatch.cs": [
        (re.compile(r"public override void Awake\(\)"), "protected override void Awake()"),
        (re.compile(r"public override void Update\(\)"), "protected override void Update()"),
    ],
    "Mods/DeepDriller/Patchers/DeepDrillerHUD.cs": [
        (re.compile(r"public override void Awake\(\)"), "protected override void Awake()"),
        (re.compile(r"public override void Update\(\)"), "protected override void Update()"),
    ],
}


def rewrite(text):
    for pattern, replacement in REWRITES:
        text = pattern.sub(replacement, text)
    return text


def copy_sources(source_dir, dest_dir):
    csproj = source_dir / (source_dir.name + ".csproj")
    includes = re.findall(r'<Compile Include="([^"]+)"',
                          csproj.read_text(encoding="utf-8-sig", errors="replace"))
    count = 0
    skipped = []
    for item in includes:
        rel = Path(item.replace("\\", "/"))
        if rel.parts[0] == "Properties":
            continue
        key = str(rel).replace("\\", "/")
        if key in EXCLUDE:
            skipped.append(key)
            continue
        path = source_dir / rel
        if not path.exists():
            print("  WARN missing source:", item)
            continue
        target = dest_dir / rel
        target.parent.mkdir(parents=True, exist_ok=True)
        text = path.read_text(encoding="utf-8-sig", errors="replace")
        text = rewrite(text)
        extra = FILE_REWRITES.get(key)
        if extra:
            for pattern, replacement in extra:
                text = pattern.sub(replacement, text)
        target.write_text(text, encoding="utf-8")
        count += 1
    for key in skipped:
        print("  excluded:", key)
    return count


def copy_common(dest_dir):
    target_root = dest_dir / "FCSCommon" / "Utilities"
    target_root.mkdir(parents=True, exist_ok=True)
    for name in ("QuickLogger.cs", "CouroutineManager.cs"):
        text = (UP / "FCSCommon" / "Utilities" / name).read_text(encoding="utf-8-sig", errors="replace")
        (target_root / name).write_text(
            rewrite(text).replace("QModServices.Main.GetMyMod().DisplayName", '"FCS"'),
            encoding="utf-8")


def copy_assets(dest_dir):
    source = ROOT / "work" / "fcs_release" / "FCS_ProductionSolutions"
    if not source.exists():
        print("  WARN no release assets at", source)
        return
    for name in ("Assets", "language"):
        src = source / name
        if not src.exists():
            continue
        target = dest_dir / name
        if target.exists():
            shutil.rmtree(target)
        shutil.copytree(src, target)
        print("  assets:", name)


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
        print("  injected:", path.relative_to(source))


def main():
    if DEST.exists():
        shutil.rmtree(DEST)
    DEST.mkdir(parents=True)

    n = copy_sources(UP / "FCS_ProductionSolutions", DEST)
    copy_common(DEST)
    inject(DEST)
    copy_assets(DEST)

    (DEST / "FCS_ProductionSolutions.csproj").write_text(
        CSPROJ.format(version=VERSION, game=GAME), encoding="utf-8")
    (DEST / "Plugin.cs").write_text(PLUGIN, encoding="utf-8")
    (DEST / "language").mkdir(exist_ok=True)
    print("copied:", n, "Production .cs into", DEST)


CSPROJ = """<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net472</TargetFramework>
    <AssemblyName>FCS_ProductionSolutions</AssemblyName>
    <RootNamespace>FCS_ProductionSolutions</RootNamespace>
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
    <Reference Include="FCS_AlterraHub"><HintPath>..\\FCS_AlterraHub\\bin\\Build\\FCS_AlterraHub.dll</HintPath><Private>false</Private></Reference>
    <Reference Include="$(ManagedDir)\\Assembly-CSharp.dll"><Private>false</Private></Reference>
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

PLUGIN = """using System;
using System.IO;
using System.Reflection;
using BepInEx;

namespace FCS_ProductionSolutions
{
    /// <summary>
    /// BepInEx entry point for the Production Solutions catalog.
    /// </summary>
    [BepInPlugin("com.fcstudios.productionsolutions", "FCS Production Solutions (Nautilus Edition)", "1.0.1.117")]
    [BepInDependency("com.fcstudios.alterrahub", "1.0.1.91")]
    [BepInDependency("com.snmodding.nautilus", "1.0.0.47")]
    [BepInIncompatibility("com.ahk1221.smlhelper")]
    [BepInProcess("Subnautica.exe")]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            string folder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            FcsLocalization.RegisterFolder(Path.Combine(folder, "language"));

            try
            {
                new QPatch().Patch();
                Logger.LogInfo("[FCS] Production Solutions started");
            }
            catch (Exception ex)
            {
                Logger.LogError("[FCS] Production Solutions failed to initialize: " + ex);
            }
        }
    }
}
"""

if __name__ == "__main__":
    main()
