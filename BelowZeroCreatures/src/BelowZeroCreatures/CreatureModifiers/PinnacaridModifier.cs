using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(0.5f, 9f, new string[] { "sfx_creature_pinnacarid_callout_01", "sfx_creature_pinnacarid_callout_02", "sfx_creature_pinnacarid_callout_03", "sfx_creature_pinnacarid_callout_04", "sfx_creature_pinnacarid_callout_05" })]
[RequestBzSounds("pinnacarid_flinch", 0.5f, 8f, new string[] { "sfx_creature_pinnacarid_flinch_swim_01", "sfx_creature_pinnacarid_flinch_swim_02", "sfx_creature_pinnacarid_flinch_swim_03" })]
public class PinnacaridModifier : BzCreatureModifier
{
	private const string Call1 = "sfx_creature_pinnacarid_callout_01";

	private const string Call2 = "sfx_creature_pinnacarid_callout_02";

	private const string Call3 = "sfx_creature_pinnacarid_callout_03";

	private const string Call4 = "sfx_creature_pinnacarid_callout_04";

	private const string Call5 = "sfx_creature_pinnacarid_callout_05";

	private const string FlinchEvent = "pinnacarid_flinch";

	private const string Flinch1 = "sfx_creature_pinnacarid_flinch_swim_01";

	private const string Flinch2 = "sfx_creature_pinnacarid_flinch_swim_02";

	private const string Flinch3 = "sfx_creature_pinnacarid_flinch_swim_03";

	public override string[] ClassIds => new string[1] { "Pinnacarid" };

	protected override void ModifyPrefab(GameObject prefab)
	{
		Animator componentInChildren = prefab.GetComponentInChildren<Animator>();
		PinnacaridAnimations pinnacaridAnimations = prefab.AddComponent<PinnacaridAnimations>();
		pinnacaridAnimations.animator = componentInChildren;
		pinnacaridAnimations.tracker = prefab.GetComponent<OnSurfaceTracker>();
		prefab.AddComponent<FreezeRigidbodyWhenFar>().freezeDist = 43f;
		BzCreatureVoice.StartApplyingToCreature(prefab, "call", 12f, 18f, "sfx_creature_pinnacarid_callout_01", "sfx_creature_pinnacarid_callout_02", "sfx_creature_pinnacarid_callout_03", "sfx_creature_pinnacarid_callout_04", "sfx_creature_pinnacarid_callout_05").WithCallAnimationMatchingSoundIndex().CompleteAndApply();
		prefab.AddComponent<SoundOnDamage>().sound = BzCreaturesAudio.GetBzCreatureFmodAsset("pinnacarid_flinch");
	}
}
