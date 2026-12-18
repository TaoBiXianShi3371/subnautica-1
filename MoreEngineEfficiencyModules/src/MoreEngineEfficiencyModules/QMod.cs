using System;
using System.Reflection;
using BepInEx;
using HarmonyLib;
using MoreEngineEfficiencyModules;
using Nautilus.Handlers;
using UnityEngine;

/// <summary>
/// BepInEx entry point. Upstream was a QModManager [QModCore]/[QModPatch] plugin; the class name and
/// global namespace are kept so the type list still lines up with the original DLL.
/// </summary>
[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus")]
[BepInIncompatibility("com.ahk1221.smlhelper")]
[BepInProcess("Subnautica.exe")]
public class QMod : BaseUnityPlugin
{
    internal const string WorkBenchTab = "EngineEfficiencyModUpgrades";

    internal const string TabDisplayName = "Engine Efficiency Modules";

    private void Awake()
    {
        MoreEngineEfficiencyModules.Localization.Register();

        Sprite tabIcon = SpriteManager.Get(TechType.VehiclePowerUpgradeModule);
        CraftTreeHandler.AddTabNode(CraftTree.Type.Workbench, WorkBenchTab, TabDisplayName, tabIcon);

        new VehiclePowerUpgradeModuleMK2().Register();
        new VehiclePowerUpgradeModuleMK3().Register();

        try
        {
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), MyPluginInfo.PLUGIN_GUID);
        }
        catch (Exception ex)
        {
            Logger.LogError("Harmony patch failed: " + ex);
        }

        // UpgradedVehicles may load after this plugin; retry in Start as well.
        MoreEngineEfficiencyModules.VehicleUpgraderFix.RegisterAll();

        Logger.LogInfo("Registered Engine Efficiency Module MK2 and MK3.");
    }

    private void Start()
    {
        MoreEngineEfficiencyModules.VehicleUpgraderFix.RegisterAll();
    }
}
