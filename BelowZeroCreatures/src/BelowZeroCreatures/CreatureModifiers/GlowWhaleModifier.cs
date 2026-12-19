using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(5f, 120f, new string[] { "sfx_creature_glowwhale_call_01", "sfx_creature_glowwhale_call_02", "sfx_creature_glowwhale_call_03", "sfx_creature_glowwhale_call_04", "sfx_creature_glowwhale_call_05" })]
public class GlowWhaleModifier : BzCreatureModifier
{
	private const string Call1 = "sfx_creature_glowwhale_call_01";

	private const string Call2 = "sfx_creature_glowwhale_call_02";

	private const string Call3 = "sfx_creature_glowwhale_call_03";

	private const string Call4 = "sfx_creature_glowwhale_call_04";

	private const string Call5 = "sfx_creature_glowwhale_call_05";

	public override string[] ClassIds => new string[1] { "GlowWhale" };

	protected override void ModifyPrefab(GameObject prefab)
	{
		BzCreatureVoice.StartApplyingToCreature(prefab, "call", 13f, 22f, "sfx_creature_glowwhale_call_01", "sfx_creature_glowwhale_call_02", "sfx_creature_glowwhale_call_03", "sfx_creature_glowwhale_call_04", "sfx_creature_glowwhale_call_05").WithCallAnimationMatchingSoundIndex().CompleteAndApply();
	}
}
