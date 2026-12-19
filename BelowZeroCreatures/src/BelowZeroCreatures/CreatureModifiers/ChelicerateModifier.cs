using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(8f, 160f, new string[] { "sfx_creature_chelicerate_callout_01", "sfx_creature_chelicerate_callout_02", "sfx_creature_chelicerate_callout_03", "sfx_creature_chelicerate_callout_04", "sfx_creature_chelicerate_callout_05" })]
[RequestBzSounds(3f, 23f, new string[] { "sfx_creature_chelicerate_swim_slow_01", "sfx_creature_chelicerate_swim_slow_02", "sfx_creature_chelicerate_swim_slow_03", "sfx_creature_chelicerate_swim_slow_04", "sfx_creature_chelicerate_swim_slow_05" })]
[RequestBzSounds("chelicerate_bites", 4f, 23f, new string[] { "sfx_creature_chelicerate_bite_01", "sfx_creature_chelicerate_bite_02", "sfx_creature_chelicerate_bite_03" })]
[RequestBzSounds("chelicerate_attacking", 8f, 50f, new string[] { "sfx_creature_chelicerate_chase_os_01", "sfx_creature_chelicerate_chase_os_02", "sfx_creature_chelicerate_chase_os_03", "sfx_creature_chelicerate_chase_os_04", "sfx_creature_chelicerate_chase_os_05" })]
[RequestBzSounds(8f, 50f, new string[] { "sfx_creature_chelicerate_chase_loop_01" })]
public class ChelicerateModifier : BzCreatureModifier
{
	private const string RoarSound1 = "sfx_creature_chelicerate_callout_01";

	private const string RoarSound2 = "sfx_creature_chelicerate_callout_02";

	private const string RoarSound3 = "sfx_creature_chelicerate_callout_03";

	private const string RoarSound4 = "sfx_creature_chelicerate_callout_04";

	private const string RoarSound5 = "sfx_creature_chelicerate_callout_05";

	private const string Swim1 = "sfx_creature_chelicerate_swim_slow_01";

	private const string Swim2 = "sfx_creature_chelicerate_swim_slow_02";

	private const string Swim3 = "sfx_creature_chelicerate_swim_slow_03";

	private const string Swim4 = "sfx_creature_chelicerate_swim_slow_04";

	private const string Swim5 = "sfx_creature_chelicerate_swim_slow_05";

	private const string BiteEvent = "chelicerate_bites";

	private const string Bite1 = "sfx_creature_chelicerate_bite_01";

	private const string Bite2 = "sfx_creature_chelicerate_bite_02";

	private const string Bite3 = "sfx_creature_chelicerate_bite_03";

	private const string AttackingStart = "sfx_creature_chelicerate_chase_loop_01";

	private const string AttackingEvent = "chelicerate_attacking";

	private const string Attacking1 = "sfx_creature_chelicerate_chase_os_01";

	private const string Attacking2 = "sfx_creature_chelicerate_chase_os_02";

	private const string Attacking3 = "sfx_creature_chelicerate_chase_os_03";

	private const string Attacking4 = "sfx_creature_chelicerate_chase_os_04";

	private const string Attacking5 = "sfx_creature_chelicerate_chase_os_05";

	public override string[] ClassIds => new string[1] { "Chelicerate" };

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
		Transform val2 = prefab.transform.Find("Shark_Chelicerata_anim/chelicerate_skele/root_skele/head_skele");
		BzCreatureVoice.StartApplyingToCreature(prefab, "roar", 13f, 18f, "sfx_creature_chelicerate_callout_01", "sfx_creature_chelicerate_callout_02", "sfx_creature_chelicerate_callout_03", "sfx_creature_chelicerate_callout_04", "sfx_creature_chelicerate_callout_05").WithChildEmitterTransform(val2).CompleteAndApply();
		BzSwimSound.ApplyToCreature(prefab, 1.5f, "sfx_creature_chelicerate_swim_slow_01", "sfx_creature_chelicerate_swim_slow_02", "sfx_creature_chelicerate_swim_slow_03", "sfx_creature_chelicerate_swim_slow_04", "sfx_creature_chelicerate_swim_slow_05");
		AddMeleeAttackSound(prefab, BzCreaturesAudio.GetBzCreatureFmodAsset("chelicerate_bites"), 3f, val2);
		LoopingAttackSound.ApplyToCreature(prefab, 0.5f, "sfx_creature_chelicerate_chase_loop_01", "chelicerate_attacking", val2);
	}
}
