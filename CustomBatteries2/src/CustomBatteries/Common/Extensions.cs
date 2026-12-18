using System;
using System.Collections;
using UnityEngine;

namespace Common;

public static class Extensions
{
	public static TechType GetTechType(this string techTypeName)
	{
		TechType result = default(TechType);
		if (TechTypeExtensions.FromString(techTypeName, out result, true))
		{
			return result;
		}
		QuickLogger.Error("Failed to parse TechType from string: " + techTypeName);
		return (TechType)0;
	}

	public static T SafeParseEnum<T>(this string value)
	{
		try
		{
			return (T)Enum.Parse(typeof(T), value, ignoreCase: true);
		}
		catch
		{
			QuickLogger.Error("Failed to parse enum " + typeof(T).Name + " from string: " + value);
			return default(T);
		}
	}

	public static string GetDisplayName(this TechType techType)
	{
		return TechTypeExtensions.Get((ILanguage)(object)Language.main, techType);
	}

	public static string GetClassId(this TechType techType)
	{
		return CraftData.GetClassIdForTechType(techType);
	}

	public static IEnumerator GetPrefabAsync(this TechType techType, IOut<GameObject> @out)
	{
		CoroutineTask<GameObject> task = CraftData.GetPrefabForTechTypeAsync(techType, false);
		yield return task;
		@out.Set(task.GetResult());
	}
}
