using System.Collections.Generic;
using UnityEngine;
using UpgradesLIB;

namespace AirBladderUpgrades;

public class UpgradeData
{
    public static Dictionary<TechType, UpgradeData> Upgradedata = new Dictionary<TechType, UpgradeData>();

    public float CapacityMultiplier;

    public float ForceMultiplier;

    public static Dictionary<AirBladder, UpgradeData> StartingData = new Dictionary<AirBladder, UpgradeData>();

    private static readonly Dictionary<AirBladder, ModdedUpgradeConsoleInput> Panels = new Dictionary<AirBladder, ModdedUpgradeConsoleInput>();

    public bool BleachWarned;

    public UpgradeData(float capacityMultiplier = 1f, float forceMultiplier = 1f)
    {
        CapacityMultiplier = capacityMultiplier;
        ForceMultiplier = forceMultiplier;
    }

    internal static ModdedUpgradeConsoleInput GetPanel(AirBladder instance)
    {
        if (instance == null)
        {
            return null;
        }
        if (Panels.TryGetValue(instance, out ModdedUpgradeConsoleInput cached) && cached != null)
        {
            return cached;
        }
        ModdedUpgradeConsoleInput panel = Utilities.GetPanel(instance.gameObject, Plugin.StorageName, Plugin.StorageClassID);
        if (panel != null)
        {
            Panels[instance] = panel;
        }
        return panel;
    }

    internal static void Remove(AirBladder instance)
    {
        Panels.Remove(instance);
        StartingData.Remove(instance);
    }

    public static UpgradeData GetHighestUpgrade(AirBladder instance, out bool isBleach)
    {
        if (!TryGetHighestUpgrade(instance, out float capacity, out float force, out isBleach))
        {
            return null;
        }
        return new UpgradeData(capacity, force);
    }

    /// <summary>
    /// Allocation-free variant used by the per-frame UpdateInflateState prefix.
    /// Returns false when the upgrade panel is not available yet.
    /// </summary>
    public static bool TryGetHighestUpgrade(AirBladder instance, out float capacityMultiplier, out float forceMultiplier, out bool isBleach)
    {
        capacityMultiplier = 1f;
        forceMultiplier = 1f;
        isBleach = false;
        ModdedUpgradeConsoleInput panel = GetPanel(instance);
        Equipment equipment = panel != null ? panel.equipment : null;
        if (equipment == null)
        {
            return false;
        }
        Dictionary<string, InventoryItem>.Enumerator enumerator = equipment.GetEquipment();
        while (enumerator.MoveNext())
        {
            InventoryItem item = enumerator.Current.Value;
            if (item == null || item.techType == TechType.None)
            {
                continue;
            }
            if (item.techType == TechType.Bleach)
            {
                isBleach = true;
                break;
            }
            if (!Upgradedata.TryGetValue(item.techType, out UpgradeData value))
            {
                continue;
            }
            capacityMultiplier = Mathf.Max(capacityMultiplier, value.CapacityMultiplier);
            forceMultiplier = Mathf.Max(forceMultiplier, value.ForceMultiplier);
        }
        return true;
    }

    public static float GetOxygenConsumption(AirBladder instance)
    {
        ModdedUpgradeConsoleInput panel = GetPanel(instance);
        Equipment equipment = panel != null ? panel.equipment : null;
        if (equipment == null)
        {
            return 2f;
        }
        float multiplier = 1f;
        Dictionary<string, InventoryItem>.Enumerator enumerator = equipment.GetEquipment();
        while (enumerator.MoveNext())
        {
            InventoryItem item = enumerator.Current.Value;
            if (item != null && item.techType != TechType.None && item.techType != TechType.Bleach &&
                Upgradedata.TryGetValue(item.techType, out UpgradeData value))
            {
                multiplier = Mathf.Max(multiplier, value.ForceMultiplier);
            }
        }
        return 2f * multiplier;
    }
}
