using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using Nautilus.Json;
using UnityEngine;

namespace VanillaExpandedLoreFriendly;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus")]
public class Plugin : BaseUnityPlugin
{
	public static InGameConfig ingameConfig = OptionsPanelHandler.RegisterModOptions<InGameConfig>();

	public static Plugin Get;

	public static ManualLogSource Logger { get; private set; }

	private void Awake()
	{
		Get = this;
		Logger = base.Logger;
		Localization.Register();
		try
		{
			Harmony.CreateAndPatchAll(Vars.Assembly, "VanillaExpandedLoreFriendly");
		}
		catch (Exception ex)
		{
			Logger.LogError("Harmony patch failed: " + ex);
		}
		Vars.Init(base.Config);
		this.StartCoroutine(VEMethods.GetVanillaPrefabs());
		Vars.texture_alarm_bright_red = VEMethods.LoadTexture(Vars.assetsFolder + "\\bright_red.png", 512, 512);
		Vars.texture_alarm_dark_red = VEMethods.LoadTexture(Vars.assetsFolder + "\\dark_red.png", 512, 512);
		this.StartCoroutine(Registries.RegisterAll());
		VESaveData savedData = SaveDataHandler.RegisterSaveDataCache<VESaveData>();
		savedData.OnStartedLoading = (EventHandler<JsonFileEventArgs>)Delegate.Combine(savedData.OnStartedLoading, (EventHandler<JsonFileEventArgs>)delegate
		{
			savedData.LoadWorld();
		});
		savedData.OnStartedSaving = (EventHandler<JsonFileEventArgs>)Delegate.Combine(savedData.OnStartedSaving, (EventHandler<JsonFileEventArgs>)delegate
		{
			savedData.SaveWorld();
		});
		VESaveData.Get = savedData;
		Logger.LogInfo("Vanilla Expanded (Lore Friendly) loaded");
	}
}
