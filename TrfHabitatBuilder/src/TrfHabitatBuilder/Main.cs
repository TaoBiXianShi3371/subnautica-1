using System;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;

namespace TrfHabitatBuilder;

[BepInPlugin(Guid, "Habitat Builder", Version)]
[BepInDependency("com.snmodding.nautilus")]
public class Main : BaseUnityPlugin
{
    public const string Guid = "com.zorgesho.trfhabitatbuilder";
    public const string Version = "1.2.0";

    internal static ManualLogSource Log { get; private set; }
    internal static string ModFolder { get; private set; }

    private void Awake()
    {
        Log = Logger;
        ModFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

        ModConfig.Init(Config);
        Localization.Register();

        try
        {
            TrfBuilder.Register();
        }
        catch (Exception e)
        {
            Log.LogError("Failed to register TrfBuilder: " + e);
        }

        OptionsPanelHandler.RegisterModOptions(new HabitatBuilderOptions());

        // A failed patch must not take the whole plugin down: let vanilla take over instead.
        try
        {
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), Guid);
        }
        catch (Exception e)
        {
            Log.LogError("Harmony patch failed: " + e);
        }

        Log.LogInfo($"Habitat Builder {Version} loaded.");
    }
}
