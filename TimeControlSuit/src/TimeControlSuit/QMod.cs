using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;

namespace TimeControlSuit;

[BepInPlugin("EldritchCarMaker.TimeControlSuit", "Time Control Suit", "1.0.0")]
[BepInDependency("com.snmodding.nautilus")]
[BepInDependency("EldritchCarMaker.EquippableItemIcons")]
public class QMod : BaseUnityPlugin
{
	private const string HarmonyId = "EldritchCarMaker_TimeControlSuit";

	internal static Config config { get; } = OptionsPanelHandler.RegisterModOptions<Config>();

	internal static ManualLogSource logger;

	public void Awake()
	{
		logger = Logger;

		Localization.Register();

		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		try
		{
			new Harmony(HarmonyId).PatchAll(executingAssembly);
		}
		catch (Exception ex)
		{
			Logger.LogError("Harmony patching failed: " + ex);
		}

		try
		{
			TimeSuitItem.Patch();
		}
		catch (Exception ex)
		{
			Logger.LogError("Failed to register Time Suit item: " + ex);
		}

		Logger.LogInfo("Time Control Suit loaded.");
	}
}
