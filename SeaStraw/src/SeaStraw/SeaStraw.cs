using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using SeaStraw.Items;

namespace SeaStraw;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
public class SeaStraw : BaseUnityPlugin
{
	public static ManualLogSource Logger { get; private set; }

	public static Config Config { get; } = OptionsPanelHandler.RegisterModOptions<Config>();

	private static Harmony Harmony { get; } = new Harmony("SeaStraw");

	private void Awake()
	{
		Logger = base.Logger;
		Localization.Register();
		try
		{
			SeaStrawPrefab.Register();
		}
		catch (Exception ex)
		{
			Logger.LogError("Failed to register SeaStraw: " + ex);
		}
		try
		{
			RefillerChipPrefab.Register();
		}
		catch (Exception ex)
		{
			Logger.LogError("Failed to register Refiller Chip: " + ex);
		}
		PatchAll();
		Logger.LogInfo("SeaStraw loaded.");
	}

	private static void PatchAll()
	{
		foreach (Type type in Assembly.GetExecutingAssembly().GetTypes())
		{
			if (!type.IsDefined(typeof(HarmonyPatch), inherit: true))
			{
				continue;
			}
			try
			{
				Harmony.CreateClassProcessor(type).Patch();
			}
			catch (Exception ex)
			{
				Logger.LogError("Failed to apply Harmony patch " + type.Name + ": " + ex);
			}
		}
	}
}
