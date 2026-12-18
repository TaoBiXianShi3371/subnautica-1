using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using UnityEngine;

namespace IceDragon.Registration.Prefabs;

public static class ArcticKelpFactory
{
	private static readonly Color ArcticKelpColor = new Color(6f, 2f, 0f);

	private static readonly Color ArcticKelpSpec = new Color(15f, 0f, 0f);

	public static void RegisterArcticKelpVariants()
	{
		RegisterArcticKelp("ee1baf03-0560-4f4d-ad29-13a337bef0d7", "Arctic_kelp_dense_01");
		RegisterArcticKelp("9bfe02bd-60a3-401b-b7a0-627c3bdc4451", "Arctic_kelp_dense_02");
		RegisterArcticKelp("1fd4d86f-3b06-4369-945c-ca65f50b4800", "Arctic_kelp_young_01");
	}

	private static void RegisterArcticKelp(string classId, string techTypeName)
	{
		PrefabInfo val = PrefabInfo.WithTechType(techTypeName, false, (Assembly)null);
		CloneTemplate val2 = new CloneTemplate(val, classId);
		val2.ModifyPrefab = ModifyKelp;
		CustomPrefab val3 = new CustomPrefab(val);
		val3.SetGameObject((PrefabTemplate)(object)val2);
		val3.Register();
	}

	private static void ModifyKelp(GameObject gameobject)
	{
		Transform child = gameobject.transform.GetChild(0);
		foreach (Transform item in child)
		{
			Transform val = item;
			GameObject gameObject = ((Component)val.GetChild(0)).gameObject;
			Material[] materials = ((Renderer)gameObject.GetComponent<MeshRenderer>()).materials;
			foreach (Material val2 in materials)
			{
				val2.SetColor(ShaderPropertyID._Color, ArcticKelpColor);
				val2.SetColor(ShaderPropertyID._SpecColor, ArcticKelpSpec);
			}
		}
	}
}
