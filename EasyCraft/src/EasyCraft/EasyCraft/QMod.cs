using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EasyCraft
{
    [BepInPlugin(Guid, Name, Version)]
    public class QMod : BaseUnityPlugin
    {
        public const string Guid = "sn.easycraft.mod";
        public const string Name = "EasyCraft";
        public const string Version = "1.2.0";

        internal static ManualLogSource Log;

        private static bool initialized;

        public void Awake()
        {
            Load();
        }

        public static void Load()
        {
            if (initialized)
            {
                return;
            }

            initialized = true;
            Log = BepInEx.Logging.Logger.CreateLogSource(Name);

            try
            {
                new Harmony("subnautica.easycraft.mod").PatchAll(Assembly.GetExecutingAssembly());
                SceneManager.sceneLoaded += OnSceneLoaded;
                Log.LogInfo("Patched");
            }
            catch (Exception ex)
            {
                Log.LogError(ex);
            }
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == "Main")
            {
                Main.Load();
            }
        }
    }
}
