using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using WarpChip.Items;

namespace WarpChip;

[BepInPlugin("EldritchCarMaker.WarpChip", "Warp Chip", "1.0.0")]
[BepInDependency("com.snmodding.nautilus")]
[BepInDependency("EldritchCarMaker.EquippableItemIcons", "1.4.0")]
public class QMod : BaseUnityPlugin
{
	private const string HarmonyId = "EldritchCarMaker_WarpChip";

	internal static Config config { get; } = OptionsPanelHandler.RegisterModOptions<Config>();

	internal static ManualLogSource logger;

	public void Awake()
	{
		logger = Logger;

		Localization.Register();

		try
		{
			new Harmony(HarmonyId).PatchAll(Assembly.GetExecutingAssembly());
		}
		catch (Exception ex)
		{
			Logger.LogError("Harmony patching failed: " + ex);
		}

		WarpChipItem.Patch();
		UltimateWarpChip.Patch();
		TelePingBeacon.Patch();
		TelePingVehicleModule.Patch();
		Logger.LogInfo("Warp Chip loaded.");
	}
}
