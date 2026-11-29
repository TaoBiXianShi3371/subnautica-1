namespace CyclopsNuclearReactor
{
    using System.IO;
    using System.Reflection;
    using Common;
    using Nautilus.Assets;
    using Nautilus.Assets.Gadgets;
    using Nautilus.Assets.PrefabTemplates;
    using Nautilus.Utility;
    using UnityEngine;

    /// <summary>Nautilus port of the old SMLHelper Craftable "CyNukeUpgrade1".</summary>
    internal static class CyNukeEnhancerMk1
    {
        internal const string ClassId = "CyNukeUpgrade1";

        public static TechType TechTypeID { get; private set; }

        private static string AssetsFolder =>
            Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets");

        internal static void Register()
        {
            var info = PrefabInfo.WithTechType(
                ClassId,
                Localization.Get("CyNukeUpgrade1"),
                Localization.Get("Tooltip_CyNukeUpgrade1"),
                Localization.CurrentLanguageName, false, null);
            TechTypeID = info.TechType;

            string iconPath = Path.Combine(AssetsFolder, "CyNukeUpgrade1.png");
            if (File.Exists(iconPath))
            {
                info.WithIcon(ImageUtils.LoadSpriteFromFile(iconPath, TextureFormat.BC7));
            }

            var prefab = new CustomPrefab(info);
            prefab.SetUnlock(TechType.Cyclops, 1)
                  .WithPdaGroupCategory(TechGroup.Cyclops, TechCategory.CyclopsUpgrades);

            prefab.SetRecipe(new Nautilus.Crafting.RecipeData
            {
                craftAmount = 1,
                Ingredients =
                {
                    new Ingredient(TechType.Magnetite, 1),
                    new Ingredient(TechType.CopperWire, 1),
                    new Ingredient(TechType.Benzene, 1),
                    new Ingredient(TechType.Lead, 1)
                }
            })
            .WithFabricatorType(CraftTree.Type.CyclopsFabricator)
            .WithStepsToFabricatorTab(new[] { "CyclopsMenu" });

            prefab.SetEquipment(EquipmentType.CyclopsModule);
            prefab.SetGameObject(new CloneTemplate(info, TechType.CyclopsShieldModule));
            prefab.Register();

            CnrLogger.Info($"CyNukeEnhancerMk1 registered as TechType {TechTypeID}");
        }
    }
}
