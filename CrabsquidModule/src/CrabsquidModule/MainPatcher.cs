using System;
using BepInEx;
using HarmonyLib;
using VehicleFramework.Admin;

namespace CrabsquidModule;

[BepInPlugin("com.mikjaw.subnautica.crabsquidmodule.mod", "CrabsquidModule", "2.1")]
[BepInDependency("com.snmodding.nautilus")]
[BepInDependency("com.mikjaw.subnautica.vehicleframework.mod", "2.0.7.269")]
public class MainPatcher : BaseUnityPlugin
{
    public void Start()
    {
        Localization.Register();
        UpgradeRegistrar.RegisterVFUpgrade(new CrabsquidModule());

        // A failed patch must not take the whole plugin down: let vanilla take over instead.
        try
        {
            new Harmony("com.mikjaw.subnautica.crabsquidmodule.mod").PatchAll();
        }
        catch (Exception ex)
        {
            Logger.LogError("Harmony patch failed: " + ex);
        }
    }
}
