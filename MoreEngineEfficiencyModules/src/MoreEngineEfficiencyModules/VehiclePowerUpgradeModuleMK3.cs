using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Utility;
using UnityEngine;

namespace MoreEngineEfficiencyModules;

public class VehiclePowerUpgradeModuleMK3 : CustomPrefab
{
    public static TechType thisTechType;

    private static readonly string AssetsFolder =
        Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets");

    [SetsRequiredMembers]
    public VehiclePowerUpgradeModuleMK3()
        : base(
            "VehiclePowerUpgradeModuleMK3",
            "Engine Efficiency Module MK3",
            "Boosts engine efficiency by 2.5x the mark 1 variant.",
            ImageUtils.LoadSpriteFromFile(Path.Combine(AssetsFolder, "EngineEfficiencyModuleMK3Sprite.png")))
    {
        thisTechType = Info.TechType;

        this.SetGameObject(new CloneTemplate(Info, TechType.VehiclePowerUpgradeModule));
        this.SetRecipe(new RecipeData
        {
            craftAmount = 1,
            Ingredients = new List<Ingredient>
            {
                new Ingredient(VehiclePowerUpgradeModuleMK2.thisTechType, 1),
                new Ingredient(TechType.AdvancedWiringKit, 1),
                new Ingredient(TechType.Benzene, 2),
                new Ingredient(TechType.Kyanite, 2)
            }
        })
            .WithFabricatorType(CraftTree.Type.Workbench)
            .WithStepsToFabricatorTab(QMod.WorkBenchTab)
            .WithCraftingTime(3f);
        this.SetUnlock(TechType.BaseUpgradeConsole)
            .WithPdaGroupCategory(TechGroup.VehicleUpgrades, TechCategory.VehicleUpgrades);
        this.SetEquipment(EquipmentType.VehicleModule).WithQuickSlotType(QuickSlotType.Passive);
    }
}
