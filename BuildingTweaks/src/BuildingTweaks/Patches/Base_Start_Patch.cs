using System;
using HarmonyLib;
using UnityEngine;

namespace BuildingTweaks.Patches;

[HarmonyPatch(typeof(Base), "Start")]
public static class Base_Start_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Base __instance)
	{
		try
		{
			if (__instance == null)
			{
				return;
			}

			if (GameAccess.BaseWaitingForWorld(__instance))
			{
				__instance.RebuildGeometry();
			}

			Rigidbody rigidbody;
			if (!__instance.TryGetComponent(out rigidbody))
			{
				return;
			}

			if (__instance.GetComponentInParent<Vehicle>() != null
				|| __instance.GetComponentInParent<Creature>() != null
				|| __instance.GetComponentInParent<SubRoot>() != null)
			{
				rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
			}
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Base_Start_Patch", ex);
		}
	}
}
