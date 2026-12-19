using BelowZeroCreatures.CreatureModifiers.System;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

public class DiscusFishModifier : BzCreatureModifier
{
	public override string[] ClassIds => new string[1] { "DiscusFish" };

	protected override string HoldAnimationParam => "bladderfish";

	protected override void ModifyPrefab(GameObject prefab)
	{
		Transform val = prefab.transform.Find("model_FP");
		val.localPosition = new Vector3(0.07f, 0.04f, 0.16f);
		val.localEulerAngles = new Vector3(37.428f, 332.857f, 102.857f);
		val.localScale = new Vector3(1.3f, 1.3f, 1.3f);
	}
}
