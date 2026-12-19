using System;
using System.IO;
using System.Reflection;
using ArmorSuit.Items;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;

namespace ArmorSuit;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
public class QMod : BaseUnityPlugin
{
	public static Config config { get; } = OptionsPanelHandler.RegisterModOptions<Config>();

	internal static ManualLogSource Log { get; private set; }

	public void Awake()
	{
		Log = Logger;
		Localization.Register();

		try
		{
			IonFiber.Patch();
			ArmorGlovesItem.Patch();
			ArmorSuitItem.Patch();
			RegisterSuit();
		}
		catch (Exception ex)
		{
			Logger.LogError($"Failed to register ArmorSuit items or visuals: {ex}");
		}

		// Apply each patch class separately so one broken patch cannot stop the rest (or the plugin).
		Harmony harmony = new Harmony("EldritchCarMaker_" + Assembly.GetExecutingAssembly().GetName().Name);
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

		Logger.LogInfo("ArmorSuit loaded.");
	}

	private void RegisterSuit()
	{
		Texture2D body = ImageUtils.LoadTextureFromFile(Path.Combine(ArmorSuitMono.AssetsFolder, "ColoredSuitBody.png"), TextureFormat.BC7);
		Texture2D arms = ImageUtils.LoadTextureFromFile(Path.Combine(ArmorSuitMono.AssetsFolder, "ColoredSuitArms.png"), TextureFormat.BC7);
		if (body == null || arms == null)
		{
			Logger.LogError("ArmorSuit suit textures could not be loaded from Assets.");
			return;
		}

		ArmorSuitVisuals.RegisterTextures(body, arms);
	}
}
