using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using UnityEngine;
using UnityEngine.Rendering;

namespace KallieʼsPropPack.Prefabs.Grasses;

public class ColoredGrass
{
	private PrefabInfo Info { get; }

	private string CloneClassId { get; }

	private Color MainColor { get; set; }

	private Color SpecColor { get; set; }

	private bool HasShadows { get; set; }

	public ColoredGrass(string id, string cloneClassId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Info = PrefabInfo.WithTechType(id, false, (Assembly)null);
		CloneClassId = cloneClassId;
	}

	public ColoredGrass WithColor(Color color)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		MainColor = color;
		SpecColor = color;
		return this;
	}

	public ColoredGrass WithColor(Color color, Color specColor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		MainColor = color;
		SpecColor = specColor;
		return this;
	}

	public ColoredGrass WithShadows()
	{
		HasShadows = true;
		return this;
	}

	public void Register()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		CustomPrefab val = new CustomPrefab(Info);
		val.SetGameObject((PrefabTemplate)new CloneTemplate(Info, CloneClassId)
		{
			ModifyPrefab = delegate(GameObject obj)
			{
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0042: Unknown result type (might be due to invalid IL or missing references)
				Renderer[] componentsInChildren = obj.GetComponentsInChildren<Renderer>();
				Renderer[] array = componentsInChildren;
				foreach (Renderer val2 in array)
				{
					Material material = val2.material;
					if (!((Object)(object)material == (Object)null))
					{
						material.color = MainColor;
						material.SetColor(ShaderPropertyID._SpecColor, SpecColor);
						if (!HasShadows)
						{
							val2.shadowCastingMode = (ShadowCastingMode)0;
						}
					}
				}
			}
		});
		val.Register();
	}
}
