using System;
using System.Collections.Generic;
using System.IO;
using Nautilus.Json.Converters;
using Newtonsoft.Json;

namespace ImprovedGravTrap;

internal static class SaveManager
{
	public static void SaveToJson(List<TechTypeList> saveData, string filePath, string folderFilePath = null)
	{
		if (!string.IsNullOrEmpty(folderFilePath) && !Directory.Exists(folderFilePath))
		{
			Directory.CreateDirectory(folderFilePath);
		}
		string contents = JsonConvert.SerializeObject(saveData, Formatting.Indented, new JsonConverter[] { new CustomEnumConverter() });
		File.WriteAllText(filePath, contents);
	}

	public static List<TechTypeList> LoadFromJson(string filePath)
	{
		if (!File.Exists(filePath))
		{
			return null;
		}
		string text = File.ReadAllText(filePath);
		return JsonConvert.DeserializeObject<List<TechTypeList>>(text, new JsonConverter[] { new CustomEnumConverter() });
	}
}
