using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;

namespace SonarChip;

[BepInPlugin("EldritchCarMaker.SonarChip", "Sonar Chip", "1.0.0")]
[BepInDependency("com.snmodding.nautilus")]
[BepInDependency("EldritchCarMaker.EquippableItemIcons")]
public class QMod : BaseUnityPlugin
{
	private const string HarmonyId = "EldritchCarMaker_SonarChip";

	internal static Config config { get; } = OptionsPanelHandler.RegisterModOptions<Config>();

	internal static ManualLogSource logger;

	public void Awake()
	{
		logger = Logger;

		Localization.Register();

		try
		{
			new Harmony(HarmonyId).PatchAll(Assembly.GetExecutingAssembly());
		}
		catch (Exception ex)
		{
			Logger.LogError("Harmony patching failed: " + ex);
		}

		SonarChipItem.Patch();
		Logger.LogInfo("Sonar Chip loaded.");
	}
}
