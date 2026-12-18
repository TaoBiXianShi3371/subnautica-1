using System;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;

namespace TorpedoImprovements;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
[BepInDependency("com.snmodding.nautilus")]
public class Main : BaseUnityPlugin
{
    public const string PluginGuid = "com.randyknapp.torpedoimprovements";
    public const string PluginName = "Torpedo Improvements";
    public const string PluginVersion = "1.0.5";

    internal static ManualLogSource Log { get; private set; }

    private static string pluginFolder;

    internal static string GetAssetPath(string fileName)
    {
        return Path.Combine(pluginFolder, "Assets", fileName);
    }

    private void Awake()
    {
        Log = Logger;
        pluginFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

        Settings.Bind(Config);
        Localization.Register();
        OptionsPanelHandler.RegisterModOptions(new TorpedoOptions());

        // A failed patch must not take the whole plugin down: let vanilla take over instead.
        try
        {
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), PluginGuid);
        }
        catch (Exception ex)
        {
            Logger.LogError("Harmony patch failed: " + ex);
        }

        Logger.LogInfo("Torpedo Improvements loaded.");
    }
}
