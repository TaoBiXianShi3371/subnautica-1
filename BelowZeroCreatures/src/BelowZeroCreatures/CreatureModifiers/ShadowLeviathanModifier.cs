using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(7f, 100f, new string[] { "sfx_creature_shadowleviathan_callout_01", "sfx_creature_shadowleviathan_callout_02", "sfx_creature_shadowleviathan_callout_03", "sfx_creature_shadowleviathan_callout_04", "sfx_creature_shadowleviathan_callout_05" })]
[RequestBzSounds("shadow_leviathan_bites", 5f, 30f, new string[] { "sfx_creature_shadowleviathan_attack_01" })]
[RequestBzSounds(1f, 15f, new string[] { "sfx_creature_shadowleviathan_swimfast_01", "sfx_creature_shadowleviathan_swimfast_02", "sfx_creature_shadowleviathan_swimfast_03", "sfx_creature_shadowleviathan_swimfast_04", "sfx_creature_shadowleviathan_swimfast_05" })]
public class ShadowLeviathanModifier : BzCreatureModifier
{
	private const string Callout1 = "sfx_creature_shadowleviathan_callout_01";

	private const string Callout2 = "sfx_creature_shadowleviathan_callout_02";

	private const string Callout3 = "sfx_creature_shadowleviathan_callout_03";

	private const string Callout4 = "sfx_creature_shadowleviathan_callout_04";

	private const string Callout5 = "sfx_creature_shadowleviathan_callout_05";

	private const string BiteEvent = "shadow_leviathan_bites";

	private const string BiteSound = "sfx_creature_shadowleviathan_attack_01";

	private const string Swim1 = "sfx_creature_shadowleviathan_swimfast_01";

	private const string Swim2 = "sfx_creature_shadowleviathan_swimfast_02";

	private const string Swim3 = "sfx_creature_shadowleviathan_swimfast_03";

	private const string Swim4 = "sfx_creature_shadowleviathan_swimfast_04";

	private const string Swim5 = "sfx_creature_shadowleviathan_swimfast_05";

	public override string[] ClassIds => new string[1] { "ShadowLeviathan" };

	protected override void ModifyPrefab(GameObject prefab)
	{
		AttackCyclops val = prefab.AddComponent<AttackCyclops>();
		val.aggressPerSecond = 0.4f;
		val.attackAggressionThreshold = 0.75f;
		val.attackPause = 3f;
		val.maxDistToLeash = 160f;
		val.swimVelocity = 25f;
		val.swimInterval = 0.8f;
		val.aggressiveToNoise = new CreatureTrait(0f, 0.01f);
		val.lastTarget = Radical.EnsureComponent<LastTarget>(prefab);
		((CreatureAction)val).evaluatePriority = 0.91f;
		GameAccess.SetPriorityMultiplier(val, new AnimationCurve(new Keyframe[2]
		{
			new Keyframe(0f, 1f),
			new Keyframe(1f, 1f)
		}));
		Transform val2 = prefab.transform.Find("Shadow_Leviathan_anim/shadowLevi_skele_jnts/Spine_1/Head/MouthTrigger");
		BzCreatureVoice.StartApplyingToCreature(prefab, "call", 20f, 24f, "sfx_creature_shadowleviathan_callout_01", "sfx_creature_shadowleviathan_callout_02", "sfx_creature_shadowleviathan_callout_03", "sfx_creature_shadowleviathan_callout_04", "sfx_creature_shadowleviathan_callout_05").WithCallAnimationMatchingSoundIndex().WithChildEmitterTransform(val2)
			.CompleteAndApply();
		BzSwimSound.ApplyToCreature(prefab, 1f, "sfx_creature_shadowleviathan_swimfast_01", "sfx_creature_shadowleviathan_swimfast_02", "sfx_creature_shadowleviathan_swimfast_03", "sfx_creature_shadowleviathan_swimfast_04", "sfx_creature_shadowleviathan_swimfast_05");
		AddMeleeAttackSound(prefab, BzCreaturesAudio.GetBzCreatureFmodAsset("shadow_leviathan_bites"), 3f, val2);
	}
}
