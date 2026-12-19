using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

public class RockPuncherModifier : BzCreatureModifier
{
	public override string[] ClassIds => new string[1] { "RockPuncher" };

	protected override void ModifyPrefab(GameObject prefab)
	{
		Animator componentInChildren = prefab.GetComponentInChildren<Animator>();
		AnimateByVelocity val = prefab.AddComponent<AnimateByVelocity>();
		val.levelOfDetail = prefab.GetComponent<BehaviourLOD>();
		val.rootGameObject = prefab;
		val.animator = componentInChildren;
		val.animationMoveMaxSpeed = 1.5f;
		RockPuncherAnimations rockPuncherAnimations = prefab.AddComponent<RockPuncherAnimations>();
		rockPuncherAnimations.animator = componentInChildren;
		rockPuncherAnimations.tracker = prefab.GetComponent<OnSurfaceTracker>();
	}
}
