using HarmonyLib;
using HullReinforcementFix.Craftables;
using UnityEngine;

namespace HullReinforcementFix.Patches;

/// <summary>
/// Applies the module damage reduction. Vanilla only ever looks at the Mk 1 module (and stacks it in a way
/// that lets the reduction go negative), so the calculation is redone here for all three marks.
/// </summary>
[HarmonyPatch(typeof(DamageSystem), nameof(DamageSystem.CalculateDamage))]
internal static class DamageSystemPatch
{
	[HarmonyPostfix]
	private static void Postfix(GameObject target, DamageType type, ref float __result)
	{
		// Collision damage is handled by DealDamageOnImpact, not by the module stack.
		if (type == DamageType.Collide)
		{
			return;
		}

		var liveMixin = target.GetComponent<LiveMixin>();
		if (liveMixin == null || !liveMixin.TryGetComponent(out Vehicle vehicle))
		{
			return;
		}

		int mk1 = vehicle.modules.GetCount(TechType.VehicleArmorPlating);
		int mk2 = vehicle.modules.GetCount(UpgradedHullReinforcement.Mk2TechType);
		int mk3 = vehicle.modules.GetCount(UpgradedHullReinforcement.Mk3TechType);
		int modules = mk1 + mk2 + mk3;

		if (modules == 0)
		{
			return;
		}

		// Retention = the fraction of the incoming damage that survives one extra module of that mark.
		float retention = 0f;

		if (mk1 > 0)
		{
			retention += Retention(mk1, UpgradedHullReinforcement.Mk1Retention, MainPlugin.Mk1DamageReductionMultiplier.Value);
		}

		if (mk2 > 0)
		{
			retention += Retention(mk2, UpgradedHullReinforcement.Mk2Retention, MainPlugin.Mk2DamageReductionMultiplier.Value);
		}

		if (mk3 > 0)
		{
			retention += Retention(mk3, UpgradedHullReinforcement.Mk3Retention, MainPlugin.Mk3DamageReductionMultiplier.Value);
		}

		float altered = Mathf.Max(__result * (retention / modules), 0f);

		if (MainPlugin.WriteLogs.Value)
		{
			MainPlugin.Log.LogInfo(
				$"Damage {__result} ({type}) -> {altered} with Mk1={mk1}, Mk2={mk2}, Mk3={mk3}.");
		}

		__result = altered;
	}

	private static float Retention(int count, float perModule, float multiplier)
	{
		return Mathf.Max(0f, 1f / multiplier * Mathf.Pow(perModule, count) - UpgradedHullReinforcement.FlatReduction);
	}
}
