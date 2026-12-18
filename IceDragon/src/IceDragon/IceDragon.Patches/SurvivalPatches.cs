using HarmonyLib;
using IceDragon.MonoBehaviours;
using IceDragon.Registration.Prefabs;
using UnityEngine;

namespace IceDragon.Patches;

[HarmonyPatch(typeof(Survival))]
public class SurvivalPatches
{
	[HarmonyPatch("Eat")]
	[HarmonyPostfix]
	private static void Eat_PostFix(GameObject useObj)
	{
		if (useObj == null)
		{
			return;
		}
		if (useObj.TryGetComponent<Plantable>(out Plantable plantable) && plantable.plantTechType == IceFruitTree.TechType)
		{
			Player.main.liveMixin.TakeDamage(1f, useObj.transform.position, DamageType.Cold, null);
		}
		else if (useObj.TryGetComponent<FrozenBrineItem>(out FrozenBrineItem frozenBrineItem))
		{
			Player.main.liveMixin.AddHealth(frozenBrineItem.health);
		}
	}
}
