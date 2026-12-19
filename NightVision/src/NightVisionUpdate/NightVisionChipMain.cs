using System;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using UnityEngine;

namespace Night_Vision_Update;

[BepInPlugin(Guid, "Night Vision Chip Update", "1.2.1")]
[BepInDependency("com.snmodding.nautilus")]
public class NightVisionChipMain : BaseUnityPlugin
{
	public const string Guid = "com.mrjumpscare.nightvisionupdate";

	public static GameInput.Button NightVisionTogglebutton;

	public static bool nightVisionEnabled = false;

	private static readonly Harmony harmony = new Harmony(Guid);

	public static ManualLogSource logger;

	// Saved ambient values from before night vision was switched on, restored when it is switched off.
	public static float ambientIntensity;

	public static Color ambientLight;

	private static string ModPath => Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

	internal static string AssetsFolder => Path.Combine(ModPath, "Assets");

	public void Awake()
	{
		logger = Logger;

		try
		{
			harmony.PatchAll(Assembly.GetExecutingAssembly());
		}
		catch (Exception ex)
		{
			Logger.LogError("Harmony patch failed: " + ex);
		}

		Localization.Register();
		InitializePrefabs();

		var toggleBuilder = EnumHandler.AddEntry<GameInput.Button>("NightVisionTogglebutton");
		if (toggleBuilder != null)
		{
			NightVisionTogglebutton = toggleBuilder
				.CreateInput("Night Vision Toggle Button")
				.WithKeyboardBinding(GameInputHandler.Paths.Keyboard.Z);
		}

		KnownTechHandler.UnlockOnStart(NightVisionChip.Info.TechType);
		Logger.LogInfo("Night Vision Chip loaded.");
	}

	private void InitializePrefabs()
	{
		NightVisionChip.Register();
	}
}
