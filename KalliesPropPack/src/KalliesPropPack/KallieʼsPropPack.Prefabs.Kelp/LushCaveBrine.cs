using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using UnityEngine;

using CellLevel = LargeWorldEntity.CellLevel;

namespace KallieʼsPropPack.Prefabs.Kelp;

public class LushCaveBrine
{
	private readonly PrefabInfo _info;

	private readonly string _originalClassId;

	public LushCaveBrine(string classId, string originalClassId, string folderPath)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		PrefabInfo val = PrefabInfo.WithTechType(classId, false, (Assembly)null);
		_info = (val).WithFileName(folderPath + "/" + classId);
		_originalClassId = originalClassId;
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
		CustomPrefab val = new CustomPrefab(_info);
		val.SetGameObject((PrefabTemplate)new CloneTemplate(_info, _originalClassId)
		{
			ModifyPrefab = delegate(GameObject obj)
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				//IL_0044: Unknown result type (might be due to invalid IL or missing references)
				//IL_006c: Unknown result type (might be due to invalid IL or missing references)
				obj.GetComponent<LargeWorldEntity>().cellLevel = (CellLevel)3;
				Renderer component = ((Component)obj.transform.Find("Surface")).gameObject.GetComponent<Renderer>();
				Color color = default(Color);
				color = new Color(0.6f, 0.8f, 1f);
				component.material.color = color;
				Renderer component2 = ((Component)obj.transform.Find("UnderSurface")).gameObject.GetComponent<Renderer>();
				component2.material.color = color;
				GameObject gameObject = ((Component)obj.transform.Find("Trigger")).gameObject;
				AcidicBrineDamageTrigger component3 = gameObject.GetComponent<AcidicBrineDamageTrigger>();
				((Behaviour)component3).enabled = false;
				AtmosphereVolume[] componentsInChildren = obj.GetComponentsInChildren<AtmosphereVolume>();
				foreach (AtmosphereVolume val2 in componentsInChildren)
				{
					val2.overrideBiome = "lushcave_brine";
					val2.priority = 65;
				}
			}
		});
		val.Register();
	}
}
