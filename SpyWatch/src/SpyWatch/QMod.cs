using System;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using UnityEngine;

namespace SpyWatch;

[BepInPlugin("EldritchCarMaker.SpyWatch", "Spy Watch", "1.0.0")]
[BepInDependency("com.snmodding.nautilus")]
[BepInDependency("EldritchCarMaker.EquippableItemIcons")]
public class QMod : BaseUnityPlugin
{
    private const string bundlePath = "Assets/SpyWatch.shaders";

    private static readonly Assembly assembly = Assembly.GetExecutingAssembly();

    private static readonly string modPath = Path.GetDirectoryName(assembly.Location);

    internal static AssetBundle assetBundle = AssetBundle.LoadFromFile(Path.Combine(modPath, bundlePath));

    public static Material CloakMaterial;

    internal static Config config { get; } = OptionsPanelHandler.RegisterModOptions<Config>();

    internal static ManualLogSource Log { get; private set; }

    public void Awake()
    {
        Log = Logger;

        try
        {
            new Harmony("EldritchCarMaker_" + assembly.GetName().Name).PatchAll(assembly);
        }
        catch (Exception ex)
        {
            Logger.LogError("Harmony patch failed: " + ex);
        }

        try
        {
            SpyWatchItem.Patch();
        }
        catch (Exception ex)
        {
            Logger.LogError("Failed to register Spy Watch item: " + ex);
        }

        Localization.Register();

        if (!assetBundle)
        {
            Logger.LogError("Could not load Asset Bundle");
            return;
        }

        Material material = assetBundle.LoadAsset<Material>("Cloak_Material_mtl");
        if (!material)
        {
            Logger.LogError("Could not load material from bundle");
            return;
        }

        Shader shader = assetBundle.LoadAsset<Shader>("Invisibility");
        if (!shader)
        {
            Logger.LogError("Could not load shader from bundle");
            return;
        }

        material.shader = shader;
        assetBundle.Unload(false);
        CloakMaterial = material;
        Logger.LogInfo("Spy Watch loaded.");
    }
}
