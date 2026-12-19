using System.Collections.Generic;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UpgradesLIB.Items.Equipment;

namespace AirBladderUpgrades.Items.Capacity_Upgrades;

public class AirBladderCapacityUpgradeMk1
{
    public static CustomPrefab mk1capacityprefab;

    public static PrefabInfo mk1capacityprefabinfo;

    public static TechType techType = TechType.VehiclePowerUpgradeModule;

    public static void Register()
    {
        mk1capacityprefabinfo = PrefabInfo.WithTechType(
                "AirBladderCapacityUpgradeMk1",
                "Air Bladder Capacity Upgrade Mk 1",
                "Mk 1 Capacity for the Air Bladder. Doubles the Oxygen Capacity in the Air Bladder",
                "English",
                false)
            .WithIcon(SpriteManager.Get(TechType.AirBladder));

        UpgradeData.Upgradedata.Add(mk1capacityprefabinfo.TechType, new UpgradeData(2f));
        mk1capacityprefab = new CustomPrefab(mk1capacityprefabinfo);
        mk1capacityprefab.SetGameObject(new CloneTemplate(mk1capacityprefabinfo, techType));

        mk1capacityprefab.SetRecipe(new RecipeData
            {
                craftAmount = 1,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient(TechType.Battery, 1),
                    new Ingredient(TechType.Silicone, 1)
                }
            })
            .WithFabricatorType(Handheldprefab.HandheldfabTreeType)
            .WithStepsToFabricatorTab("Tools", "AirBladderTab")
            .WithCraftingTime(5f);

        mk1capacityprefab.SetUnlock(TechType.AirBladder, 1);
        mk1capacityprefab.SetEquipment(Plugin.ABEquipmentType);
        mk1capacityprefab.SetPdaGroupCategory(UpgradesLIB.Plugin.toolupgrademodules, Plugin.AirBladderCategory);
        mk1capacityprefab.Register();
    }
}
