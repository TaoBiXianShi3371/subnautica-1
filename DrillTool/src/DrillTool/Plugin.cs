using System;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;

namespace DrillTool;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
[BepInDependency(DeathrunGuid, BepInDependency.DependencyFlags.SoftDependency)]
public class Plugin : BaseUnityPlugin
{
    public const string DeathrunGuid = "com.github.tinyhoot.DeathrunRemade";

    public static ManualLogSource Logger { get; private set; }

    private static Assembly Assembly { get; } = Assembly.GetExecutingAssembly();

    public static ModOptions ModConfig { get; } = OptionsPanelHandler.RegisterModOptions<ModOptions>();

    public static string ModPath { get; } = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

    private void Awake()
    {
        Logger = base.Logger;

        Localization.Register();

        DrillablePatcher.RegisterConsoleCommands();

        try
        {
            Harmony.CreateAndPatchAll(Assembly, PluginInfo.PLUGIN_GUID);
        }
        catch (Exception ex)
        {
            Logger.LogError("Harmony patching failed: " + ex);
        }

        ArmsControllerPatcher.Initialize();
        DrillToolAuthoring.Register();
        FragmentAuthoring.Register();
        FragmentCrateAuthoring.Register();
        DeathrunRecipeChanges.Register();
    }

    private void OnDestroy()
    {
        DrillToolAuthoring.Unregister();
    }

    public static AssetBundle LoadBundle(string bundleName)
    {
        return AssetBundleLoadingUtils.LoadFromAssetsFolder(Assembly, bundleName);
    }
}
