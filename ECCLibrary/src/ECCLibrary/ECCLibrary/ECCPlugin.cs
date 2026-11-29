using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using ECCLibrary.Examples;
using HarmonyLib;
using Nautilus.Handlers;

namespace ECCLibrary
{
    [BepInPlugin(PluginInfo.GUID, PluginInfo.Name, PluginInfo.Version)]
    [BepInDependency("com.snmodding.nautilus", "1.0.0.56")]
    internal class ECCPlugin : BaseUnityPlugin
    {
        public static ECCConfig config = OptionsPanelHandler.RegisterModOptions<ECCConfig>();

        public static ManualLogSource logger;

        private void Awake()
        {
            logger = base.Logger;
            logger.LogInfo($"Patching ECC Library ({PluginInfo.GUID}) v{PluginInfo.Version}...");

            // Options screen localisation only; the library itself patches nothing else. A failure
            // here must never stop the content registration below, so it is kept separate.
            Localization.Load();
            try
            {
                new Harmony(PluginInfo.GUID).PatchAll(Assembly.GetExecutingAssembly());
            }
            catch (Exception ex)
            {
                logger.LogError("Options localisation could not be applied; the options screen will stay in English.");
                logger.LogError(ex);
            }

            // The library only exposes API for other mods to build creatures with. The example
            // creatures are developer samples and are registered only when the player asks.
            if (config.LoadExampleContent)
            {
                try
                {
                    logger.LogInfo("Registering example creatures...");
                    ExamplePatcher.PatchExampleCreatures();
                }
                catch (Exception ex)
                {
                    logger.LogError("Example creatures failed to register; the library itself is unaffected.");
                    logger.LogError(ex);
                }
            }
            else
            {
                // Saves made with the examples on still hold those entities; placeholders let them
                // load and remove themselves instead of erroring on every cell load.
                try
                {
                    ExamplePatcher.RegisterTombstones();
                }
                catch (Exception ex)
                {
                    logger.LogError("Failed to register example placeholders.");
                    logger.LogError(ex);
                }

                logger.LogInfo("Example content disabled (enable 'Load example content' in the options to register it).");
            }

            logger.LogInfo("Finished patching ECC Library!");
        }
    }
}
