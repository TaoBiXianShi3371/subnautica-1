using System;
using HarmonyLib;
using UnityEngine;

namespace BuildingTweaks.Patches;

[HarmonyPatch(typeof(Constructable), "Start")]
public static class Constructable_Start_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Constructable __instance)
	{
		try
		{
			if (__instance == null)
			{
				return;
			}

			Rigidbody rigidbody;
			if (!__instance.TryGetComponent(out rigidbody))
			{
				return;
			}

			if (__instance.GetComponentInParent<Vehicle>() != null || __instance.GetComponentInParent<Creature>() != null)
			{
				rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
			}
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Constructable_Start_Patch", ex);
		}
	}
}
