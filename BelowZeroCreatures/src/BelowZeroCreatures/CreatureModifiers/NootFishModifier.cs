using BelowZeroCreatures.CreatureModifiers.System;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

public class NootFishModifier : BzCreatureModifier
{
	public override string[] ClassIds => new string[1] { "NootFish" };

	protected override string HoldAnimationParam => "peeper";

	protected override void ModifyPrefab(GameObject prefab)
	{
		Transform val = prefab.transform.Find("model_FP");
		val.localPosition = new Vector3(-0.02f, 0f, 0f);
		val.localEulerAngles = new Vector3(351f, 10f, 0f);
		Renderer[] componentsInChildren = prefab.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer val2 in componentsInChildren)
		{
			Material material = val2.material;
			material.color = Color.white;
			material.SetColor("_SpecColor", Color.white);
			material.SetFloat("_Shininess", 7f);
		}
	}
}
