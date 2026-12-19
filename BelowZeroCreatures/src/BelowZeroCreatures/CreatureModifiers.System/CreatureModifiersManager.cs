using System;
using System.Collections.Generic;
using System.Linq;

namespace BelowZeroCreatures.CreatureModifiers.System;

internal static class CreatureModifiersManager
{
	private static Dictionary<string, BzCreatureModifier> Modifiers { get; set; }

	internal static void RegisterCreatureEdits()
	{
		Modifiers = new Dictionary<string, BzCreatureModifier>(StringComparer.OrdinalIgnoreCase);
		IEnumerable<Type> enumerable = from t in Plugin.Assembly.GetTypes()
			where t.IsSubclassOf(typeof(BzCreatureModifier))
			select t;
		foreach (Type item in enumerable)
		{
			BzCreatureModifier bzCreatureModifier = (BzCreatureModifier)Activator.CreateInstance(item);
			string[] classIds = bzCreatureModifier.ClassIds;
			foreach (string key in classIds)
			{
				Modifiers.Add(key, bzCreatureModifier);
			}
		}
	}

	public static bool TryGetCreatureEdit(string classId, out BzCreatureModifier modifier)
	{
		return Modifiers.TryGetValue(classId, out modifier);
	}

	internal static void CheckForInvalidModifiers(HashSet<string> allValidPrefabClassIDs)
	{
		foreach (KeyValuePair<string, BzCreatureModifier> modifier in Modifiers)
		{
			if (!allValidPrefabClassIDs.Contains(modifier.Key))
			{
				throw new Exception("Creature modifier references unknown ClassID '" + modifier.Key + "'");
			}
		}
	}
}
