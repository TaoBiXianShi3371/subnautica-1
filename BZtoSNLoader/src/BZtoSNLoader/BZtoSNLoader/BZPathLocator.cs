using System;
using System.IO;
using BepInEx.Configuration;
using UnityEngine;

namespace BZtoSNLoader;

internal static class BZPathLocator
{
	private static ConfigEntry<string> bzRootPath;

	internal static bool TryDetermineBZAddressables(out LocatedPaths locatedPaths)
	{
		if (TryCheckConfigPath(out locatedPaths, out var errorMsg) || TryDetermineAutomaticBZPath(out locatedPaths, out var errorMsg2))
		{
			return true;
		}
		Plugin.Logger.LogError((object)("Failed to determine Subnautica: Below Zero folder!\nConfig failed: " + errorMsg + "\nAutomatic failed: " + errorMsg2));
		locatedPaths = default(LocatedPaths);
		return false;
	}

	private static bool TryCheckConfigPath(out LocatedPaths paths, out string errorMsg)
	{
		bzRootPath = Plugin.Config.Bind<string>("BelowZero", "PathToBZFolder", "C:\\Program Files (x86)\\Steam\\steamapps\\common\\SubnauticaZero", "Path to your Subnautica: Below Zero folder. This should point to the folder containing the game's .exe on windows (Or .app on macos)");
		if (bzRootPath.Value == null)
		{
			paths = default(LocatedPaths);
			errorMsg = "Config Value Null!";
			return false;
		}
		string bundleFolderPath = GetBundleFolderPath(bzRootPath.Value);
		paths = CreateLocatedPaths(bundleFolderPath);
		return ArePathsValid(paths, out errorMsg);
	}

	private static bool TryDetermineAutomaticBZPath(out LocatedPaths paths, out string errorMsg)
	{
		string fullPath = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "SubnauticaZero"));
		string bundleFolderPath = GetBundleFolderPath(fullPath);
		paths = CreateLocatedPaths(bundleFolderPath);
		return ArePathsValid(paths, out errorMsg);
	}

	private static string GetBundleFolderPath(string gameRootFolder)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		RuntimePlatform platform = Application.platform;
		if (1 == 0)
		{
		}
		string result;
		if ((int)platform != 1)
		{
			if ((int)platform != 2)
			{
				throw new Exception("Unsupported platform detected!");
			}
			result = Path.Combine(gameRootFolder, "SubnauticaZero_Data", "StreamingAssets", "aa", "StandaloneWindows64");
		}
		else
		{
			result = Path.Combine(gameRootFolder, "SubnauticaZero.app", "Contents", "Resources", "Data", "StreamingAssets", "aa", "StandaloneOSX");
		}
		if (1 == 0)
		{
		}
		return result;
	}

	private static LocatedPaths CreateLocatedPaths(string bundleFolderPath)
	{
		return new LocatedPaths(bundleFolderPath, GetLocalizationFolderPath(bundleFolderPath), GetBankFolderPath(bundleFolderPath));
	}

	private static string GetLocalizationFolderPath(string bundleFolder)
	{
		return Path.GetFullPath(Path.Combine(bundleFolder, "..", "..", "SNUnmanagedData", "LanguageFiles"));
	}

	private static string GetBankFolderPath(string bundleFolder)
	{
		return Path.GetFullPath(Path.Combine(bundleFolder, "..", ".."));
	}

	private static bool ArePathsValid(LocatedPaths paths, out string errorMsg)
	{
		errorMsg = string.Empty;
		return ValidatePath(paths.AddressablesFolder, "shadowleviathan.prefab_414f7245007e8f135caaae693fbdf7d5.bundle", ref errorMsg) && ValidatePath(paths.LocalizationFolder, "English.json", ref errorMsg) && ValidatePath(paths.BankFolder, "Player.bank", ref errorMsg);
		bool ValidatePath(string path, string fileToCheck, ref string msg)
		{
			if (!Directory.Exists(path))
			{
				msg = msg + "\n\tFolder does not exist at: \"" + path + "\"";
				return false;
			}
			if (!File.Exists(Path.Combine(path, fileToCheck)))
			{
				msg = msg + "\n\tFile is missing: \"" + path + "\"";
				return false;
			}
			return true;
		}
	}
}
