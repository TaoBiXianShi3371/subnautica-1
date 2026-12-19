using System;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace NeonStarworLeviathan;

[BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus")]
[BepInDependency("com.lee23.ecclibrary")]
public class Plugin : BaseUnityPlugin
{
	public const string PLUGIN_GUID = "com.norbertpl222.neonstarworleviathan";

	public const string PLUGIN_NAME = "Neon Starworm Leviathan";

	public const string PLUGIN_VERSION = "1.0.4.25";

	public const string PLUGIN_AUTHOR = "norbertpl222";

	public static ManualLogSource Log { get; private set; }

	public static AssetBundle Bundle { get; private set; }

	private void Awake()
	{
		Log = Logger;
		Localization.Register();
		ModConfig.Initialize();

		try
		{
			Harmony.CreateAndPatchAll(typeof(Plugin).Assembly, PLUGIN_GUID);
		}
		catch (Exception ex)
		{
			Log.LogWarning("Failed to apply Harmony patches; options page text may stay in English: " + ex.Message);
		}

		string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		string bundlePath = Path.Combine(directoryName, "Assets", "neonstarwor_bundle");
		if (!File.Exists(bundlePath))
		{
			bundlePath = Path.Combine(directoryName, "neonstarwor_bundle");
		}

		if (!File.Exists(bundlePath))
		{
			Log.LogError("AssetBundle not found at: " + bundlePath);
			return;
		}

		Bundle = AssetBundle.LoadFromFile(bundlePath);
		if (Bundle == null)
		{
			Log.LogError("Failed to load AssetBundle from: " + bundlePath);
			return;
		}

		new NeonStarworAsset(Bundle).Register();
		Log.LogInfo(PLUGIN_NAME + " loaded.");
	}
}
