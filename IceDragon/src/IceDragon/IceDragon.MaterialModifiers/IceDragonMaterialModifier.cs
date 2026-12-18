using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;

namespace IceDragon.MaterialModifiers;

public class IceDragonMaterialModifier : MaterialModifier
{
	private readonly bool _baby;

	public IceDragonMaterialModifier(bool baby)
	{
		_baby = baby;
	}

	public override void EditMaterial(Material material, Renderer renderer, int materialIndex, MaterialUtils.MaterialType materialType)
	{
		if (renderer is ParticleSystemRenderer)
		{
			material.DisableKeyword("FX_NEARCLIP");
			return;
		}
		if (materialType == MaterialUtils.MaterialType.Transparent)
		{
			if (_baby)
			{
				material.color = new Color(0.3f, 0.3f, 0.3f, 0.17f);
			}
			else
			{
				material.color = Color.white;
			}
			material.SetColor("_SpecColor", new Color(1f, 1f, 0.85f));
			material.SetFloat("_Shininess", 7.5f);
			material.SetFloat("_SpecInt", 20f);
			material.SetFloat("_IBLreductionAtNight", 0.25f);
			material.SetFloat("_Fresnel", 0.7f);
		}
		else if (materialIndex == 0)
		{
			material.EnableKeyword("MARMO_EMISSION");
			material.SetColor("_GlowColor", Color.black);
			material.SetFloat("_GlowStrength", 0f);
			material.SetFloat("_GlowStrengthNight", 0f);
			material.SetFloat("_EmissionLM", 0.005f);
			material.SetFloat("_EmissionLMNight", 0.005f);
			material.SetFloat("_Fresnel", 0f);
			material.color = new Color(1.1f, 1.1f, 1.1f);
			material.SetColor("_SpecColor", new Color(1.1f, 1.1f, 1.1f));
		}
		if (material.name.Contains("Pupil"))
		{
			material.SetFloat("_Shininess", 6f);
			material.SetFloat("_SpecInt", 10f);
			material.SetFloat("_Fresnel", 0f);
			material.SetFloat("_GlowStrength", 0.2f);
			material.SetFloat("_GlowStrengthNight", 0.2f);
		}
	}
}
