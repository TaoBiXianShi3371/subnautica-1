using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using Nautilus.Assets.Gadgets;
using UnityEngine;

[assembly: AssemblyTitle("UpgradesLIB")]
[assembly: AssemblyCompany("AirBladderUpgrades")]
[assembly: AssemblyProduct("UpgradesLIB")]
[assembly: AssemblyVersion("1.4.0.2")]
[assembly: AssemblyFileVersion("1.4.0.2")]

namespace UpgradesLIB
{
    /// <summary>Compile-time stub of UpgradesLIB.ModdedUpgradeConsoleInput.</summary>
    public class ModdedUpgradeConsoleInput : MonoBehaviour
    {
        public Equipment equipment;

        public void OpenPDA()
        {
        }
    }

    /// <summary>Compile-time stub of UpgradesLIB.Utilities.</summary>
    public static class Utilities
    {
        public static ModdedUpgradeConsoleInput GetPanel(GameObject go, string storageName, string storageClassID)
        {
            return null;
        }

        public static IEnumerator CreateUpgradesContainer(TechType techType, string upgradeID, string storageName,
            string storageClassID, string label, int slots, BaseUnityPlugin plugin, Action<GameObject> callback)
        {
            return null;
        }

        public static List<EquipmentType> ClaimEquipmentTypes(BaseUnityPlugin plugin)
        {
            return null;
        }
    }

    /// <summary>Compile-time stub of UpgradesLIB.Plugin.</summary>
    public static class Plugin
    {
        public static TechGroup toolupgrademodules;
    }
}

namespace UpgradesLIB.Items.Equipment
{
    /// <summary>Compile-time stub of UpgradesLIB.Items.Equipment.Handheldprefab.</summary>
    public static class Handheldprefab
    {
        public static FabricatorGadget HandheldfabGadget;
        public static CraftTree.Type HandheldfabTreeType;
    }
}
