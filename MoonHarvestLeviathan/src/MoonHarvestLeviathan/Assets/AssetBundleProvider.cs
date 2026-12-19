using System;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx.Logging;
using Nautilus.Utility;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MoonHarvestLeviathan.Assets;

internal sealed class AssetBundleProvider
{
    private sealed class CreatureSourceAssets
    {
        public string ModelAssetPath { get; }

        public GameObject SourceModel { get; }

        public RuntimeAnimatorController AnimatorController { get; }

        public AnimationClip SourceSwimClip { get; }

        public Texture2D Albedo { get; }

        public Texture2D Emission { get; }

        public Texture2D MetallicSmoothness { get; }

        public Texture2D Normal { get; }

        public bool IsValid
        {
            get
            {
                if (SourceModel != null && AnimatorController != null && SourceSwimClip != null && Albedo != null && Emission != null && MetallicSmoothness != null)
                {
                    return Normal != null;
                }
                return false;
            }
        }

        public CreatureSourceAssets(string modelAssetPath, GameObject sourceModel, RuntimeAnimatorController animatorController, AnimationClip sourceSwimClip, Texture2D albedo, Texture2D emission, Texture2D metallicSmoothness, Texture2D normal)
        {
            ModelAssetPath = modelAssetPath;
            SourceModel = sourceModel;
            AnimatorController = animatorController;
            SourceSwimClip = sourceSwimClip;
            Albedo = albedo;
            Emission = emission;
            MetallicSmoothness = metallicSmoothness;
            Normal = normal;
        }
    }

    private readonly ManualLogSource logger;

    private AssetBundle bundle;

    private CreatureSourceAssets sourceAssets;

    private GameObject prefabCacheRoot;

    private GameObject creatureModel;

    private Texture2D pdaTexture;

    private Sprite icon;

    public AssetBundleProvider(ManualLogSource logger)
    {
        this.logger = logger;
    }

    public void LoadAndValidate()
    {
        if (bundle != null)
        {
            return;
        }
        Assembly assembly = typeof(Plugin).Assembly;
        string bundlePath = Path.Combine(Path.GetDirectoryName(assembly.Location) ?? string.Empty, "Assets", PluginInfo.BundleName);
        AssetBundle loadedBundle = AssetBundleLoadingUtils.LoadFromAssetsFolder(assembly, PluginInfo.BundleName);
        if (loadedBundle == null)
        {
            throw new FileNotFoundException("The asset bundle could not be loaded. Expected '" + bundlePath + "'.", bundlePath);
        }
        CreatureSourceAssets loadedSourceAssets = null;
        GameObject cacheRoot = null;
        Texture2D loadedPdaTexture = null;
        Texture2D loadedIconTexture = null;
        Sprite loadedIcon = null;
        try
        {
            loadedSourceAssets = LoadSourceAssets(loadedBundle);
            RuntimeCreaturePrefabFactory.ValidateSource(loadedSourceAssets.SourceModel, loadedSourceAssets.AnimatorController, loadedSourceAssets.SourceSwimClip, loadedSourceAssets.Albedo, loadedSourceAssets.Emission, loadedSourceAssets.MetallicSmoothness, loadedSourceAssets.Normal);
            loadedPdaTexture = EmbeddedTextureLoader.LoadPng(assembly, PluginInfo.PdaTextureResourceName, "MoonHarvestLeviathanPda");
            loadedIconTexture = EmbeddedTextureLoader.LoadPng(assembly, PluginInfo.IconTextureResourceName, "MoonHarvestLeviathanIconTexture");
            loadedIcon = Sprite.Create(loadedIconTexture, new Rect(0f, 0f, loadedIconTexture.width, loadedIconTexture.height), new Vector2(0.5f, 0.5f), 100f);
            loadedIcon.name = "MoonHarvestLeviathanIcon";
            Object.DontDestroyOnLoad(loadedPdaTexture);
            Object.DontDestroyOnLoad(loadedIconTexture);
            Object.DontDestroyOnLoad(loadedIcon);
            cacheRoot = CreateCacheRoot();
            bundle = loadedBundle;
            sourceAssets = loadedSourceAssets;
            prefabCacheRoot = cacheRoot;
            pdaTexture = loadedPdaTexture;
            icon = loadedIcon;
        }
        catch
        {
            if (cacheRoot != null)
            {
                Object.DestroyImmediate(cacheRoot);
            }
            if (loadedIcon != null)
            {
                Object.DestroyImmediate(loadedIcon);
            }
            if (loadedIconTexture != null)
            {
                Object.DestroyImmediate(loadedIconTexture);
            }
            if (loadedPdaTexture != null)
            {
                Object.DestroyImmediate(loadedPdaTexture);
            }
            loadedBundle.Unload(true);
            throw;
        }
    }

