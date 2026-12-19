using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;

namespace BurstFins;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
[BepInDependency("EldritchCarMaker.EquippableItemIcons", BepInDependency.DependencyFlags.HardDependency)]
[BepInProcess("Subnautica.exe")]
public class QMod : BaseUnityPlugin
{
	public const string PluginGuid = "EldritchCarMaker.BurstFins";

	public const string PluginName = "Burst Fins";

	public const string PluginVersion = "1.0.1";

	internal static Config config { get; } = OptionsPanelHandler.RegisterModOptions<Config>();

	internal static ManualLogSource logger { get; private set; }

	public void Awake()
	{
		logger = Logger;
		Localization.Register();

		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string harmonyId = "EldritchCarMaker_" + executingAssembly.GetName().Name;
		try
		{
			new Harmony(harmonyId).PatchAll(executingAssembly);
		}
		catch (Exception ex)
		{
			Logger.LogError("Failed to apply Harmony patches: " + ex);
		}

		try
		{
			BurstFinsItem.Patch();
		}
		catch (Exception ex)
		{
			Logger.LogError("Failed to register Burst Fins item: " + ex);
		}

		Logger.LogInfo("Burst Fins loaded.");
	}
}
