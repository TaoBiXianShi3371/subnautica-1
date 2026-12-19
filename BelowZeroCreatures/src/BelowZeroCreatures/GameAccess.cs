using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace BelowZeroCreatures;

/// <summary>
/// Reflection handles for game members that were publicized in the author's build of
/// Assembly-CSharp (private in the real game assembly). Only used while building prefabs
/// at load time, never on a hot path.
/// </summary>
internal static class GameAccess
{
	private static readonly FieldInfo RespawnerPrefabField =
		typeof(CreatureDeath).GetField("respawnerPrefab", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo DefaultHealthField =
		typeof(LiveMixin).GetField("defaultHealth", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo WaterParkDataField =
		typeof(WaterParkCreature).GetField("data", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo BioReactorChargeField =
		typeof(BaseBioReactor).GetField("charge", BindingFlags.Static | BindingFlags.NonPublic);

	private static readonly FieldInfo BehaviourTypeListField =
		typeof(CreatureData).GetField("behaviourTypeList", BindingFlags.Static | BindingFlags.NonPublic);

	private static readonly FieldInfo PriorityMultiplierField =
		typeof(CreatureAction).GetField("priorityMultiplier", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo MinActionCheckIntervalField =
		typeof(CreatureAction).GetField("minActionCheckInterval", BindingFlags.Instance | BindingFlags.NonPublic);

	public static GameObject GetRespawnerPrefab(CreatureDeath death)
	{
		return RespawnerPrefabField?.GetValue(death) as GameObject;
	}

	public static void SetRespawnerPrefab(CreatureDeath death, GameObject prefab)
	{
		RespawnerPrefabField?.SetValue(death, prefab);
	}

	public static void SetDefaultHealth(LiveMixin liveMixin, float value)
	{
		DefaultHealthField?.SetValue(liveMixin, value);
	}

	public static void SetWaterParkData(WaterParkCreature creature, WaterParkCreatureData data)
	{
		WaterParkDataField?.SetValue(creature, data);
	}

	public static void SetBioReactorCharge(TechType techType, float charge)
	{
		if (BioReactorChargeField?.GetValue(null) is Dictionary<TechType, float> dictionary)
		{
			dictionary[techType] = charge;
		}
	}

	public static void SetBehaviourType(TechType techType, BehaviourType behaviourType)
	{
		if (BehaviourTypeListField?.GetValue(null) is Dictionary<TechType, BehaviourType> dictionary)
		{
			dictionary[techType] = behaviourType;
		}
	}

	public static void SetPriorityMultiplier(CreatureAction action, AnimationCurve curve)
	{
		PriorityMultiplierField?.SetValue(action, curve);
	}

	public static void SetMinActionCheckInterval(CreatureAction action, float value)
	{
		MinActionCheckIntervalField?.SetValue(action, value);
	}
}
