using BelowZeroCreatures.CreatureModifiers.System;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

public class TriopsModifier : BzCreatureModifier
{
	public override string[] ClassIds => new string[1] { "Triops" };

	protected override string HoldAnimationParam => "eyeye";

	protected override void ModifyPrefab(GameObject prefab)
	{
		Transform val = prefab.transform.Find("model_FP");
		val.localPosition = new Vector3(0.05f, 0f, 0.03f);
		val.localEulerAngles = new Vector3(53.428f, 77.143f, 351.429f);
		val.localScale = Vector3.one * 0.6f;
		Renderer[] componentsInChildren = prefab.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer val2 in componentsInChildren)
		{
			Material material = val2.material;
			material.color = new Color(0.6f, 0.6f, 0.6f);
		}
	}
}
