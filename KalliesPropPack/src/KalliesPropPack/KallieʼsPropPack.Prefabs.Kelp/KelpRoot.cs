using System;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Handlers;
using UnityEngine;

using CellLevel = LargeWorldEntity.CellLevel;

using Object = UnityEngine.Object;

namespace KallieʼsPropPack.Prefabs.Kelp;

public class KelpRoot
{
	private PrefabInfo Info { get; }

	private string OriginalClassId { get; }

	public KelpRoot(string classId, string originalClassId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		PrefabInfo val = PrefabInfo.WithTechType(classId, false, (Assembly)null);
		Info = (val).WithFileName("KallieʼsPropPack/Kelp/" + classId);
		OriginalClassId = originalClassId;
	}

	public void Register()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		CustomPrefab val = new CustomPrefab(Info);
		val.SetGameObject((PrefabTemplate)new CloneTemplate(Info, OriginalClassId)
		{
			ModifyPrefab = delegate(GameObject obj)
			{
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_004d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0080: Unknown result type (might be due to invalid IL or missing references)
				//IL_0087: Expected O, but got Unknown
				//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
				//IL_0207: Unknown result type (might be due to invalid IL or missing references)
				//IL_0228: Unknown result type (might be due to invalid IL or missing references)
				//IL_0101: Unknown result type (might be due to invalid IL or missing references)
				//IL_0122: Unknown result type (might be due to invalid IL or missing references)
				//IL_0143: Unknown result type (might be due to invalid IL or missing references)
				PickPrefab[] componentsInChildren = obj.GetComponentsInChildren<PickPrefab>();
				foreach (PickPrefab val2 in componentsInChildren)
				{
					val2.pickTech = (TechType)2503;
				}
				Light[] componentsInChildren2 = obj.GetComponentsInChildren<Light>();
				foreach (Light val3 in componentsInChildren2)
				{
					val3.color = new Color(0.95f, 0.85f, 0f);
				}
				foreach (Transform item in obj.transform)
				{
					Transform val4 = item;
					string name = ((Object)((Component)val4).gameObject).name;
					if ((name == "model" || name == "models") ? true : false)
					{
						Renderer[] componentsInChildren3 = ((Component)val4).gameObject.GetComponentsInChildren<Renderer>();
						foreach (Renderer val5 in componentsInChildren3)
						{
							Material material = val5.material;
							material.color = new Color(0.2f, 0.62f, 0.25f);
							material.SetColor(ShaderPropertyID._SpecColor, new Color(0f, 0.71f, 0.38f));
							material.SetColor(ShaderPropertyID._GlowColor, new Color(0.38f, 2f, 0f));
							material.SetFloat(ShaderPropertyID._EmissionLM, 0f);
							material.SetFloat("_EmissionLMNight", 0f);
							material.SetFloat("_Shininess", 5f);
							material.SetFloat("_SpecInt", 0.2f);
						}
					}
					else
					{
						Renderer[] componentsInChildren4 = ((Component)val4).gameObject.GetComponentsInChildren<Renderer>();
						foreach (Renderer val6 in componentsInChildren4)
						{
							Material material2 = val6.material;
							material2.color = new Color(1f, 0.905f, 0f);
							material2.SetColor(ShaderPropertyID._SpecColor, new Color(2.5f, 1.8f, 0f));
							material2.SetColor(ShaderPropertyID._GlowColor, new Color(0.84f, 1.6f, 0f));
							material2.SetFloat("_SpecInt", 0.6f);
							material2.SetFloat("_Shininess", 4.2f);
							material2.SetFloat("_Fresnel", 0.42f);
						}
					}
				}
			}
		});
		val.Register();
		PrefabInfo info = Info;
		string classID = (info).ClassID;
		info = Info;
		WorldEntityDatabaseHandler.AddCustomInfo(classID, (info).TechType, Vector3.one, true, (CellLevel)1, (EntitySlot.Type)2);
	}
}
