"""Final targeted rewrites for game API changes that reflection alone cannot express."""
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS/FCS/src")

# (project, relative path, old, new)
RULES = [
    ("FCS_AlterraHub", "Systems/VoiceNotificationSystem.cs",
     "Subtitles.main.Add(message, null);", "Subtitles.Add(message, null);"),

    ("FCS_AlterraHub", "Extensions/AsyncExtensions.cs",
     "GameObject gameObject = CraftData.InstantiateFromPrefab(techType);",
     'GameObject gameObject = FcsLegacy.Invoke(typeof(CraftData), "InstantiateFromPrefab", null, techType, false);'),
    ("FCS_AlterraHub", "Extensions/AsyncExtensions.cs",
     "return new InventoryItem(pickupable.Pickup(false));",
     "pickupable.Pickup(false); return new InventoryItem(pickupable);"),

    ("FCS_AlterraHub", "Buildables/AlterraHubModelPrefab.cs",
     "listEntry.text = encyclopediaEntryPrefab.GetComponentInChildren<Text>();",
     'FcsLegacy.Set(listEntry, "text", encyclopediaEntryPrefab.GetComponentInChildren<Text>());'),

    ("FCS_AlterraHub", "Helpers/TechDataHelpers.cs",
     'cellConcatTech = new HashSet<TechType>(FcsLegacy.Get(typeof(BatteryCharger), "compatibleTech")).Concat(FcsLegacy.Get(typeof(PowerCellCharger), "compatibleTech")).ToHashSet();',
     'var a = FcsLegacy.Get(typeof(BatteryCharger), "compatibleTech") as IEnumerable<TechType>; '
     'var b = FcsLegacy.Get(typeof(PowerCellCharger), "compatibleTech") as IEnumerable<TechType>; '
     'cellConcatTech = new HashSet<TechType>(a ?? Enumerable.Empty<TechType>()); '
     'if (b != null) cellConcatTech.UnionWith(b);'),

    ("FCS_AlterraHub", "Managers/PortManager.cs",
     "gameObject.GetComponent<PrefabIdentifier>().id",
     'FcsLegacy.Get(gameObject.GetComponent<PrefabIdentifier>(), "id")'),

    ("FCS_AlterraHub", "Helpers/SpawnHelper.cs",
     "DeferredSpawner.instance.InstantiateAsync(",
     'FcsLegacy.Invoke(DeferredSpawner.instance, "InstantiateAsync", '),

    ("FCS_AlterraHub", "Helpers/WorldHelpers.cs",
     "Ocean.main.GetDepthOf(", "Ocean.GetDepthOf("),
    ("FCS_AlterraHub", "Helpers/WorldHelpers.cs",
     "Ocean.main.GetOceanLevel()", "Ocean.GetOceanLevel()"),
    ("FCS_AlterraHub", "Mods/OreConsumer/Mono/OreConsumerController.cs",
     "Ocean.main.GetDepthOf(", "Ocean.GetDepthOf("),

    ("FCS_AlterraHub", "Mono/SearchField.cs",
     "LockMovement(false);", 'FcsLegacy.Invoke(this, "LockMovement", false);'),
    ("FCS_AlterraHub", "Mono/SearchField.cs",
     "LockMovement(true);", 'FcsLegacy.Invoke(this, "LockMovement", true);'),
    ("FCS_AlterraHub", "Mono/SearchField.cs",
     "InterceptInput(false);", 'FcsLegacy.Invoke(this, "InterceptInput", false);'),
    ("FCS_AlterraHub", "Mono/SearchField.cs",
     "InterceptInput(true);", 'FcsLegacy.Invoke(this, "InterceptInput", true);'),
    ("FCS_AlterraHub", "Mono/SearchField.cs",
     "_inputField?.SetText(value);", 'FcsLegacy.Set(_inputField, "text", value);'),

    ("FCS_AlterraHub", "Patches/SubRoot_Patches.cs",
     "__instance.gameObject.GetComponent<PrefabIdentifier>()?.id",
     'FcsLegacy.Get(__instance.gameObject.GetComponent<PrefabIdentifier>(), "id")'),

    ("FCS_AlterraHub", "Mono/BaseManager.cs",
     "var result = TakeItem(item).Pickup(false).GetTechType().ToInventoryItemLegacy();",
     "var taken = TakeItem(item); taken.Pickup(false); var result = taken.GetTechType().ToInventoryItemLegacy();"),

    ("FCS_AlterraHub", "Mods/AlterraHubFabricatorBuilding/Spawnables/AlterraStationSpawnable.cs",
     "prefab.EnsureComponent<PrefabIdentifier>().classId = ClassID;",
     'FcsLegacy.Set(prefab.EnsureComponent<PrefabIdentifier>(), "classId", ClassID);'),

    ("FCS_AlterraHub", "Patches/PlayerPatch.cs",
     "SoundSystem.voiceVolume", 'FcsLegacy.Get(FcsLegacy.TypeOf("SoundSystem"), "voiceVolume")'),

    ("FCS_AlterraHub", "Mono/DumpContainer.cs",
     "pda.Open(PDATab.Inventory, null, OnDumpClose, 4f);", "pda.Open(PDATab.Inventory, null, OnDumpClose);"),
    ("FCS_AlterraHub", "Mono/DumpContainerSimplified.cs",
     "pda.Open(PDATab.Inventory, null, OnDumpClose, 4f);", "pda.Open(PDATab.Inventory, null, OnDumpClose);"),
    ("FCS_AlterraHub", "Mods/FCSPDA/Mono/Dialogs/DSSVehicleDockingManager.cs",
     "pda.Open(PDATab.Inventory, null, null, 4f);", "pda.Open(PDATab.Inventory, null, null);"),

    ("FCS_AlterraHub", "Registration/FCSAlterraHubService.cs",
     "timeCapsule = false,", ""),

    ("FCS_AlterraHub", "Mods/FCSPDA/Mono/FCSPDAController.cs",
     "HandReticle.main?.hideCount > 1", 'FcsLegacy.Get(HandReticle.main, "hideCount") > 1'),
    ("FCS_AlterraHub", "Mods/FCSPDA/Mono/FCSPDAController.cs",
     "PDAObj?.GetComponent<PDA>()?.screen?.gameObject?.GetComponent<Canvas>()",
     'FcsLegacy.Get(FcsLegacy.Get(PDAObj?.GetComponent<PDA>(), "screen"), "gameObject")?.GetComponent<Canvas>()'),

    ("FCS_AlterraHub", "Model/FilterSystem.cs",
     'FcsLegacy.Get(TechType, "StillsuitWater")', 'TechType.None'),
    ("FCS_AlterraHub", "Model/FilterSystem.cs",
     'FcsLegacy.Get(TechType, "Stillsuit")', 'TechType.None'),
]

