using System;
using System.Reflection;
using BepInEx;
using HarmonyLib;

namespace VS.Subnautica.CyclopsHUDAlwaysOn;

[BepInPlugin("com.vs.subnautica.cyclopshudalwayson", "Cyclops HUD Always ON", "1.0.0")]
public class CyclopsHUDAlwaysOnPlugin : BaseUnityPlugin
{
	private const string MyGuid = "com.vs.subnautica.cyclopshudalwayson";

	private const string PluginName = "Cyclops HUD Always ON";

	private const string VersionString = "1.0.0";

	private void Awake()
	{
		Harmony harmony = new Harmony(MyGuid);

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

		Logger.LogInfo("Cyclops HUD Always On loaded.");
	}
}
