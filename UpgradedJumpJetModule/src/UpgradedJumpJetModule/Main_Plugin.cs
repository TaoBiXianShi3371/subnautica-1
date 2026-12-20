using System;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace UpgradedJumpJetModule;

[BepInPlugin("Indigocoder.UpgradedJumpJetModule", "Upgraded Jump Jet Module", "1.1.7")]
[BepInDependency("com.snmodding.nautilus")]
[BepInProcess("Subnautica.exe")]
public class Main_Plugin : BaseUnityPlugin
{
	private static readonly Harmony harmony = new Harmony("Indigocoder.UpgradedJumpJetModule");

	public static ManualLogSource logger;

	public static ConfigEntry<float> UpgradedJetForce;

	public static ConfigEntry<float> UpgradedJetAcceleration;

	public static ConfigEntry<float> UpgradedJumpForce;

	public static ConfigEntry<float> UpgradedJetCapacity;

	private void Awake()
	{
		logger = Logger;

		UpgradedJetForce = Config.Bind<float>("Upgraded Jump Jet Module", "Jet force", 10f,
			new ConfigDescription("How much force each module gives while holding the jump button (stacks: 1 module = value, each extra module adds +20%, 6 modules = 2x value)",
				new AcceptableValueRange<float>(8f, 20f)));
		UpgradedJetAcceleration = Config.Bind<float>("Upgraded Jump Jet Module", "Prawn acceleration", 0.5f,
			new ConfigDescription("How much acceleration each module gives in the air (stacks: 1 module = value, each extra module adds +20%, 6 modules = 2x value)",
				new AcceptableValueRange<float>(0.3f, 2f)));
		UpgradedJumpForce = Config.Bind<float>("Upgraded Jump Jet Module", "Jump force", 10f,
			new ConfigDescription("How much jump force each module gives when pushing off the ground (stacks: 1 module = value, each extra module adds +20%, 6 modules = 2x value)",
				new AcceptableValueRange<float>(5f, 20f)));
		UpgradedJetCapacity = Config.Bind<float>("Upgraded Jump Jet Module", "Jet capacity", 2f,
			new ConfigDescription("How much jet energy capacity each module gives (stacks: 1 module = value, each extra module adds +20%, 6 modules = 2x value; 1 = vanilla capacity)",
				new AcceptableValueRange<float>(1f, 5f)));

		Localization.Register();
		UpgradedJetsModule.RegisterModule();
		new UpgradedJumpJet_ModOptions();

		ApplyHarmonyPatches();

		Logger.LogInfo("Upgraded Jump Jet Module 1.1.7 loaded.");
	}

	/// <summary>
	/// Apply each Harmony patch class independently so one failing patch cannot abort all the others.
	/// </summary>
	private static void ApplyHarmonyPatches()
	{
		int total = 0;
		int failed = 0;
		foreach (Type type in typeof(Main_Plugin).Assembly.GetTypes())
		{
			if (!Attribute.IsDefined(type, typeof(HarmonyPatch), inherit: true))
			{
				continue;
			}

			total++;
			try
			{
				harmony.CreateClassProcessor(type).Patch();
			}
			catch (Exception ex)
			{
				failed++;
				logger.LogError($"Harmony patch failed for {type.Name}: {ex}");
			}
		}

		if (failed > 0)
		{
			logger.LogWarning($"Harmony patches: {total - failed}/{total} applied, {failed} failed.");
		}
		else
		{
			logger.LogInfo($"Harmony patches applied: {total}/{total}.");
		}
	}
}
