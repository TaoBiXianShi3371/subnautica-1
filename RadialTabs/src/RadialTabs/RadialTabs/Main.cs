using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using Common;
using HarmonyLib;

namespace RadialTabs
{
    [BepInPlugin("com.mrpurple6411.RadialTabs", "RadialTabs (Purple Edition)", "2.0.1")]
    [BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
    [BepInProcess("Subnautica.exe")]
    public class Main : BaseUnityPlugin
    {
        private void Awake()
        {
            Logging.Initialize(base.Logger);
            Settings.Load(Config);

            try
            {
                new Harmony("com.mrpurple6411.RadialTabs").PatchAll(Assembly.GetExecutingAssembly());
                base.Logger.LogInfo("Radial tabs active; options under Mods -> RadialTabs.");
            }
            catch (Exception ex)
            {
                base.Logger.LogError(ex);
            }
        }
    }
}
