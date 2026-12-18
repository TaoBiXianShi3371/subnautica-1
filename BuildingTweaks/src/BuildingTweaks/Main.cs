using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using BuildingTweaks.Configuration;
using HarmonyLib;
using Nautilus.Handlers;

namespace BuildingTweaks;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus", "1.0.0.47")]
[BepInIncompatibility("com.ahk1221.smlhelper")]
[BepInProcess("Subnautica.exe")]
public class Main : BaseUnityPlugin
{
	public static new SMLConfig Config { get; } = OptionsPanelHandler.RegisterModOptions<SMLConfig>();

	internal static new ManualLogSource Logger { get; private set; }

	private static readonly HashSet<string> LoggedErrors = new HashSet<string>();

	private void Awake()
	{
		Logger = base.Logger;
		PatchEachClass();
		Logger.LogInfo("Building Tweaks loaded.");
	}

	/// <summary>
	/// Apply Harmony patch classes one by one so a single unresolved target cannot stop the
	/// remaining patches from being applied.
	/// </summary>
	private void PatchEachClass()
	{
		Harmony harmony = new Harmony("BuildingTweaks");
		Type[] types;
		try
		{
			types = Assembly.GetExecutingAssembly().GetTypes();
		}
		catch (Exception ex)
		{
			Logger.LogError("Building Tweaks: could not enumerate patch classes. " + ex);
			return;
		}

		for (int i = 0; i < types.Length; i++)
		{
			Type type = types[i];
			if (type.GetCustomAttributes(typeof(HarmonyPatch), true).Length == 0)
			{
				continue;
			}

			try
			{
				harmony.CreateClassProcessor(type).Patch();
			}
			catch (Exception ex)
			{
				Logger.LogError("Building Tweaks: patch class " + type.Name + " failed and was skipped. " + ex);
			}
		}
	}

	internal static void LogErrorOnce(string context, Exception ex)
	{
		if (LoggedErrors.Add(context))
		{
			Logger?.LogError(context + ": " + ex);
		}
	}
}
