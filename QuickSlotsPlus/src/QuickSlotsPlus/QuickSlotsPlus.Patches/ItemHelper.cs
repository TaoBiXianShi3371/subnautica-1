using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using Nautilus.Utility;
using Newtonsoft.Json;
using UnityEngine;

namespace QuickSlotsPlus.Patches;

internal class ItemHelper
{
	private static Dictionary<string, int> allowedTechtypes = new Dictionary<string, int>();

	// allowItems.json was re-read (file + regex + JSON) on every call; FirstEmpty alone called it once per
	// slot per pickup. Cache it and only re-read when the file changes on disk.
	private static DateTime loadedStamp = DateTime.MinValue;

	private static bool warnedMissing;

	public static bool AllowedTechType(InventoryItem item)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		LoadAllowedTypes();
		Dictionary<string, int> dictionary = allowedTechtypes;
		TechType techType = item.techType;
		int value;
		return dictionary.TryGetValue(techType.ToString(), out value);
	}

	public static int ReservedSlot(InventoryItem item)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		LoadAllowedTypes();
		Dictionary<string, int> dictionary = allowedTechtypes;
		TechType techType = item.techType;
		if (dictionary.TryGetValue(techType.ToString(), out var value))
		{
			return value;
		}
		return -1;
	}

	public static List<int> ReservedSlots()
	{
		LoadAllowedTypes();
		return new List<int>(allowedTechtypes.Values);
	}

	private static void LoadAllowedTypes()
	{
		string path = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "allowItems.json");
		if (!File.Exists(path))
		{
			return;
		}
		DateTime stamp = File.GetLastWriteTimeUtc(path);
		if (stamp == loadedStamp)
		{
			return;
		}
		loadedStamp = stamp;
		try
		{
			allowedTechtypes = JsonConvert.DeserializeObject<Dictionary<string, int>>(StripComments(File.ReadAllText(path))) ?? new Dictionary<string, int>();
		}
		catch (JsonReaderException ex)
		{
			if (!warnedMissing)
			{
				warnedMissing = true;
				new BasicText(0, 100, 20, Color.red).ShowMessage("[QuickSlotsPlus] Error reading allowItems.json\n" + ex.Message, 15f);
				QuickSlotsPlus.logger.LogError("Error reading allowItems.json\n" + ex.Message);
			}
		}
	}

	private static string StripComments(string input)
	{
		input = Regex.Replace(input, "^\\s*//.*$", "", RegexOptions.Multiline);
		input = Regex.Replace(input, "^\\s*/\\*(\\s|\\S)*?\\*/\\s*$", "", RegexOptions.Multiline);
		return input;
	}
}
