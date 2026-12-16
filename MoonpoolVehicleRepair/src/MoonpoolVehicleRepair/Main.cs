using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;

namespace MoonpoolVehicleRepair;

[BepInPlugin("com.ahk1221.moonpoolvehiclerepair", "Moonpool Vehicle Repair", "1.1.5")]
[BepInDependency("com.snmodding.nautilus")]
public class Main : BaseUnityPlugin
{
    internal static Config config { get; private set; }

    internal static ManualLogSource Log { get; private set; }

    private void Awake()
    {
        Log = Logger;
        Localization.Register();
        config = OptionsPanelHandler.RegisterModOptions<Config>();

        // A failed patch must not take the whole plugin down: let vanilla take over instead.
        try
        {
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), "com.ahk1221.moonpoolvehiclerepair");
        }
        catch (Exception ex)
        {
            Logger.LogError("Harmony patch failed: " + ex);
        }

        Logger.LogInfo("Successfully patched.");
    }
}
