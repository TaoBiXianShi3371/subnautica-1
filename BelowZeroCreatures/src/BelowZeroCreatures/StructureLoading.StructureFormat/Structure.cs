using System;
using System.IO;
using Newtonsoft.Json;

namespace BelowZeroCreatures.StructureLoading.StructureFormat;

[Serializable]
public class Structure
{
	public string Name { get; set; }

	public Entity[] Entities { get; private set; }

	public Structure(string name, Entity[] entities)
	{
		Name = name;
		Entities = entities;
	}

	public static Structure LoadFromFile(string jsonFilePath)
	{
		Structure structure = JsonConvert.DeserializeObject<Structure>(File.ReadAllText(jsonFilePath));
		structure.Name = Path.GetFileNameWithoutExtension(jsonFilePath);
		return structure;
	}

	public void SaveToFile(string jsonFilePath)
	{
		File.WriteAllText(jsonFilePath, JsonConvert.SerializeObject((object)this, (Formatting)1));
	}
}
