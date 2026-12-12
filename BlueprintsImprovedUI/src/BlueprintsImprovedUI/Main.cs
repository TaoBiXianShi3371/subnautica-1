using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System;

namespace Blueprints_Improved_UI
{
    [BepInPlugin(GUID, pluginName, version)]
    public class Main : BaseUnityPlugin
    {
        private const string GUID = "me.greaterdane.subnautica.mod.blueprintsimprovedui";
        private const string pluginName = "Blueprints Improved UI";
        private const string version = "1.0.2";

        private static readonly Harmony harmony = new Harmony(GUID);

        public static ManualLogSource logger;

        private void Awake()
        {
            // A failed patch must not take the whole plugin down: let vanilla take over instead.
            try
            {
                harmony.PatchAll();
            }
            catch (Exception ex)
            {
                Logger.LogError("Harmony patch failed: " + ex);
            }

            Logger.LogInfo(pluginName + " " + version + " loaded.");
            logger = Logger;
        }
    }
}
