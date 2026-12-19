using System.Collections.Generic;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UpgradesLIB.Items.Equipment;

namespace AirBladderUpgrades.Items.Capacity_Upgrades;

public class AirBladderCapacityUpgradeMk3
{
    public static CustomPrefab mk3capacityprefab;

    public static PrefabInfo mk3capacityprefabinfo;

    public static TechType techType = TechType.VehiclePowerUpgradeModule;

    public static void Register()
    {
        mk3capacityprefabinfo = PrefabInfo.WithTechType(
                "AirBladderCapacityUpgradeMk3",
                "Air Bladder Capacity Upgrade Mk 3",
                "Mk 3 Capacity for the Air Bladder. Multiples the Oxygen Capacity of the Air Bladder by 7x.",
                "English",
                false)
            .WithIcon(SpriteManager.Get(TechType.AirBladder));

        UpgradeData.Upgradedata.Add(mk3capacityprefabinfo.TechType, new UpgradeData(7f));
        mk3capacityprefab = new CustomPrefab(mk3capacityprefabinfo);
        mk3capacityprefab.SetGameObject(new CloneTemplate(mk3capacityprefabinfo, techType));

        mk3capacityprefab.SetRecipe(new RecipeData
            {
                craftAmount = 1,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient(TechType.Gold, 1),
                    new Ingredient(TechType.Titanium, 1),
                    new Ingredient(AirBladderCapacityUpgradeMk2.mk2capacityprefabinfo.TechType, 1)
                }
            })
            .WithFabricatorType(Handheldprefab.HandheldfabTreeType)
            .WithStepsToFabricatorTab("Tools", "AirBladderTab")
            .WithCraftingTime(5f);

        mk3capacityprefab.SetUnlock(TechType.AirBladder, 1);
        mk3capacityprefab.SetEquipment(Plugin.ABEquipmentType);
        mk3capacityprefab.SetPdaGroupCategory(UpgradesLIB.Plugin.toolupgrademodules, Plugin.AirBladderCategory);
        mk3capacityprefab.Register();
    }
}
