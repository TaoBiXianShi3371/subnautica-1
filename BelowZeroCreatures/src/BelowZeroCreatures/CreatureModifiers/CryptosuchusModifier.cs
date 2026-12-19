using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(2f, 44f, new string[] { "sfx_creature_hiddencroc_callout_01", "sfx_creature_hiddencroc_callout_02", "sfx_creature_hiddencroc_callout_03", "sfx_creature_hiddencroc_callout_04", "sfx_creature_hiddencroc_callout_05" })]
[RequestBzSounds("cryptosuchus_bites", 3f, 16f, new string[] { "sfx_creature_hiddencroc_bite_01", "sfx_creature_hiddencroc_bite_02", "sfx_creature_hiddencroc_bite_03" })]
[RequestBzSounds("cryptosuchus_flinch", 2f, 22f, new string[] { "sfx_creature_hiddencroc_flinch_01", "sfx_creature_hiddencroc_flinch_02", "sfx_creature_hiddencroc_flinch_03", "sfx_creature_hiddencroc_flinch_04" })]
public class CryptosuchusModifier : BzCreatureModifier
{
	private const string RoarSound1 = "sfx_creature_hiddencroc_callout_01";

	private const string RoarSound2 = "sfx_creature_hiddencroc_callout_02";

	private const string RoarSound3 = "sfx_creature_hiddencroc_callout_03";

	private const string RoarSound4 = "sfx_creature_hiddencroc_callout_04";

	private const string RoarSound5 = "sfx_creature_hiddencroc_callout_05";

	private const string BiteEvent = "cryptosuchus_bites";

	private const string Bite1 = "sfx_creature_hiddencroc_bite_01";

	private const string Bite2 = "sfx_creature_hiddencroc_bite_02";

	private const string Bite3 = "sfx_creature_hiddencroc_bite_03";

	private const string FlinchEvent = "cryptosuchus_flinch";

	private const string Flinch1 = "sfx_creature_hiddencroc_flinch_01";

	private const string Flinch2 = "sfx_creature_hiddencroc_flinch_02";

	private const string Flinch3 = "sfx_creature_hiddencroc_flinch_03";

	private const string Flinch4 = "sfx_creature_hiddencroc_flinch_04";

	public override string[] ClassIds => new string[1] { "Cryptosuchus" };

	protected override void ModifyPrefab(GameObject prefab)
	{
		BzCreatureVoice.StartApplyingToCreature(prefab, "call", 15f, 21f, "sfx_creature_hiddencroc_callout_01", "sfx_creature_hiddencroc_callout_02", "sfx_creature_hiddencroc_callout_03", "sfx_creature_hiddencroc_callout_04", "sfx_creature_hiddencroc_callout_05").WithCallAnimationMatchingSoundIndex().CompleteAndApply();
		AddMeleeAttackSound(prefab, BzCreaturesAudio.GetBzCreatureFmodAsset("cryptosuchus_bites"), 3f);
		prefab.AddComponent<SoundOnDamage>().sound = BzCreaturesAudio.GetBzCreatureFmodAsset("cryptosuchus_flinch");
	}
}
