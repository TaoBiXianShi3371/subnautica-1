using System;
using System.IO;
using System.Reflection;
using BepInEx.Configuration;
using UnityEngine;

namespace VanillaExpandedLoreFriendly;

public static class Vars
{
	public static Config config = new Config();

	public static Lang lang = new Lang();

	public static Recipes recipes = new Recipes();

	public static KeyCode key_save = KeyCode.F2;

	public static KeyCode key_turretConfig = KeyCode.T;

	public static KeyCode key_onlineHUD = KeyCode.O;

	public static string modFolder = Path.GetDirectoryName(typeof(Vars).Assembly.Location);

	public static string assetsFolder = modFolder + "\\Assets";

	public static AssetBundle assetBundle = AssetBundle.LoadFromFile(assetsFolder + "\\ve_assets");

	public static GameObject vanillaSolarPanel;

	public static GameObject precursorTeleporter;

	public static Texture2D texture_alarm_dark_red;

	public static Texture2D texture_alarm_bright_red;

	public static LayerMask layerMask_ignoreRaycast;

	public static LayerMask layerMask_terrain;

	public static float turretMaxVisionRadius = 1000f;

	public static Assembly Assembly { get; } = Assembly.GetExecutingAssembly();


	public static void Init(ConfigFile configFile)
	{
		layerMask_ignoreRaycast = LayerMask.NameToLayer("Ignore Raycast");
		layerMask_terrain = Voxeland.GetTerrainLayerMask();
		Localization.Apply(lang);
		config.Bind(configFile);
		key_save = ParseKey(config.key_save, KeyCode.F2);
		key_turretConfig = ParseKey(config.key_turretConfig, KeyCode.T);
		key_onlineHUD = ParseKey(config.key_onlineHUD, KeyCode.O);
	}

	private static KeyCode ParseKey(string value, KeyCode fallback)
	{
		if (!string.IsNullOrWhiteSpace(value) && Enum.TryParse(value.Trim(), ignoreCase: true, out KeyCode key))
		{
			return key;
		}

		return fallback;
	}
}
