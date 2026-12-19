using System;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace VoidmawLeviathan;

[BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
[BepInDependency("com.snmodding.nautilus")]
[BepInDependency("com.lee23.ecclibrary")]
public class Plugin : BaseUnityPlugin
{
	public const string PLUGIN_GUID = "com.norbertpl222.voidmawleviathan";

	public const string PLUGIN_NAME = "Voidmaw Leviathan";

	public const string PLUGIN_VERSION = "1.0.3";

	public const string PLUGIN_AUTHOR = "norbertpl222";

	public static ManualLogSource Log { get; private set; }

	public static AssetBundle Bundle { get; private set; }

	private void Awake()
	{
		Log = Logger;
		try
		{
			try
			{
				LocalizationRegistrar.Load();
			}
			catch (Exception ex)
			{
				Log.LogWarning("Failed to load language files.\n" + ex);
			}
			ModConfig.Initialize();
			try
			{
				Harmony.CreateAndPatchAll(typeof(Plugin).Assembly, PLUGIN_GUID);
			}
			catch (Exception ex)
			{
				Log.LogWarning("Failed to apply Harmony patches; options heading may stay in English.\n" + ex);
			}
			string directory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
			string bundlePath = Path.Combine(directory, "Assets", "voidmaw_bundle");
			if (!File.Exists(bundlePath))
			{
				bundlePath = Path.Combine(directory, "voidmaw_bundle");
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
			new VoidmawAsset(Bundle).Register();
			Log.LogInfo(PLUGIN_NAME + " loaded.");
		}
		catch (Exception ex)
		{
			Log.LogError(PLUGIN_NAME + " failed to initialize.\n" + ex);
		}
	}
}
