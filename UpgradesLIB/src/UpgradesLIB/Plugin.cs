using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using UnityEngine;
using UnityEngine.InputSystem;
using UpgradesLIB.Items.Equipment;

namespace UpgradesLIB;

[BepInPlugin("com.lawabidingmodder.upgradeslib", "UpgradesLIB", "1.4.0.2")]
[BepInDependency("com.snmodding.nautilus")]
public class Plugin : BaseUnityPlugin
{
    public static TechGroup toolupgrademodules;

    public static TechGroup equipmentupgrademodules;

    public static TechCategory upgradelib;

    public static GameInput.Button TryPickUpButton = EnumHandler.AddEntry<GameInput.Button>("UpgradesLIBTryPickUp")
        .CreateInput("Pick up item", "Button for trying to pick up an item in the fabricator while crafting it", "English", InputActionType.Button)
        .WithKeyboardBinding(GameInputHandler.Paths.Keyboard.G)
        .WithControllerBinding(GameInputHandler.Paths.Gamepad.LeftBumper)
        .WithCategory("UpgradeLIB");

    public static ManualLogSource Logger { get; private set; }

    public void Awake()
    {
        Logger = base.Logger;
        LanguageHandler.RegisterLocalizationFolder("Localization");
        InitializeEnums();
        InitializePrefabs();
        try
        {
            Harmony.CreateAndPatchAll(typeof(Plugin).Assembly, "UpgradesLIB");
        }
        catch (Exception ex)
        {
            Logger.LogError("Failed to apply Harmony patches: " + ex);
        }
        Logger.LogInfo("UpgradesLIB loaded");
    }

    private void InitializeEnums()
    {
        toolupgrademodules = EnumHandler.AddEntry<TechGroup>("Equipment Upgrades")
            .WithPdaInfo("Equipment Upgrade Modules", "English");
        equipmentupgrademodules = EnumHandler.AddEntry<TechGroup>("EquipmentUpgrades")
            .WithPdaInfo("Equipment Upgrade Modules", "English");
        upgradelib = EnumHandler.AddEntry<TechCategory>("UpgradesLIB")
            .WithPdaInfo("UpgradesLIB", "English")
            .RegisterToTechGroup(equipmentupgrademodules);
    }

    private void InitializePrefabs()
    {
        Handheldprefab.Register();
    }
}
