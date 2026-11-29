"""Create the FCS_LifeSupportSolutions Nautilus/BepInEx project from upstream.

Same recipe as the Energy port: the GitHub sources are the compile baseline,
copied into src/FCS_LifeSupportSolutions with mechanical compatibility rewrites;
all SMLHelper/QModManager/FCSCommon types come from the compatibility layer in
FCS_AlterraHub. The factory DLL in work/fcs_release is the behavioural baseline.

Idempotent: only touches src/FCS_LifeSupportSolutions.
"""
import re
import shutil
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
UP = ROOT / "work/fcs_github/FCStudios_SubnauticaMods-master"
SRC = ROOT / "src"
DEST = SRC / "FCS_LifeSupportSolutions"
GAME = r"D:\game\steam\steamapps\common\Subnautica"
VERSION = "1.0.1.13"

REWRITES = [
    (re.compile(r"Oculus\.Newtonsoft\.Json"), "Newtonsoft.Json"),
    (re.compile(r"using Sprite = Atlas\.Sprite;"), "using Sprite = UnityEngine.Sprite;"),
    (re.compile(r"Atlas\.Sprite"), "UnityEngine.Sprite"),
    (re.compile(r"\[QModCore\]"), ""),
    (re.compile(r"\[QModPatch\]"), ""),
    # Removed in current builds / unused by the compatibility layer.
    (re.compile(r"CraftData\.GetPrefabForTechType\("), "FCSCompat.GetPrefabForTechType("),
    (re.compile(r"^[ \t]*using SMLHelper\.V2\.Json\.ExtensionMethods;[ \t]*\r?\n", re.M), ""),
    # The game added a static global TechData; recipe declarations must be fully
    # qualified so they keep resolving to the SMLHelper type.
    (re.compile(r"internal static TechData (\w+Ingredients) => new TechData"),
     r"internal static SMLHelper.V2.Crafting.TechData \1 => new SMLHelper.V2.Crafting.TechData"),
    # CraftData.GetItemSize is gone, the static game TechData keeps it.
    (re.compile(r"CraftData\.GetItemSize\("), "TechData.GetItemSize("),
    # Keep the full stack: Message alone hides which member failed.
    (re.compile(r"QuickLogger\.Error\(e\.Message\);"), "QuickLogger.Error(e.ToString());"),
    # HandReticle.SetInteractTextRaw no longer exists (only SetText/SetTextRaw).
    (re.compile(r'main\.SetInteractTextRaw\(AuxPatchers\.TakeMedKit\(\),""\);'),
     "main.SetTextRaw(HandReticle.TextType.Hand, AuxPatchers.TakeMedKit());\n"
     "                main.SetTextRaw(HandReticle.TextType.HandSubscript, string.Empty);"),
    (re.compile(r"main\.SetInteractTextRaw\(AuxPatchers\.TakeMedKit\(\),\s*\r?\n"
                r"\s*\$?\"Progress: \{Mathf\.FloorToInt\(_mono\.Container\.Progress \* 100\)\}%\"\);"),
     "main.SetTextRaw(HandReticle.TextType.Hand, AuxPatchers.TakeMedKit());\n"
     "                    main.SetTextRaw(HandReticle.TextType.HandSubscript,\n"
     "                        string.Format(FcsLocalization.Localize(\"Progress: {0}%\"),\n"
     "                            Mathf.FloorToInt(_mono.Container.Progress * 100)));"),
    (re.compile(r'main\.SetInteractTextRaw\(\$"\{Mod\.BaseOxygenTankFriendly\} - \{UnitID\}", _sb\.ToString\(\)\);'),
     "main.SetTextRaw(HandReticle.TextType.Hand,\n"
     "                FcsLocalization.Localize(Mod.BaseOxygenTankFriendly) + \" - \" + UnitID);\n"
     "            main.SetTextRaw(HandReticle.TextType.HandSubscript, _sb.ToString());"),
    # Oxygen tank hover subtitle: English literals never reached the dictionary.
    (re.compile(r'_sb\.Append\(\$"Pipe Connected"\);'),
     '_sb.Append(FcsLocalization.Localize("Pipe Connected"));'),
    (re.compile(r'_sb\.Append\(\$"Searching for Oxygen Pipe"\);'),
     '_sb.Append(FcsLocalization.Localize("Searching for Oxygen Pipe"));'),
    (re.compile(r'_sb\.Append\(\$"Pipe Connection Disabled\."\);'),
     '_sb.Append(FcsLocalization.Localize("Pipe Connection Disabled."));'),
    (re.compile(r'_sb\.Append\(\$"Active Tanks: \{Manager\.ActiveBaseOxygenTankCount\}, '
                r'Required Tank Count: \{requiredTankCount\}"\);'),
     '_sb.Append(string.Format(FcsLocalization.Localize("Active Tanks: {0}, Required Tank Count: {1}"),\n'
     '                Manager.ActiveBaseOxygenTankCount, requiredTankCount));'),
    # The prefab factory localises before instantiation; re-run on the live device
    # as soon as its controller starts.
    (re.compile(r"^([ \t]*)FCSAlterraHubService\.PublicAPI\.RegisterDevice\(this,", re.M),
     r"\1FcsLocalization.LocalizeChildText(gameObject);\n"
     r"\1FCSAlterraHubService.PublicAPI.RegisterDevice(this,"),
    # The blueprint description now explains what the tank is for and how to
    # hook it up (users kept asking whether it is a wearable tank).
    (re.compile(r'internal const string BaseOxygenTankDescription = "[^"]*";'),
     'internal const string BaseOxygenTankDescription = '
     '"Connects to a Floating Air Pump through the pipe network and provides breathable oxygen for your base while active. '
     'Mount it on the outside of a habitat, run a pipe to its inlet and keep the pump running: each connected tank covers part of the base\'s oxygen demand, '
     'so larger bases need more tanks. Move close to see running tanks versus the required count. '
     'The Base Utility Unit is an alternative that also supplies pressurized water.";'),
    # Pills now cost 10 food and 10 water instead of restoring 1 food.
    (re.compile(r"eatable\.waterValue = 0;\r?\n(\s*)eatable\.foodValue = 1;"),
     r"eatable.waterValue = -10f;\n\1eatable.foodValue = -10f;"),
    # The KitType variant existed only so the FCS store could sell a kit for the
    # tank. The tank is hidden now, so the kit must not be purchasable either.
    (re.compile(r"[ \t]*var baseOxygenTankPatchKit = new BaseOxygenTankPatch\([^;]+;\r?\n"
                r"[ \t]*baseOxygenTankPatchKit\.Patch\(\);[ \t]*\r?\n"),
     "                // Tank kit (store entry) removed with the hidden blueprint.\n"),
    # The game's TempSave folder is discarded after its own save pass; resolve
    # the real slot instead.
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
    # The pills are described as a boost but upstream never touched movement:
    # the only effect was forcing Survival.GetWeaknessSpeedScalar to 1 (normal
    # speed while starving) plus invincibility. Give them a real, visible swim
    # boost through UnderwaterMotor.playerSpeedModifier (the game only ever sets
    # it to 1, so raising it while active and restoring afterwards is safe).
    (re.compile(r'The red adrenaline pill refills your adrenaline bar to give you a 2 minute boost, returning your speed to normal when you are extremely hungry or thirstyy?\.'),
     'Refills your adrenaline bar for 2 minutes: instantly restores 80 oxygen, halves oxygen use, boosts swim and Seaglide speed by 70%, keeps your speed normal even when starving or dehydrated, and blocks all damage. Side effect: consumes 10 food and 10 water.'),
    (re.compile(r'The green adrenaline pill refills your adrenaline bar to give you a 1 minute boost, returning your speed to normal when you are extremely hungry or thirstyy?\.'),
     'Refills your adrenaline bar for 1 minute: instantly restores 80 oxygen, halves oxygen use, boosts swim and Seaglide speed by 70%, keeps your speed normal even when starving or dehydrated, and blocks all damage. Side effect: consumes 10 food and 10 water.'),
    (re.compile(r'The blue adrenaline pill refills your adrenaline bar to give you a 30 second boost, returning your speed to normal when you are extremely hungry or thirstyy?\.'),
     'Refills your adrenaline bar for 30 seconds: instantly restores 80 oxygen, halves oxygen use, boosts swim and Seaglide speed by 70%, keeps your speed normal even when starving or dehydrated, and blocks all damage. Side effect: consumes 10 food and 10 water.'),
]

