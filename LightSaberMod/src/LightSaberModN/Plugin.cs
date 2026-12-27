using System;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using LightSaberModN.Items.Equipment;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;

namespace LightSaberModN;

[BepInPlugin(PluginInfo.PLUGIN_GUID, PluginInfo.PLUGIN_NAME, PluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
public class Plugin : BaseUnityPlugin
{
	// cfg keys and section kept from the upstream build so existing cfg files keep their values.
	public const string SaberDamageKey = "Saber Damage Multiplier";
	public const string SaberDistanceKey = "Saber Distance Multiplier";
	public const string SaberSoundVolumeKey = "Saber Sound Volume";
	public const string SaberBrightnessKey = "Saber Brightness";
	private const string Section = "General";

	internal const float BaseDamage = 80f;
	internal const float BaseAttackDistance = 5f;
	internal const float DefaultMultiplier = 2f;
	internal const float MinMultiplier = 0.2f;
	internal const float MaxMultiplier = 20f;
	internal const float DefaultSoundVolume = 0.3f;
	internal const float MinSoundVolume = 0f;
	internal const float MaxSoundVolume = 1f;
	internal const float DefaultBrightness = 0.25f;
	internal const float MinBrightness = 0.05f;
	internal const float MaxBrightness = 1f;

	public static ConfigEntry<float> fSaberDamageMultiplier;
	public static ConfigEntry<float> fSaberDistanceMultiplier;
	public static ConfigEntry<float> fSaberSoundVolume;
	public static ConfigEntry<float> fSaberBrightness;

	internal static ManualLogSource Log { get; private set; }
	internal static AssetBundle lightSaber;
	internal static Sprite lightSaberIcon;
	internal static GameObject Lightsabervariant1;
	internal static AudioClip lightsaberslash1;
	internal static AudioClip lightsaberslash2;
	internal static AudioClip lightsaberslash3;
	internal static AudioClip lightsaberimpact1;
	internal static AudioClip lightsaberimpact2;
	internal static AudioClip lightsaberimpact3;
	internal static AudioClip lightsaberconstant;

	internal static string ModFolder => Path.GetDirectoryName(typeof(Plugin).Assembly.Location);

	private void Awake()
	{
		Log = Logger;

		ConfigDescription damageDescription = new ConfigDescription(
			"Multiplier applied to the light saber's base damage (80). Default 2 = 160 damage.",
			new AcceptableValueRange<float>(MinMultiplier, MaxMultiplier));
		ConfigDescription distanceDescription = new ConfigDescription(
			"Multiplier applied to the light saber's base attack range (5 m). Default 2 = 10 m.",
			new AcceptableValueRange<float>(MinMultiplier, MaxMultiplier));
		ConfigDescription soundVolumeDescription = new ConfigDescription(
			"Volume of the light saber's sounds. Default 0.3 (original 0.75-0.8).",
			new AcceptableValueRange<float>(MinSoundVolume, MaxSoundVolume));
		ConfigDescription brightnessDescription = new ConfigDescription(
			"Brightness multiplier for the light saber's light and blade glow. Default 0.25 = 25% of original brightness (1 = original).",
			new AcceptableValueRange<float>(MinBrightness, MaxBrightness));

		fSaberDamageMultiplier = Config.Bind(Section, SaberDamageKey, DefaultMultiplier, damageDescription);
		fSaberDistanceMultiplier = Config.Bind(Section, SaberDistanceKey, DefaultMultiplier, distanceDescription);
		fSaberSoundVolume = Config.Bind(Section, SaberSoundVolumeKey, DefaultSoundVolume, soundVolumeDescription);
		fSaberBrightness = Config.Bind(Section, SaberBrightnessKey, DefaultBrightness, brightnessDescription);

		Localization.Register(ModFolder);
		if (!LoadAssets())
		{
			return;
		}

		LightSaberPrefab.Register();
		OptionsPanelHandler.RegisterModOptions(new LightSaberOptions());

		try
		{
			Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), PluginInfo.PLUGIN_GUID);
		}
		catch (Exception ex)
		{
			Log.LogError($"Failed to apply Harmony patches: {ex}");
		}

		Log.LogInfo($"LightSaberModN {PluginInfo.PLUGIN_VERSION} loaded.");
	}

	private static bool LoadAssets()
	{
		lightSaber = AssetBundleLoadingUtils.LoadFromAssetsFolder(Assembly.GetExecutingAssembly(), "lightsaber");
		if (lightSaber == null)
		{
			Log.LogError("Failed to load 'Assets/lightsaber' asset bundle.");
			return false;
		}

		Lightsabervariant1 = lightSaber.LoadAsset<GameObject>("LightSaber");
		if (Lightsabervariant1 == null)
		{
			Log.LogError("'Assets/lightsaber' is missing the LightSaber prefab.");
			return false;
		}

		string iconPath = Path.Combine(ModFolder, "Assets", "lightsabericon.png");
		lightSaberIcon = ImageUtils.LoadSpriteFromFile(iconPath, TextureFormat.RGBA32);

		lightsaberslash1 = lightSaber.LoadAsset<AudioClip>("lightsaberslash1");
		lightsaberslash2 = lightSaber.LoadAsset<AudioClip>("lightsaberslash2");
		lightsaberslash3 = lightSaber.LoadAsset<AudioClip>("lightsaberslash3");
		lightsaberimpact1 = lightSaber.LoadAsset<AudioClip>("lightsaberimpact1");
		lightsaberimpact2 = lightSaber.LoadAsset<AudioClip>("lightsaberimpact2");
		lightsaberimpact3 = lightSaber.LoadAsset<AudioClip>("lightsaberimpact3");
		lightsaberconstant = lightSaber.LoadAsset<AudioClip>("lightsaberconstant");
		return true;
	}
}
