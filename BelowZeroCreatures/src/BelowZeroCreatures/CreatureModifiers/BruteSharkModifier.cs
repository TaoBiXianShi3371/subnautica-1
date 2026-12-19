using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(2f, 24f, new string[] { "sfx_creature_bruteshark_callout_01", "sfx_creature_bruteshark_callout_02", "sfx_creature_bruteshark_callout_03", "sfx_creature_bruteshark_callout_04", "sfx_creature_bruteshark_callout_05" })]
[RequestBzSounds("bruteshark_bites", 2f, 15f, new string[] { "sfx_creature_bruteshark_bite_01" })]
public class BruteSharkModifier : BzCreatureModifier
{
	private const string RoarSound1 = "sfx_creature_bruteshark_callout_01";

	private const string RoarSound2 = "sfx_creature_bruteshark_callout_02";

	private const string RoarSound3 = "sfx_creature_bruteshark_callout_03";

	private const string RoarSound4 = "sfx_creature_bruteshark_callout_04";

	private const string RoarSound5 = "sfx_creature_bruteshark_callout_05";

	private const string BiteEvent = "bruteshark_bites";

	private const string Bite1 = "sfx_creature_bruteshark_bite_01";

	public override string[] ClassIds => new string[1] { "BruteShark" };

	protected override void ModifyPrefab(GameObject prefab)
	{
		BzCreatureVoice.StartApplyingToCreature(prefab, "roar", 16f, 22f, "sfx_creature_bruteshark_callout_01", "sfx_creature_bruteshark_callout_02", "sfx_creature_bruteshark_callout_03", "sfx_creature_bruteshark_callout_04", "sfx_creature_bruteshark_callout_05").CompleteAndApply();
		AddMeleeAttackSound(prefab, BzCreaturesAudio.GetBzCreatureFmodAsset("bruteshark_bites"), 3f);
	}
}
