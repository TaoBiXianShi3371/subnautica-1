using System;
using System.Collections.Generic;
using System.IO;
using BepInEx.Logging;
using LitJson;
using Nautilus.Assets;
using Nautilus.Handlers;
using UWE;
using UnityEngine;

namespace BelowZeroCreatures;

internal static class BzCreatureLootDistribution
{
	public static void LoadAllFromJson(IEnumerable<PrefabInfo> infos)
	{
		Dictionary<string, PrefabInfo> dictionary = MapPrefabInfos(infos);
		string path = Path.Combine(Path.GetDirectoryName(Plugin.Assembly.Location), "SpawnDistributions");
		if (!Directory.Exists(path))
		{
			Plugin.Logger.LogWarning((object)"'SpawnDistributions' directory not found in mod folder.");
			return;
		}
		string[] files = Directory.GetFiles(path, "*.json");
		foreach (string path2 in files)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path2);
			if (!dictionary.TryGetValue(fileNameWithoutExtension, out var value))
			{
				Plugin.Logger.LogWarning((object)("Unknown creature TechType or ClassID found in SpawnDistributions folder: '" + fileNameWithoutExtension + "'"));
				continue;
			}
			List<LootDistributionData.BiomeData> data = ParseJsonData(path2);
			RegisterBiomeData(value, data);
		}
	}

	private static void RegisterBiomeData(PrefabInfo info, IEnumerable<LootDistributionData.BiomeData> data)
	{
		if ((int)(info).TechType == 0)
		{
			Plugin.Logger.LogWarning((object)"Registering creature spawns for TechType.None");
			return;
		}
		Dictionary<string, ModData.CreatureDataEntry> creatureData = ModData.CreatureData;
		TechType techType = (info).TechType;
		if (!creatureData.TryGetValue(techType.ToString(), out var value))
		{
			ManualLogSource logger = Plugin.Logger;
			techType = (info).TechType;
			logger.LogWarning((object)("Could not find CellLevel for creature TechType: " + techType.ToString()));
		}
		LootDistributionHandler.AddLootDistributionData(info, data, new WorldEntityInfo
		{
			cellLevel = value.CellLevel,
			classId = (info).ClassID,
			techType = (info).TechType,
			localScale = Vector3.one,
			prefabZUp = false,
			slotType = EntitySlot.Type.Creature
		});
	}

	private static Dictionary<string, PrefabInfo> MapPrefabInfos(IEnumerable<PrefabInfo> allInfo)
	{
		Dictionary<string, PrefabInfo> dictionary = new Dictionary<string, PrefabInfo>(StringComparer.OrdinalIgnoreCase);
		foreach (PrefabInfo item in allInfo)
		{
			PrefabInfo current = item;
			dictionary.Add((current).ClassID, current);
		}
		return dictionary;
	}

	private static List<LootDistributionData.BiomeData> ParseJsonData(string path)
	{
		using StreamReader streamReader = new StreamReader(path);
		try
		{
			JsonMapper.RegisterImporter<double, float>((ImporterFunc<double, float>)Convert.ToSingle);
			return JsonMapper.ToObject<List<LootDistributionData.BiomeData>>((TextReader)streamReader);
		}
		catch
		{
			Plugin.Logger.LogError((object)("Exception thrown while loading JSON file at path " + path));
			throw;
		}
	}
}
