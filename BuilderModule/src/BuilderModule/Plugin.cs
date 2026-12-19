using System;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using BuilderModule.Config;
using HarmonyLib;
using Nautilus.Handlers;

namespace BuilderModule;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus")]
[BepInProcess("Subnautica.exe")]
public class Plugin : BaseUnityPlugin
{
	public static TechType BuilderModuleTechType;

	private static readonly Assembly myAssembly = Assembly.GetExecutingAssembly();

	private static readonly string ModPath = Path.GetDirectoryName(myAssembly.Location);

	internal static string AssetsFolder = Path.Combine(ModPath, "Assets");

	internal static ManualLogSource Log;

	internal static BuilderModuleConfig Config { get; } = OptionsPanelHandler.RegisterModOptions<BuilderModuleConfig>();

	public void Awake()
	{
		Log = Logger;
		Localization.Register();
		BuilderModule.Register();
		try
		{
			new Harmony(PluginInfo.PLUGIN_GUID).PatchAll();
		}
		catch (Exception ex)
		{
			Logger.LogError("Harmony patch failed: " + ex);
		}
		Logger.LogInfo($"Builder Module {PluginInfo.PLUGIN_VERSION} loaded.");
	}
}
