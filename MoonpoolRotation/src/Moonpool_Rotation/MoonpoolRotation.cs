using System.Runtime.CompilerServices;
using DG.Tweening;
using HarmonyLib;
using UnityEngine;

namespace Ungeziefi.Moonpool_Rotation;

[HarmonyPatch]
public class MoonpoolRotation
{
	private static bool isRotatingAny;

	private static Tween currentTween;

	private static readonly AccessTools.FieldRef<VehicleDockingBay, Vehicle> InterpolatingVehicleField =
		AccessTools.FieldRefAccess<VehicleDockingBay, Vehicle>("interpolatingVehicle");

	private static readonly ConditionalWeakTable<VehicleDockingBay, Transform> animCache = new ConditionalWeakTable<VehicleDockingBay, Transform>();

	[HarmonyPatch(typeof(VehicleDockingBay), "LateUpdate")]
	[HarmonyPrefix]
	public static bool VehicleDockingBay_LateUpdate(VehicleDockingBay __instance)
	{
		Config config = Main.Config;
		if (!config.EnableFeature)
		{
			return true;
		}

		if (isRotatingAny)
		{
			// Recover if DOTween dropped the tween without firing OnComplete/OnKill (target destroyed, safe mode).
			if (currentTween != null && currentTween.IsActive())
			{
				return true;
			}

			isRotatingAny = false;
		}

		Vehicle interpolatingVehicle = InterpolatingVehicleField(__instance);
		if (interpolatingVehicle == null)
		{
			return true;
		}

		if (!animCache.TryGetValue(__instance, out Transform moonpoolAnim))
		{
			Transform parent = __instance.transform.parent;
			moonpoolAnim = parent != null ? parent.Find("moon_pool_anim") : null;
			if (moonpoolAnim == null)
			{
				// ConditionalWeakTable rejects null values; skip instead of throwing every frame.
				return true;
			}

			animCache.Add(__instance, moonpoolAnim);
		}

		if (moonpoolAnim == null)
		{
			return true;
		}

		if (config.UseAdvancedRotation)
		{
			return !Rotate(moonpoolAnim, interpolatingVehicle.transform, isAdvanced: true);
		}

		if (Vector3.Dot(interpolatingVehicle.transform.right, moonpoolAnim.right) < 0f)
		{
			return !Rotate(moonpoolAnim, null, isAdvanced: false);
		}

		return true;
	}

	private static bool Rotate(Transform moonpoolAnim, Transform vehicleTransform, bool isAdvanced)
	{
		Quaternion originalRotation = moonpoolAnim.rotation;
		Vector3 localEulerAngles = moonpoolAnim.localEulerAngles;
		Quaternion targetRotation;
		if (isAdvanced)
		{
			if (vehicleTransform == null)
			{
				return false;
			}

			Vector3 forward = vehicleTransform.forward;
			forward.y = 0f;
			float sqrMagnitude = forward.sqrMagnitude;
			if (sqrMagnitude < 1e-6f)
			{
				// Vertical forward vector has no horizontal direction; LookRotation would log an error.
				return false;
			}

			targetRotation = Quaternion.LookRotation(forward / Mathf.Sqrt(sqrMagnitude), Vector3.up);
		}
		else
		{
			targetRotation = originalRotation * Quaternion.Euler(0f, 180f, 0f);
		}

		float angle = Quaternion.Angle(targetRotation, originalRotation);
		Config config = Main.Config;
		float duration = isAdvanced
			? Mathf.Max(config.MinReturnRotationDuration, Mathf.Lerp(0.2f, config.MaxReturnRotationDuration, Mathf.Clamp01(angle / 180f)))
			: config.MaxReturnRotationDuration;

		moonpoolAnim.rotation = targetRotation;
		isRotatingAny = true;

		currentTween = DOTween.Sequence()
			.AppendInterval(config.WaitBeforeRotation)
			.Append(moonpoolAnim.DOLocalRotate(localEulerAngles, duration).SetEase(Ease.InOutQuad))
			.SetLink(moonpoolAnim.gameObject)
			.OnComplete(ResetRotationState)
			.OnKill(ResetRotationState);
		return true;
	}

	private static void ResetRotationState()
	{
		isRotatingAny = false;
	}
}
