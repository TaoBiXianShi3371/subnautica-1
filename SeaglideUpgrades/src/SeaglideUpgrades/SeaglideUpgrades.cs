using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Assets;
using Nautilus.Handlers;
using Ramune.SeaglideUpgrades.Prefabs.Deployables;
using RamuneLib.Utils.Miscellaneous;
using UnityEngine;

namespace Ramune.SeaglideUpgrades;

[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
[BepInDependency("com.ramune.RamunesWorkbench", BepInDependency.DependencyFlags.HardDependency)]
[BepInPlugin("com.ramune.SeaglideUpgrades", "SeaglideUpgrades", "5.0.2")]
[BepInProcess("Subnautica.exe")]
public class SeaglideUpgrades : BaseUnityPlugin
{
	public static SeaglideUpgrades Instance;

	public static readonly Harmony harmony = new Harmony("com.ramune.SeaglideUpgrades");

	public const string GUID = "com.ramune.SeaglideUpgrades";

	public const string Name = "SeaglideUpgrades";

	public const string Version = "5.0.2";

	public static Config config { get; } = OptionsPanelHandler.RegisterModOptions<Config>();

	public static ManualLogSource logger => Instance != null ? Instance.Logger : null;

	// Player.SetMotorMode and Player.UpdateMotorMode are private in the shipped Assembly-CSharp
	// (upstream was compiled against a publicized copy), so they are cached once and invoked here.
	private static readonly MethodInfo SetMotorModeMethod =
		AccessTools.Method(typeof(Player), "SetMotorMode", new[] { typeof(Player.MotorMode) });

	private static readonly MethodInfo UpdateMotorModeMethod = AccessTools.Method(typeof(Player), "UpdateMotorMode");

	public void Awake()
	{
		Instance = this;

		if (!config.EnableThisMod)
		{
			Logger.LogWarning("SeaglideUpgrades is disabled in the config and will not be loaded");
			return;
		}

		Localization.Register();

		RamunesWorkbenchUtils.AddTabNode(Localization.WorkbenchTabName, SpriteManager.Get(TechType.Seaglide), RamunesWorkbenchUtils.Tabs.Equipment);
		SeaglideMK1.Register();
		SeaglideMK2.Register();
		SeaglideMK3.Register();

		try
		{
			harmony.PatchAll();
			Logger.LogInfo($"SeaglideUpgrades {Version} loaded");
		}
		catch (Exception ex)
		{
			Logger.LogError($"Failed to apply Harmony patches: {ex}");
		}
	}

	public static void SetSeaglideSpeed(float speed, float accel, float multiplier)
	{
		Player main = Player.main;
		PlayerController controller = main != null ? main.playerController : null;
		if (main == null || controller == null || !main.IsUnderwaterForSwimming())
		{
			return;
		}

		controller.seaglideForwardMaxSpeed = speed * multiplier;
		controller.seaglideWaterAcceleration = accel * multiplier;

		// Force the motor mode to be recomputed so the new speeds reach the active controller
		// immediately (switching to Dive guarantees UpdateMotorMode picks Seaglide again while the
		// Seaglide is held underwater).
		try
		{
			if (SetMotorModeMethod != null && UpdateMotorModeMethod != null)
			{
				SetMotorModeMethod.Invoke(main, new object[] { Player.MotorMode.Dive });
				UpdateMotorModeMethod.Invoke(main, null);
				return;
			}
		}
		catch (Exception)
		{
			// Fall through to the public controller refresh below.
		}

		controller.SetMotorMode(Player.MotorMode.Seaglide);
	}
}
