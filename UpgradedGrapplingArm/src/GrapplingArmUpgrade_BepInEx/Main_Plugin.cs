using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace GrapplingArmUpgrade_BepInEx;

[BepInPlugin("Indigocoder.GrapplingArmUpgrade", "Grappling Arm Upgrade", "1.1.3")]
[BepInDependency("com.snmodding.nautilus")]
[BepInProcess("Subnautica.exe")]
public class Main_Plugin : BaseUnityPlugin
{
	public static ConfigEntry<bool> EnableMod;

	public static ConfigEntry<float> ArmCooldown;

	public static ConfigEntry<float> HookMaxDistance;

	public static ConfigEntry<float> InitialHookSpeed;

	public static ConfigEntry<float> ExosuitAcceleration;

	public static ConfigEntry<float> AttachedObjectAcceleration;

	private static readonly Harmony harmony = new Harmony("Indigocoder.GrapplingArmUpgrade");

	public static ManualLogSource logger;

	private void Awake()
	{
		logger = Logger;
		SetUpConfigs();
		Localization.Register();
		UpgradedArm_Craftable.RegisterModule();
		new GrapplingArmUpgrade_Options();
		try
		{
			harmony.PatchAll();
		}
		catch (Exception ex)
		{
			Logger.LogError("Grappling Arm Upgrade: Harmony patching failed. " + ex);
		}
		Logger.LogInfo("Grappling Arm Upgrade 1.1.3 loaded.");
	}

	private void SetUpConfigs()
	{
		const string section = "Grappling Arm Upgrade Options";
		EnableMod = Config.Bind(section, "Enable", true);
		ArmCooldown = Config.Bind(section, "Grappling Use Cooldown", 0.5f,
			new ConfigDescription("Time in seconds before you can grapple again after grappling",
				new AcceptableValueRange<float>(0f, 5f)));
		HookMaxDistance = Config.Bind(section, "Grappling Hook Max Distance", 50f,
			new ConfigDescription("Max distance the grappling hook can travel before resetting",
				new AcceptableValueRange<float>(35f, 100f)));
		InitialHookSpeed = Config.Bind(section, "Initial Grappling Hook Speed", 50f,
			new ConfigDescription("The amount of force with which the grappling travels is shot through the air",
				new AcceptableValueRange<float>(25f, 100f)));
		ExosuitAcceleration = Config.Bind(section, "Prawn Grappling Acceleration", 20f,
			new ConfigDescription("How much acceleration is given to the Prawn while grappling",
				new AcceptableValueRange<float>(15f, 30f)));
		AttachedObjectAcceleration = Config.Bind(section, "Attached Object Acceleration", 600f,
			new ConfigDescription("How much accleration is given to the object your hook is attached to",
				new AcceptableValueRange<float>(400f, 1000f)));
	}

	public static bool IsEnabled => EnableMod == null || EnableMod.Value;
}
