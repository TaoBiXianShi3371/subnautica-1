using System;
using System.Reflection;
using BepInEx;
using Common;
using HarmonyLib;
using MoreCyclopsUpgrades.API;
using MoreCyclopsUpgrades.API.Charging;
using MoreCyclopsUpgrades.API.General;
using MoreCyclopsUpgrades.API.Upgrades;

namespace CyclopsNuclearReactor
{
    /// <summary>
    /// BepInEx entry point. Replaces the old QModManager QPatch / mod.json combination.
    /// Keep registrations inside Awake: MCU refuses registrations after patch time.
    /// </summary>
    [BepInPlugin("com.primesonic.cyclopsnuclearreactor", "Cyclops Nuclear Reactor (Nautilus Edition)", "4.2.5")]
    [BepInDependency("com.snmodding.nautilus", "1.0.0.47")]
    [BepInDependency("com.mrpurple6411.MoreCyclopsUpgrades", "1.0.2.1")]
    [BepInIncompatibility("com.ahk1221.smlhelper")]
    [BepInProcess("Subnautica.exe")]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            CnrLogger.SetLogger(Logger);
            CnrLogger.Info("Started patching v" + CnrLogger.GetAssemblyVersion());

            try
            {
                // 0) Language files must be registered before TechTypes are created,
                //    otherwise the PDA display names would be hard-coded.
                Localization.Initialize();

                // 1) Custom TechTypes / prefabs must exist before MCU handlers reference them.
                CyNukReactorBuildable.Register();
                CyNukeEnhancerMk1.Register();
                CyNukeEnhancerMk2.Register();

                // 2) Same three MCU registrations the original mod used.
                CnrLogger.Debug("Registering with MoreCyclopsUpgrades");
                MCUServices.Register.CyclopsCharger<CyNukeChargeManager>(
                    (CreateCyclopsCharger)(cyclops => new CyNukeChargeManager(cyclops)));
                MCUServices.Register.CyclopsUpgradeHandler(
                    (CreateUpgradeHandler)(cyclops => new CyNukeEnhancerHandler(cyclops)));
                MCUServices.Register.AuxCyclopsManager<CyNukeManager>(
                    (CreateAuxCyclopsManager)(cyclops => new CyNukeManager(cyclops)));

                // 3) Tooltip captions are patched separately: a missing Nautilus
                //    helper must never abort the PDA overlay hook below.
                var harmony = new Harmony("com.cyclopsnuclearreactor.psmod");
                ModNameLocalizer.Apply(harmony);

                // 4) PDA inventory overlay hook.
                harmony.PatchAll(Assembly.GetExecutingAssembly());

                CnrLogger.Info("Finished patching");
            }
            catch (Exception ex)
            {
                CnrLogger.Error("Cyclops Nuclear Reactor failed to initialize", ex);
            }
        }
    }
}
