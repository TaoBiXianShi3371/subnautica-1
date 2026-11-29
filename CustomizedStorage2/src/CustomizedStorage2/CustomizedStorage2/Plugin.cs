using System;
using System.Reflection;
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
[BepInPlugin("com.btnomad.customizedstorage2", "Customized Storage 2", "2.0.4")]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
public sealed class Plugin : BaseUnityPlugin
{
	internal static Settings Settings { get; } = new Settings();

	public static ManualLogSource Logger { get; private set; }

	private void Awake()
	{
		Logger = base.Logger;

		Step("settings", () => ((ConfigFile)Settings).Load(true));
		Step("mod options", () => OptionsPanelHandler.RegisterModOptions((ModOptions)new CustomizedStorageOptions()));
		Step("scrolling assets", AdvancedInventory.Main.LoadAssets);
		Step("harmony", PatchEachClass);
		Logger.LogInfo("Customized Storage 2 (with Advanced Inventory) is loaded!");
	}

	/// <summary>
	/// Applied class by class instead of one PatchAll: upstream shipped a patch whose target
	/// attribute decoded to nothing, and a single unresolved target made PatchAll throw before
	/// any of the other ten patches were applied - the whole plugin looked dead.
	/// </summary>
	private static void PatchEachClass()
	{
		var harmony = new Harmony("com.btnomad.customizedstorage2");
		int applied = 0;
		foreach (var type in typeof(Plugin).Assembly.GetTypes())
		{
			if (type.GetCustomAttributes(typeof(HarmonyPatch), true).Length == 0)
			{
				continue;
			}

			try
			{
				harmony.CreateClassProcessor(type).Patch();
				applied++;
			}
			catch (Exception ex)
			{
				Logger.LogError($"patch class {type.Name} failed, it will be skipped: {ex.Message}");
			}
		}
		Logger.LogInfo($"applied {applied} patch classes");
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