WORLD_OLD = '''                    if (FcsLegacy.Get(typeof(CraftData), "techData").TryGetValue(techType, out CraftData.TechData data))
                    {
                        int ingredientCount = data?.ingredientCount ?? 0;
                        for (int i = 0; i < ingredientCount; i++)
                        {
                            IIngredient ingredient = data.GetIngredient(i);
                            if (!BlackList.Contains(techType) &&
                                !CrafterLogic.IsCraftRecipeUnlocked(ingredient.techType))
'''
WORLD_NEW = '''                    var techDataMap = FcsLegacy.Invoke(typeof(CraftData), "GetTechData", techType);
                    if (techDataMap != null)
                    {
                        int ingredientCount = FcsLegacy.Get(techDataMap, "ingredientCount");
                        for (int i = 0; i < ingredientCount; i++)
                        {
                            var ingredient = FcsLegacy.Invoke(techDataMap, "GetIngredient", i);
                            if (!BlackList.Contains(techType) &&
                                !CrafterLogic.IsCraftRecipeUnlocked(FcsLegacy.Get(ingredient, "techType")))
'''


def main():
    applied = 0
    for project, rel, old, new in RULES:
        path = ROOT / project / rel
        if not path.exists():
            print("  MISSING FILE", project, rel)
            continue
        text = path.read_text(encoding="utf-8", errors="replace")
        if old in text:
            path.write_text(text.replace(old, new), encoding="utf-8")
            applied += 1
        else:
            print("  NOT FOUND", rel, "->", old[:60])

    p = ROOT / "FCS_AlterraHub" / "Helpers" / "WorldHelpers.cs"
    text = p.read_text(encoding="utf-8", errors="replace")
    if WORLD_OLD in text:
        p.write_text(text.replace(WORLD_OLD, WORLD_NEW), encoding="utf-8")
        applied += 1
    else:
        print("  NOT FOUND WorldHelpers techData block")

    print("applied", applied, "of", len(RULES) + 1)


if __name__ == "__main__":
    main()
