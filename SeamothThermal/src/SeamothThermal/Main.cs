using BepInEx;
using HarmonyLib;
using SeamothThermal.Modules;
using System;
using System.Reflection;

namespace SeamothThermal;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus")]
[BepInIncompatibility("com.ahk1221.smlhelper")]
[BepInProcess("Subnautica.exe")]
public class Main : BaseUnityPlugin
{
    internal static TechType thermalModule;

    private void Awake()
    {
        // A failed patch must not take the whole plugin down: let vanilla take over instead.
        try
        {
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), MyPluginInfo.PLUGIN_GUID);
        }
        catch (Exception ex)
        {
            Logger.LogError("Harmony patch failed: " + ex);
        }

        Localization.Register();

        thermalModule = new SeamothThermalModule().Info.TechType;
        Logger.LogInfo("Succesfully patched!");
    }
}
