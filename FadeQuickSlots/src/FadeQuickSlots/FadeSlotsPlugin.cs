using System;
using BepInEx;
using HarmonyLib;

namespace SubnauticaFadeSlots;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public class FadeSlotsPlugin : BaseUnityPlugin
{
	public const string PluginGuid = "com.austin.fadeslots";

	public const string PluginName = "Fade Quick Slots";

	public const string PluginVersion = "2.0.0";

	private void Awake()
	{
		try
		{
			Harmony harmony = new Harmony(PluginGuid);
			harmony.PatchAll();
			Logger.LogInfo(PluginName + " loaded");
		}
		catch (Exception ex)
		{
			Logger.LogError("Failed to apply Harmony patches: " + ex);
		}
	}
}
