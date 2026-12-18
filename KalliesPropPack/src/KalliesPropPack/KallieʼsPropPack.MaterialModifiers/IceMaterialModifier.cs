using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;

using MaterialType = Nautilus.Utility.MaterialUtils.MaterialType;

namespace KallieʼsPropPack.MaterialModifiers;

public class IceMaterialModifier : MaterialModifier
{
	private static readonly int Fresnel = Shader.PropertyToID("_Fresnel");

	private static readonly int IbLreductionAtNight = Shader.PropertyToID("_IBLreductionAtNight");

	private static readonly int GlowStrengthNight = Shader.PropertyToID("_GlowStrengthNight");

	private static readonly int GlowStrength = Shader.PropertyToID("_GlowStrength");

	private static readonly int MyCullVariable = Shader.PropertyToID("_MyCullVariable");

	private static readonly int Shininess = Shader.PropertyToID("_Shininess");

	private bool _dark;

	public IceMaterialModifier(bool dark)
	{
		_dark = dark;
	}

	public override void EditMaterial(Material material, Renderer renderer, int materialIndex, MaterialType materialType)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		material.SetFloat(Fresnel, 0.63f);
		material.SetFloat(IbLreductionAtNight, 0.8f);
		material.SetFloat(GlowStrength, _dark ? 0.15f : 1f);
		material.SetFloat(GlowStrengthNight, _dark ? 0.15f : 0.3f);
		if (_dark)
		{
			Color color = material.color;
			material.color = new Color(color.r / 2f, color.g / 2f, color.b / 2f, color.a);
		}
		if ((int)materialType == 1)
		{
			material.color = SystemExtensions.WithAlpha(material.color, 0.6f);
			material.SetFloat(MyCullVariable, 0f);
			material.SetFloat(Shininess, 6f);
		}
	}
}
