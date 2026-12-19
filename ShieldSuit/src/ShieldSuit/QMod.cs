using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;

namespace ShieldSuit;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
public class QMod : BaseUnityPlugin
{
	internal static Config config { get; } = OptionsPanelHandler.RegisterModOptions<Config>();

	internal static ManualLogSource Log { get; private set; }

	public void Awake()
	{
		Log = Logger;
		Localization.Register();

		try
		{
			ShieldSuitItem.Patch();
		}
		catch (Exception ex)
		{
			Logger.LogError($"Failed to register the Shield Suit item: {ex}");
		}

		// Apply each patch class separately so one broken patch cannot stop the rest (or the plugin).
		Harmony harmony = new Harmony("EldritchCarMaker_" + Assembly.GetExecutingAssembly().GetName().Name);
		foreach (Type type in Assembly.GetExecutingAssembly().GetTypes())
		{
			if (!type.IsDefined(typeof(HarmonyPatch), inherit: true))
			{
				continue;
			}

			try
			{
				harmony.CreateClassProcessor(type).Patch();
			}
			catch (Exception ex)
			{
				Logger.LogError($"Failed to apply Harmony patch {type.Name}: {ex}");
			}
		}

		Logger.LogInfo("Shield Suit loaded.");
	}
}
