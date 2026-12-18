using System.IO;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using UnityEngine;

namespace MAC.WarpShield;

public static class WarpShieldModule
{
    private const string ClassId = "WarpShieldModule";
    private const string DisplayName = "Phasic Stabilization Module";
    private const string Description = "Stabilizes reality in the vicinity, preventing most forms of teleportation.";

    public static PrefabInfo Info { get; private set; }

    internal static TechType TechTypeID => Info.TechType;

    public static void PatchNautilus()
    {
        string iconPath = Path.Combine(
            Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location),
            "Assets",
            "WarpShieldModule.png");

        Info = PrefabInfo.WithTechType(ClassId, DisplayName, Description, "English", false, null)
            .WithIcon(ImageUtils.LoadSpriteFromFile(iconPath, TextureFormat.ARGB32));

        var prefab = new CustomPrefab(Info);
        prefab.SetGameObject(new CloneTemplate(Info, TechType.HullReinforcementModule));
        prefab.SetRecipe(new RecipeData(
                new Ingredient(TechType.Diamond, 3),
                new Ingredient(TechType.AdvancedWiringKit, 1),
                new Ingredient(TechType.Polyaniline, 1))
            {
                craftAmount = 1
            })
            .WithFabricatorType(CraftTree.Type.SeamothUpgrades)
            .WithStepsToFabricatorTab("CommonModules");
        prefab.SetPdaGroupCategory(TechGroup.VehicleUpgrades, TechCategory.VehicleUpgrades);
        prefab.SetEquipment(EquipmentType.VehicleModule);
        prefab.Register();

        // Kept from upstream: 4242 in the original DLL is TechType.PrecursorPrisonIonGenerator.
        KnownTechHandler.SetAnalysisTechEntry(TechType.PrecursorPrisonIonGenerator, new[] { TechTypeID });
    }
}
