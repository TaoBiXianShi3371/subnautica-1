using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using Nautilus.Utility;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

public class TitanHolefishModifier : BzCreatureModifier
{
	public override string[] ClassIds => new string[1] { "TitanHolefish" };

	protected override void ModifyPrefab(GameObject prefab)
	{
		Transform val = prefab.transform.Find("Collisions/AirSack");
		TitanHolefishOxygenHandTarget titanHolefishOxygenHandTarget = ((Component)val).gameObject.AddComponent<TitanHolefishOxygenHandTarget>();
		titanHolefishOxygenHandTarget.liveMixin = prefab.GetComponent<LiveMixin>();
		titanHolefishOxygenHandTarget.sound = AudioUtils.GetFmodAsset("event:/env/bubble_pop_player", (string)null);
		AvoidObstacles component = prefab.GetComponent<AvoidObstacles>();
		component.avoidTerrainOnly = true;
		component.avoidanceDistance = 12f;
		component.scanDistance = 12f;
	}
}
