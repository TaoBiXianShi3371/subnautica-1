using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using HarmonyLib;

namespace Ramune.ShowUnlockRequirements.Patches;

[HarmonyPatch(typeof(TooltipFactory))]
public static class TooltipFactoryPatch
{
	// KnownTech.analysisTech / compoundTech are private static fields filled by KnownTech.Initialize(PDAData).
	private static readonly FieldInfo AnalysisTechField = AccessTools.Field(typeof(KnownTech), "analysisTech");
	private static readonly FieldInfo CompoundTechField = AccessTools.Field(typeof(KnownTech), "compoundTech");

	// WriteTitle / WriteDescription are private static helpers on TooltipFactory.
	private static readonly MethodInfo WriteTitleMethod =
		AccessTools.Method(typeof(TooltipFactory), "WriteTitle", new[] { typeof(StringBuilder), typeof(string) });

	private static readonly MethodInfo WriteDescriptionMethod =
		AccessTools.Method(typeof(TooltipFactory), "WriteDescription", new[] { typeof(StringBuilder), typeof(string) });

	private static readonly Dictionary<TechType, List<TechType>> EmptyMap = new Dictionary<TechType, List<TechType>>();

	private static Dictionary<TechType, List<TechType>> _unlockTechTypes;
	private static Dictionary<TechType, List<TechType>> _compoundTechTypes;

	public static Dictionary<TechType, List<TechType>> UnlockTechTypes
	{
		get
		{
			if (_unlockTechTypes == null)
			{
				_unlockTechTypes = BuildUnlockTechTypes();
			}

			return _unlockTechTypes ?? EmptyMap;
		}
	}

	public static Dictionary<TechType, List<TechType>> CompoundTechTypes
	{
		get
		{
			if (_compoundTechTypes == null)
			{
				_compoundTechTypes = BuildCompoundTechTypes();
			}

			return _compoundTechTypes ?? EmptyMap;
		}
	}

	[HarmonyPrepare]
	public static bool Prepare()
	{
		return WriteTitleMethod != null && WriteDescriptionMethod != null;
	}

	public static Dictionary<TechType, List<TechType>> BuildUnlockTechTypes()
	{
		if (!(AnalysisTechField?.GetValue(null) is List<KnownTech.AnalysisTech> analysisTech))
		{
			return null;
		}

		Dictionary<TechType, List<TechType>> dictionary = new Dictionary<TechType, List<TechType>>();
		foreach (KnownTech.AnalysisTech item in analysisTech)
		{
			if (item.unlockTechTypes == null)
			{
				continue;
			}

			foreach (TechType unlockTechType in item.unlockTechTypes)
			{
				if (!dictionary.TryGetValue(unlockTechType, out List<TechType> list))
				{
					list = new List<TechType>();
					dictionary[unlockTechType] = list;
				}

				list.Add(item.techType);
			}
		}

		return dictionary;
	}

	public static Dictionary<TechType, List<TechType>> BuildCompoundTechTypes()
	{
		if (!(CompoundTechField?.GetValue(null) is List<KnownTech.CompoundTech> compoundTech))
		{
			return null;
		}

		Dictionary<TechType, List<TechType>> dictionary = new Dictionary<TechType, List<TechType>>();
		foreach (KnownTech.CompoundTech item in compoundTech)
		{
			if (item.dependencies != null && item.dependencies.Count != 0)
			{
				dictionary[item.techType] = item.dependencies;
			}
		}

		return dictionary;
	}

	[HarmonyPatch("CraftRecipe")]
	[HarmonyPrefix]
	public static bool CraftRecipe(TechType techType, bool locked, TooltipData data)
	{
		try
		{
			return !ShowUnlockRequirements.config.AffectCraftingUI || !locked || !TryWriteLockedTooltip(techType, data);
		}
		catch
		{
			return true; // let the vanilla tooltip take over
		}
	}

	[HarmonyPatch("BuilderItem")]
	[HarmonyPrefix]
	public static bool BuilderItem(TechType techType, bool locked, TooltipData data)
	{
		try
		{
			return !ShowUnlockRequirements.config.AffectBuildingUI || !locked || !TryWriteLockedTooltip(techType, data);
		}
		catch
		{
			return true;
		}
	}

	[HarmonyPatch("Blueprint")]
	[HarmonyPrefix]
	public static bool Blueprint(TechType techType, bool locked, TooltipData data)
	{
		try
		{
			return !ShowUnlockRequirements.config.AffectPDAUI || !locked || !TryWriteLockedTooltip(techType, data);
		}
		catch
		{
			return true;
		}
	}

	public static string Format(string key, params object[] args)
	{
		return string.Format(TranslateKey(key), args);
	}

	private static string TranslateKey(string key)
	{
		string line = Language.main != null ? Language.main.Get("ramune.sur." + key) : null;
		return line ?? key;
	}

	public static bool TryWriteLockedTooltip(TechType techType, TooltipData data)
	{
		string unlockText = GetUnlockText(techType);
		string text;
		if (string.IsNullOrEmpty(unlockText) || !ShowUnlockRequirements.config.RemoveIngredientsUnknown)
		{
			text = Language.main.Get("LockedRecipeHint") + (string.IsNullOrEmpty(unlockText) ? "" : ("\n" + unlockText));
		}
		else
		{
			text = unlockText;
		}

		WriteTitleMethod.Invoke(null, new object[] { data.prefix, Language.main.Get(techType) });
		WriteDescriptionMethod.Invoke(null, new object[] { data.prefix, text });
		return true;
	}

	public static string GetUnlockText(TechType techType)
	{
		List<TechType> unlockTechTypes = techType.GetUnlockTechTypes();
		if (unlockTechTypes.Count > 0)
		{
			return Format("unlocktext", string.Join("</color>, <color=#07fafa>", unlockTechTypes.Select(t => Language.main.Get(t))) + "</color>");
		}

		if (CompoundTechTypes.TryGetValue(techType, out List<TechType> compound))
		{
			return Format("unlockcompoundtext", string.Join("</color>, <color=#07fafa>", compound.Select(t => Language.main.Get(t))) + "</color>");
		}

		if (KnownTechPatch.ScannerUnlockEntries.TryGetValue(techType, out List<PDAScanner.EntryData> entries))
		{
			using IEnumerator<PDAScanner.EntryData> enumerator = entries.OrderByDescending(x => x.totalFragments).GetEnumerator();
			if (enumerator.MoveNext())
			{
				PDAScanner.EntryData current = enumerator.Current;
				string name = Language.main.Get(current.key);
				if (PDAScanner.GetPartialEntryByKey(current.key, out PDAScanner.Entry entry))
				{
					return Format("unlockfragmenttext", name, entry.unlocked, current.totalFragments);
				}

				if (current.totalFragments > 1 || current.isFragment)
				{
					return Format("unlockfragmenttext", name, 0, current.totalFragments);
				}

				return Format("unlocktext", name);
			}
		}

		return "";
	}

	public static List<TechType> GetUnlockTechTypes(this TechType unlockableTechType)
	{
		return UnlockTechTypes.TryGetValue(unlockableTechType, out List<TechType> value) ? value : new List<TechType>();
	}
}
