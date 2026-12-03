using HarmonyLib;
using HullReinforcementFix.Craftables;
using UnityEngine;

namespace HullReinforcementFix.Patches;

/// <summary>
/// Collision damage mirrors a fraction of the impact onto the vehicle, and the module effect is expressed by
/// lowering that fraction. It used to be written when a module was equipped, which made the result depend on
/// the equip order (and left stale values behind when the vehicle was rebuilt from a save). Recomputing it
/// right before the collision is resolved is order-independent: the strongest installed mark wins, and vanilla
/// still governs the plain Mk 1 case.
/// </summary>
[HarmonyPatch(typeof(DealDamageOnImpact), "OnCollisionEnter")]
internal static class DealDamageOnImpactPatch
{
	/// <summary>Vanilla value when no module is installed.</summary>
	private const float DefaultSelfDamageFraction = 0.5f;

	private static bool loggedFirstCollision;

	[HarmonyPrefix]
	private static void Prefix(DealDamageOnImpact __instance)
	{
		var vehicle = __instance.GetComponent<Vehicle>();
		if (vehicle == null)
		{
			return;
		}

		int mk1 = vehicle.modules.GetCount(TechType.VehicleArmorPlating);
		int mk2 = vehicle.modules.GetCount(UpgradedHullReinforcement.Mk2TechType);
		int mk3 = vehicle.modules.GetCount(UpgradedHullReinforcement.Mk3TechType);

		float fraction = DefaultSelfDamageFraction;

		// Vanilla's own Mk 1 curve: 50% of the impact, halved per additional plate.
		if (mk1 > 0)
		{
			fraction = 0.5f * Mathf.Pow(0.5f, mk1);
		}

		if (mk2 > 0)
		{
			fraction = Mathf.Min(fraction, 0.4f * Mathf.Pow(0.55f, mk2));
		}

		if (mk3 > 0)
		{
			fraction = Mathf.Min(fraction, 0.3f * Mathf.Pow(0.3f, mk3));
		}

		// One unconditional line per session so a wrong value can be diagnosed without touching the config.
		if (!loggedFirstCollision)
		{
			loggedFirstCollision = true;
			MainPlugin.Log.LogInfo(
				$"First collision: self damage fraction {__instance.mirroredSelfDamageFraction:F4} -> {fraction:F4} " +
				$"(Mk1={mk1}, Mk2={mk2}, Mk3={mk3}).");
		}
		else if (MainPlugin.WriteLogs.Value)
		{
			MainPlugin.Log.LogInfo(
				$"Collision self damage fraction {__instance.mirroredSelfDamageFraction:F4} -> {fraction:F4} " +
				$"(Mk1={mk1}, Mk2={mk2}, Mk3={mk3}).");
		}

		__instance.mirroredSelfDamageFraction = fraction;
	}
}
