using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace SuitLib.API.JSON;

internal static class JsonLoader<T>
{
    public static List<T> LoadJsons(string folderPath)
    {
        List<T> list = new List<T>();
        if (!Directory.Exists(folderPath))
        {
            return list;
        }
        foreach (string item in Directory.EnumerateFiles(folderPath, "*.json"))
        {
            try
            {
                List<T> collection = LoadJson(item);
                if (collection != null)
                {
                    list.AddRange(collection);
                }
            }
            catch (Exception ex)
            {
                Main.logger?.LogError("Error loading JSON at " + item + " \nMessage is: " + ex.Message);
            }
        }
        return list;
    }

    private static List<T> LoadJson(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return null;
        }
        string text = File.ReadAllText(filePath);
        return JsonConvert.DeserializeObject<List<T>>(text);
    }

    public static void SaveToJson(List<T> saveData, string filePath)
    {
        string contents = JsonConvert.SerializeObject(saveData, Formatting.Indented);
        File.WriteAllText(filePath, contents);
    }
}
