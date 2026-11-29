using System;
using System.IO;
using System.Text;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Assets;
using Nautilus.Handlers;
using OdinSerializer;
using ResourceMonitor.Components;
using ResourceMonitor.Game_Items;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ResourceMonitor;

[BepInPlugin("Cookie_ResourceMonitor", "ResourceMonitor", "1.0.1")]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
public class EntryPoint : BaseUnityPlugin
{
	public const string MODNAME = "ResourceMonitor";

	public const string AUTHOR = "Cookie";

	public const string GUID = "Cookie_ResourceMonitor";

	public const string VERSION = "1.0.1";

	private const string myGUID = "com.mvc.resourcemonitor100";

	private const string pluginName = "Resource Monitor";

	private const string versionString = "1.0.1";

	private static readonly Harmony harmony = new Harmony("com.mvc.resourcemonitor100");

	public static ManualLogSource logger;

	public const string MOD_FOLDER_LOCATION = "./BepInEx/plugins/ResourceMonitor/";

	public const string QMODS_ASSETS_FOLDER_LOCATION = "Assets/";

	public const string ASSETS_FOLDER_LOCATION = "./BepInEx/plugins/ResourceMonitor/Assets/";

	public const string ASSET_BUNDLE_LOCATION = "./BepInEx/plugins/ResourceMonitor/Assets/resources";

	public const string SETTINGS_FILE_LOCATION = "./BepInEx/plugins/ResourceMonitor/Settings.json";

	public const string DONT_TRACK_LOCATION = "./BepInEx/plugins/ResourceMonitor/Assets/DontTrackList.txt";

	public static GameObject RESOURCE_MONITOR_DISPLAY_UI_PREFAB { get; private set; }

	public static GameObject RESOURCE_MONITOR_DISPLAY_ITEM_UI_PREFAB { get; private set; }

	public static GameObject RESOURCE_MONITOR_DISPLAY_MODEL { get; private set; }

	public static SettingsData SETTINGS { get; private set; }

	public void Awake()
	{
		// Upstream never assigned logger, so every logger call would have thrown. It also let any single
		// failure here abort the rest of Awake - one bad call and neither screen got registered, which
		// is exactly the "cannot find the blueprint" report. Each step is isolated and logged now.
		logger = base.Logger;

		Step("Harmony", () => harmony.PatchAll());
		Step("dont-track list", LoadDontTrackList);
		Step("asset bundle", LoadAssets);
		Step("large screen", () => new ResourceMonitorScreenLarge().Register());
		Step("small screen", () => new ResourceMonitorScreenSmall().Register());
		Step("settings", () => SETTINGS = File.Exists(SETTINGS_FILE_LOCATION) ? LoadSettings() : CreateSettingsIfItDoesntExist());

		if (SETTINGS == null)
		{
			logger.LogWarning("Settings unavailable, using defaults for this session.");
			SETTINGS = new SettingsData();
		}

		Step("chinese lines", RegisterChineseLines);
	}

	private static void Step(string what, Action action)
	{
		try
		{
			action();
		}
		catch (Exception ex)
		{
			logger.LogError($"{what} failed: {ex}");
		}
	}

	/// <summary>
	/// Blueprint names and tooltips. Keys are the prefab class IDs, the same ones Nautilus uses for
	/// the TechType display name, so these do not depend on Language.main being ready.
	/// </summary>
	private static void RegisterChineseLines()
	{
		const string zh = "Chinese (Simplified)";
		LanguageHandler.SetLanguageLine(ResourceMonitorScreenLarge.CLASS_ID, "资源监视器屏幕（大）", zh);
		LanguageHandler.SetLanguageLine(ResourceMonitorScreenSmall.CLASS_ID, "资源监视器屏幕（小）", zh);
		LanguageHandler.SetLanguageLine("Tooltip_" + ResourceMonitorScreenLarge.CLASS_ID, "在一张大屏上汇总基地里所有储物柜的资源数量，可直接取用。", zh);
		LanguageHandler.SetLanguageLine("Tooltip_" + ResourceMonitorScreenSmall.CLASS_ID, "在一张小屏上汇总基地里所有储物柜的资源数量，可直接取用。", zh);
	}

	public static void LoadAssets()
	{
		AssetBundle bundle = AssetBundle.LoadFromFile(ASSET_BUNDLE_LOCATION);
		if (bundle == null)
		{
			logger.LogError($"Could not load {ASSET_BUNDLE_LOCATION}; the screens will be built without models.");
			return;
		}

		Object ui = bundle.LoadAsset("ResourceMonitorDisplayUI");
		RESOURCE_MONITOR_DISPLAY_UI_PREFAB = ui as GameObject;
		Object item = bundle.LoadAsset("ResourceItem");
		RESOURCE_MONITOR_DISPLAY_ITEM_UI_PREFAB = item as GameObject;
		Object model = bundle.LoadAsset("ResourceMonitorModel");
		RESOURCE_MONITOR_DISPLAY_MODEL = model as GameObject;
	}

	private static void LoadDontTrackList()
	{
		if (File.Exists(DONT_TRACK_LOCATION))
		{
			Console.WriteLine($"[ResourceMonitor] Found the dont track list at {DONT_TRACK_LOCATION}");
			using (StreamReader streamReader = new StreamReader(DONT_TRACK_LOCATION))
			{
				string text;
				while ((text = streamReader.ReadLine()) != null)
				{
					if (!string.IsNullOrEmpty(text))
					{
						ResourceMonitorLogic.DONT_TRACK_GAMEOBJECTS.Add(text.ToLower());
					}
				}
			}
			ResourceMonitorLogic.DONT_TRACK_GAMEOBJECTS.Sort();
		}
		else
		{
			Console.WriteLine($"[ResourceMonitor] Did not find the dont track list at {DONT_TRACK_LOCATION}");
		}
	}

	private static SettingsData CreateSettingsIfItDoesntExist()
	{
		SettingsData settingsData = new SettingsData();
		using (StreamWriter streamWriter = new StreamWriter("./BepInEx/plugins/ResourceMonitor/Settings.json", append: false))
		{
			streamWriter.WriteLine(Encoding.UTF8.GetString(SerializationUtility.SerializeValue(settingsData, DataFormat.JSON)));
		}
		return settingsData;
	}

	private static SettingsData LoadSettings()
	{
		using StreamReader streamReader = new StreamReader("./BepInEx/plugins/ResourceMonitor/Settings.json", Encoding.UTF8);
		string s = streamReader.ReadToEnd();
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		return SerializationUtility.DeserializeValue<SettingsData>(bytes, DataFormat.JSON);
	}
}
