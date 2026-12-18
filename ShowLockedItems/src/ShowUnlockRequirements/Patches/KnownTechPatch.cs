using System;
using System.Collections.Generic;
using HarmonyLib;

namespace Ramune.ShowUnlockRequirements.Patches;

[HarmonyPatch(typeof(KnownTech))]
public static class KnownTechPatch
{
	// Story / developer / unreleased items that should never be forced to Locked.
	public static readonly HashSet<TechType> IgnoredTechTypes = new HashSet<TechType>
	{
		TechType.Centrifuge,
		TechType.StarshipCargoCrate,
		TechType.StarshipCircuitBox,
		TechType.StarshipMonitor,
		TechType.DevTestItem,
		TechType.BikemanHullPlate,
		TechType.DioramaHullPlate,
		TechType.EatMyDictionHullPlate,
		TechType.GilathissHullPlate,
		TechType.IGPHullPlate,
		TechType.JackSepticEyeHullPlate,
		TechType.LordMinionHullPlate,
		TechType.MarkiplierHullPlate,
		TechType.MuyskermHullPlate,
		TechType.SpecialHullPlate,
		TechType.Marki1,
		TechType.Marki2,
		TechType.JackSepticEye,
		TechType.EatMyDiction,
		TechType.Terraformer,
		TechType.PowerGlide,
		TechType.LithiumIonBattery,
		TechType.Transfuser
	};

	private static Dictionary<TechType, List<PDAScanner.EntryData>> _scannerUnlockEntries;

	private static readonly Dictionary<TechType, List<PDAScanner.EntryData>> EmptyScannerEntries =
		new Dictionary<TechType, List<PDAScanner.EntryData>>();

	/// <summary>
	/// Built lazily: PDAScanner.Initialize runs during Player.Awake, so building this in a static
	/// initializer could run before PDAScanner.mapping exists and poison the type with a
	/// TypeInitializationException. Returns an empty map until the scanner data is ready.
	/// </summary>
	public static Dictionary<TechType, List<PDAScanner.EntryData>> ScannerUnlockEntries
	{
		get
		{
			if (_scannerUnlockEntries != null)
			{
				return _scannerUnlockEntries;
			}

			try
			{
				_scannerUnlockEntries = BuildScannerUnlockEntries();
			}
			catch (NullReferenceException)
			{
				return EmptyScannerEntries;
			}

			return _scannerUnlockEntries;
		}
	}

	[HarmonyPatch("GetTechUnlockState", new[] { typeof(TechType), typeof(int), typeof(int) },
		new[] { ArgumentType.Normal, ArgumentType.Out, ArgumentType.Out })]
	[HarmonyPostfix]
	public static void GetTechUnlockState(TechType techType, ref int __1, ref int __2, ref TechUnlockState __result)
	{
		if (!ShowUnlockRequirements.config.ShowAllUnknownNodes
			|| IgnoredTechTypes.Contains(techType)
			|| (__result == TechUnlockState.Available && CrafterLogic.IsCraftRecipeUnlocked(techType)))
		{
			return;
		}

		__result = TechUnlockState.Locked;
		if (__2 < 1)
		{
			__1 = 0;
			__2 = 1;
			if (TryGetScannerProgress(techType, out int unlocked, out int total))
			{
				__1 = unlocked;
				__2 = total;
			}
		}
	}

	public static bool TryGetScannerProgress(TechType techType, out int unlocked, out int total)
	{
		unlocked = 0;
		total = 0;
		if (!ScannerUnlockEntries.TryGetValue(techType, out List<PDAScanner.EntryData> entries))
		{
			return false;
		}

		foreach (PDAScanner.EntryData item in entries)
		{
			if (item.totalFragments > total)
			{
				total = item.totalFragments;
				unlocked = PDAScanner.GetPartialEntryByKey(item.key, out PDAScanner.Entry entry) ? entry.unlocked : 0;
			}
		}

		return total > 0;
	}

	public static Dictionary<TechType, List<PDAScanner.EntryData>> BuildScannerUnlockEntries()
	{
		Dictionary<TechType, List<PDAScanner.EntryData>> dictionary = new Dictionary<TechType, List<PDAScanner.EntryData>>();
		Dictionary<TechType, PDAScanner.EntryData>.Enumerator allEntriesData = PDAScanner.GetAllEntriesData();
		while (allEntriesData.MoveNext())
		{
			PDAScanner.EntryData value = allEntriesData.Current.Value;
			if (!dictionary.TryGetValue(value.blueprint, out List<PDAScanner.EntryData> list))
			{
				list = new List<PDAScanner.EntryData>();
				dictionary[value.blueprint] = list;
			}

			list.Add(value);
		}

		return dictionary;
	}
}
