using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using Nautilus.Json;
using Nautilus.Options.Attributes;
using System;
using UnityEngine;
using VehicleFramework.Admin;
using VehicleFramework.Assets;

namespace StealthModule;

[BepInPlugin("com.mikjaw.subnautica.stealthmodule.mod", "StealthModule", "4.0.0")]
[BepInDependency("com.mikjaw.subnautica.vehicleframework.mod")]
[BepInDependency("com.snmodding.nautilus")]
public class MainPatcher : BaseUnityPlugin
{
    [Menu("Stealth Module Options")]
    public class MyConfig : ConfigFile
    {
        [Toggle("Enable Leviathan Distance Indicator")]
        public bool isDistanceIndicatorEnabled = true;

        [Toggle("Effect Logging", Tooltip = "Write in the BepInEx log whenever a stealth module causes a creature to not attack a target.")]
        public bool isEffectLogging = true;
    }

    public const string pluginGUID = "com.mikjaw.subnautica.stealthmodule.mod";

    internal const string tabName = "StealthModules";

    internal const string tabDisplayName = "Stealth Modules";

    internal static Sprite stealthIcon = SpriteHelper.GetSprite("assets/SeamothStealthModuleIcon.png");

    public static ManualLogSource logger { get; private set; }

    internal static MyConfig config { get; private set; }

    public void Start()
    {
        logger = Logger;
        Localization.Register();
        config = OptionsPanelHandler.RegisterModOptions<MyConfig>();
        RegisterUpgrades();

        // A failed patch must not take the whole plugin down: let vanilla take over instead.
        try
        {
            new Harmony(pluginGUID).PatchAll();
        }
        catch (Exception ex)
        {
            Logger.LogError("Harmony patch failed: " + ex);
        }
    }

    public void RegisterUpgrades()
    {
        UpgradeTechTypes tt1 = UpgradeRegistrar.RegisterUpgrade(new StealthUpgradeMk1());

        var sum2 = new StealthUpgradeMk2();
        sum2.ExtendRecipe(tt1);
        UpgradeTechTypes tt2 = UpgradeRegistrar.RegisterUpgrade(sum2);

        var sum3 = new StealthUpgradeMk3();
        sum3.ExtendRecipe(tt2);
        UpgradeTechTypes tt3 = UpgradeRegistrar.RegisterUpgrade(sum3);

        var sum4 = new StealthUpgradeMk4();
        sum4.ExtendRecipe(tt3);
        UpgradeTechTypes tt4 = UpgradeRegistrar.RegisterUpgrade(sum4);

        var sum5 = new StealthUpgradeMk5();
        sum5.ExtendRecipe(tt4);
        UpgradeTechTypes tt5 = UpgradeRegistrar.RegisterUpgrade(sum5);
    }
}
