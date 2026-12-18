using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;

namespace Ramune.NoEpilepsyWarning;

[BepInPlugin("com.ramune.NoEpilepsyWarning", "NoEpilepsyWarning", "5.0.1")]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
[BepInProcess("Subnautica.exe")]
public class NoEpilepsyWarning : BaseUnityPlugin
{
	public const string GUID = "com.ramune.NoEpilepsyWarning";

	public const string Name = "NoEpilepsyWarning";

	public const string Version = "5.0.1";

	public static NoEpilepsyWarning Instance;

	public static readonly Harmony harmony = new Harmony("com.ramune.NoEpilepsyWarning");

	public static Config config { get; } = OptionsPanelHandler.RegisterModOptions<Config>();

	public static ManualLogSource logger => Instance != null ? Instance.Logger : null;

	public void Awake()
	{
		Instance = this;

		// The option is only read at startup, as its tooltip says; a restart is required to re-enable.
		if (!config.EnableThisMod)
		{
			Logger.LogWarning("NoEpilepsyWarning is disabled in the config and will not be loaded");
			return;
		}

		try
		{
			harmony.PatchAll();
			Logger.LogInfo("NoEpilepsyWarning loaded");
		}
		catch (Exception ex)
		{
			Logger.LogError("Failed to apply Harmony patches: " + ex);
		}
	}
}
