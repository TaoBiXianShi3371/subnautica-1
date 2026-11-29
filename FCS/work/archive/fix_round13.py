"""Round 13: freestanding-device manager, tooltip localization, ore consumer HUD,
destination depot detection, and removal of two runtime exceptions.

Idempotent: each step checks a marker before patching.
"""
import shutil
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"
COMPAT = HUB / "Compat"
INJECT = ROOT / "work/inject/FCS_AlterraHub/Compat"
TRANSLATIONS = ROOT / "work/fcs_translations.py"


def patch(path, old, new, label):
    if not path.exists():
        print("  MISSING", path)
        return False
    text = path.read_text(encoding="utf-8")
    if new.strip() and new.strip() in text:
        print("  already applied:", label)
        return False
    if old not in text:
        print("  PATTERN MISS:", label)
        return False
    path.write_text(text.replace(old, new, 1), encoding="utf-8")
    print("  patched:", label)
    return True


# ---------------------------------------------------------------- 1. dictionary
R13 = {
    # Ore Consumer HUD (baked uGUI Text in fcsalterrahubbundle)
    "Ore Consumer": "矿石消耗机",
    "ADD ORES": "添加矿石",
    "CLOSE": "关闭",
    "Speed": "速度",
    "Low": "低",
    "Medium": "中",
    "High": "高",
    "Normal": "正常",
    "VeryLow": "极低",
    "VeryHigh": "极高",
    "Changes to speed slider, will take affect  after current ore is processed.":
        "更改速度滑块将在当前矿石处理完成后生效。",
    "Changes to speed slider, will take affect after current ore is processed.":
        "更改速度滑块将在当前矿石处理完成后生效。",
    "Warning this device may cause nausea from the vibrations.":
        "警告：本设备的震动可能引起眩晕。",
    "EMPTY": "空",
    "DONE": "完成",
    "Base Selection": "基地选择",
    # Vanilla tooltip strings (registered as Tooltip_<ClassID> language lines)
    "This card lets you access your Alterra Account. You must have this card with you to make Alterra Hub purchases.":
        "使用此卡访问您的 Alterra 账户。进行 Alterra Hub 购物时必须随身携带此卡。",
    "Holds delivered AlterraHub Orders for pickup.":
        "存放已送达的 AlterraHub 订单，供您领取。",
    "Receives Transport Drones to transfer items to and from the AlterraHub Depot.":
        "接收无人运输机，在 AlterraHub 仓库之间运送物品。",
    "FCS_AlterraHub": "FCS 阿尔特拉中心",
    "Depot Not Built At Base": "本基地尚未建造提货站",
}


def dictionary():
    text = TRANSLATIONS.read_text(encoding="utf-8")
    if "R13_SCREENSHOTS" not in text:
        lines = ["\n\n# Round 13: Ore Consumer HUD, base-selection dialog, and vanilla\n",
                 "# tooltip captions reported by the tester.\n",
                 "R13_SCREENSHOTS = {\n"]
        for key, value in R13.items():
            lines.append("    %r: %r,\n" % (key, value))
        lines.append("}\nEXTRA.update(R13_SCREENSHOTS)\n")
        TRANSLATIONS.write_text(text + "".join(lines), encoding="utf-8")
        print("  patched: round-13 translations")
    else:
        print("  already applied: round-13 translations")