    public GameObject GetCreatureModel()
    {
        GameObject model = creatureModel;
        if (model != null)
        {
            return model;
        }
        CreatureSourceAssets sources = GetSourceAssets();
        GameObject createdModel = null;
        try
        {
            createdModel = RuntimeCreaturePrefabFactory.Create(sources.SourceModel, sources.AnimatorController, sources.SourceSwimClip, sources.Albedo, sources.Emission, sources.MetallicSmoothness, sources.Normal);
            createdModel.transform.SetParent(GetOrCreateCacheRoot().transform, false);
            creatureModel = createdModel;
            return createdModel;
        }
        catch (Exception arg)
        {
            logger.LogError("Failed to create the runtime model for ECC from " + $"'{sources.ModelAssetPath}'.\n{arg}");
            if (createdModel != null)
            {
                Object.DestroyImmediate(createdModel);
            }
            throw;
        }
    }

    public Texture2D GetPdaTexture()
    {
        Texture2D texture = pdaTexture;
        if (texture == null)
        {
            throw new InvalidOperationException("The PDA texture has not been loaded.");
        }
        return texture;
    }

    public Sprite GetIcon()
    {
        Sprite sprite = icon;
        if (sprite == null)
        {
            throw new InvalidOperationException("The creature icon has not been created.");
        }
        return sprite;
    }

    private CreatureSourceAssets GetSourceAssets()
    {
        CreatureSourceAssets cached = sourceAssets;
        if (cached != null && cached.IsValid)
        {
            return cached;
        }
        AssetBundle loadedBundle = bundle;
        if (loadedBundle == null)
        {
            throw new InvalidOperationException("The creature asset bundle has not been loaded.");
        }
        logger.LogWarning("One or more cached source assets were released; reloading them from the asset bundle.");
        CreatureSourceAssets reloaded = LoadSourceAssets(loadedBundle);
        RuntimeCreaturePrefabFactory.ValidateSource(reloaded.SourceModel, reloaded.AnimatorController, reloaded.SourceSwimClip, reloaded.Albedo, reloaded.Emission, reloaded.MetallicSmoothness, reloaded.Normal);
        sourceAssets = reloaded;
        return reloaded;
    }

    private GameObject GetOrCreateCacheRoot()
    {
        GameObject cacheRoot = prefabCacheRoot;
        if (cacheRoot != null)
        {
            return cacheRoot;
        }
        logger.LogWarning("The persistent prefab cache holder was released; recreating it.");
        return prefabCacheRoot = CreateCacheRoot();
    }

    private static GameObject CreateCacheRoot()
    {
        GameObject cacheRoot = new GameObject("MoonHarvestLeviathanPrefabCache");
        try
        {
            cacheRoot.AddComponent<SceneCleanerPreserve>();
            Object.DontDestroyOnLoad(cacheRoot);
            return cacheRoot;
        }
        catch
        {
            Object.DestroyImmediate(cacheRoot);
            throw;
        }
    }

