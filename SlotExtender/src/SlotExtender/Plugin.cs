using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine.SceneManagement;

namespace SlotExtender
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInProcess("Subnautica.exe")]
    public class SlotExtenderPlugin : BaseUnityPlugin
    {
        internal const string PluginGuid = "com.senna.slotextender";
        internal const string PluginName = "Slot Extender";
        internal const string PluginVersion = "3.1.0";

        internal static ManualLogSource Log;

        private void Awake()
        {
            Log = Logger;

            Localization.Load(Info.Location);
            SlotHelper.Initialize();

            ApplyPatches();

            // Back to the main menu: the dev console object is destroyed with the scene, so its
            // "is open" flag would otherwise stick and swallow every hotkey after the next load.
            SceneManager.sceneLoaded += (scene, mode) => DevConsoleState.Active = false;

            Log.LogInfo($"{PluginName} {PluginVersion} ready - " +
                         $"chips {SlotHelper.ChipExtraSlotIds.Length}, " +
                         $"seamoth {SlotHelper.SeamothSlotIds.Length}, " +
                         $"exosuit {SlotHelper.ExosuitSlotIds.Length}, " +
                         $"cyclops extra {SlotHelper.CyclopsExtraSlotIds.Length}");
        }

        /// <summary>
        /// Patches are applied class by class: a single broken patch then only disables that
        /// feature instead of aborting the whole plugin like CreateAndPatchAll would.
        /// </summary>
        private static void ApplyPatches()
        {
            var harmony = new Harmony(PluginGuid);

            foreach (Type type in Assembly.GetExecutingAssembly().GetTypes())
            {
                if (type.GetCustomAttributes(typeof(HarmonyPatch), true).Length == 0)
                {
                    continue;
                }

                try
                {
                    harmony.CreateClassProcessor(type).Patch();
                }
                catch (Exception e)
                {
                    Log.LogError($"Failed to apply {type.FullName}: {e}");
                }
            }
        }
    }
}
