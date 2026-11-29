"""Create the FCS_StorageSolutions Nautilus/BepInEx project from upstream.

GitHub sources are the compile baseline, copied into src/FCS_StorageSolutions
with mechanical compatibility rewrites; SMLHelper/QModManager/FCSCommon types
come from FCS_AlterraHub.

Idempotent: only touches src/FCS_StorageSolutions.
"""
import re
import shutil
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
UP = ROOT / "work/fcs_github/FCStudios_SubnauticaMods-master"
SRC = ROOT / "src"
DEST = SRC / "FCS_StorageSolutions"
GAME = r"D:\game\steam\steamapps\common\Subnautica"
VERSION = "1.0.1.26"

REWRITES = [
    (re.compile(r"Oculus\.Newtonsoft\.Json"), "Newtonsoft.Json"),
    (re.compile(r"using Sprite = Atlas\.Sprite;"), "using Sprite = UnityEngine.Sprite;"),
    (re.compile(r"Atlas\.Sprite"), "UnityEngine.Sprite"),
    (re.compile(r"\[QModCore\]"), ""),
    (re.compile(r"\[QModPatch\]"), ""),
    (re.compile(r"CraftData\.GetPrefabForTechType\("), "FCSCompat.GetPrefabForTechType("),
    (re.compile(r"^[ \t]*using SMLHelper\.V2\.Json\.ExtensionMethods;[ \t]*\r?\n", re.M), ""),
    (re.compile(r"QuickLogger\.Error\(e\.Message\);"), "QuickLogger.Error(e.ToString());"),

    # The game added a static global TechData; recipe declarations must be fully
    # qualified so they keep resolving to the SMLHelper type.
    (re.compile(r"internal static TechData (\w+Ingredients) => new TechData"),
     r"internal static SMLHelper.V2.Crafting.TechData \1 => new SMLHelper.V2.Crafting.TechData"),

    # ItemsContainer._items became private; the public GetItemTypes/GetCount pair
    # gives the same grouped view for the storage grid.
    (re.compile(r"[ \t]*var grouped = _storageContainer\.container\._items;"),
     "                var grouped = new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<TechType, int>>();\n"
     "                foreach (TechType groupedType in _storageContainer.container.GetItemTypes())\n"
     "                {\n"
     "                    grouped.Add(new System.Collections.Generic.KeyValuePair<TechType, int>(\n"
     "                        groupedType, _storageContainer.container.GetCount(groupedType)));\n"
     "                }"),
    (re.compile(r"\.Value\.items\.Count\)"), ".Value)"),

    # HandReticle.SetInteractTextRaw / SetInteractText are gone; only SetTextRaw.
    (re.compile(r"main\.SetInteractTextRaw\(([^;]*?),\s*([^;]*?)\);"),
     r"main.SetTextRaw(HandReticle.TextType.Hand, \g<1>);" "\n"
     r"            main.SetTextRaw(HandReticle.TextType.HandSubscript, \g<2>);"),
    (re.compile(r"main\.SetInteractText\(([^;]+)\);"),
     r"main.SetTextRaw(HandReticle.TextType.Hand, \1);"),

    # PDA.Open lost the four-argument overload.
    (re.compile(r"pda\.Open\(PDATab\.Inventory, null, null, 4f\);"),
     "pda.Open(PDATab.Inventory);"),

    # Remaining interpolated strings shown in tooltips.
    (re.compile(r'\$"Power Usage Per Second: \{GetPowerUsage\(\)\}"'),
     'string.Format(FcsLocalization.Localize("Power Usage Per Second: {0}"), GetPowerUsage())'),
    (re.compile(r'\$"UNIT ID: \{UnitID\}"'),
     'string.Format(FcsLocalization.Localize("UNIT ID: {0}"), UnitID)'),
    (re.compile(r'\$"Item Count: \{_itemContainer\.count\}"'),
     'string.Format(FcsLocalization.Localize("Item Count: {0}"), _itemContainer.count)'),

    # Remaining runtime literals that are shown to the player.
    (re.compile(r'_nameController\.SetCurrentName\("Remote Storage"\);'),
     '_nameController.SetCurrentName(FcsLocalization.Localize("Remote Storage"));'),
    (re.compile(r'\$"Add server to rack"'),
     'FcsLocalization.Localize("Add server to rack")'),
    (re.compile(r'\$"Slot \{i \+ 1\}"'),
     'string.Format(FcsLocalization.Localize("Slot {0}"), i + 1)'),
    (re.compile(r'_sb\.Append\(\$"Filters:"\);'),
     '_sb.Append(FcsLocalization.Localize("Filters:"));'),

    # TextLineOne / .Tooltip / label text assigned at runtime never passes through
    # LocalizeChildText (that only runs on the prefab), so route it through the
    # dictionary explicitly. The attribute form Tooltip="..." must NOT match.
    (re.compile(r'((?:TextLineOne|\.Tooltip|_label\.text)\s*=\s*)"([A-Za-z][^"]*)"'),
     r'\1FcsLocalization.Localize("\2")'),

    # The prefab factory localises before instantiation; re-run on the live device.
    (re.compile(r"^([ \t]*)FCSAlterraHubService\.PublicAPI\.RegisterDevice\(this,", re.M),
     r"\1FcsLocalization.LocalizeChildText(gameObject);\n"
     r"\1FCSAlterraHubService.PublicAPI.RegisterDevice(this,"),

    # The game's TempSave folder is discarded after its own save pass.
    (re.compile(r"internal static string GetSaveFileDirectory\(\)\s*\{\s*"
                r"return Path\.Combine\(SaveUtils\.GetCurrentSaveDataDir\(\), ModPackID\);\s*\}"),
     "internal static string GetSaveFileDirectory()\n"
     "        {\n"
     "            try\n"
     "            {\n"
     "                string slot = SaveLoadManager.main != null ? SaveLoadManager.main.GetCurrentSlot() : null;\n"
     "                if (!string.IsNullOrEmpty(slot))\n"
     "                {\n"
     "                    string gameRoot = Path.GetDirectoryName(UnityEngine.Application.dataPath);\n"
     "                    if (!string.IsNullOrEmpty(gameRoot))\n"
     "                    {\n"
     "                        return Path.Combine(gameRoot, \"SNAppData\", \"SavedGames\", slot, ModPackID);\n"
     "                    }\n"
     "                }\n"
     "            }\n"
     "            catch (Exception ex)\n"
     "            {\n"
     "                QuickLogger.Warning(\"[FCS] Direct save slot lookup failed: \" + ex.Message);\n"
     "            }\n"
     "\n"
     "            return Path.Combine(SaveUtils.GetCurrentSaveDataDir(), ModPackID);\n"
     "        }"),
]

