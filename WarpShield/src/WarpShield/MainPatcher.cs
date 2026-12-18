using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;

namespace MAC.WarpShield;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
public class MainPatcher : BaseUnityPlugin
{
    private const string PluginGuid = "com.oldark.subnautica.warpshield.mod";
    private const string PluginName = "Phasic Stabilizer";
    private const string PluginVersion = "1.3.0";

    public static ManualLogSource Log;

    public void Awake()
    {
        Log = Logger;
        Localization.Register();
        WarpShieldConfig.Initialize(Config);
        WarpShieldModule.PatchNautilus();

        try
        {
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), PluginGuid);
        }
        catch (Exception ex)
        {
            Logger.LogError("Harmony patch failed: " + ex);
        }

        OptionsPanelHandler.RegisterModOptions(new Options("Warp Shield"));
        Logger.LogInfo("Warp Shield loaded.");
    }
}
