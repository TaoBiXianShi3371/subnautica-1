using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds("penguin_flinches", 3f, 17f, new string[] { "sfx_creature_penguin_flinch_sea_01", "sfx_creature_penguin_flinch_sea_02", "sfx_creature_penguin_flinch_sea_03" })]
public class PenguinModifier : BzCreatureModifier
{
	private const string FlinchEvent = "penguin_flinches";

	private const string Flinch1 = "sfx_creature_penguin_flinch_sea_01";

	private const string Flinch2 = "sfx_creature_penguin_flinch_sea_02";

	private const string Flinch3 = "sfx_creature_penguin_flinch_sea_03";

	public override string[] ClassIds => new string[1] { "Penguin" };

	protected override void ModifyPrefab(GameObject prefab)
	{
		Animator componentInChildren = prefab.GetComponentInChildren<Animator>();
		prefab.AddComponent<SetAnimationOverrideOnStart>().SetUpBoolValue(componentInChildren, "on_surface", val: false);
		prefab.AddComponent<SetAnimationOverrideOnStart>().SetUpBoolValue(componentInChildren, "in_water", val: true);
		prefab.GetComponentInChildren<AnimateByVelocity>().animationMoveMaxSpeed = 2.5f;
		PlayRandomTriggerAnimations playRandomTriggerAnimations = prefab.AddComponent<PlayRandomTriggerAnimations>();
		playRandomTriggerAnimations.animator = componentInChildren;
		playRandomTriggerAnimations.minInterval = 3f;
		playRandomTriggerAnimations.maxInterval = 9f;
		playRandomTriggerAnimations.triggerNames = new string[3] { "seal_check", "swim_idle", "barrell_roll" };
		GameObject gameObject = ((Component)prefab.transform.Find("collisions")).gameObject;
		SphereCollider[] components = gameObject.GetComponents<SphereCollider>();
		((Collider)components[0]).enabled = false;
		((Collider)components[1]).enabled = true;
		prefab.AddComponent<SoundOnDamage>().sound = BzCreaturesAudio.GetBzCreatureFmodAsset("penguin_flinches");
	}
}
