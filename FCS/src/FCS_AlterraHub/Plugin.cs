using System;
using System.IO;
using System.Reflection;
using BepInEx;

namespace FCS_AlterraHub
{
    /// <summary>
    /// BepInEx entry point replacing the QModManager QPatch / mod.json combination.
    /// The Alterra Hub is the required dependency of all FCS catalogs.
    /// </summary>
    [BepInPlugin("com.fcstudios.alterrahub", "FCS Alterra Hub (Nautilus Edition)", "1.0.1.91")]
    [BepInDependency("com.snmodding.nautilus", "1.0.0.47")]
    [BepInIncompatibility("com.ahk1221.smlhelper")]
    [BepInProcess("Subnautica.exe")]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            string folder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            FcsLocalization.RegisterFolder(Path.Combine(folder, "language"));

            try
            {
                QPatch.Patch();
                Configuration.Mod.RegisterSaveEvents();
                Logger.LogInfo("[FCS] Alterra Hub started");
            }
            catch (Exception ex)
            {
                Logger.LogError("[FCS] Alterra Hub failed to initialize: " + ex);
            }
        }
    }
}
