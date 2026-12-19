using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(1f, 14f, new string[] { "sfx_creature_seamonkey_gimme_01", "sfx_creature_seamonkey_gimme_02", "sfx_creature_seamonkey_gimme_03" })]
[RequestBzSounds(1f, 12f, new string[] { "sfx_creature_seamonkey_flinch_01" })]
public class SeaMonkeyModifier : BzCreatureModifier
{
	private const string GimmeSound1 = "sfx_creature_seamonkey_gimme_01";

	private const string GimmeSound2 = "sfx_creature_seamonkey_gimme_02";

	private const string GimmeSound3 = "sfx_creature_seamonkey_gimme_03";

	private const string Flinch1 = "sfx_creature_seamonkey_flinch_01";

	public override string[] ClassIds => new string[1] { "SeaMonkey" };

	protected override void ModifyPrefab(GameObject prefab)
	{
		BzCreatureVoice.StartApplyingToCreature(prefab, null, 17f, 27f, "sfx_creature_seamonkey_gimme_01", "sfx_creature_seamonkey_gimme_02", "sfx_creature_seamonkey_gimme_03").CompleteAndApply();
		prefab.AddComponent<SoundOnDamage>().sound = BzCreaturesAudio.GetBzCreatureFmodAsset("sfx_creature_seamonkey_flinch_01");
	}
}