# ---------------------------------------------------------------- 2. Tooltip_* language lines
def tooltip_lines():
    path = COMPAT / "SmlAssets.cs"
    old = """                string chineseName = FcsLocalization.Translate("Chinese (Simplified)", FriendlyName);
                string chineseDescription = FcsLocalization.Translate("Chinese (Simplified)", Description);"""
    new = """                string chineseName = FcsLocalization.Translate("Chinese (Simplified)", FriendlyName.Trim());
                string chineseDescription = FcsLocalization.Translate("Chinese (Simplified)", Description.Trim());"""
    patch(path, old, new, "trim dictionary lookups")

    old2 = """                        Nautilus.Handlers.LanguageHandler.SetLanguageLine(ClassID + "Description",
                            chineseDescription, "Chinese (Simplified)");
                    }"""
    new2 = """                        Nautilus.Handlers.LanguageHandler.SetLanguageLine(ClassID + "Description",
                            chineseDescription, "Chinese (Simplified)");
                        // TooltipFactory.techTypeTooltipStrings is a
                        // CachedEnumString<TechType>("Tooltip_"), so vanilla
                        // tooltips look up "Tooltip_" + techType.ToString().
                        // Without this row the game falls back to the English
                        // description even when the item name is Chinese.
                        string[] tooltipKeys = {
                            "Tooltip_" + ClassID,
                            "Tooltip_" + ((int)TechType),
                            "Tooltip_" + ClassID + "Description",
                            ClassID + "_Description"
                        };
                        foreach (string tooltipKey in tooltipKeys)
                        {
                            Nautilus.Handlers.LanguageHandler.SetLanguageLine(
                                tooltipKey, chineseDescription, "Chinese (Simplified)");
                        }
                    }"""
    patch(path, old2, new2, "register Tooltip_<ClassID> Chinese rows")


# ---------------------------------------------------------------- 3. mod name patch
TOOLTIP_PATCH = r'''using System;
using System.Text;
using HarmonyLib;
using UnityEngine;

/// <summary>
/// Nautilus' TooltipPatcher appends the owning assembly name (FCS_AlterraHub)
/// directly to the tooltip StringBuilder, bypassing the language system. Patch
/// the vanilla tooltip builders and substitute the caption from the external
/// language files. No Chinese literal lives in this source.
/// </summary>
internal static class FcsTooltipLocalizer
{
    public static void Replace(StringBuilder sb)
    {
        if (sb == null) return;
        try
        {
            string label = FcsLocalization.Localize("FCS_AlterraHub");
            if (string.Equals(label, "FCS_AlterraHub", StringComparison.Ordinal)) return;
            if (sb.ToString().IndexOf("FCS_AlterraHub", StringComparison.Ordinal) < 0) return;
            sb.Replace("FCS_AlterraHub", label);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[FCS] Tooltip caption localization failed: " + ex.Message);
        }
    }
}

[HarmonyPatch(typeof(TooltipFactory), "BuildTech",
    new Type[] { typeof(TechType), typeof(bool), typeof(TooltipData) })]
internal static class FcsTooltipBuildTechPatch
{
    private static void Postfix(TooltipData data)
    {
        if (data != null) FcsTooltipLocalizer.Replace(data.prefix);
    }
}

[HarmonyPatch(typeof(TooltipFactory), "ItemCommons",
    new Type[] { typeof(StringBuilder), typeof(TechType), typeof(GameObject) })]
internal static class FcsTooltipItemCommonsPatch
{
    private static void Postfix(StringBuilder sb)
    {
        FcsTooltipLocalizer.Replace(sb);
    }
}

/// <summary>
/// Nautilus writes the owning assembly name into every modded item's tooltip
/// through this internal helper, bypassing the language system entirely.
/// Intercept it and emit the caption from the external dictionary instead.
/// Assemblies without a translation fall through to the original behaviour,
/// so other mods are unaffected.
/// </summary>
[HarmonyPatch]
internal static class FcsNautilusModNamePatch
{
    private static System.Reflection.MethodBase TargetMethod()
    {
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            var type = asm.GetType("Nautilus.Patchers.TooltipPatcher");
            if (type == null) continue;
            var method = type.GetMethod("WriteModNameFromAssembly",
                System.Reflection.BindingFlags.Static |
                System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.NonPublic);
            if (method != null) return method;
        }
        return null;
    }

    private static bool Prefix(StringBuilder sb, System.Reflection.Assembly assembly)
    {
        if (sb == null || assembly == null) return true;
        try
        {
            string name = assembly.GetName().Name;
            string label = FcsLocalization.Localize(name);
            if (string.Equals(label, name, StringComparison.Ordinal)) return true;
            sb.AppendFormat("\n<size=23><color=#00ffffff>{0}</color></size>", label);
            return false;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[FCS] Mod name caption failed: " + ex.Message);
            return true;
        }
    }
}'''


