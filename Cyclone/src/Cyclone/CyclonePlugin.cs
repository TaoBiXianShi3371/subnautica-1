using System;
using BepInEx;
using BepInEx.Logging;
using Cyclone.Patches;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Cyclone;

[BepInPlugin("com.nexucfluxdev.cyclone", "Cyclone", "0.1.7")]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.SoftDependency)]
public class CyclonePlugin : BaseUnityPlugin
{
	internal static ManualLogSource Log;

	internal static CyclonePlugin Instance;

	private Harmony harmony;

	private void Awake()
	{
		Instance = this;
		Log = base.Logger;
		Localization.Register();
		ConfigManager.BindConfig(base.Config);
		harmony = new Harmony("com.nexucfluxdev.cyclone");
		try
		{
			InputBlocker.Apply(harmony);
		}
		catch (Exception ex)
		{
			Log.LogError("[Boot] InputBlocker: " + ex.Message);
		}
		try
		{
			WaveAmplitudePatch.TryApply(harmony);
		}
		catch (Exception ex2)
		{
			Log.LogError("[Boot] WavePatch: " + ex2.Message);
		}
		try
		{
			USkyWeatherPatch.TryApply(harmony);
		}
		catch (Exception ex3)
		{
			Log.LogError("[Boot] USkyWeatherPatch: " + ex3.Message);
		}
		try
		{
			SolarPanelWeatherPatch.TryApply(harmony);
		}
		catch (Exception ex4)
		{
			Log.LogError("[Boot] SolarPanelWeatherPatch: " + ex4.Message);
		}
		try
		{
			harmony.PatchAll(typeof(KnownTechUnlockPatch));
		}
		catch (Exception ex5)
		{
			Log.LogError("[Boot] KnownTechUnlockPatch: " + ex5.Message);
		}
		try
		{
			WeatherScannerItem.Register();
		}
		catch (Exception ex6)
		{
			Log.LogError("[Boot] Scanner: " + ex6);
		}
		try
		{
			PhysicsEntry.Register();
		}
		catch (Exception ex7)
		{
			Log.LogError("[Boot] PhysicsEntry: " + ex7.Message);
		}
		SceneManager.sceneLoaded += OnSceneLoaded;
		Log.LogInfo("Cyclone loaded.");
	}

	private void OnDestroy()
	{
		SceneManager.sceneLoaded -= OnSceneLoaded;
		harmony?.UnpatchSelf();
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		switch (scene.name)
		{
		case "StartScreen":
		case "XMenu":
		case "MenuEnvironment":
		case "PreStartScreen":
			return;
		}
		if (ConfigManager.Instance != null && WeatherManager.Instance != null)
		{
			return;
		}
		CreateCore();
	}

	private void CreateCore()
	{
		GameObject leftover = GameObject.Find("Cyclone_Core");
		if (leftover != null)
		{
			Log.LogWarning("[Boot] Found leftover Cyclone_Core - destroying it");
			Object.Destroy(leftover);
		}
		GameObject core = new GameObject("Cyclone_Core");
		Object.DontDestroyOnLoad(core);
		core.AddComponent<ConfigManager>();
		core.AddComponent<WeatherManager>();
		core.AddComponent<WeatherScannerHUD>();
		core.AddComponent<WeatherIconHUD>();
		core.AddComponent<LightningStrikeSystem>();
		core.AddComponent<StormEffects>();
		core.AddComponent<SkyFogController>();
		core.AddComponent<RainbowController>();
		core.AddComponent<WaterspoutController>();
		core.AddComponent<SkyLightningRenderer>();
		core.AddComponent<RaindropsOnLens>();
		core.AddComponent<HeatLightning>();
		core.AddComponent<WaterRipples>();
		core.AddComponent<RedSpriteEffect>();
		core.AddComponent<MeteorShower>();
		Log.LogInfo("Cyclone core ready.");
	}
}
