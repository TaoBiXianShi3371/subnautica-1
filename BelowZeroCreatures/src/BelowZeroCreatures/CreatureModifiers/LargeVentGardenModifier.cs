using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

public class LargeVentGardenModifier : BzCreatureModifier
{
	public override string[] ClassIds => new string[1] { "LargeVentGarden" };

	protected override void ModifyPrefab(GameObject prefab)
	{
		LargeVentGardenAnimations largeVentGardenAnimations = prefab.AddComponent<LargeVentGardenAnimations>();
		largeVentGardenAnimations.animator = prefab.GetComponentInChildren<Animator>();
	}
}
