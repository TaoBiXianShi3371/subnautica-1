using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(1f, 14f, new string[] { "sfx_creature_seamonkeybaby_flinch_01" })]
public class SeaMonkeyBabyModifier : BzCreatureModifier
{
	private const string Flinch1 = "sfx_creature_seamonkeybaby_flinch_01";

	public override string[] ClassIds => new string[1] { "SeaMonkeyBaby" };

	protected override string HoldAnimationParam => "beacon";

	protected override void ModifyPrefab(GameObject prefab)
	{
		Transform val = prefab.transform.Find("modelFP");
		val.localPosition = new Vector3(0f, 0f, 0.12f);
		val.localEulerAngles = new Vector3(15f, 0f, 0f);
		prefab.AddComponent<SoundOnDamage>().sound = BzCreaturesAudio.GetBzCreatureFmodAsset("sfx_creature_seamonkeybaby_flinch_01");
	}
}
