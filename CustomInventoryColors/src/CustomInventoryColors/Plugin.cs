using System;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using Nautilus.Options;

namespace CustomInventoryColors;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus", "1.0.0.57")]
internal class Plugin : BaseUnityPlugin
{
	public static ManualLogSource Logger { get; private set; }

	private static Assembly Assembly { get; } = Assembly.GetExecutingAssembly();

	internal static string AssetFolderPath { get; } = Path.Combine(Path.GetDirectoryName(Assembly.Location) ?? string.Empty, "Assets");

	internal static Options ModConfig { get; private set; }

	private void Awake()
	{
		Logger = base.Logger;
		CustomColorChoiceManager.LoadCustomFiles();
		ColorChoiceManager.Initialize();
		ModConfig = new Options();
		OptionsPanelHandler.RegisterModOptions(ModConfig);

		// Apply each patch class separately so one unresolved target cannot stop the remaining patches.
		Harmony harmony = new Harmony(PluginInfo.PLUGIN_GUID);
		try
		{
			harmony.PatchAll(Assembly);
		}
		catch (Exception ex)
		{
			Logger.LogError("Failed to apply Harmony patches: " + ex);
		}

		WaitScreenHandler.RegisterLateLoadTask(PluginInfo.PLUGIN_NAME, delegate
		{
			BackgroundTypeAssociations.RefreshAllBackgroundTypes();
		}, null);
		Logger.LogInfo("Custom Inventory Colors loaded");
	}

	internal static string GetPathInAssetsFolder(string pathRelativeToAssetsFolder)
	{
		return Path.Combine(AssetFolderPath, pathRelativeToAssetsFolder);
	}
}