def mod_name():
    for folder in (COMPAT, INJECT):
        f = folder / "FcsTooltipLocalizer.cs"
        if not f.exists() or "FcsTooltipBuildTechPatch" not in f.read_text(encoding="utf-8"):
            f.write_text(TOOLTIP_PATCH, encoding="utf-8")
            print("  wrote FcsTooltipLocalizer.cs in", folder.parent.name)


# ---------------------------------------------------------------- 4. freestanding manager
def base_manager():
    p = HUB / "Mono/BaseManager.cs"
    old = """        public BaseManager(SubRoot habitat)
        {
            if (habitat == null) return;
            Habitat = habitat;
            
            BaseComponent = Habitat.GetComponent<Base>();
            _baseHullStrength = Habitat.GetComponent<BaseHullStrength>();
            BaseID = habitat.gameObject.gameObject?.GetComponentInChildren<PrefabIdentifier>()?.Id;

            FCSAlterraHubService.PublicAPI.RegisterBase(this);
            
            _registeredDevices = new Dictionary<string, FcsDevice>();
            _baseTechLights = new Dictionary<string, TechLight>();
            Initialize(habitat);
            Player_Patches.OnPlayerUpdate += Update;

        }"""
    new = """        public BaseManager(SubRoot habitat)
        {
            Habitat = habitat;

            // Devices built on modded platforms (HabitatPlatform) or outside a
            // vanilla base have no SubRoot. They still need a manager so power
            // queries, device lookups and the depot check do not dereference
            // null every frame. This lightweight manager is a pure container:
            // it never ticks and never consumes base power.
            if (habitat != null)
            {
                BaseComponent = Habitat.GetComponent<Base>();
                _baseHullStrength = Habitat.GetComponent<BaseHullStrength>();
                BaseID = habitat.gameObject.gameObject?.GetComponentInChildren<PrefabIdentifier>()?.Id;
                FCSAlterraHubService.PublicAPI.RegisterBase(this);
            }
            else
            {
                BaseID = "FCS_FREESTANDING";
            }

            _registeredDevices = new Dictionary<string, FcsDevice>();
            _baseTechLights = new Dictionary<string, TechLight>();
            if (habitat != null)
            {
                Initialize(habitat);
                Player_Patches.OnPlayerUpdate += Update;
            }
        }

        private static BaseManager _fallback;

        /// <summary>Shared manager for devices that are not attached to a vanilla base.</summary>
        public static BaseManager Fallback
        {
            get
            {
                if (_fallback == null) _fallback = new BaseManager(null);
                return _fallback;
            }
        }"""
    patch(p, old, new, "BaseManager null-safe constructor + Fallback")

    old2 = """        public PowerSystem.Status GetPowerState()
        {
            if (Habitat?.powerRelay?.GetPowerStatus() == null)
            {
                QuickLogger.DebugError("GetPowerState returned null");
            }
            return Habitat?.powerRelay?.GetPowerStatus() ?? PowerSystem.Status.Offline;
        }"""
    new2 = """        public PowerSystem.Status GetPowerState()
        {
            if (Habitat == null) return PowerSystem.Status.Normal;
            if (Habitat?.powerRelay?.GetPowerStatus() == null)
            {
                QuickLogger.DebugError("GetPowerState returned null");
            }
            return Habitat?.powerRelay?.GetPowerStatus() ?? PowerSystem.Status.Offline;
        }"""
    patch(p, old2, new2, "GetPowerState freestanding fallback")

    old3 = """                _registeredDevices.Add(device.UnitID, device);
                GlobalNotifyByID(String.Empty, "DeviceBuiltUpdate");"""
    new3 = """                _registeredDevices.Add(device.UnitID, device);
                if (Habitat != null) GlobalNotifyByID(String.Empty, "DeviceBuiltUpdate");"""
    patch(p, old3, new3, "RegisterDevice skips global notify on fallback")

    svc = HUB / "Registration/FCSAlterraHubService.cs"
    old4 = """            if (string.IsNullOrEmpty(device.BaseId))
            {
                var subRoot = device.gameObject.GetComponentInParent<SubRoot>();
                if (subRoot != null)
                {
                    device.BaseId = subRoot.gameObject.GetComponent<PrefabIdentifier>().Id;
                }
                else
                {
                    QuickLogger.DebugError($"Failed to Setup the Base Manager for device {device.UnitID} with prefab id {device.GetPrefabID()} - Subroot returned null");
                    return;
                }
            }

            var manager = BaseManager.FindManager(device.BaseId);
            if (manager != null)
            {
                device.Manager = manager;
                manager.RegisterDevice(device);
            }"""
    new4 = """            if (string.IsNullOrEmpty(device.BaseId))
            {
                var subRoot = device.gameObject.GetComponentInParent<SubRoot>();
                if (subRoot != null)
                {
                    device.BaseId = subRoot.gameObject.GetComponent<PrefabIdentifier>().Id;
                }
            }

            var manager = string.IsNullOrEmpty(device.BaseId)
                ? BaseManager.Fallback
                : (BaseManager.FindManager(device.BaseId) ?? BaseManager.Fallback);
            device.Manager = manager;
            manager.RegisterDevice(device);"""
    patch(svc, old4, new4, "BaseManagerSetup attaches freestanding devices")

    port = HUB / "Mods/AlterraHubFabricatorBuilding/Mono/DroneSystem/AlterraDronePortController.cs"
    old5 = """        internal bool HasDepot()
        {
            return Manager?.GetDevices(Mod.AlterraHubDepotTabID)?.Any() ?? false;
        }"""
    new5 = """        internal bool HasDepot()
        {
            try
            {
                if (Manager?.GetDevices(Mod.AlterraHubDepotTabID)?.Any() ?? false) return true;
                // A depot built on a modded platform can belong to a different
                // manager than the port. Fall back to the global registry.
                return FCSAlterraHubService.PublicAPI
                    .GetRegisteredDevicesOfId(Mod.AlterraHubDepotTabID).Count > 0;
            }
            catch (System.Exception)
            {
                return false;
            }
        }"""
    patch(port, old5, new5, "HasDepot global fallback")