    private CreatureSourceAssets LoadSourceAssets(AssetBundle loadedBundle)
    {
        string modelPath = ResolveModelPath(loadedBundle);
        GameObject sourceModel = LoadRequiredAsset<GameObject>(loadedBundle, modelPath, "creature model");
        RuntimeAnimatorController animatorController = LoadRequiredAnimatorController(loadedBundle);
        AnimationClip sourceSwimClip = LoadRequiredSwimClip(animatorController);
        Texture2D albedo = LoadRequiredAsset<Texture2D>(loadedBundle, PluginInfo.AlbedoAssetPath, "albedo texture");
        Texture2D emission = LoadRequiredAsset<Texture2D>(loadedBundle, PluginInfo.EmissionAssetPath, "emission texture");
        Texture2D metallicSmoothness = LoadRequiredAsset<Texture2D>(loadedBundle, PluginInfo.MetallicSmoothnessAssetPath, "metallic/smoothness texture");
        Texture2D normal = LoadRequiredAsset<Texture2D>(loadedBundle, PluginInfo.NormalAssetPath, "normal texture");
        return new CreatureSourceAssets(modelPath, sourceModel, animatorController, sourceSwimClip, albedo, emission, metallicSmoothness, normal);
    }

    private string ResolveModelPath(AssetBundle loadedBundle)
    {
        string[] allAssetNames = loadedBundle.GetAllAssetNames();
        string modelPath = allAssetNames.FirstOrDefault(name => string.Equals(name, PluginInfo.ModelAssetPath, StringComparison.OrdinalIgnoreCase));
        if (modelPath != null)
        {
            return modelPath;
        }
        string[] candidates = allAssetNames.Where(name => name.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase) || name.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase)).ToArray();
        if (candidates.Length == 1)
        {
            logger.LogWarning("Expected model '" + PluginInfo.ModelAssetPath + "' was not found; using the bundle's only model '" + candidates[0] + "'.");
            return candidates[0];
        }
        throw new InvalidDataException("Asset bundle '" + PluginInfo.BundleName + "' does not contain the expected model '" + PluginInfo.ModelAssetPath + "'. Available assets: " + string.Join(", ", allAssetNames));
    }

    private static RuntimeAnimatorController LoadRequiredAnimatorController(AssetBundle loadedBundle)
    {
        RuntimeAnimatorController controller = loadedBundle.LoadAsset<RuntimeAnimatorController>(PluginInfo.AnimatorControllerAssetPath);
        if (controller != null)
        {
            return controller;
        }
        RuntimeAnimatorController[] controllers = loadedBundle.LoadAllAssets<RuntimeAnimatorController>();
        if (controllers.Length == 1)
        {
            return controllers[0];
        }
        throw new InvalidDataException("Asset bundle '" + PluginInfo.BundleName + "' must contain the Animator Controller '" + PluginInfo.AnimatorControllerAssetPath + "'. Found: " + (controllers.Length == 0 ? "none" : string.Join(", ", controllers.Select(candidate => candidate.name))));
    }

    private static T LoadRequiredAsset<T>(AssetBundle loadedBundle, string assetPath, string description) where T : Object
    {
        T asset = loadedBundle.LoadAsset<T>(assetPath);
        if (asset == null)
        {
            throw new InvalidDataException("Asset bundle '" + PluginInfo.BundleName + "' does not contain the required " + description + " '" + assetPath + "'.");
        }
        return asset;
    }

    private static AnimationClip LoadRequiredSwimClip(RuntimeAnimatorController animatorController)
    {
        AnimationClip[] animationClips = animatorController.animationClips;
        AnimationClip clip = animationClips.FirstOrDefault(candidate => string.Equals(candidate.name, PluginInfo.SourceSwimClipName, StringComparison.Ordinal));
        if (clip != null)
        {
            return ValidateSwimClip(clip);
        }
        throw new InvalidDataException("Animator Controller '" + animatorController.name + "' must reference an animation clip named '" + PluginInfo.SourceSwimClipName + "'. Found: " + (animationClips.Length == 0 ? "none" : string.Join(", ", animationClips.Select(candidate => candidate.name))));
    }

    private static AnimationClip ValidateSwimClip(AnimationClip clip)
    {
        if (clip.empty)
        {
            throw new InvalidDataException("Animation clip '" + clip.name + "' contains no animation curves.");
        }
        if (clip.length < 1f)
        {
            throw new InvalidDataException($"Animation clip '{clip.name}' is only {clip.length:F3} seconds long; expected a full swim cycle.");
        }
        if (clip.legacy)
        {
            throw new InvalidDataException("Animation clip '" + clip.name + "' is marked Legacy and cannot be played by the supplied Animator Controller.");
        }
        return clip;
    }
}
