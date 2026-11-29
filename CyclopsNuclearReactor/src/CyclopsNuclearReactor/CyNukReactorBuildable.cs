namespace CyclopsNuclearReactor
{
    using System;
    using System.IO;
    using System.Reflection;
    using Common;
    using FCStudioHelpers;
    using MoreCyclopsUpgrades.API;
    using Nautilus.Assets;
    using Nautilus.Assets.Gadgets;
    using Nautilus.Handlers;
    using Nautilus.Utility;
    using UnityEngine;

    /// <summary>
    /// Nautilus port of the old SMLHelper.V2.Assets.Buildable.
    /// Keeps the original ClassID ("CyNukReactor") so existing saves still resolve the TechType.
    /// </summary>
    internal static class CyNukReactorBuildable
    {
        internal const string ClassId = "CyNukReactor";
        internal const string PowerIndicatorIconID = "CyNukReactorHUD";
        internal const string BundleAssetName = "CyNukReactor";

        public static TechType TechTypeID { get; private set; }
        public static PrefabInfo Info { get; private set; }
        internal static Sprite IndicatorSprite { get; private set; }

        private static GameObject _cyNukReactorPrefab;
        private static AssetBundle _assetBundle;

        private const string StorageLabelKey = "CyNukeRodsLabel";
        private const string DepletedMessageKey = "CyNukeRodDepleted";
        private const string OnHoverPoweredKey = "CyNukeOnHover";
        private const string OnHoverNoPowerKey = "CyNukeHoverUnpowered";
        private const string NoPowerKey = "CyNukeNoPower";
        private const string UpgradedMsgKey = "CyNukeUpgradedKey";
        private const string InactiveRodKey = "CyNukeInactiveRod";

        public static string StorageLabel() => Localization.Get(StorageLabelKey);
        public static string DepletedMessage() => Localization.Get(DepletedMessageKey);
        public static string OnHoverNoPowerText() => Localization.Get(OnHoverNoPowerKey);
        public static string NoPoweMessage() => Localization.Get(NoPowerKey);
        public static string UpgradedMsg() => Localization.Get(UpgradedMsgKey);
        public static string InactiveRodMsg() => Localization.Get(InactiveRodKey);

        public static string OnHoverPoweredText(string currentPower, int rods, int maxRods)
        {
            return Localization.Get(OnHoverPoweredKey, currentPower, rods, maxRods);
        }

        private static string AssetsFolder =>
            Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets");

        internal static void Register()
        {
            if (!LoadPrefabs())
            {
                const string msg = "CyNukReactor failed to retrieve the prefab from the asset bundle";
                CnrLogger.Error(msg);
                throw new NullReferenceException(msg);
            }

            Info = PrefabInfo.WithTechType(
                ClassId,
                Localization.Get("CyNukReactor"),
                Localization.Get("Tooltip_CyNukReactor"),
                Localization.CurrentLanguageName, false, null);
            TechTypeID = Info.TechType;

            string iconPath = Path.Combine(AssetsFolder, "CyNukReactor.png");
            if (File.Exists(iconPath))
            {
                Info.WithIcon(ImageUtils.LoadSpriteFromFile(iconPath, TextureFormat.BC7));
            }

            var prefab = new CustomPrefab(Info);
            var scanning = prefab.SetUnlock(TechType.BaseNuclearReactor, 1)
                                 .WithPdaGroupCategory(TechGroup.InteriorModules, TechCategory.InteriorModule);
            scanning.SetBuildable(true);

            CraftDataHandler.SetRecipeData(TechTypeID, GetBlueprintRecipe());
            prefab.SetGameObject((Func<GameObject>)BuildGameObject);
            prefab.Register();

            LoadIndicatorSprite();

            CnrLogger.Info($"CyNukReactor registered as TechType {TechTypeID}");
        }

        private static void LoadIndicatorSprite()
        {
            string path = Path.Combine(AssetsFolder, "CyNukReactorHUD.png");
            try
            {
                IndicatorSprite = File.Exists(path)
                    ? ImageUtils.LoadSpriteFromFile(path, TextureFormat.BC7)
                    : null;
            }
            catch (Exception ex)
            {
                CnrLogger.Warning("Could not load HUD indicator sprite: " + ex.Message);
                IndicatorSprite = null;
            }

            if (IndicatorSprite == null)
            {
                IndicatorSprite = Sprite.Create(Texture2D.whiteTexture,
                    new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f));
            }
        }

        private static Nautilus.Crafting.RecipeData GetBlueprintRecipe()
        {
            return new Nautilus.Crafting.RecipeData
            {
                craftAmount = 1,
                Ingredients =
                {
                    new Ingredient(TechType.PlasteelIngot, 1),
                    new Ingredient(TechType.AdvancedWiringKit, 1),
                    new Ingredient(TechType.Lead, 3)
                }
            };
        }

        private static string FindBundlePath()
        {
            if (!Directory.Exists(AssetsFolder))
            {
                return null;
            }

            foreach (string file in Directory.GetFiles(AssetsFolder))
            {
                if (string.Equals(Path.GetFileName(file), "CyNukReactorbundle", StringComparison.OrdinalIgnoreCase))
                {
                    return file;
                }
            }
            return null;
        }

        private static bool LoadPrefabs()
        {
            string bundlePath = FindBundlePath();
            if (bundlePath == null)
            {
                CnrLogger.Error("Asset bundle 'CyNukReactorbundle' not found in " + AssetsFolder);
                return false;
            }

            _assetBundle = AssetBundle.LoadFromFile(bundlePath);
            if (_assetBundle == null)
            {
                CnrLogger.Error("AssetBundle.LoadFromFile returned null for " + bundlePath +
                                  " (the bundle was built with an older Unity version and may be unreadable)");
                return false;
            }

            _cyNukReactorPrefab = _assetBundle.LoadAsset<GameObject>(BundleAssetName);
            if (_cyNukReactorPrefab == null)
            {
                CnrLogger.Error("Prefab '" + BundleAssetName + "' not found inside the asset bundle");
                return false;
            }

            try
            {
                ApplyShaders(_cyNukReactorPrefab);
            }
            catch (Exception ex)
            {
                // A missing legacy shader must not prevent the item from being registered.
                CnrLogger.Warning("Legacy shader application skipped: " + ex.Message);
            }

            return true;
        }

        private static void ApplyShaders(GameObject prefab)
        {
            MaterialHelpers.ApplyEmissionShader("SystemLights_BaseColor", "SystemLights_OnMode_Emissive",
                prefab, _assetBundle, new Color(0.08235294f, 1f, 1f));
            MaterialHelpers.ApplyNormalShader("SystemLights_BaseColor", "SystemLights_Norm", prefab, _assetBundle);
            MaterialHelpers.ApplyAlphaShader("SystemLights_BaseColor", prefab);
            MaterialHelpers.ApplyAlphaShader("FCS_SUBMods_GlobalDecals", prefab);
            MaterialHelpers.ApplyEmissionShader("NuclearPowerStorage", "NuclearPowerStorage_Emissive",
                prefab, _assetBundle, new Color(0.08235294f, 0.7686275f, 0.227451f));
            MaterialHelpers.ApplyNormalShader("NuclearPowerStorage", "NuclearPowerStorage_Norm", prefab, _assetBundle);
        }

        private static GameObject BuildGameObject()
        {
            // Nautilus caches this object under an inactive root. Building an active
            // template would run CyNukeReactorMono.Awake() at patch time and bake a rod
            // container into every real instance (the duplicated PDA number labels).
            GameObject prefab;
            try
            {
                prefab = UWE.Utils.InstantiateDeactivated(_cyNukReactorPrefab);
            }
            catch
            {
                // Fallback that does not depend on UWE.EditorModifications.
                bool originalState = _cyNukReactorPrefab.activeSelf;
                _cyNukReactorPrefab.SetActive(false);
                prefab = GameObject.Instantiate(_cyNukReactorPrefab);
                _cyNukReactorPrefab.SetActive(originalState);
            }
            prefab.SetActive(false);
            prefab.name = ClassId;

            GameObject consoleModel = prefab.FindChild("model");
            if (consoleModel == null)
            {
                CnrLogger.Warning("Child 'model' was not found on the CyNukReactor prefab");
            }

            SkyApplier skyApplier = prefab.GetComponent<SkyApplier>() ?? prefab.AddComponent<SkyApplier>();
            skyApplier.renderers = consoleModel != null
                ? consoleModel.GetComponentsInChildren<MeshRenderer>()
                : new MeshRenderer[0];
            skyApplier.anchorSky = Skies.Auto;

            Constructable constructible = prefab.GetComponent<Constructable>() ?? prefab.AddComponent<Constructable>();
            constructible.allowedInBase = false;
            constructible.allowedInSub = true;
            constructible.allowedOutside = false;
            constructible.allowedOnCeiling = false;
            constructible.allowedOnGround = true;
            constructible.allowedOnWall = false;
            constructible.allowedOnConstructables = false;
            constructible.controlModelState = true;
            constructible.rotationEnabled = true;
            constructible.techType = TechTypeID;
            constructible.model = consoleModel;

            PrefabIdentifier prefabId = prefab.GetComponent<PrefabIdentifier>() ?? prefab.AddComponent<PrefabIdentifier>();
            prefabId.ClassId = ClassId;

            if (prefab.GetComponent<CyNukeReactorMono>() == null)
            {
                prefab.AddComponent<CyNukeReactorMono>();
            }

            return prefab;
        }
    }
}
