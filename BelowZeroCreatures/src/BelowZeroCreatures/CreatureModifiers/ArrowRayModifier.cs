using BelowZeroCreatures.CreatureModifiers.System;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

public class ArrowRayModifier : BzCreatureModifier
{
	public override string[] ClassIds => new string[1] { "ArrowRay" };

	protected override string HoldAnimationParam => "boomerang";

	protected override void ModifyPrefab(GameObject prefab)
	{
		Transform val = prefab.transform.Find("model_FP");
		val.localPosition = new Vector3(0f, -0.01f, -0.02f);
		val.localEulerAngles = new Vector3(300f, 334.2f, 180f);
	}
}
