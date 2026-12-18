using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using UnityEngine.InputSystem;

namespace Ungeziefi.Creature_Healthbars;

[BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
public class Main : BaseUnityPlugin
{
	public const string PLUGIN_GUID = "Ungeziefi.Creature_Healthbars";

	public const string PLUGIN_NAME = "Creature Healthbars";

	public const string PLUGIN_VERSION = "2.2.0";

	public static GameInput.Button FreezeCreaturesToggleButton;

	private static Assembly Assembly => Assembly.GetExecutingAssembly();

	internal static ManualLogSource Logger { get; private set; }

	internal static Config Config { get; } = OptionsPanelHandler.RegisterModOptions<Config>();

	public void Awake()
	{
		Logger = base.Logger;

		try
		{
			FreezeCreaturesToggleButton = EnumHandler.AddEntry<GameInput.Button>("FreezeCreaturesToggleButton")
				.CreateInput("Toggle frozen creatures", "", "English", InputActionType.Button)
				.WithKeyboardBinding(GameInputHandler.Paths.Keyboard.Backslash)
				.WithCategory("Creature Healthbars (Debug)")
				.AvoidConflicts();

			// The keybind label is resolved through Nautilus' language lines; add the Chinese one from the language file.
			LanguageHandler.SetLanguageLine("OptionFreezeCreaturesToggleButton",
				Localization.TranslateForLanguage("Chinese (Simplified)", "Toggle frozen creatures"), "Chinese (Simplified)");

			Harmony.CreateAndPatchAll(Assembly, PLUGIN_GUID);
			Logger.LogInfo($"Creature Healthbars {PLUGIN_VERSION} loaded");
		}
		catch (Exception ex)
		{
			Logger.LogError($"Failed to initialize Creature Healthbars: {ex}");
		}
	}
}
