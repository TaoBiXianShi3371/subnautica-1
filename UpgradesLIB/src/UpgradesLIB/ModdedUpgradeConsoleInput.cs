using UnityEngine;
using UnityEngine.Serialization;

namespace UpgradesLIB;

public class ModdedUpgradeConsoleInput : MonoBehaviour
{
    [FormerlySerializedAs("_slots")]
    [SerializeField]
    private string[] slots;

    public Equipment equipment;

    private GameObject _child;

    public void Start()
    {
        if (equipment == null)
        {
            InitializeEquipment();
        }
    }

    public virtual void InitializeEquipment()
    {
        TechType techType = CraftData.GetTechType(gameObject);
        if (!DataTypes.ChildObjects.TryGetValue(techType, out string childName) ||
            !DataTypes.Equipment.TryGetValue(techType, out string[] equipmentSlots) ||
            !DataTypes.Labels.TryGetValue(techType, out string label))
        {
            return;
        }
        _child = Radical.FindChild(gameObject, childName);
        if (_child == null)
        {
            return;
        }
        equipment = new Equipment(gameObject, _child.transform);
        slots = equipmentSlots;
        GameAccess.EquipmentLabel(equipment) = label;
        equipment.AddSlots(slots);
        equipment.Recover(_child.transform, slots);
    }

    public void OpenPDA()
    {
        if (equipment != null)
        {
            Inventory.main.SetUsedStorage(equipment, false);
            if (!Player.main.pda.Open(PDATab.Inventory, null, null))
            {
                Player.main.pda.Close();
            }
        }
    }

    private PrefabIdentifier GetPrefabIdentifier()
    {
        GameObject gameObject = this.gameObject;
        while ((object)gameObject.GetComponent<PrefabIdentifier>() == null)
        {
            gameObject = gameObject.transform.parent.gameObject;
        }
        return gameObject.GetComponent<PrefabIdentifier>();
    }
}
