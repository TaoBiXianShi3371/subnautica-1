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

public class VehiclePowerUpgradeModuleMK2 : CustomPrefab
{
    public static TechType thisTechType;

    private static readonly string AssetsFolder =
        Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets");

    [SetsRequiredMembers]
    public VehiclePowerUpgradeModuleMK2()
        : base(
            "VehiclePowerUpgradeModuleMK2",
            "Engine Efficiency Module MK2",
            "Boosts engine efficiency by 1.75x the mark 1 variant.",
            ImageUtils.LoadSpriteFromFile(Path.Combine(AssetsFolder, "EngineEfficiencyModuleMK2Sprite.png")))
    {
        thisTechType = Info.TechType;

        this.SetGameObject(new CloneTemplate(Info, TechType.VehiclePowerUpgradeModule));
        this.SetRecipe(new RecipeData
        {
            craftAmount = 1,
            Ingredients = new List<Ingredient>
            {
                new Ingredient(TechType.VehiclePowerUpgradeModule, 1),
                new Ingredient(TechType.ComputerChip, 1),
                new Ingredient(TechType.KooshChunk, 2),
                new Ingredient(TechType.AluminumOxide, 2)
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
