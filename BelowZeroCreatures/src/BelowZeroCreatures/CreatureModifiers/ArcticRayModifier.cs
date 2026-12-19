using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(1f, 20f, new string[] { "sfx_creature_arcticray_idle_01", "sfx_creature_arcticray_idle_02", "sfx_creature_arcticray_idle_03", "sfx_creature_arcticray_idle_04" })]
[RequestBzSounds(1f, 10f, new string[] { "sfx_creature_arcticray_flinch_01" })]
public class ArcticRayModifier : BzCreatureModifier
{
	private const string Idle1 = "sfx_creature_arcticray_idle_01";

	private const string Idle2 = "sfx_creature_arcticray_idle_02";

	private const string Idle3 = "sfx_creature_arcticray_idle_03";

	private const string Idle4 = "sfx_creature_arcticray_idle_04";

	private const string FlinchSound = "sfx_creature_arcticray_flinch_01";

	public override string[] ClassIds => new string[1] { "ArcticRay" };

	protected override void ModifyPrefab(GameObject prefab)
	{
		PlayRandomTriggerAnimations playRandomTriggerAnimations = prefab.AddComponent<PlayRandomTriggerAnimations>();
		playRandomTriggerAnimations.animator = prefab.GetComponentInChildren<Animator>();
		playRandomTriggerAnimations.minInterval = 14f;
		playRandomTriggerAnimations.maxInterval = 20f;
		playRandomTriggerAnimations.triggerNames = new string[1] { "twist" };
		BzCreatureVoice.StartApplyingToCreature(prefab, null, 20f, 33f, "sfx_creature_arcticray_idle_01", "sfx_creature_arcticray_idle_02", "sfx_creature_arcticray_idle_03", "sfx_creature_arcticray_idle_04").CompleteAndApply();
		prefab.AddComponent<SoundOnDamage>().sound = BzCreaturesAudio.GetBzCreatureFmodAsset("sfx_creature_arcticray_flinch_01");
	}
}
