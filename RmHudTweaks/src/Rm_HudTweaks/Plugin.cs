using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace Rm_HudTweaks;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
[BepInProcess("Subnautica.exe")]
public class Plugin : BaseUnityPlugin
{
	public static ManualLogSource Logger { get; private set; }

	private static Assembly Assembly { get; } = Assembly.GetExecutingAssembly();

	private void Awake()
	{
		Logger = base.Logger;
		global::Rm_HudTweaks.Config.RegisterConfig();
		try
		{
			Harmony.CreateAndPatchAll(Assembly, PluginInfo.PLUGIN_GUID);
			Logger.LogInfo("Rm_HudTweaks loaded");
		}
		catch (Exception ex)
		{
			Logger.LogError("Failed to apply Harmony patches: " + ex);
		}
	}
}
