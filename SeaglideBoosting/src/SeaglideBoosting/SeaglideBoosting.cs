using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using UnityEngine.InputSystem;

namespace Ramune.SeaglideBoosting;

[BepInPlugin("com.ramune.SeaglideBoosting", "SeaglideBoosting", "1.0.1")]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
[BepInProcess("Subnautica.exe")]
public class SeaglideBoosting : BaseUnityPlugin
{
	public const string GUID = "com.ramune.SeaglideBoosting";

	public const string Name = "SeaglideBoosting";

	public const string Version = "1.0.1";

	public static SeaglideBoosting Instance;

	public static readonly Harmony harmony = new Harmony("com.ramune.SeaglideBoosting");

	// Hold-to-boost action (keyboard: Left Shift, gamepad: right stick press), grouped under its own heading.
	public static GameInput.Button Boost = EnumHandler.AddEntry<GameInput.Button>("ramune.sb.boostseaglide")
		.CreateInput("Activate Boost (Hold)", "", "English", InputActionType.Button)
		.WithKeyboardBinding(GameInputHandler.Paths.Keyboard.LeftShift)
		.WithControllerBinding(GameInputHandler.Paths.Gamepad.RightStick)
		.WithCategory("Seaglide Boosting")
		.AvoidConflicts();

	public static Config config { get; } = OptionsPanelHandler.RegisterModOptions<Config>();

	public static ManualLogSource logger => Instance != null ? Instance.Logger : null;

	public void Awake()
	{
		Instance = this;

		// The option is only read at startup, as its tooltip says; a restart is required to re-enable.
		if (!config.EnableThisMod)
		{
			Logger.LogWarning("SeaglideBoosting is disabled in the config and will not be loaded");
			return;
		}

		try
		{
			harmony.PatchAll();
			Logger.LogInfo($"SeaglideBoosting {Version} loaded");
		}
		catch (Exception ex)
		{
			Logger.LogError($"Failed to apply Harmony patches: {ex}");
		}
	}
}
