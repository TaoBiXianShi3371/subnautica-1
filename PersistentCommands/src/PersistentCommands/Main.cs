using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using PersistentCommands.Configuration;

namespace PersistentCommands;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus", "1.0.0.47")]
[BepInIncompatibility("com.ahk1221.smlhelper")]
[BepInProcess("Subnautica.exe")]
public class Main : BaseUnityPlugin
{
	public static ManualLogSource Log { get; internal set; }

	internal static SMLConfig Config { get; } = OptionsPanelHandler.RegisterModOptions<SMLConfig>();

	private void Awake()
	{
		Log = Logger;
		PatchEachClass();
		Logger.LogInfo("Persistent Commands loaded.");
	}

	/// <summary>
	/// Apply Harmony patch classes one by one so a single unresolved target cannot stop the
	/// functional patches (or the options-localization patches) from being applied.
	/// </summary>
	private void PatchEachClass()
	{
		Harmony harmony = new Harmony("PersistentCommands");
		Type[] types;
		try
		{
			types = Assembly.GetExecutingAssembly().GetTypes();
		}
		catch (Exception ex)
		{
			Logger.LogError("Persistent Commands: could not enumerate patch classes. " + ex);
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
				Logger.LogError("Persistent Commands: patch class " + type.Name + " failed and was skipped. " + ex);
			}
		}
	}
}
