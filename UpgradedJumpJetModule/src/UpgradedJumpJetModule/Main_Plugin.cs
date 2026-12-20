using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace UpgradedJumpJetModule;

[BepInPlugin("Indigocoder.UpgradedJumpJetModule", "Upgraded Jump Jet Module", "1.1.5")]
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
			new ConfigDescription("How much force each module gives while holding the jump button (stacks: total = value x module count)",
				new AcceptableValueRange<float>(8f, 20f)));
		UpgradedJetAcceleration = Config.Bind<float>("Upgraded Jump Jet Module", "Prawn acceleration", 0.5f,
			new ConfigDescription("How much acceleration each module gives in the air (stacks: total = value x module count)",
				new AcceptableValueRange<float>(0.3f, 2f)));
		UpgradedJumpForce = Config.Bind<float>("Upgraded Jump Jet Module", "Jump force", 10f,
			new ConfigDescription("How much jump force each module gives when pushing off the ground (stacks: total = value x module count)",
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

		Logger.LogInfo("Upgraded Jump Jet Module 1.1.5 loaded.");
	}
}
