using System;
using System.IO;
using System.Reflection;
using AlienRifle.Items.Equipment;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using UnityEngine;

namespace AlienRifle;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
public class Plugin : BaseUnityPlugin
{
    private const string BundleFileName = "alienrifle";
    private const string NautilusId = "com.snmodding.nautilus";

    public static Plugin mainPlugin { get; private set; }
    public static string ModFolder { get; private set; }
    public static AssetBundle bundle { get; private set; }
    public static ManualLogSource Logger { get; private set; }

    private void Awake()
    {
        Logger = base.Logger;
        mainPlugin = this;
        ModFolder = ResolveModFolder();

        Settings.Bind(Config, ModFolder);
        Localization.Register(ModFolder);
        RegisterEnglishLines();

        string bundlePath = Path.Combine(ModFolder, BundleFileName);
        bundle = AssetBundle.LoadFromFile(bundlePath);
        if (bundle == null)
        {
            // Registering still adds the blueprints and PDA entries; the prefabs just come back empty.
            Logger.LogError($"Could not load the asset bundle '{bundlePath}'; the rifles will not be buildable.");
        }

        RiflePrefab.RegisterAll();

        try
        {
            new Harmony(PluginInfo.PLUGIN_GUID).PatchAll(Assembly.GetExecutingAssembly());
        }
        catch (Exception ex)
        {
            Logger.LogError($"Harmony patching failed: {ex}");
        }

        Logger.LogInfo($"Plugin {PluginInfo.PLUGIN_NAME} {PluginInfo.PLUGIN_VERSION} is loaded!");
    }

    private static void RegisterEnglishLines()
    {
        // Display names and tooltips are registered by PrefabInfo.WithTechType; this one is used
        // directly by the reticle, so it needs an English fallback of its own.
        LanguageHandler.SetLanguageLine(
            MonoBehaviours.RifleTool.AimHintKey, "Press F to aim", "English");
    }

    private static string ResolveModFolder()
    {
        string location = Assembly.GetExecutingAssembly().Location;
        if (!string.IsNullOrEmpty(location))
        {
            string directory = Path.GetDirectoryName(location);
            if (!string.IsNullOrEmpty(directory))
            {
                return directory + Path.DirectorySeparatorChar;
            }
        }

        return Path.Combine(Paths.PluginPath, "AlienRifle") + Path.DirectorySeparatorChar;
    }
}
