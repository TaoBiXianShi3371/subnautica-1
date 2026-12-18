using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;

namespace Ramune.ShowUnlockRequirements;

[BepInPlugin("com.ramune.ShowUnlockRequirements", "ShowUnlockRequirements", "2.0.1")]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
[BepInProcess("Subnautica.exe")]
public class ShowUnlockRequirements : BaseUnityPlugin
{
	public static ShowUnlockRequirements Instance;

	public static readonly Harmony harmony = new Harmony("com.ramune.ShowUnlockRequirements");

	public const string GUID = "com.ramune.ShowUnlockRequirements";

	public const string Name = "ShowUnlockRequirements";

	public const string Version = "2.0.1";

	public static Config config { get; } = OptionsPanelHandler.RegisterModOptions<Config>();

	public static ManualLogSource logger => Instance != null ? Instance.Logger : null;

	public void Awake()
	{
		Instance = this;

		// The option is read once at startup; a restart is required to toggle the mod back on.
		if (!config.EnableThisMod)
		{
			Logger.LogWarning("ShowUnlockRequirements is disabled in the config and will not be loaded");
			return;
		}

		// Apply each patch class separately so one unresolved target cannot stop the remaining patches.
		foreach (Type type in Assembly.GetExecutingAssembly().GetTypes())
		{
			if (type.GetCustomAttributes(typeof(HarmonyPatch), inherit: true).Length == 0)
			{
				continue;
			}

			try
			{
				harmony.CreateClassProcessor(type).Patch();
			}
			catch (Exception ex)
			{
				Logger.LogWarning("Harmony patch " + type.Name + " failed: " + ex.Message);
			}
		}

		LanguageHandler.RegisterLocalizationFolder("Localization");
		Logger.LogInfo("ShowUnlockRequirements loaded");
	}
}
