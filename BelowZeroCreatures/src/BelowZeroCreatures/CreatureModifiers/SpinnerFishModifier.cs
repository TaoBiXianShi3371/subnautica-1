using BelowZeroCreatures.CreatureModifiers.System;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

public class SpinnerFishModifier : BzCreatureModifier
{
	public override string[] ClassIds => new string[1] { "SpinnerFish" };

	protected override string HoldAnimationParam => "peeper";

	protected override void ModifyPrefab(GameObject prefab)
	{
		Transform val = prefab.transform.Find("Spinner_holding_anim");
		val.localPosition = new Vector3(-0.025f, -0.01f, -0.02f);
		val.localEulerAngles = new Vector3(34.28f, 197.1f, 197.1f);
	}
}
