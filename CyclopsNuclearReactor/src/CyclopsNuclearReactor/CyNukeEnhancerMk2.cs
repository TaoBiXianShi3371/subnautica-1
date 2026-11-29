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

    /// <summary>Nautilus port of the old SMLHelper Craftable "CyNukeUpgrade2".</summary>
    internal static class CyNukeEnhancerMk2
    {
        internal const string ClassId = "CyNukeUpgrade2";

        public static TechType TechTypeID { get; private set; }

        private static string AssetsFolder =>
            Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets");

        internal static void Register()
        {
            var info = PrefabInfo.WithTechType(
                ClassId,
                Localization.Get("CyNukeUpgrade2"),
                Localization.Get("Tooltip_CyNukeUpgrade2"),
                Localization.CurrentLanguageName, false, null);
            TechTypeID = info.TechType;

            string iconPath = Path.Combine(AssetsFolder, "CyNukeUpgrade2.png");
            if (File.Exists(iconPath))
            {
                info.WithIcon(ImageUtils.LoadSpriteFromFile(iconPath, TextureFormat.BC7));
            }

            var prefab = new CustomPrefab(info);
            prefab.SetUnlock(TechType.Workbench, 1)
                  .WithPdaGroupCategory(TechGroup.Cyclops, TechCategory.CyclopsUpgrades);

            prefab.SetRecipe(new Nautilus.Crafting.RecipeData
            {
                craftAmount = 1,
                Ingredients =
                {
                    new Ingredient(CyNukeEnhancerMk1.TechTypeID, 1),
                    new Ingredient(TechType.WiringKit, 1),
                    new Ingredient(TechType.Aerogel, 1),
                    new Ingredient(TechType.Lead, 1)
                }
            })
            .WithFabricatorType(CraftTree.Type.Workbench)
            .WithStepsToFabricatorTab(new[] { "CyclopsMenu" });

            prefab.SetEquipment(EquipmentType.CyclopsModule);
            prefab.SetGameObject(new CloneTemplate(info, TechType.CyclopsShieldModule));
            prefab.Register();

            CnrLogger.Info($"CyNukeEnhancerMk2 registered as TechType {TechTypeID}");
        }
    }
}
