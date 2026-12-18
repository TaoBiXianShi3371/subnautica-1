using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using UnityEngine;

namespace KallieʼsPropPack.Prefabs.SingleCellLandscape;

public class SingleCellRib
{
	private PrefabInfo Info { get; }

	private string OriginalClassId { get; }

	public SingleCellRib(string classId, string originalClassId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Info = PrefabInfo.WithTechType(classId, false, (Assembly)null);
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
		//IL_0037: Expected O, but got Unknown
		CustomPrefab val = new CustomPrefab(Info);
		val.SetGameObject((PrefabTemplate)new CloneTemplate(Info, OriginalClassId)
		{
			ModifyPrefab = ModifyPrefab
		});
		val.Register();
	}

	private void ModifyPrefab(GameObject prefab)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		Material material = prefab.GetComponentInChildren<Renderer>().material;
		material.color = Color.black;
		material.SetColor("_SpecColor", new Color(0.1f, 0.2f, 0.4f));
		material.SetFloat("_SpecInt", 2f);
		material.SetFloat("_Shininess", 7f);
		material.SetFloat("_Fresnel", 0.5f);
		material.SetTexture("_BumpMap", (Texture)null);
		material.SetVector("_Scale", new Vector4(0.3f, 0.3f, 0.3f, 0.3f));
		material.SetVector("_Frequency", new Vector4(0.38f, 0.4f, 0.13f, 0.37f));
		material.SetVector("_Speed", new Vector4(0.62f, 0.35f, 0f));
		material.SetFloat("_WaveUpMin", 1f);
		material.EnableKeyword("UWE_WAVING");
		material.DisableKeyword("UWE_DETAILMAP");
	}
}
