using System.Collections.Generic;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UpgradesLIB.Items.Equipment;

namespace AirBladderUpgrades.Items.Capacity_Upgrades;

public class AirBladderCapacityUpgradeMk2
{
    public static CustomPrefab mk2capacityprefab;

    public static PrefabInfo mk2capacityprefabinfo;

    public static TechType techType = TechType.VehiclePowerUpgradeModule;

    public static void Register()
    {
        mk2capacityprefabinfo = PrefabInfo.WithTechType(
                "AirBladderCapacityUpgradeMk2",
                "Air Bladder Capacity Upgrade Mk 2",
                "Mk 2 Capacity for the Air Bladder. Multiples the Oxygen Capacity of the Air Bladder by 4x.",
                "English",
                false)
            .WithIcon(SpriteManager.Get(TechType.AirBladder));

        UpgradeData.Upgradedata.Add(mk2capacityprefabinfo.TechType, new UpgradeData(4f));
        mk2capacityprefab = new CustomPrefab(mk2capacityprefabinfo);
        mk2capacityprefab.SetGameObject(new CloneTemplate(mk2capacityprefabinfo, techType));

        mk2capacityprefab.SetRecipe(new RecipeData
            {
                craftAmount = 1,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient(TechType.Silicone, 2),
                    new Ingredient(AirBladderCapacityUpgradeMk1.mk1capacityprefabinfo.TechType, 1)
                }
            })
            .WithFabricatorType(Handheldprefab.HandheldfabTreeType)
            .WithStepsToFabricatorTab("Tools", "AirBladderTab")
            .WithCraftingTime(5f);

        mk2capacityprefab.SetUnlock(TechType.AirBladder, 1);
        mk2capacityprefab.SetEquipment(Plugin.ABEquipmentType);
        mk2capacityprefab.SetPdaGroupCategory(UpgradesLIB.Plugin.toolupgrademodules, Plugin.AirBladderCategory);
        mk2capacityprefab.Register();
    }
}
