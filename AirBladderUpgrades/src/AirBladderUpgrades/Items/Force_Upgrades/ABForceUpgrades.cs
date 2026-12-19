using System.Collections.Generic;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UpgradesLIB.Items.Equipment;

namespace AirBladderUpgrades.Items.Force_Upgrades;

public class ABForceUpgrades
{
    public static CustomPrefab[] ForcePrefabs = new CustomPrefab[3];

    public static PrefabInfo[] ForcePIs = new PrefabInfo[3];

    private static readonly TechType _techTypeToCopy = TechType.VehiclePowerUpgradeModule;

    public static void Register()
    {
        int num = 2;
        for (int i = 0; i < 3; i++)
        {
            if (i != 0)
            {
                num += i + 1;
            }
            ForcePIs[i] = PrefabInfo.WithTechType(
                    "AirBladderForceUpgradeMk" + (i + 1),
                    "Air Bladder Force Upgrade Mk " + (i + 1),
                    $"Mk {i + 1} Force for the Air Bladder. Increases the amount of force the air bladder applies by {num}x",
                    "English",
                    false)
                .WithIcon(SpriteManager.Get(TechType.AirBladder));

            UpgradeData.Upgradedata.Add(ForcePIs[i].TechType, new UpgradeData(0f, num));
            ForcePrefabs[i] = new CustomPrefab(ForcePIs[i]);
            ForcePrefabs[i].SetGameObject(new CloneTemplate(ForcePIs[i], _techTypeToCopy));

            ForcePrefabs[i].SetRecipe(new RecipeData
                {
                    craftAmount = 1,
                    Ingredients = GetIngredients(i)
                })
                .WithFabricatorType(Handheldprefab.HandheldfabTreeType)
                .WithStepsToFabricatorTab("Tools", "AirBladderTab")
                .WithCraftingTime(5f);

            ForcePrefabs[i].SetUnlock(TechType.AirBladder, 1);
            ForcePrefabs[i].SetEquipment(Plugin.ABEquipmentType);
            ForcePrefabs[i].SetPdaGroupCategory(UpgradesLIB.Plugin.toolupgrademodules, Plugin.AirBladderCategory);
            ForcePrefabs[i].Register();
        }
    }

    private static List<Ingredient> GetIngredients(int index)
    {
        switch (index)
        {
            case 0:
                return new List<Ingredient>
                {
                    new Ingredient(TechType.Titanium, 1),
                    new Ingredient(TechType.Lithium, 1)
                };
            case 1:
                return new List<Ingredient>
                {
                    new Ingredient(TechType.Lithium, 1),
                    new Ingredient(ForcePIs[0].TechType, 1)
                };
            case 2:
                return new List<Ingredient>
                {
                    new Ingredient(TechType.JeweledDiskPiece, 2),
                    new Ingredient(ForcePIs[1].TechType, 1)
                };
            default:
                return null;
        }
    }
}
