using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using DaftAppleGames.ModTools;
using DaftAppleGames.SubnauticaPets.BaseParts;
using DaftAppleGames.SubnauticaPets.Pets;
using HarmonyLib;
using Nautilus.Handlers;
using Nautilus.Json;
using UnityEngine;

namespace DaftAppleGames.SubnauticaPets;

[BepInDependency("com.snmodding.nautilus")]
[BepInPlugin("com.daftapplegames.subnauticapets2", "SubnauticaPets2", "2.13.0")]
public class SubnauticaPetsPlugin : BaseUnityPlugin
{
	private const string MyGuid = "com.daftapplegames.subnauticapets2";

	private const string PluginName = "SubnauticaPets2";

	internal static ManualLogSource Log = new ManualLogSource("SubnauticaPets2");

	internal static ModAssetBundleUtils ModAssetUtils;

	internal static PetSaver PetSaver;

	internal static HashSet<PetSaver.PetDetails> LoadedPetDetailsHashSet;

	internal static ModConfigFile ConfigFile = OptionsPanelHandler.RegisterModOptions<ModConfigFile>();

	internal static ModLog ModDebugLog;

	internal static TechType SelectedCreaturePetType;

	private static readonly Harmony Harmony = new Harmony("com.daftapplegames.subnauticapets2");

	private void Awake()
	{
		Log = Logger;
		ModDebugLog = new ModLog(Logger, ConfigFile.DetailedLogging);
		ModAssetUtils = new ModAssetBundleUtils("subnauticapets2assetbundle", Assembly.GetExecutingAssembly(), loadImmediately: true, ModDebugLog);
		Localization.Register();
		PetCommands.RegisterAll();
		PetSaver = ((Component)this).gameObject.AddComponent<PetSaver>();
		SaveData saveData = SaveDataHandler.RegisterSaveDataCache<SaveData>();
		((JsonFile)saveData).OnStartedSaving = (EventHandler<JsonFileEventArgs>)Delegate.Combine(((JsonFile)saveData).OnStartedSaving, (EventHandler<JsonFileEventArgs>)delegate(object sender, JsonFileEventArgs e)
		{
			ModDebugLog.LogDebug("Started Saving Data...");
			HashSet<PetSaver.PetDetails> loadedPetDetailsHashSet = ((e.Instance as SaveData).PetDetailsHashSet = PetSaver.GetPetListAsHashSet());
			LoadedPetDetailsHashSet = loadedPetDetailsHashSet;
			ModDebugLog.LogDebug("Started Saving Data... Done.");
		});
		((JsonFile)saveData).OnFinishedLoading = (EventHandler<JsonFileEventArgs>)Delegate.Combine(((JsonFile)saveData).OnFinishedLoading, (EventHandler<JsonFileEventArgs>)delegate(object sender, JsonFileEventArgs e)
		{
			ModDebugLog.LogDebug("Finished Loading Data...");
			SaveData saveData2 = e.Instance as SaveData;
			if (saveData2.PetDetailsHashSet != null)
			{
				LoadedPetDetailsHashSet = saveData2.PetDetailsHashSet;
			}
			else
			{
				LoadedPetDetailsHashSet = new HashSet<PetSaver.PetDetails>();
			}
			CraftData.PreparePrefabIDCache();
			PetSaver.Init();
			PetSaver.LoadData();
			ModDebugLog.LogDebug("Finished Loading Data... Done.");
		});
		try
		{
			Harmony.PatchAll();
		}
		catch (Exception ex)
		{
			Logger.LogError("Harmony patching failed: " + ex);
		}
		PetDnaPrefabs.RegisterAll();
		PetPrefabs.RegisterAll();
		CustomPetPrefabs.RegisterAll();
		PetFabricatorPrefab.Register();
		PetConsolePrefab.Register();
		PetFabricatorFragmentPrefab.Register();
		PetConsoleFragmentPrefab.Register();
		Logger.LogInfo(PluginName + " loaded.");
	}
}
