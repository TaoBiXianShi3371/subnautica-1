using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Common;
using CustomBatteries.API;
using CustomBatteries.Items;

namespace CustomBatteries.PackReading;

internal static class PackReader
{
	private const string PluginFileName = "CustomBatteriesPlugin.txt";

	public static void PatchTextPacks()
	{
		string text = Path.Combine(CbDatabase.ExecutingFolder, "Packs");
		if (!Directory.Exists(text))
		{
			QuickLogger.Warning("'Packs' folder was not found. Folder will be created. No text plugins were patched.");
			Directory.CreateDirectory(text);
			return;
		}
		List<TextPluginPack> list = new List<TextPluginPack>();
		foreach (IParsedPluginPack allPack in GetAllPacks(text))
		{
			try
			{
				list.Add(new TextPluginPack(allPack));
			}
			catch (Exception ex)
			{
				QuickLogger.Error("Error loading plugin pack '" + allPack.PluginPackName + "'", ex);
			}
		}
		if (list.Count == 0)
		{
			QuickLogger.Warning("No plugin files were found in the 'Packs' folder. No text plugins were patched.");
			return;
		}
		foreach (TextPluginPack item in list)
		{
			item.Patch();
		}
	}

	private static List<IParsedPluginPack> GetAllPacks(string folderLocation)
	{
		List<IParsedPluginPack> list = new List<IParsedPluginPack>();
		string[] directories = Directory.GetDirectories(folderLocation);
		foreach (string text in directories)
		{
			try
			{
				string text2 = Path.Combine(text, "CustomBatteriesPlugin.txt");
				string name = new DirectoryInfo(Path.GetDirectoryName(text2)).Name;
				if (!File.Exists(text2))
				{
					QuickLogger.Warning("Plugin packs folder '" + name + "' did not contain a file named 'CustomBatteriesPlugin.txt'");
					continue;
				}
				EmTextPluginPack emTextPluginPack = LoadFromFile(text2);
				if (emTextPluginPack == null)
				{
					QuickLogger.Warning("Pack file in '" + text + "' contained errors and could not be read");
					continue;
				}
				emTextPluginPack.PluginPackFolder = text;
				list.Add(emTextPluginPack);
			}
			catch (Exception ex)
			{
				QuickLogger.Error("Error reading plugin pack in '" + text + "'", ex);
			}
		}
		return list;
	}

	private static EmTextPluginPack LoadFromFile(string file)
	{
		string rawValue = File.ReadAllText(file, Encoding.UTF8);
		EmTextPluginPack emTextPluginPack = new EmTextPluginPack();
		try
		{
			if (emTextPluginPack.FromString(rawValue))
			{
				return emTextPluginPack;
			}
			return null;
		}
		catch (Exception ex)
		{
			QuickLogger.Error("Error reading file '" + file + "'", ex);
			return null;
		}
	}
}
