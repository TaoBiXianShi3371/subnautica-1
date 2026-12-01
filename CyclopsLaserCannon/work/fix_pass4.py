"""Fourth-pass fixes: nested types, GameInput.Button, out params, removed APIs."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SRC = ROOT / "work" / "decompiled"

EDITS = {
    "Common/SNLogger.cs": [
        ("Debug.Log((object)message);", "UnityEngine.Debug.Log((object)message);", 1),
    ],
    "CyclopsLaserCannonModule/CannonButton.cs": [
        ("foreach (Entry trigger", "foreach (EventTrigger.Entry trigger", 1),
        ("Entry val = new Entry", "EventTrigger.Entry val = new EventTrigger.Entry", 1),
        ("Entry val2 = new Entry", "EventTrigger.Entry val2 = new EventTrigger.Entry", 1),
        ("Entry val3 = new Entry", "EventTrigger.Entry val3 = new EventTrigger.Entry", 1),
        ("SetIcon((IconType)1", "SetIcon((HandReticle.IconType)1", 1),
        ("SetText((TextType)0", "SetText((HandReticle.TextType)0", 1),
        ("(Button)44", "(GameInput.Button)44", 1),
    ],
    "CyclopsLaserCannonModule/CannonCamera.cs": [
        ("(Button)3", "(GameInput.Button)3", 1),
        ("Input.GetKeyUp", "UnityEngine.Input.GetKeyUp", 1),
    ],
    "CyclopsLaserCannonModule/CannonControl.cs": [
        ("new OnEquip(OnEquip)", "new Equipment.OnEquip(OnEquip)", 1),
        ("new OnUnequip(OnUnequip)", "new Equipment.OnUnequip(OnUnequip)", 1),
        ("(HandleFunction<string>)", "(Event<string>.HandleFunction)", 1),
        ("(HandleFunction<Player.Mode>)", "(Event<Player.Mode>.HandleFunction)", 2),
        ("(HandleFunction<SubRoot>)", "(Event<SubRoot>.HandleFunction)", 2),
        ("(Button)4", "(GameInput.Button)4", 1),
    ],
    "CyclopsLaserCannonModule/CannonPrefab.cs": [
        ("(BackgroundType)0", "(CraftData.BackgroundType)0", 1),
        ("new CraftTreeType((Type)9, null)", "new CraftTreeType((CraftTree.Type)9, null)", 1),
    ],
    "NautilusExpander/ModPrefab_Craftable.cs": [
        ("EntryData val = new EntryData();", "PDAEncyclopedia.EntryData val = new PDAEncyclopedia.EntryData();", 1),
        ("EntryData val2 = new EntryData();", "PDAEncyclopedia.EntryData val2 = new PDAEncyclopedia.EntryData();", 1),
        ("val.kind = (Kind)0;", "val.kind = (PDAEncyclopedia.EntryData.Kind)0;", 1),
        ("GameObjectClone = Utils.InstantiateDeactivated(result, (Transform)null, Vector3.zero, Quaternion.identity);",
         "GameObjectClone = InstantiateDeactivated(result);", 1),
        ("GameObjectClone = Utils.InstantiateDeactivated(result2, (Transform)null, Vector3.zero, Quaternion.identity);",
         "GameObjectClone = InstantiateDeactivated(result2);", 1),
    ],
    "NautilusExpander/ModPrefab_Fragment.cs": [
        ("SrcData val = new SrcData", "LootDistributionData.SrcData val = new LootDistributionData.SrcData", 1),
    ],
    "CyclopsLaserCannonModule/CyclopsLaserCannon.cs": [
        ("((BaseUnityPlugin)this).Logger.LogInfo", "base.Logger.LogInfo", 1),
    ],
}


def main():
    problems = []
    for rel, edits in EDITS.items():
        path = SRC / rel
        text = path.read_text(encoding="utf-8")
        for old, new, expected in edits:
            count = text.count(old)
            if count != expected:
                problems.append(f"{rel}: expected {expected} of {old[:45]!r}, found {count}")
            if count:
                text = text.replace(old, new)
        path.write_text(text, encoding="utf-8")
    print("problems:", problems if problems else "none")


if __name__ == "__main__":
    main()
