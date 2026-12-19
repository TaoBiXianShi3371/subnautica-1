using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

public class SmallVentGardenModifier : BzCreatureModifier
{
	public override string[] ClassIds => new string[1] { "SmallVentGarden" };

	protected override void ModifyPrefab(GameObject prefab)
	{
		SmallVentGardenMotion smallVentGardenMotion = prefab.AddComponent<SmallVentGardenMotion>();
		smallVentGardenMotion.swimBehaviour = prefab.GetComponent<SwimBehaviour>();
	}
}
