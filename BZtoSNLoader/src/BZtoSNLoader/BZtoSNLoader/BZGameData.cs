using System;
using System.IO;
using DependencyDataFormat;
using Newtonsoft.Json;

namespace BZtoSNLoader;

internal static class BZGameData
{
	internal static BundleDependencyFormat bundleDependencyData;

	internal static FMODFileLocatorFormat fmodFileLocatorData;

	private static LocatedPaths paths;

	internal static bool BelowZeroFound { get; private set; }

	internal static void InitDependencyData()
	{
		BelowZeroFound = BZPathLocator.TryDetermineBZAddressables(out paths);
		string text = Plugin.ReadTextResources("assetPathToBundleDeps.json");
		bundleDependencyData = JsonConvert.DeserializeObject<BundleDependencyFormat>(text);
		string text2 = Plugin.ReadTextResources("fmodFilePaths.json");
		fmodFileLocatorData = JsonConvert.DeserializeObject<FMODFileLocatorFormat>(text2);
	}

	internal static void ThrowIfNotFound()
	{
		if (!BelowZeroFound)
		{
			throw new Exception("BZ Asset Loader not initialized! Check the console for previous path errors");
		}
	}

	internal static string GetPathToBelowZeroBundle(string bundleName)
	{
		return Path.Combine(paths.AddressablesFolder, bundleName);
	}

	internal static string GetLocalizationFilePath(string localizationFileName)
	{
		return Path.Combine(paths.LocalizationFolder, localizationFileName);
	}

	internal static string GetBankFilePath(string bankFileNameNoExt)
	{
		return Path.Combine(paths.BankFolder, bankFileNameNoExt + ".bank");
	}
}
