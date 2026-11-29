using System;
using System.IO;
using System.Reflection;
using BepInEx;

namespace FCS_ProductionSolutions
{
    /// <summary>
    /// BepInEx entry point for the Production Solutions catalog.
    /// </summary>
    [BepInPlugin("com.fcstudios.productionsolutions", "FCS Production Solutions (Nautilus Edition)", "1.0.1.117")]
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
                Logger.LogInfo("[FCS] Production Solutions started");
            }
            catch (Exception ex)
            {
                Logger.LogError("[FCS] Production Solutions failed to initialize: " + ex);
            }
        }
    }
}