FILE_REWRITES = {
    # Nautilus applies custom language rows when the game loads its language,
    # which happens before our plugins register theirs, so Language.main returns
    # the English fallback for ALS_* keys. Ask our own dictionary first.
    "Configuration/AuxPatchers.cs": [
        (re.compile(r"private static string GetLanguage\(string key\)\r?\n\s*\{\r?\n"
                    r"\s*return LanguageDictionary\.ContainsKey\(key\) \? Language\.main\.Get\(key\) : \"N/A\";\r?\n"
                    r"\s*\}"),
         "private static string GetLanguage(string key)\n"
         "        {\n"
         "            if (!LanguageDictionary.TryGetValue(key, out var english)) return \"N/A\";\n"
         "\n"
         "            string translated = FcsLocalization.Translate(\"Chinese (Simplified)\", key);\n"
         "            if (!string.Equals(translated, key, System.StringComparison.Ordinal)) return translated;\n"
         "\n"
         "            return Language.main.Get(key);\n"
         "        }"),
    ],
    # The "KitType" variant only exists to create the store entry, but upstream
    # also registered it as a buildable: the builder showed a second
    # "Base Oxygen Tank" whose recipe was a leftover from another mod
    # (TrashRecyclerIngredients). Keep the TechType (the store needs it) and drop
    # it from the build menu.
    "Mods/OxygenTank/Buildable/BaseOxygenTankPatch.cs": [
        # The tank only participates in the optional "require a utility unit for
        # oxygen" rule, which ships disabled; with vanilla base oxygen intact it
        # has no gameplay effect. Keep the TechType (placed tanks in old saves
        # still load) but never list it in the builder or the PDA databank.
        (re.compile(r"([ \t]*)private TechType kitTechType = TechType\.None;"),
         r"\1private TechType kitTechType = TechType.None;\n\n"
         r"\1public override bool HiddenFromBuildMenu => true;"),
    ],
    # A shader failure used to bubble out of LoadAsset, GetPrefab returned null
    # and the patcher then had no prefab at all (blueprint click did nothing).
    # Keep the model even when the material pass fails.
    "Buildable/ModelPrefab.cs": [
        (re.compile(r"^([ \t]*)AlterraHub\.ReplaceShadersV2\(prefab\);", re.M),
         r"\1try\n"
         r"\1{\n"
         r"\1    AlterraHub.ReplaceShadersV2(prefab);\n"
         r"\1}\n"
         r"\1catch (Exception shaderEx)\n"
         r"\1{\n"
         r'\1    QuickLogger.Warning("[FCS] Shader pass failed for " + prefabName + ": " + shaderEx.Message);\n'
         r"\1}"),
    ],
    # Consuming a pill threw a NullReferenceException: the cached adrenaline
    # component is only created by GetWeaknessSpeedScalar, which never runs on a
    # healthy player. Harmony aborts the original method on a prefix exception,
    # so left clicking a pill did nothing at all.
    "Patches/Survival_Patch.cs": [
        (re.compile(
            r"[ \t]*var comp = useObj\.GetComponent<PillComponent>\(\);\r?\n"
            r"\r?\n"
            r"\s*if \(comp != null\)\r?\n"
            r"\s*\{\r?\n"
            r"\s*Survival_GetWeaknessSpeedScalar\.PlayerAdrenaline\.AddAdrenaline\(comp\);\r?\n"
            r"\s*\}"),
         "            if (useObj == null) return;\n"
         "\n"
         "            var comp = useObj.GetComponent<PillComponent>();\n"
         "            if (comp == null) return;\n"
         "\n"
         "            // GetWeaknessSpeedScalar only runs when the player is weak, so\n"
         "            // this cache is normally null. Never dereference it blindly.\n"
         "            var adrenaline = Survival_GetWeaknessSpeedScalar.PlayerAdrenaline;\n"
         "            if (adrenaline == null && Player.main != null)\n"
         "            {\n"
         "                adrenaline = Player.main.gameObject.EnsureComponent<PlayerAdrenaline>();\n"
         "                Survival_GetWeaknessSpeedScalar.PlayerAdrenaline = adrenaline;\n"
         "            }\n"
         "\n"
         "            if (adrenaline != null) adrenaline.AddAdrenaline(comp);"),
    ],
    "Mods/EnergyPillVendingMachine/mono/PlayerAdrenaline.cs": [
        (re.compile(
            r"        public void Update\(\)\r?\n        \{\r?\n"
            r"            AdrenalineLevel = Mathf\.Clamp\(AdrenalineLevel - DayNightCycle\.main\.deltaTime, 0, MaxAdrenaline\);\r?\n"
            r"            Percentage = AdrenalineLevel / MaxAdrenaline;\r?\n"
            r"        \}"),
         "        private const float SpeedMultiplier = 1.7f;\n"
         "        private UnderwaterMotor _motor;\n"
         "        private bool _invincibleOwned;\n"
         "\n"
         "        public void Update()\n"
         "        {\n"
         "            AdrenalineLevel = Mathf.Clamp(AdrenalineLevel - DayNightCycle.main.deltaTime, 0, MaxAdrenaline);\n"
         "            Percentage = AdrenalineLevel / MaxAdrenaline;\n"
         "            ApplySpeedBoost();\n"
         "            ApplyInvincibility();\n"
         "        }\n"
         "\n"
         "        /// <summary>\n"
         "        /// UnderwaterMotor.playerSpeedModifier is 1 everywhere in the game, so\n"
         "        /// raising it while adrenaline is active is safe and gives the pill a\n"
         "        /// visible effect instead of only cancelling the starvation penalty.\n"
         "        /// </summary>\n"
         "        private void ApplySpeedBoost()\n"
         "        {\n"
         "            if (Player.main == null) return;\n"
         "\n"
         "            if (_motor == null && Player.main.playerController != null)\n"
         "            {\n"
         "                _motor = Player.main.playerController.underWaterController as UnderwaterMotor;\n"
         "            }\n"
         "\n"
         "            if (_motor == null) return;\n"
         "\n"
         "            float target = HasAdrenaline ? SpeedMultiplier : 1f;\n"
         "            if (Mathf.Abs(_motor.playerSpeedModifier - target) > 0.0001f)\n"
         "            {\n"
         "                _motor.playerSpeedModifier = target;\n"
         "            }\n"
         "        }\n"
         "\n"
         "        /// <summary>\n"
         "        /// The pill must block every damage source (gas pods included), and\n"
         "        /// GetWeaknessSpeedScalar is not called every frame, so the flag is\n"
         "        /// maintained here and only cleared when this component set it.\n"
         "        /// </summary>\n"
         "        private void ApplyInvincibility()\n"
         "        {\n"
         "            if (Player.main == null || Player.main.liveMixin == null) return;\n"
         "\n"
         "            if (HasAdrenaline)\n"
         "            {\n"
         "                if (!Player.main.liveMixin.invincible)\n"
         "                {\n"
         "                    Player.main.liveMixin.invincible = true;\n"
         "                    _invincibleOwned = true;\n"
         "                }\n"
         "            }\n"
         "            else if (_invincibleOwned)\n"
         "            {\n"
         "                Player.main.liveMixin.invincible = false;\n"
         "                _invincibleOwned = false;\n"
         "            }\n"
         "        }\n"
         "\n"
         "        private void OnDisable()\n"
         "        {\n"
         "            if (_motor != null) _motor.playerSpeedModifier = 1f;\n"
         "            if (_invincibleOwned && Player.main != null && Player.main.liveMixin != null)\n"
         "            {\n"
         "                Player.main.liveMixin.invincible = false;\n"
         "                _invincibleOwned = false;\n"
         "            }\n"
         "        }\n"
         "\n"
         "        private void OnDestroy()\n"
         "        {\n"
         "            if (_motor != null) _motor.playerSpeedModifier = 1f;\n"
         "            if (_invincibleOwned && Player.main != null && Player.main.liveMixin != null)\n"
         "            {\n"
         "                Player.main.liveMixin.invincible = false;\n"
         "                _invincibleOwned = false;\n"
         "            }\n"
         "        }"),
    ],
    # The weakness prefix used to own liveMixin.invincible and cleared it even
    # when another system (god mode, another mod) had set it. PlayerAdrenaline
    # now maintains the flag; the prefix only cancels the speed penalty.
    "Patches/Survival_Patch.cs": [
        (re.compile(r"[ \t]*if \(!PlayerAdrenaline\.HasAdrenaline\)\r?\n"
                    r"\s*\{\r?\n"
                    r"\s*Player\.main\.liveMixin\.invincible = false;\r?\n"
                    r"\s*return true;\r?\n"
                    r"\s*\}\r?\n"
                    r"\s*Player\.main\.liveMixin\.invincible = true;\r?\n"
                    r"\s*__result = 1;"),
         "            if (!PlayerAdrenaline.HasAdrenaline) return true;\n"
         "            __result = 1;"),
    ],
    # Start() calls TurnOffDevice() before Initialize() ever resolves _canvas when
    # the device has no manager yet, which spammed a NullReferenceException.
    "Mods/BaseUtilityUnit/Mono/BaseUtilityUnitController.cs": [
        (re.compile(r"public override void TurnOffDevice\(\)\r?\n\s*\{\r?\n\s*_canvas\.SetActive\(false\);\r?\n\s*\}"),
         "public override void TurnOffDevice()\n        {\n"
         "            if (_canvas != null) _canvas.SetActive(false);\n        }"),
        (re.compile(r"public override void TurnOnDevice\(\)\r?\n\s*\{\r?\n\s*_canvas\.SetActive\(true\);\r?\n\s*\}"),
         "public override void TurnOnDevice()\n        {\n"
         "            if (_canvas != null) _canvas.SetActive(true);\n        }"),
    ],
    # The HUD anchor lookup dereferenced the whole ScreenCanvas chain; if the
    # game ever renames a node the postfix threw on every power-indicator init.
    "Patches/PowerIndicatorPatch.cs": [
        (re.compile(
            r"[ \t]*var prefab = GameObject\.Instantiate\(ModelPrefab\.PillHudPrefab\);\r?\n"
            r"\s*var hudTransform = GameObject\.Find\(\"ScreenCanvas\"\)\.transform\.Find\(\"HUD\"\)\.Find\(\"Content\"\)\.Find\(\"BarsPanel\"\);\r?\n"
            r"(\s*)prefab\.transform\.SetParent\(hudTransform, false\);"),
         "            if (ModelPrefab.PillHudPrefab == null) return;\n"
         "            var prefab = GameObject.Instantiate(ModelPrefab.PillHudPrefab);\n"
         "            var screenCanvas = GameObject.Find(\"ScreenCanvas\");\n"
         "            var hudTransform = screenCanvas != null\n"
         "                ? screenCanvas.transform.Find(\"HUD\")?.Find(\"Content\")?.Find(\"BarsPanel\")\n"
         "                : null;\n"
         "            if (hudTransform == null)\n"
         "            {\n"
         "                UnityEngine.Debug.LogWarning(\"[FCS] Life Support HUD anchor missing; adrenaline bar disabled\");\n"
         "                UnityEngine.Object.Destroy(prefab);\n"
         "                return;\n"
         "            }\n"
         r"\1prefab.transform.SetParent(hudTransform, false);"),
    ],
}


