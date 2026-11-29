using System;
using BepInEx;
using BepInEx.Logging;
using ECCLibrary.Examples;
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

            // The library itself carries no Harmony patches; it only exposes API for other
            // mods to build creatures with. The example creatures below are developer samples
            // and are registered only when the player asks for them.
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
                logger.LogInfo("Example content disabled (enable 'Load example content' in the options to register it).");
            }

            logger.LogInfo("Finished patching ECC Library!");
        }
    }
}
