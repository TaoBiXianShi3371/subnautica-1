using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace UpgradedJumpJetModule;

[BepInPlugin("Indigocoder.UpgradedJumpJetModule", "Upgraded Jump Jet Module", "1.1.4")]
[BepInDependency("com.snmodding.nautilus")]
[BepInProcess("Subnautica.exe")]
public class Main_Plugin : BaseUnityPlugin
{
	private static readonly Harmony harmony = new Harmony("Indigocoder.UpgradedJumpJetModule");

	public static ManualLogSource logger;

	public static ConfigEntry<float> UpgradedJetForce;

	public static ConfigEntry<float> UpgradedJetAcceleration;

	public static ConfigEntry<float> UpgradedJumpForce;

	private void Awake()
	{
		logger = Logger;

		UpgradedJetForce = Config.Bind<float>("Upgraded Jump Jet Module", "Jet force", 10f,
			new ConfigDescription("How much force you have while holding the jump button",
				new AcceptableValueRange<float>(8f, 20f)));
		UpgradedJetAcceleration = Config.Bind<float>("Upgraded Jump Jet Module", "Prawn acceleration", 0.5f,
			new ConfigDescription("How much you accelerate while in the air",
				new AcceptableValueRange<float>(0.3f, 2f)));
		UpgradedJumpForce = Config.Bind<float>("Upgraded Jump Jet Module", "Jump force", 10f,
			new ConfigDescription("How much force you push off from the ground with",
				new AcceptableValueRange<float>(5f, 20f)));

		Localization.Register();
		UpgradedJetsModule.RegisterModule();
		new UpgradedJumpJet_ModOptions();

		try
		{
			harmony.PatchAll();
		}
		catch (Exception ex)
		{
			Logger.LogError("Harmony patch failed: " + ex);
		}

		Logger.LogInfo("Upgraded Jump Jet Module 1.1.4 loaded.");
	}
}
