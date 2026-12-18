using HarmonyLib;
using ImprovedGravTrap.Monobehaviours;
using UnityEngine;

namespace ImprovedGravTrap.Patches;

[HarmonyPatch(typeof(Gravsphere))]
internal static class ObjectType_Patches
{
	[HarmonyPatch("Start")]
	[HarmonyPostfix]
	private static void Start_Postfix(Gravsphere __instance)
	{
		Radical.EnsureComponent<GravTrapObjectsType>(__instance.gameObject);
	}

	[HarmonyPatch("AddAttractable")]
	[HarmonyPostfix]
	private static void Gravsphere_AddAttractable_Postfix(Gravsphere __instance, Rigidbody r)
	{
		GravTrapObjectsType component = __instance.GetComponent<GravTrapObjectsType>();
		if (component != null)
		{
			component.HandleAttracted(r.gameObject, true);
		}
	}

	[HarmonyPatch(typeof(Gravsphere), "DestroyEffect")]
	[HarmonyPostfix]
	private static void Gravsphere_DestroyEffect_Postfix(Gravsphere __instance, int index)
	{
		Rigidbody val = GameAccess.AttractableList(__instance)[index];
		if (val != null)
		{
			GravTrapObjectsType component = __instance.GetComponent<GravTrapObjectsType>();
			if (component != null)
			{
				component.HandleAttracted(val.gameObject, false);
			}
		}
	}

	[HarmonyPatch(typeof(Gravsphere), "IsValidTarget")]
	[HarmonyPostfix]
	private static void Gravsphere_IsValidTarget_Prefix(Gravsphere __instance, GameObject obj, ref bool __result)
	{
		if (__instance.GetComponent<EnhancedGravSphere>() != null)
		{
			GravTrapObjectsType component = __instance.GetComponent<GravTrapObjectsType>();
			if (component != null)
			{
				__result = component.IsValidTarget(obj);
			}
		}
	}
}
