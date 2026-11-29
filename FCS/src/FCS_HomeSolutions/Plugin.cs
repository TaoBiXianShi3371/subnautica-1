using System;
using System.IO;
using System.Reflection;
using BepInEx;

namespace FCS_HomeSolutions
{
    /// <summary>
    /// BepInEx entry point for the Home Solutions pilot catalog.
    /// </summary>
    [BepInPlugin("com.fcstudios.homesolutions", "FCS Home Solutions (Nautilus Edition)", "1.1.1.96")]
    [BepInDependency("com.fcstudios.alterrahub", "1.0.1.91")]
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
                new QPatch().Patch();
                Logger.LogInfo("[FCS] Home Solutions started");
            }
            catch (Exception ex)
            {
                Logger.LogError("[FCS] Home Solutions failed to initialize: " + ex);
            }
        }
    }
}
