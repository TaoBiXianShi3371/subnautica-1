using System;
using HarmonyLib;
using UnityEngine;

namespace PrawnDrillArmUpgrades;

[HarmonyPatch(typeof(Drillable), "OnDrill")]
internal static class Drillable_OnDrill_Patch
{
	private sealed class DrillSpeedState
	{
		public readonly float[] OriginalHealth;

		public readonly float Divider;

		public DrillSpeedState(float[] originalHealth, float divider)
		{
			OriginalHealth = originalHealth;
			Divider = divider;
		}
	}

	private const float WarningInterval = 1f;

	private const float DrillDamagePerHit = 5f;

	private const string MismatchWarningKey = "pdau.warning.mismatched_drills";

	private const string MismatchWarningFallback = "<color=#ff4444><b>Warning:</b></color> Mismatched drill tiers detected! The mod is not designed to use two drills of different strengths simultaneously. This may lead to unexpected behavior.";

	private static float lastWarningTime = 0f;

	private static readonly System.Collections.Generic.Dictionary<Drillable, int> originalMinYield = new System.Collections.Generic.Dictionary<Drillable, int>();

	private static readonly System.Collections.Generic.Dictionary<Drillable, int> originalMaxYield = new System.Collections.Generic.Dictionary<Drillable, int>();

	private static void Prefix(Drillable __instance, Exosuit exo, out DrillSpeedState __state)
	{
		__state = null;
		if (__instance == null || __instance.health == null || exo == null)
		{
			return;
		}

		int leftTier = GetDrillTier(exo.leftArmType);
		int rightTier = GetDrillTier(exo.rightArmType);
		int tier = ResolveDrillTier(leftTier, rightTier);

		float speedMultiplier = 1f;
		float yieldMultiplier = 1f;
		switch (tier)
		{
		case 2:
			speedMultiplier = Mathf.Max(1f, PrawnDrillArmUpgrades.Mk2SpeedMultiplier.Value);
			yieldMultiplier = 1f + Mathf.Max(0f, PrawnDrillArmUpgrades.Mk2YieldBonusPercent.Value) / 100f;
			break;
		case 3:
			speedMultiplier = PrawnDrillArmUpgrades.Mk3UltraMode50x.Value
				? PrawnDrillArmUpgrades.Mk3UltraDivider
				: Mathf.Max(1f, PrawnDrillArmUpgrades.Mk3SpeedMultiplier.Value);
			yieldMultiplier = 1f + Mathf.Max(0f, PrawnDrillArmUpgrades.Mk3YieldBonusPercent.Value) / 100f;
			break;
		}

		if (speedMultiplier > 1f)
		{
			float[] health = __instance.health;
			float[] original = new float[health.Length];
			Array.Copy(health, original, health.Length);
			for (int i = 0; i < health.Length; i++)
			{
				if (original[i] > 0f)
				{
					health[i] = Mathf.Max(1f, original[i] / speedMultiplier);
				}
			}
			__state = new DrillSpeedState(original, speedMultiplier);
		}

		if (yieldMultiplier > 1f)
		{
			if (!originalMinYield.ContainsKey(__instance))
			{
				originalMinYield[__instance] = __instance.minResourcesToSpawn;
				originalMaxYield[__instance] = __instance.maxResourcesToSpawn;
			}
			int min = originalMinYield[__instance];
			int max = originalMaxYield[__instance];
			int boostedMin = Mathf.Max(1, Mathf.RoundToInt(min * yieldMultiplier));
			int boostedMax = Mathf.Max(boostedMin, Mathf.RoundToInt(max * yieldMultiplier));
			__instance.minResourcesToSpawn = boostedMin;
			__instance.maxResourcesToSpawn = boostedMax;
		}
	}

	private static void Postfix(Drillable __instance, DrillSpeedState __state)
	{
		if (__instance == null)
		{
			return;
		}

		if (__state != null && __instance.health != null)
		{
			float[] health = __instance.health;
			float[] original = __state.OriginalHealth;
			float divider = __state.Divider;
			if (health.Length == original.Length)
			{
				for (int i = 0; i < health.Length; i++)
				{
					float scaled = original[i] > 0f ? Mathf.Max(1f, original[i] / divider) : original[i];
					if (health[i] < scaled)
					{
						health[i] = Mathf.Max(0f, original[i] - DrillDamagePerHit * divider);
					}
					else
					{
						health[i] = original[i];
					}
				}
			}
		}

		if (originalMinYield.TryGetValue(__instance, out int min) && originalMaxYield.TryGetValue(__instance, out int max))
		{
			__instance.minResourcesToSpawn = min;
			__instance.maxResourcesToSpawn = max;
			originalMinYield.Remove(__instance);
			originalMaxYield.Remove(__instance);
		}
	}

	private static int ResolveDrillTier(int leftTier, int rightTier)
	{
		if (leftTier > 0 && rightTier > 0)
		{
			if (leftTier == rightTier)
			{
				return leftTier;
			}
			if (Time.time - lastWarningTime > WarningInterval)
			{
				lastWarningTime = Time.time;
				ErrorMessage.AddMessage(Localization.Translate(MismatchWarningKey, MismatchWarningFallback));
			}
			return 0;
		}
		if (leftTier > 0)
		{
			return leftTier;
		}
		return rightTier > 0 ? rightTier : 0;
	}

	private static int GetDrillTier(TechType tech)
	{
		if (tech == TechType.None)
		{
			return 0;
		}
		if (tech == TechType.ExosuitDrillArmModule)
		{
			return 1;
		}
		if (tech == PrawnDrillArmUpgrades.DrillMk2TechType)
		{
			return 2;
		}
		if (tech == PrawnDrillArmUpgrades.DrillMk3TechType)
		{
			return 3;
		}
		return 0;
	}
}