CSPROJ = """<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net472</TargetFramework>
    <AssemblyName>FCS_LifeSupportSolutions</AssemblyName>
    <RootNamespace>FCS_LifeSupportSolutions</RootNamespace>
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

namespace FCS_LifeSupportSolutions
{
    /// <summary>
    /// BepInEx entry point for the Life Support Solutions catalog.
    /// </summary>
    [BepInPlugin("com.fcstudios.lifesupportsolutions", "FCS Life Support Solutions (Nautilus Edition)", "1.0.1.13")]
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
                Logger.LogInfo("[FCS] Life Support Solutions started");
            }
            catch (Exception ex)
            {
                Logger.LogError("[FCS] Life Support Solutions failed to initialize: " + ex);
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
    """Copy only the files the original (non-SDK) csproj actually compiled."""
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

    n = copy_sources(UP / "FCS_LifeSupportSolutions", DEST)
    copy_common(DEST)
    inject(DEST)

    (DEST / "FCS_LifeSupportSolutions.csproj").write_text(
        CSPROJ.format(version=VERSION, game=GAME), encoding="utf-8")
    (DEST / "Plugin.cs").write_text(PLUGIN, encoding="utf-8")
    (DEST / "language").mkdir(exist_ok=True)
    print("copied:", n, "LifeSupport .cs into", DEST)


if __name__ == "__main__":
    main()
