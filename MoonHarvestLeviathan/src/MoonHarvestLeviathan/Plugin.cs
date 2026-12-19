using System;
using BepInEx;
using HarmonyLib;
using MoonHarvestLeviathan.Assets;
using MoonHarvestLeviathan.Configuration;
using MoonHarvestLeviathan.Localization;
using MoonHarvestLeviathan.Registration;
using Nautilus.Handlers;

namespace MoonHarvestLeviathan;

[BepInPlugin(PluginInfo.Guid, PluginInfo.Name, PluginInfo.Version)]
[BepInProcess("Subnautica.exe")]
[BepInDependency(PluginInfo.NautilusGuid, "1.0.0.50")]
[BepInDependency(PluginInfo.EccLibraryGuid, "2.2.3")]
public sealed class Plugin : BaseUnityPlugin
{
    private void Awake()
    {
        Logger.LogInfo(PluginInfo.Name + " loaded.");
        try
        {
            LocalizationRegistrar.Register();
            try
            {
                Harmony.CreateAndPatchAll(typeof(Plugin).Assembly, PluginInfo.Guid);
            }
            catch (Exception arg)
            {
                Logger.LogWarning("Failed to apply Harmony patches; options page text may stay in English.\n" + arg);
            }

            CreatureSettings settings = CreatureSettings.FromConfig(OptionsPanelHandler.RegisterModOptions<ModConfig>(), Logger);
            AssetBundleProvider assetBundleProvider = new AssetBundleProvider(Logger);
            assetBundleProvider.LoadAndValidate();
            CreatureRegistrar creatureRegistrar = new CreatureRegistrar(assetBundleProvider, settings);
            creatureRegistrar.Register();

        }
        catch (Exception arg)
        {
            Logger.LogFatal(PluginInfo.Name + " could not be registered. The plugin has been disabled.\n" + arg);
            enabled = false;
        }
    }
}
