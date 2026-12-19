using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace ShadowStalkerLeviathanMod;

public class BaseLeviathanRamTracker : MonoBehaviour
{
	public float accumulatedRamPenalty;

	private static readonly FieldInfo BaseHullTotalStrengthField = AccessTools.Field(typeof(BaseHullStrength), "totalStrength");

	private static readonly FieldInfo BaseHullVictimsField = AccessTools.Field(typeof(BaseHullStrength), "victims");

	private static readonly Dictionary<int, BaseHullStrength> hullStrengthCache = new Dictionary<int, BaseHullStrength>(8);

	public static BaseHullStrength FindBaseHullStrength(SubRoot baseSub)
	{
		if ((Object)(object)baseSub == (Object)null)
		{
			return null;
		}
		int instanceID = ((Object)baseSub).GetInstanceID();
		if (hullStrengthCache.TryGetValue(instanceID, out var cached) && (Object)(object)cached != (Object)null)
		{
			return cached;
		}
		hullStrengthCache.Remove(instanceID);
		BaseHullStrength val = ResolveBaseHullStrength(baseSub);
		if (hullStrengthCache.Count >= 64)
		{
			hullStrengthCache.Clear();
		}
		if ((Object)(object)val != (Object)null)
		{
			hullStrengthCache[instanceID] = val;
		}
		return val;
	}

	private static BaseHullStrength ResolveBaseHullStrength(SubRoot baseSub)
	{
		BaseHullStrength val = ((Component)baseSub).GetComponent<BaseHullStrength>() ?? ((Component)baseSub).GetComponentInChildren<BaseHullStrength>(true);
		if ((Object)(object)val != (Object)null)
		{
			return val;
		}
		BaseRoot component = ((Component)baseSub).GetComponent<BaseRoot>();
		if ((Object)(object)component != (Object)null && (Object)(object)component.baseComp != (Object)null)
		{
			val = ((Component)component.baseComp).GetComponent<BaseHullStrength>() ?? ((Component)component.baseComp).GetComponentInChildren<BaseHullStrength>(true);
			if ((Object)(object)val != (Object)null)
			{
				return val;
			}
		}
		Base componentInChildren = ((Component)baseSub).GetComponentInChildren<Base>(true);
		if ((Object)(object)componentInChildren != (Object)null)
		{
			return ((Component)componentInChildren).GetComponent<BaseHullStrength>();
		}
		return null;
	}

	public static Vector3 FindClosestBaseImpactPoint(SubRoot baseSub, Vector3 playerPos, Vector3 attackerPos)
	{
		if ((Object)(object)baseSub == (Object)null)
		{
			return playerPos;
		}
		BaseHullStrength val = FindBaseHullStrength(baseSub);
		if ((Object)(object)val != (Object)null && BaseHullVictimsField != null && BaseHullVictimsField.GetValue(val) is List<LiveMixin> { Count: >0 } list)
		{
			Vector3 result = playerPos;
			float num = float.MaxValue;
			for (int i = 0; i < list.Count; i++)
			{
				LiveMixin val2 = list[i];
				if (!((Object)(object)val2 == (Object)null) && !((Object)(object)((Component)val2).transform == (Object)null))
				{
					Vector3 position = ((Component)val2).transform.position;
					float num2 = Vector3.Distance(position, playerPos) + Vector3.Distance(position, attackerPos) * 0.25f;
					if (num2 < num)
					{
						num = num2;
						result = position;
					}
				}
			}
			return result;
		}
		return playerPos;
	}

	public static bool ApplyLeviathanBaseRam(SubRoot baseSub, Vector3 impactPoint, float integrityReduction = 2f)
	{
		if ((Object)(object)baseSub == (Object)null || !baseSub.isBase)
		{
			return false;
		}
		BaseHullStrength val = FindBaseHullStrength(baseSub);
		if ((Object)(object)val == (Object)null || BaseHullTotalStrengthField == null)
		{
			if (Plugin.ModLogger != null)
			{
				Plugin.ModLogger.LogWarning((object)("[ShadowStalker] Could not find BaseHullStrength on rammed base '" + ((Object)baseSub).name + "'."));
			}
			return false;
		}
		BaseLeviathanRamTracker baseLeviathanRamTracker = ((Component)val).GetComponent<BaseLeviathanRamTracker>();
		if ((Object)(object)baseLeviathanRamTracker == (Object)null)
		{
			baseLeviathanRamTracker = ((Component)val).gameObject.AddComponent<BaseLeviathanRamTracker>();
		}
		baseLeviathanRamTracker.accumulatedRamPenalty += integrityReduction;
		float totalStrength = val.GetTotalStrength();
		float num = totalStrength - integrityReduction;
		BaseHullTotalStrengthField.SetValue(val, num);
		if (!WaitScreen.IsWaiting)
		{
			string text = null;
			if ((Object)(object)Language.main != (Object)null)
			{
				text = Language.main.GetFormat<float, float>("BaseHullStrChanged", 0f - integrityReduction, num);
			}
			if (string.IsNullOrEmpty(text) || text == "BaseHullStrChanged")
			{
				text = "Base hull integrity -" + integrityReduction.ToString("F0") + " (current: " + num.ToString("F1") + ")";
			}
			ErrorMessage.AddMessage(text);
		}
		if (val.crushSounds != null && val.crushSounds.Length != 0)
		{
			int num2 = ((num < 0f) ? Mathf.Min(2, val.crushSounds.Length - 1) : Mathf.Min(1, val.crushSounds.Length - 1));
			FMODAsset val2 = val.crushSounds[num2] ?? val.crushSounds[0];
			if ((Object)(object)val2 != (Object)null)
			{
				Transform val3 = (((Object)(object)Player.main != (Object)null) ? ((Component)Player.main).transform : ((Component)val).transform);
				Utils.PlayFMODAsset(val2, val3, 25f);
			}
		}
		if (num < 0f && GameModeUtils.RequiresReinforcements() && BaseHullVictimsField != null && BaseHullVictimsField.GetValue(val) is List<LiveMixin> { Count: >0 } list)
		{
			LiveMixin val4 = null;
			float num3 = float.MaxValue;
			for (int i = 0; i < list.Count; i++)
			{
				LiveMixin val5 = list[i];
				if (!((Object)(object)val5 == (Object)null) && val5.IsAlive())
				{
					Vector3 val6 = ((Component)val5).transform.position - impactPoint;
					float sqrMagnitude = (val6).sqrMagnitude;
					if (sqrMagnitude < num3)
					{
						num3 = sqrMagnitude;
						val4 = val5;
					}
				}
			}
			if ((Object)(object)val4 != (Object)null)
			{
				val4.TakeDamage(10f, ((Component)val4).transform.position, (DamageType)2, (GameObject)null);
			}
		}
		return true;
	}

	internal static void ReapplyPenaltyAfterRebuild(BaseHullStrength hull)
	{
		if (!((Object)(object)hull == (Object)null) && !(BaseHullTotalStrengthField == null))
		{
			BaseLeviathanRamTracker component = ((Component)hull).GetComponent<BaseLeviathanRamTracker>();
			if (!((Object)(object)component == (Object)null) && !(component.accumulatedRamPenalty <= 0.001f))
			{
				float totalStrength = hull.GetTotalStrength();
				BaseHullTotalStrengthField.SetValue(hull, totalStrength - component.accumulatedRamPenalty);
			}
		}
	}
}
