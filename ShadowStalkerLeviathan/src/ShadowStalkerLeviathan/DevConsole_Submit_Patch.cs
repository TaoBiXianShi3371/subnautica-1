using System.Text.RegularExpressions;
using HarmonyLib;
using UnityEngine;

namespace ShadowStalkerLeviathanMod;

[HarmonyPatch(typeof(DevConsole))]
public static class DevConsole_Submit_Patch
{
	private static readonly Regex CommandPattern = new Regex("^\\s*(?:spawn\\s+)?(shadow[\\s\\-_]*stalker[\\s\\-_]*leviathan|shadowstalker[\\s\\-_]*leviathan|shadow[\\s\\-_]*stalker|shadowstalker|shadowstalkerleviathan)(?:\\s+(\\d+))?\\s*$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex VoidCommandPattern = new Regex("^\\s*(?:spawn\\s+)?(void[\\s\\-_]*stalker[\\s\\-_]*leviathan|voidstalker[\\s\\-_]*leviathan|void[\\s\\-_]*stalker|voidstalker|void[\\s\\-_]*titan|voidtitan)(?:\\s+(\\d+))?\\s*$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly Regex AneksisCommandPattern = new Regex("^\\s*(?:spawn[\\s\\-_]*)?aneksis(?:\\s+([a-zA-Z0-9]+))?\\s*$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	[HarmonyPrefix]
	[HarmonyPatch("Submit")]
	public static bool Prefix(DevConsole __instance, string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return true;
		}
		string text = value.Trim();
		Match match = VoidCommandPattern.Match(text);
		if (match.Success)
		{
			int count = 1;
			if (match.Groups[2].Success && int.TryParse(match.Groups[2].Value, out var result))
			{
				count = Mathf.Max(1, result);
			}
			Plugin.ModLogger.LogInfo((object)("[ConsoleCommand] Handled Void Titan command: '" + text + "' -> Count: " + count));
			ShadowStalkerConsoleCommands.SpawnLeviathan(count, 140f, isVoid: true);
			DevConsole.SetUsedConsole(true);
			if ((Object)(object)Player.main != (Object)null)
			{
				Player.main.hasUsedConsole = true;
			}
			return false;
		}
		Match match2 = CommandPattern.Match(text);
		if (match2.Success)
		{
			int count2 = 1;
			if (match2.Groups[2].Success && int.TryParse(match2.Groups[2].Value, out var result2))
			{
				count2 = Mathf.Max(1, result2);
			}
			Plugin.ModLogger.LogInfo((object)("[ConsoleCommand] Handled spawn command: '" + text + "' -> Count: " + count2));
			ShadowStalkerConsoleCommands.SpawnLeviathan(count2, 28f);
			DevConsole.SetUsedConsole(true);
			if ((Object)(object)Player.main != (Object)null)
			{
				Player.main.hasUsedConsole = true;
			}
			return false;
		}
		return true;
	}
}
