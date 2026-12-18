using System;
using HarmonyLib;
using UnityEngine;

namespace BuildingTweaks.Patches;

[HarmonyPatch(typeof(Base), "BuildAccessoryGeometry")]
public static class Base_BuildPillars_Patch
{
	[HarmonyPrefix]
	[HarmonyPriority(Priority.Last)]
	public static void Prefix(Base __instance)
	{
		try
		{
			if (__instance == null || __instance.isGhost)
			{
				return;
			}

			GameObject target = UWE.Utils.GetEntityRoot(__instance.gameObject);
			if (target == null)
			{
				target = __instance.gameObject;
			}

			GameObject finalTarget = null;
			if (target != null)
			{
				Pickupable pickupable = target.GetComponentInParent<Pickupable>();
				if (pickupable != null)
				{
					finalTarget = pickupable.gameObject;
				}
				else
				{
					Creature creature = target.GetComponentInParent<Creature>();
					if (creature != null)
					{
						finalTarget = creature.gameObject;
					}
					else
					{
						Transform parent = target.transform.parent;
						SubRoot subRoot = parent != null ? parent.gameObject.GetComponentInParent<SubRoot>() : null;
						if (subRoot != null)
						{
							if (subRoot.modulesRoot != null)
							{
								finalTarget = subRoot.modulesRoot.gameObject;
							}
						}
						else
						{
							Vehicle vehicle = target.GetComponentInParent<Vehicle>();
							if (vehicle != null && vehicle.modulesRoot != null)
							{
								finalTarget = vehicle.modulesRoot.gameObject;
							}
						}
					}
				}
			}

			if (finalTarget == null)
			{
				return;
			}

			IBaseAccessoryGeometry[] componentsInChildren = __instance.gameObject.GetComponentsInChildren<IBaseAccessoryGeometry>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i] is BaseFoundationPiece foundationPiece)
				{
					foundationPiece.maxPillarHeight = 0f;
				}
			}
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Base_BuildPillars_Patch", ex);
		}
	}
}
