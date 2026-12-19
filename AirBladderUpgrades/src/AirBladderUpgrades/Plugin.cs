using System;
using System.Reflection;
using AirBladderUpgrades.Items.Capacity_Upgrades;
using AirBladderUpgrades.Items.Force_Upgrades;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using UnityEngine;
using UnityEngine.InputSystem;
using UpgradesLIB;
using UpgradesLIB.Items.Equipment;

namespace AirBladderUpgrades;

[BepInPlugin("com.lawabidingtroller.airbladderupgrades", "AirBladderUpgrades", "0.1.7.5")]
[BepInDependency("com.snmodding.nautilus")]
[BepInDependency("com.lawabidingmodder.upgradeslib")]
public class Plugin : BaseUnityPlugin
{
    public static ModOptions ModOptions;

    public static GameInput.Button OpenUpgradesButton = EnumHandler.AddEntry<GameInput.Button>("OpenABUpgrades")
        .CreateInput("Open Air Bladder Upgrades", "", "English", InputActionType.Button)
        .WithKeyboardBinding(GameInputHandler.Paths.Keyboard.V)
        .WithCategory("Tools Upgrades");

    public static TechCategory AirBladderCategory = EnumHandler.AddEntry<TechCategory>("Air Bladder Upgrades")
        .WithPdaInfo("Air Bladder Upgrades", "English")
        .RegisterToTechGroup(UpgradesLIB.Plugin.toolupgrademodules);

    public static EquipmentType ABEquipmentType = default;

    public const string StorageName = "AirBladderContainer";

    public const string StorageClassID = "AirBladderContainerClassID";

    public static ManualLogSource Logger { get; private set; }

    private static Assembly Assembly { get; } = Assembly.GetExecutingAssembly();

    private void Awake()
    {
        Logger = base.Logger;
        Localization.Register();

        try
        {
            Harmony.CreateAndPatchAll(Assembly, "AirBladderUpgrades");
        }
        catch (Exception ex)
        {
            Logger.LogError($"Failed to apply Harmony patches: {ex}");
        }

        StartCoroutine(Utilities.CreateUpgradesContainer(TechType.AirBladder, "AirBladderUpgrade", StorageName, StorageClassID, "AIR BLADDER", 2, this, null));
        InitializePrefabs();
        ModOptions = OptionsPanelHandler.RegisterModOptions<ModOptions>();
        CraftTreeHandler.AddTabNode(Handheldprefab.HandheldfabGadget.CraftTreeType, "AirBladderTab", "Air Bladder", SpriteManager.Get(TechType.AirBladder), "Tools");

        Logger.LogInfo($"Air Bladder Upgrades {PluginInfo.PLUGIN_VERSION} loaded.");
    }

    private void InitializePrefabs()
    {
        ABEquipmentType = Utilities.ClaimEquipmentTypes(this)[0];
        AirBladderCapacityUpgradeMk1.Register();
        AirBladderCapacityUpgradeMk2.Register();
        AirBladderCapacityUpgradeMk3.Register();
        ABForceUpgrades.Register();
    }
}