# ---------------------------------------------------------------- 5. runtime exceptions
def exceptions():
    checkout = HUB / "Mods/FCSPDA/Mono/Dialogs/CheckOutPopupDialogWindow.cs"
    old = """        private bool MakePurchase()
        {
            var totalSize = new List<Vector2int>();
            foreach (CartItem cartItem in _cart.GetItems())
            {
                for (int i = 0; i < cartItem.ReturnAmount; i++)
                {
#if SUBNAUTICA
                    totalSize.Add(FcsLegacy.Invoke(typeof(CraftData), "GetItemSize", cartItem.TechType));
#else
                    totalSize.Add(TechData.GetItemSize(cartItem.TechType));
#endif
                }
            }

            //if (!Inventory.main.container.HasRoomFor(totalSize))
            //{
            //    QuickLogger.ModMessage(Buildables.AlterraHub.InventoryFull());
            //    return false;
            //}

            if (SelectedDestination == null)"""
    new = """        private bool MakePurchase()
        {
            // The accumulated item-size list was dead code (the HasRoomFor
            // check below is commented out) and called a CraftData overload
            // removed in current builds, raising RuntimeBinderException on
            // every purchase click. Inventory space is validated by the game
            // itself when the ordered items are delivered.
            if (SelectedDestination == null)"""
    patch(checkout, old, new, "MakePurchase removes dead size accumulation")

    player = HUB / "Patches/PlayerPatch.cs"
    old2 = """        private static void AddUnlockedEncyclopediaEntries(List<Dictionary<string, List<EncyclopediaEntryData>>> encyclopediaEntries)
        {
            foreach (var data in from entry in encyclopediaEntries from data in entry from entryData in data.Value where entryData.Unlocked select data)"""
    new2 = """        private static void AddUnlockedEncyclopediaEntries(List<Dictionary<string, List<EncyclopediaEntryData>>> encyclopediaEntries)
        {
            if (encyclopediaEntries == null) return;
            foreach (var data in from entry in encyclopediaEntries where entry != null
                                 from data in entry where data.Value != null
                                 from entryData in data.Value where entryData != null && entryData.Unlocked
                                 select data)"""
    patch(player, old2, new2, "encyclopedia initialization null-safe")

    old3 = 'QuickLogger.Warning("FCS PDA initialization partially failed: " + ex.Message);'
    new3 = 'QuickLogger.Warning("FCS PDA initialization partially failed: " + ex);'
    patch(player, old3, new3, "PDA init warning includes stack trace")


