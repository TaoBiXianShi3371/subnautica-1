using System;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using TechPistol.Configuration;
using TechPistol.Module;
using UnityEngine;

namespace TechPistol;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus", "1.0.0.47")]
[BepInIncompatibility("com.ahk1221.smlhelper")]
[BepInProcess("Subnautica.exe")]
public class Main : BaseUnityPlugin
{
    public const string bundlePath = "Assets/TechPistol";

    private static readonly Assembly _assembly = Assembly.GetExecutingAssembly();

    private static readonly string _modPath = Path.GetDirectoryName(_assembly.Location);

    internal static ManualLogSource Log { get; private set; }

    internal static AssetBundle assetBundle;

    internal static SMLConfig SMLConfig { get; private set; }

    internal static PistolFragmentPrefab PistolFragment { get; private set; }

    internal static PistolPrefab Pistol { get; private set; }

    private void Awake()
    {
        Log = Logger;
        Localization.Register();

        assetBundle = AssetBundle.LoadFromFile(Path.Combine(_modPath, bundlePath));
        if (assetBundle == null)
        {
            Logger.LogError("Could not load asset bundle: " + Path.Combine(_modPath, bundlePath));
            return;
        }

        SMLConfig = OptionsPanelHandler.RegisterModOptions<SMLConfig>();

        PistolFragment = new PistolFragmentPrefab();
        PistolFragment.Prefab.Register();
        Pistol = new PistolPrefab();
        Pistol.Prefab.Register();

        try
        {
            // Also unlock the TechPistol blueprint when the vanilla Workbench is unlocked.
            TechType pistolTechType = Pistol.Info.TechType;
            if (pistolTechType != TechType.None)
            {
                KnownTechHandler.SetAnalysisTechEntry(TechType.Workbench, new[] { pistolTechType });
            }
        }
        catch (Exception ex)
        {
            Logger.LogWarning("Could not bind TechPistol unlock to Workbench: " + ex.Message);
        }

        try
        {
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), "TechPistol");
        }
        catch (Exception ex)
        {
            Logger.LogError("Harmony patch failed: " + ex);
        }

        Logger.LogInfo("TechPistol loaded");
    }
}
