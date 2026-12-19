using System;
using System.IO;
using System.Reflection;
using BelowZeroCreatures.StructureLoading.StructureFormat;
using Nautilus.Handlers;
using Newtonsoft.Json;
using UnityEngine;

namespace BelowZeroCreatures.StructureLoading;

public static class StructureRegistrationUtils
{
	public static void RegisterStructures(string structuresFolderPath)
	{
		Plugin.Logger.LogInfo((object)("Registering structures from '" + structuresFolderPath + "'..."));
		if (!Directory.Exists(structuresFolderPath))
		{
			Plugin.Logger.LogWarning((object)"'Structures' directory not found in mod folder. Skipping structure registration.");
			return;
		}
		string[] files = Directory.GetFiles(structuresFolderPath, "*.structure", SearchOption.AllDirectories);
		int num = 0;
		string[] array = files;
		foreach (string structurePath in array)
		{
			if (LoadAndRegisterStructureAtPath(structurePath))
			{
				num++;
			}
		}
		Plugin.Logger.LogInfo((object)$"Successfully registered {num} structure(s)!");
	}

	public static string GetStructuresFolderPath(Assembly assembly)
	{
		string directoryName = Path.GetDirectoryName(assembly.Location);
		string text = Path.Combine(directoryName, "Structures");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	private static bool LoadAndRegisterStructureAtPath(string structurePath)
	{
		try
		{
			string text = File.ReadAllText(structurePath);
			Structure structure = JsonConvert.DeserializeObject<Structure>(text);
			structure.Name = Path.GetFileNameWithoutExtension(structurePath);
			RegisterStructure(structure);
			return true;
		}
		catch (Exception ex)
		{
			Plugin.Logger.LogError((object)ex.ToString());
			return false;
		}
	}

	private static void RegisterStructure(Structure structure)
	{
		Entity[] entities = structure.Entities;
		foreach (Entity entity in entities)
		{
			if (!string.IsNullOrEmpty(entity.classId))
			{
				if (entity.scale.x == 0f)
				{
					Plugin.Logger.LogWarning((object)$"Registering entity '{entity}' with zero scale to structure '{structure.Name}'!");
				}
				CoordinatedSpawnsHandler.RegisterCoordinatedSpawn(new SpawnInfo(entity.classId, entity.position.ToVector3(), entity.rotation.ToQuaternion(), entity.scale.ToVector3(), (Action<GameObject>)delegate(GameObject obj)
				{
					obj.GetComponent<UniqueIdentifier>().Id = entity.id;
				}));
			}
		}
	}
}
