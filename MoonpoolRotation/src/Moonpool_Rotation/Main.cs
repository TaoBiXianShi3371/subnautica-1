using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;

namespace Ungeziefi.Moonpool_Rotation;

[BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
public class Main : BaseUnityPlugin
{
	public const string PLUGIN_GUID = "Ungeziefi.Moonpool_Rotation";

	public const string PLUGIN_NAME = "Moonpool Rotation";

	public const string PLUGIN_VERSION = "1.1.3";

	private static Assembly Assembly => Assembly.GetExecutingAssembly();

	internal static ManualLogSource Logger { get; private set; }

	internal static Config Config { get; } = OptionsPanelHandler.RegisterModOptions<Config>();

	public void Awake()
	{
		Logger = base.Logger;

		// A failed patch must not take the whole plugin down: let vanilla take over instead.
		try
		{
			Harmony.CreateAndPatchAll(Assembly, PLUGIN_GUID);
			Logger.LogInfo($"Moonpool Rotation {PLUGIN_VERSION} loaded");
		}
		catch (Exception ex)
		{
			Logger.LogError($"Failed to initialize Moonpool Rotation: {ex}");
		}
	}
}
