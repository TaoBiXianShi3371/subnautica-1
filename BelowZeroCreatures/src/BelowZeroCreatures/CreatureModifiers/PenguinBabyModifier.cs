using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds("babypenguin_flinches", 1f, 14f, new string[] { "sfx_creature_babypenguin_flinch_swim_01", "sfx_creature_babypenguin_flinch_swim_02", "sfx_creature_babypenguin_flinch_swim_03", "sfx_creature_babypenguin_flinch_swim_04" })]
[RequestBzSounds(1f, 10f, new string[] { "sfx_creature_babypenguin_shudder_01", "sfx_creature_babypenguin_shudder_02", "sfx_creature_babypenguin_shudder_03", "sfx_creature_babypenguin_call_01", "sfx_creature_babypenguin_call_02" })]
public class PenguinBabyModifier : BzCreatureModifier
{
	private const string FlinchEvent = "babypenguin_flinches";

	private const string Flinch1 = "sfx_creature_babypenguin_flinch_swim_01";

	private const string Flinch2 = "sfx_creature_babypenguin_flinch_swim_02";

	private const string Flinch3 = "sfx_creature_babypenguin_flinch_swim_03";

	private const string Flinch4 = "sfx_creature_babypenguin_flinch_swim_04";

	private const string Shudder1 = "sfx_creature_babypenguin_shudder_01";

	private const string Shudder2 = "sfx_creature_babypenguin_shudder_02";

	private const string Shudder3 = "sfx_creature_babypenguin_shudder_03";

	private const string Call1 = "sfx_creature_babypenguin_call_01";

	private const string Call2 = "sfx_creature_babypenguin_call_02";

	public override string[] ClassIds => new string[1] { "PenguinBaby" };

	protected override string HoldAnimationParam => "beacon";

	protected override void ModifyPrefab(GameObject prefab)
	{
		Transform val = prefab.transform.Find("model_fp");
		val.localPosition = new Vector3(0f, -0.118f, -0.1f);
		val.localEulerAngles = new Vector3(17f, 0f, 0f);
		prefab.AddComponent<SoundOnDamage>().sound = BzCreaturesAudio.GetBzCreatureFmodAsset("babypenguin_flinches");
		BzCreatureVoice.StartApplyingToCreature(prefab, null, 16f, 19f, "sfx_creature_babypenguin_shudder_01", "sfx_creature_babypenguin_shudder_02", "sfx_creature_babypenguin_shudder_03", "sfx_creature_babypenguin_call_01", "sfx_creature_babypenguin_call_02").CompleteAndApply();
	}
}
