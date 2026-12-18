using System;
using System.Reflection;
using BepInEx;
using HarmonyLib;

namespace CyclopsWindows;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
[BepInDependency("com.snmodding.nautilus")]
public class QMod : BaseUnityPlugin
{
	public const string PluginGuid = "EldritchCarMaker.CyclopsWindows";
	public const string PluginName = "Cyclops Windows";
	public const string PluginVersion = "1.0.1";

	private void Awake()
	{
		Harmony harmony = new Harmony("EldritchCarMaker_" + Assembly.GetExecutingAssembly().GetName().Name);

		// Apply each patch class separately so one broken patch cannot stop the rest (or the plugin).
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

		Logger.LogInfo("Cyclops Windows loaded.");
	}
}
