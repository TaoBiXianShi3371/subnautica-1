using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace ShadowStalkerLeviathanMod;

[HarmonyPatch(typeof(StasisSphere))]
public static class StasisSphere_ShadowStalker_Patch
{
	[HarmonyPrefix]
	[HarmonyPatch("Freeze")]
	public static bool Freeze_Prefix(StasisSphere __instance, Collider other, ref Rigidbody target, List<Rigidbody> ___targets, ref bool __result)
	{
		if ((Object)(object)other == (Object)null)
		{
			return true;
		}
		ShadowStalkerAI componentInParent = ((Component)other).GetComponentInParent<ShadowStalkerAI>();
		if ((Object)(object)componentInParent == (Object)null)
		{
			return true;
		}
		target = ((Component)componentInParent).GetComponent<Rigidbody>();
		if ((Object)(object)target == (Object)null)
		{
			__result = false;
			return false;
		}
		if (___targets != null && ___targets.Contains(target))
		{
			componentInParent.RegisterStasisSphere(__instance);
			__result = true;
			return false;
		}
		target.isKinematic = true;
		target.interpolation = (RigidbodyInterpolation)0;
		___targets?.Add(target);
		if ((Object)(object)__instance.vfxFreeze != (Object)null)
		{
			GameObject vfxFreeze = __instance.vfxFreeze;
			Bounds bounds = other.bounds;
			Utils.PlayOneShotPS(vfxFreeze, (bounds).center, Quaternion.identity, (Transform)null);
		}
		if ((Object)(object)__instance.soundEnter != (Object)null)
		{
			FMODUWE.PlayOneShot(__instance.soundEnter, ((Component)__instance).transform.position, 1f);
		}
		componentInParent.RegisterStasisSphere(__instance);
		((Component)target).SendMessage("OnFreezeByStasisSphere", (SendMessageOptions)1);
		__result = true;
		return false;
	}

	[HarmonyPrefix]
	[HarmonyPatch("Unfreeze")]
	public static bool Unfreeze_Prefix(StasisSphere __instance, Rigidbody target)
	{
		if ((Object)(object)target == (Object)null)
		{
			return true;
		}
		ShadowStalkerAI component = ((Component)target).GetComponent<ShadowStalkerAI>();
		if ((Object)(object)component == (Object)null)
		{
			return true;
		}
		if ((Object)(object)__instance.vfxUnfreeze != (Object)null)
		{
			Utils.PlayOneShotPS(__instance.vfxUnfreeze, ((Component)target).transform.position, Quaternion.identity, (Transform)null);
		}
		target.isKinematic = true;
		target.interpolation = (RigidbodyInterpolation)0;
		target.velocity = Vector3.zero;
		target.angularVelocity = Vector3.zero;
		component.UnregisterStasisSphere(__instance);
		((Component)target).SendMessage("OnUnfreezeByStasisSphere", (SendMessageOptions)1);
		return false;
	}
}
