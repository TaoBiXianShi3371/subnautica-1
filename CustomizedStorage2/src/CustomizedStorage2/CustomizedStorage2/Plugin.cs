using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using Nautilus.Json;
using Nautilus.Options;

namespace CustomizedStorage2;

/// <summary>
/// Customized Storage 2 (sizing) and Advanced Inventory (scrolling UI) in one plugin. The GUID,
/// Harmony id and config class are CustomizedStorage2's, so existing config files keep loading.
/// Advanced Inventory's code lives under the AdvancedInventory namespace and references this
/// class through a using-alias; its behaviour is unchanged apart from the EnableScrolling switch.
/// </summary>
[BepInPlugin("com.btnomad.customizedstorage2", "Customized Storage 2", "2.0.0")]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
public sealed class Plugin : BaseUnityPlugin
{
	internal static Settings Settings { get; } = new Settings();

	public static ManualLogSource Logger { get; private set; }

	private void Awake()
	{
		Logger = base.Logger;

		// Each step is isolated: the scrolling assets failing must not stop the sizing patches,
		// and a failed patch group must not stop the options page from appearing.
		Step("settings", () => ((ConfigFile)Settings).Load(true));
		Step("mod options", () => OptionsPanelHandler.RegisterModOptions((ModOptions)new CustomizedStorageOptions()));
		Step("scrolling assets", AdvancedInventory.Main.LoadAssets);
		Step("harmony", () => Harmony.CreateAndPatchAll(typeof(Plugin).Assembly, "com.btnomad.customizedstorage2"));
		Logger.LogInfo("Customized Storage 2 (with Advanced Inventory) is loaded!");
	}

	private static void Step(string what, Action action)
	{
		try
		{
			action();
		}
		catch (Exception ex)
		{
			Logger.LogError($"{what} failed: {ex}");
		}
	}
}
