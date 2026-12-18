using System;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Utility;
using UnityEngine;

using CellLevel = LargeWorldEntity.CellLevel;

namespace KallieʼsPropPack.Prefabs;

public sealed class LightPrefab
{
	private PrefabInfo Info { get; }

	private Color Color { get; }

	private float Intensity { get; }

	private float Range { get; }

	public LightPrefab(string classId, string folderPath, Color color, float intensity, float range)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		PrefabInfo val = PrefabInfo.WithTechType(classId, false, (Assembly)null);
		Info = (val).WithFileName(folderPath + "/" + classId);
		Color = color;
		Intensity = intensity;
		Range = range;
	}

	public void Register()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		CustomPrefab val = new CustomPrefab(Info);
		val.SetGameObject((Func<GameObject>)GetPrefab);
		val.Register();
	}

	private GameObject GetPrefab()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		PrefabInfo info = Info;
		GameObject val = new GameObject((info).ClassID);
		val.SetActive(false);
		info = Info;
		string classID = (info).ClassID;
		info = Info;
		PrefabUtils.AddBasicComponents(val, classID, (info).TechType, (CellLevel)((Range > 20f) ? 2 : 0));
		Light val2 = val.AddComponent<Light>();
		val2.color = Color;
		val2.intensity = Intensity;
		val2.range = Range;
		return val;
	}
}
