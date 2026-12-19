using System;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using Nautilus.Options;

namespace AlterraBinoculars;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
public class Plugin : BaseUnityPlugin
{
	public const string PluginGuid = "com.alterra.binoculars";

	public const string PluginName = "Alterra Binoculars";

	public const string PluginVersion = "1.2.1";

	private Harmony _harmony;

	public static ManualLogSource Log { get; private set; }

	public static string PluginFolder { get; private set; }

	public static string AssetsFolder { get; private set; }

	public static BinocularsConfig ModConfig { get; private set; }

	private void Awake()
	{
		Log = Logger;
		PluginFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
		AssetsFolder = Path.Combine(PluginFolder, "Assets");
		ModConfig = new BinocularsConfig(Config);
		Localization.Register(Log);
		OptionsPanelHandler.RegisterModOptions(new BinocularsModOptions(ModConfig));
		BinocularsPrefab.Register();
		_harmony = new Harmony(PluginGuid);
		try
		{
			_harmony.PatchAll(Assembly.GetExecutingAssembly());
		}
		catch (Exception ex)
		{
			Log.LogError("Failed to apply Harmony patches: " + ex);
		}
		Log.LogInfo("Alterra Binoculars " + PluginVersion + " loaded.");
	}

	private void OnDestroy()
	{
		if (_harmony != null)
		{
			_harmony.UnpatchSelf();
		}
	}
}