FILE_REWRITES = {
    # Start() / UpdateScreenState dereference the base manager; a rack built
    # without one (platform build) NREd and aborted Start.
    "Mods/DataStorageSolutions/Mono/Rack/DSSRackBase.cs": [
        (re.compile(r"([ \t]*)Manager\.OnPowerStateChanged \+= OnPowerStateChanged;"),
         r"\g<1>if (Manager != null) Manager.OnPowerStateChanged += OnPowerStateChanged;"),
        (re.compile(r"([ \t]*)Manager\.OnBreakerStateChanged \+= OnBreakerStateChanged;"),
         r"\g<1>if (Manager != null) Manager.OnBreakerStateChanged += OnBreakerStateChanged;"),
        (re.compile(r"([ \t]*)if \(Manager\.GetBreakerState\(\) \|\| Manager\.GetPowerState\(\) == PowerSystem\.Status\.Offline\)"),
         r"\g<1>if (Manager == null) return;" "\n"
         "\n"
         r"\g<1>if (Manager.GetBreakerState() || Manager.GetPowerState() == PowerSystem.Status.Offline)"),
    ],
    # Nautilus applies custom language rows when the game loads its language,
    # which happens before our plugins register theirs, so Language.main returns
    # the English fallback for ASS_* keys. Ask our own dictionary first.
    "Configuration/AuxPatchers.cs": [
        (re.compile(r"private static string GetLanguage\(string key\)\r?\n\s*\{\r?\n"
                    r"\s*return LanguageDictionary\.ContainsKey\(key\) \? "
                    r"Language\.main\.Get\(LanguageDictionary\[key\]\) : string\.Empty;\r?\n"
                    r"\s*\}"),
         "private static string GetLanguage(string key)\n"
         "        {\n"
         "            if (!LanguageDictionary.TryGetValue(key, out var english)) return string.Empty;\n"
         "\n"
         "            string translated = FcsLocalization.Translate(\"Chinese (Simplified)\", key);\n"
         "            if (!string.Equals(translated, key, System.StringComparison.Ordinal)) return translated;\n"
         "\n"
         "            return Language.main.Get(english);\n"
         "        }"),
    ],
    # Start() ran before Initialize resolved the motor when the device had no
    # manager, spamming a NullReferenceException.
    "Mods/DataStorageSolutions/Mono/Antenna/DSSAntennaController.cs": [
        (re.compile(r"([ \t]*)MotorHandler\.StopMotor\(\);"),
         r"\1MotorHandler?.StopMotor();"),
    ],
    # Devices without a base manager (platform build) NREd here and aborted Start.
    "Mods/AlterraStorage/Mono/AlterraStorageController.cs": [
        (re.compile(r"([ \t]*)Manager\.AlertNewFcsStoragePlaced\(this\);"),
         r"\1Manager?.AlertNewFcsStoragePlaced(this);"),
    ],
    # The terminal can start before the base manager exists and subscribing to
    # its events aborted the rest of Start.
    "Mods/DataStorageSolutions/Mono/Terminal/DSSTerminalController.cs": [
        (re.compile(r"[ \t]*Manager\.OnPowerStateChanged \+= OnPowerStateChanged;\r?\n"
                    r"\s*Manager\.OnBreakerStateChanged \+= OnBreakerStateChanged;\r?\n"
                    r"\s*if \(Manager\.GetBreakerState\(\)\)\r?\n"
                    r"\s*\{\r?\n"
                    r"\s*_display\?\.HibernateDisplay\(\);\r?\n"
                    r"\s*\}"),
         "            if (Manager != null)\n"
         "            {\n"
         "                Manager.OnPowerStateChanged += OnPowerStateChanged;\n"
         "                Manager.OnBreakerStateChanged += OnBreakerStateChanged;\n"
         "                if (Manager.GetBreakerState())\n"
         "                {\n"
         "                    _display?.HibernateDisplay();\n"
         "                }\n"
         "            }"),
    ],
    # Move the "Pull from vehicles" toggle into the empty cell under the
    # blacklist button, and extract from already-docked vehicles when enabled.
    "Mods/DataStorageSolutions/Mono/Terminal/MoonPoolPageController.cs": [
        (re.compile(r'([ \t]*)_pullFromVehiclesToggleObj = GameObjectHelpers\.FindGameObject\(gameObject, "PullFromVehicles"\);'),
         r'\1_pullFromVehiclesToggleObj = GameObjectHelpers.FindGameObject(gameObject, "PullFromVehicles");' "\n"
         "\n"
         "            // The toggle shipped in the bottom-right corner; the docking page has\n"
         "            // an empty cell right under the blacklist button, so move it there.\n"
         "            var pullToggleRect = _pullFromVehiclesToggleObj != null\n"
         "                ? _pullFromVehiclesToggleObj.GetComponent<RectTransform>()\n"
         "                : null;\n"
         "            if (pullToggleRect != null)\n"
         "            {\n"
         "                pullToggleRect.anchorMin = new Vector2(0f, 0.5f);\n"
         "                pullToggleRect.anchorMax = new Vector2(0f, 0.5f);\n"
         "                pullToggleRect.pivot = new Vector2(0.5f, 0.5f);\n"
         "                pullToggleRect.anchoredPosition = new Vector2(158.5f, 190f);\n"
         "            }"),
        (re.compile(r"([ \t]*)_mono\.GetController\(\)\.Manager\.PullFromDockedVehicles = IsPullingFromVehicles\(\);"),
         r"\1_mono.GetController().Manager.PullFromDockedVehicles = IsPullingFromVehicles();\n"
         r"\1_mono.GetController().Manager.DockingManager?.RequestExtractDockedVehicles();"),
    ],
    # The slot prefab does not contain the "Pecentage" node the source looks up
    # (the bundle spells it "Percentage"), so FindChild returned null and the
    # whole Initialize aborted: no eject button, no progress readout.
    "Mods/DataStorageSolutions/Mono/Rack/DSSSlotController.cs": [
        (re.compile(
            r"[ \t]*if \(readerMesh != null\)\r?\n"
            r"\s*\{\r?\n"
            r"\s*readerMesh\.FindChild\(\"Header\"\)\.GetComponent<Text>\(\)\.text = slotName;\r?\n"
            r"\s*_readerPreloader = readerMesh\.FindChild\(\"Pecentage\"\)\.FindChild\(\"Bar\"\)\.GetComponent<Image>\(\);\r?\n"
            r"\s*_readerPreloaderPercentage = readerMesh\.FindChild\(\"Pecentage\"\)\.FindChild\(\"Percentage\"\)\.GetComponent<Text>\(\);\r?\n"
            r"\s*_readerPercentage = readerMesh\.FindChild\(\"Amount\"\)\.GetComponent<Text>\(\);\r?\n"
            r"\s*\}"),
         "            if (readerMesh != null)\n"
         "            {\n"
         "                var header = readerMesh.FindChild(\"Header\");\n"
         "                if (header != null) header.GetComponent<Text>().text = slotName;\n"
         "\n"
         "                var readerRoot = readerMesh.FindChild(\"Pecentage\") ?? readerMesh.FindChild(\"Percentage\");\n"
         "                if (readerRoot != null)\n"
         "                {\n"
         "                    var bar = readerRoot.FindChild(\"Bar\");\n"
         "                    if (bar != null) _readerPreloader = bar.GetComponent<Image>();\n"
         "                    var pct = readerRoot.FindChild(\"Percentage\");\n"
         "                    if (pct != null) _readerPreloaderPercentage = pct.GetComponent<Text>();\n"
         "                }\n"
         "\n"
         "                var amount = readerMesh.FindChild(\"Amount\");\n"
         "                if (amount != null) _readerPercentage = amount.GetComponent<Text>();\n"
         "            }"),
    ],
    # StorageContainer.OnConstructedChanged does not exist in the current build
    # and Harmony would abort the whole PatchAll. Constructable's version is the
    # live API (and the one the Below Zero branch already used).
    "Patches/StorageContainerPatches.cs": [
        (re.compile(r"#if SUBNAUTICA_STABLE\r?\n.*?#endif\r?\n", re.S),
         "    [HarmonyPatch(typeof(Constructable))]\n"
         "    [HarmonyPatch(nameof(Constructable.OnConstructedChanged))]\n"),
    ],
    # TooltipFactory.InventoryItem now takes TooltipData instead of ref string.
    # Keep the BZ branch and use Append: AppendFormat would treat '{' inside the
    # filter text as a format placeholder and throw.
    "Patches/ToolTipFactory_Patch.cs": [
        (re.compile(r"#if SUBNAUTICA\r?\n[ \t]*public static void GetToolTip\(InventoryItem item, ref string __result\)\r?\n"
                    r"#else\r?\n([ \t]*public static void GetToolTip\(InventoryItem item, TooltipData data\))\r?\n#endif"),
         r"\1"),
        (re.compile(r"#if SUBNAUTICA\r?\n[ \t]*__result = sb\.ToString\(\);\r?\n"
                    r"#else\r?\n([ \t]*data\.prefix\.Clear\(\);\r?\n[ \t]*data\.prefix\.AppendFormat\(sb\.ToString\(\)\);)\r?\n#endif"),
         r"\1"),
        (re.compile(r"data\.prefix\.AppendFormat\(sb\.ToString\(\)\);"),
         "data.prefix.Append(sb.ToString());"),
    ],
}