# ---------------------------------------------------------------- 6. Ore Consumer HUD localization
def ore_hud():
    p = HUB / "Patches/PowerIndicatorPatch.cs"
    old = """            _powerSlider.SetValueWithoutNotify(sender.GetSpeedMultiplier());
            ChangeSpeedLabelText(((SpeedModes)sender.GetSpeedMultiplier()).ToString());
            _isOpen = true;"""
    new = """            _powerSlider.SetValueWithoutNotify(sender.GetSpeedMultiplier());
            ChangeSpeedLabelText(FcsLocalization.Localize(
                ((SpeedModes)sender.GetSpeedMultiplier()).ToString()));
            FcsLocalization.LocalizeChildText(gameObject);
            _isOpen = true;"""
    patch(p, old, new, "Ore Consumer HUD localized on open")

    controller = HUB / "Mods/OreConsumer/Mono/OreConsumerController.cs"
    old2 = """            InvokeRepeating(nameof(UpdateVisibleElements),1,1);"""
    new2 = """            FcsLocalization.LocalizeChildText(gameObject);
            InvokeRepeating(nameof(UpdateVisibleElements),1,1);"""
    patch(controller, old2, new2, "Ore Consumer device labels localized")

    old3 = """            var isPowered = !_isBreakerTripped && Manager.GetPowerState() != PowerSystem.Status.Offline;"""
    new3 = """            if (_antenna == null) return;
            var isPowered = !_isBreakerTripped && (Manager == null
                || Manager.GetPowerState() != PowerSystem.Status.Offline);"""
    patch(controller, old3, new3, "UpdateVisibleElements null-safe")

    old4 = """            if (Manager == null)
            {
                VoiceNotificationSystem.main.ShowSubtitle(AlterraHub.MustBeBuiltOnBasePlatform());
                return;
            }

            OreConsumerHUD.Main.Show(this);"""
    new4 = """            // Devices on modded platforms now get a fallback BaseManager, so
            // a null Manager is no longer a reason to block the HUD.
            OreConsumerHUD.Main.Show(this);"""
    patch(controller, old4, new4, "Ore Consumer HUD opens on modded platforms")


def main():
    dictionary()
    tooltip_lines()
    mod_name()
    base_manager()
    exceptions()
    ore_hud()
    for name in ("SmlAssets.cs", "FcsTooltipLocalizer.cs", "FcsLocalization.cs"):
        s = COMPAT / name
        if s.exists():
            shutil.copy2(s, INJECT / name)
    print("round 13 patches applied")


if __name__ == "__main__":
    main()
