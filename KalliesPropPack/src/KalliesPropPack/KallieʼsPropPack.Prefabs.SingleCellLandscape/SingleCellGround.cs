using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using UnityEngine;

using CellLevel = LargeWorldEntity.CellLevel;

namespace KallieʼsPropPack.Prefabs.SingleCellLandscape;

public class SingleCellGround
{
	private const string ObstructionRockClassId = "56531208-8d32-47e9-8207-52acbfb7d8ff";

	private PrefabInfo Info { get; }

	private CellLevel CellLevel { get; }

	private bool BaseIsRock { get; }

	public SingleCellGround(string classId, CellLevel cellLevel, bool baseIsRock)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Info = PrefabInfo.WithTechType(classId, false, (Assembly)null);
		CellLevel = cellLevel;
		BaseIsRock = baseIsRock;
	}

	public void Register()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		CustomPrefab val = new CustomPrefab(Info);
		val.SetGameObject((PrefabTemplate)new CloneTemplate(Info, "56531208-8d32-47e9-8207-52acbfb7d8ff")
		{
			ModifyPrefab = ModifyPrefab
		});
		val.Register();
	}

	private void ModifyPrefab(GameObject prefab)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		LargeWorldEntity component = prefab.GetComponent<LargeWorldEntity>();
		component.cellLevel = CellLevel;
		Renderer componentInChildren = prefab.GetComponentInChildren<Renderer>();
		Material material = componentInChildren.material;
		material.color = (Color)(BaseIsRock ? new Color(0.3f, 0.3f, 0.3f) : Color.black);
		material.SetColor("_CapColor", Color.black);
		material.SetFloat("_CapBorderBlendRange", 0.13f);
		material.SetFloat("_CapBorderBlendOffset", 0.4f);
		material.SetFloat("_CapBorderBlendAngle", 1.88f);
		material.SetFloat("_Gloss", 0.49f);
		material.SetColor("_SpecColor", new Color(3f, 3f, 3f));
		material.SetColor("_CapSpecColor", new Color(3f, 3f, 3f));
		material.SetFloat("_CapScale", 0.04f);
	}
}