CSPROJ = """<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net472</TargetFramework>
    <AssemblyName>FCS_StorageSolutions</AssemblyName>
    <RootNamespace>FCS_StorageSolutions</RootNamespace>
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

namespace FCS_StorageSolutions
{
    /// <summary>
    /// BepInEx entry point for the Storage Solutions catalog.
    /// </summary>
    [BepInPlugin("com.fcstudios.storagesolutions", "FCS Storage Solutions (Nautilus Edition)", "1.0.1.26")]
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
                Logger.LogInfo("[FCS] Storage Solutions started");
            }
            catch (Exception ex)
            {
                Logger.LogError("[FCS] Storage Solutions failed to initialize: " + ex);
            }
        }
    }
}
"""


def rewrite(text):
    for pattern, replacement in REWRITES:
        text = pattern.sub(replacement, text)
    return text


def copy_sources(source_dir, dest_dir):
    csproj = source_dir / (source_dir.name + ".csproj")
    includes = re.findall(r'<Compile Include="([^"]+)"',
                          csproj.read_text(encoding="utf-8-sig", errors="replace"))
    count = 0
    for item in includes:
        rel = Path(item.replace("\\", "/"))
        if rel.parts[0] == "Properties":
            continue
        path = source_dir / rel
        if not path.exists():
            print("  WARN missing source:", item)
            continue
        target = dest_dir / rel
        target.parent.mkdir(parents=True, exist_ok=True)
        text = path.read_text(encoding="utf-8-sig", errors="replace")
        text = rewrite(text)
        extra = FILE_REWRITES.get(str(rel).replace("\\", "/"))
        if extra:
            for pattern, replacement in extra:
                text = pattern.sub(replacement, text)
        target.write_text(text, encoding="utf-8")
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
        print("  injected:", path.relative_to(source))


def main():
    if DEST.exists():
        shutil.rmtree(DEST)
    DEST.mkdir(parents=True)

    n = copy_sources(UP / "FCS_StorageSolutions", DEST)
    copy_common(DEST)
    inject(DEST)

    (DEST / "FCS_StorageSolutions.csproj").write_text(
        CSPROJ.format(version=VERSION, game=GAME), encoding="utf-8")
    (DEST / "Plugin.cs").write_text(PLUGIN, encoding="utf-8")
    (DEST / "language").mkdir(exist_ok=True)
    print("copied:", n, "Storage .cs into", DEST)


if __name__ == "__main__":
    main()
