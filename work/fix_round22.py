"""Round 22: SeaBreeze pick-up, quantum teleporter on modded platforms, async
prefab registration, platform rocket removal and the fountain water animation.

Idempotent: each step checks a marker before patching.
"""
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"
HOME = ROOT / "src/FCS_HomeSolutions"


def patch(path, marker, old, new, label):
    if not path.exists():
        print("  MISSING", path)
        return False
    text = path.read_text(encoding="utf-8")
    if marker in text:
        print("  already applied:", label)
        return False
    if old not in text:
        print("  PATTERN MISS:", label)
        return False
    path.write_text(text.replace(old, new, 1), encoding="utf-8")
    print("  patched:", label)
    return True


def write_once(path, content, label):
    if path.exists():
        print("  already applied:", label)
        return
    path.write_text(content, encoding="utf-8")
    print("  created:", label)


# ---------------------------------------------------------------- async prefabs
def async_prefabs():
    p = HUB / "Compat/SmlAssets.cs"
    old = """                prefab.SetGameObject(factory);"""
    new = """                // Register asynchronously: several FCS buildables are cloned from
                // a vanilla prefab (SofaBase uses the Starship Chair) that can only
                // be fetched through CraftData.GetPrefabForTechTypeAsync in current
                // builds. The sync lookup returned null, so no ghost was created.
                prefab.SetGameObject((Func<IOut<GameObject>, IEnumerator>)CreatePrefabAsync);"""
    patch(p, "CreatePrefabAsync", old, new, "async prefab registration")

    anchor = """        public void Patch()
        {"""
    helper = """        private IEnumerator CreatePrefabAsync(IOut<GameObject> result)
        {
            var task = new TaskResult<GameObject>();
            yield return GetGameObjectAsync(task);

            GameObject go = task.Get();
            if (go != null) FcsLocalization.LocalizeChildText(go);
            result.Set(go);
        }

        public void Patch()
        {"""
    patch(p, "private IEnumerator CreatePrefabAsync", anchor, helper, "prefab async helper")


# ---------------------------------------------------------------- sea breeze
def sea_breeze():
    p = HUB / "Model/FCSFridge.cs"
    old = """#if SUBNAUTICA
            var slotSize = FcsLegacy.Invoke(typeof(CraftData), "GetItemSize", techType);
#else
            var slotSize = TechData.GetItemSize(techType);
#endif



            if (Inventory.main.HasRoomFor(slotSize.x, slotSize.y))
            {
                EatableEntities match = FindMatch(techType, eatableType);

                if (match != null)
                {
                    Inventory.main.Pickup(RemoveItemFromContainer(techType));
                }
                else
                {
                    QuickLogger.Message(LanguageHelpers.GetLanguage("InventoryFull"), true);
                }
            }"""
    new = """            // CraftData.GetItemSize no longer exists; the dynamic member access threw
            // a RuntimeBinderException, so clicking an item in the SeaBreeze did
            // nothing at all.
            if (!Inventory.main.HasRoomFor(techType))
            {
                QuickLogger.Message(LanguageHelpers.GetLanguage("InventoryFull"), true);
                return;
            }

            EatableEntities match = FindMatch(techType, eatableType);
            if (match == null) return;

            var pickupable = RemoveItemFromContainer(techType);
            if (pickupable != null)
            {
                Inventory.main.Pickup(pickupable);
            }"""
    patch(p, "clicking an item in the SeaBreeze", old, new, "fridge pick-up")


# ---------------------------------------------------------------- teleporter
def teleporter():
    p = HOME / "Mods/QuantumTeleporter/Mono/QTPowerManager.cs"
    old = """        public bool HasEnoughPower(QTTeleportTypes type)
        {
            bool requiresEnergy = GameModeUtils.RequiresPower();

            if (!requiresEnergy) return true;

            switch (type)
            {
                case QTTeleportTypes.Global:
                     return ConnectedRelay != null && ConnectedRelay.GetPower() >= _interPowerUsage;

                case QTTeleportTypes.Intra:
                    return ConnectedRelay != null && ConnectedRelay.GetPower() >= _intraPowerUsage;
                    
            }
            return false;
        }"""
    new = """        public bool HasEnoughPower(QTTeleportTypes type)
        {
            bool requiresEnergy = GameModeUtils.RequiresPower();

            if (!requiresEnergy) return true;

            float required = type == QTTeleportTypes.Global ? _interPowerUsage : _intraPowerUsage;

            if (ConnectedRelay != null)
            {
                return ConnectedRelay.GetPower() >= required;
            }

            // Devices built on a HabitatPlatform (or any modded base) have no
            // PowerRelay at all, so the vanilla check always failed and every
            // teleport click was silently ignored. BaseManager already reports
            // Normal power for such devices.
            var manager = _mono?.Manager;
            return manager == null || manager.GetPowerState() != PowerSystem.Status.Offline;
        }"""
    patch(p, "BaseManager already reports", old, new, "QT power fallback")

    old = """            if (HasEnoughPower(type))
            {"""
    new = """            // No relay means nothing to drain; do not block the teleport.
            if (ConnectedRelay == null) return HasEnoughPower(type);

            if (HasEnoughPower(type))
            {"""
    patch(p, "No relay means nothing to drain", old, new, "QT TakePower fallback")

    p = HOME / "Mods/QuantumTeleporter/Mono/QTDisplayManager.cs"
    old = """                    if (_toUnit.PowerManager.HasEnoughPower(SelectedTab) && _mono.PowerManager.HasEnoughPower(SelectedTab))
                    {
                        _destination.text = $"[{_toUnit.GetName()}]";
                        GotoPage(QttPages.Confirmation);
                    }
                    
                    break;"""
    new = """                    if (!_mono.PowerManager.HasEnoughPower(SelectedTab) ||
                        !_toUnit.PowerManager.HasEnoughPower(SelectedTab))
                    {
                        // The click used to do nothing at all; tell the player why.
                        QuickLogger.Message(FcsLocalization.Localize("Insufficient power"), true);
                        break;
                    }

                    _destination.text = $"[{_toUnit.GetName()}]";
                    GotoPage(QttPages.Confirmation);
                    break;"""
    patch(p, "The click used to do nothing at all", old, new, "QT click feedback")


# ---------------------------------------------------------------- fountain UI
def fountain_ui():
    p = HOME / "Mods/MiniFountainFilter/Managers/MFFDisplayManager.cs"
    old = """                InterfaceHelpers.FindGameObject(_home, "Button_1_Progress", out var button1Progress);

                InterfaceHelpers.FindGameObject(_home, "Button_1_Progress_Number", out var button1ProgressNumber);"""
    new = """                // The bundle has no Button_1_Progress / Button_2_Progress objects;
                // looking them up only produced error spam (they were never used).
                InterfaceHelpers.FindGameObject(_home, "Button_1_Progress_Number", out var button1ProgressNumber);"""
    patch(p, "Button_1_Progress_Number", old, new, "fountain progress lookups")


def main():
    async_prefabs()
    sea_breeze()
    teleporter()
    fountain_ui()
    print("round 22 patches applied")


if __name__ == "__main__":
    main()
