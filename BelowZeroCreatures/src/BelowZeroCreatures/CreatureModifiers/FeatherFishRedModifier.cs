using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds("featherfish_red_flinches", 1f, 8f, new string[] { "sfx_creature_featherfish_flinch_01" })]
public class FeatherFishRedModifier : BzCreatureModifier
{
	private const string FlinchEvent = "featherfish_red_flinches";

	private const string Flinch1 = "sfx_creature_featherfish_flinch_01";

	public override string[] ClassIds => new string[1] { "FeatherFishRed" };

	protected override string HoldAnimationParam => "boomerang";

	protected override void ModifyPrefab(GameObject prefab)
	{
		Transform val = prefab.transform.Find("model_FP");
		val.localPosition = new Vector3(0.01f, -0.03f, -0.03f);
		val.localEulerAngles = new Vector3(316.1f, 12.14f, 1f);
		Renderer[] componentsInChildren = prefab.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer val2 in componentsInChildren)
		{
			Material material = val2.material;
			material.color = Color.white;
			material.SetFloat("_SpecInt", 2f);
			material.SetFloat("_Shininess", 7f);
			material.SetFloat("_Fresnel", 0.3f);
		}
		prefab.AddComponent<SoundOnDamage>().sound = BzCreaturesAudio.GetBzCreatureFmodAsset("featherfish_red_flinches");
	}
}
