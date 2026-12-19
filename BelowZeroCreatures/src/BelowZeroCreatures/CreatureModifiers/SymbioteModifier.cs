using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds("symbiote_bites", 1f, 9f, new string[] { "sfx_creature_symbiote_bite_01" })]
public class SymbioteModifier : BzCreatureModifier
{
	private const string BiteEvent = "symbiote_bites";

	private const string Bite1 = "sfx_creature_symbiote_bite_01";

	public override string[] ClassIds => new string[1] { "Symbiote" };

	protected override string HoldAnimationParam => "spadefish";

	protected override void ModifyPrefab(GameObject prefab)
	{
		Transform val = prefab.transform.Find("Symbiote_Fish_view");
		val.localPosition = new Vector3(0.23f, -0.025f, 0.322f);
		val.localEulerAngles = new Vector3(358.9f, 154.1f, 1.654f);
		AddMeleeAttackSound(prefab, BzCreaturesAudio.GetBzCreatureFmodAsset("symbiote_bites"), 1f);
	}
}
