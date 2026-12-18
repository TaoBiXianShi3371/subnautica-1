using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using UnityEngine;

namespace KallieʼsPropPack.Prefabs.Kelp;

public static class HangingCreepvineSeedCluster
{
	private static PrefabInfo Info { get; }

	public static void Register()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		CustomPrefab val = new CustomPrefab(Info);
		val.SetGameObject((PrefabTemplate)new CloneTemplate(Info, "e0b1f772-b1bd-43a3-9b56-5f6979aab42d")
		{
			ModifyPrefab = delegate(GameObject obj)
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				Transform child = obj.transform.GetChild(0);
				child.localScale *= 4f;
				child.localPosition = new Vector3(0.079f, -30.87f, 0.043f);
				Object.DestroyImmediate((Object)(object)obj.GetComponent<Pickupable>());
				Object.DestroyImmediate((Object)(object)obj.GetComponent<WorldForces>());
				Object.DestroyImmediate((Object)(object)obj.GetComponent<Rigidbody>());
			}
		});
		val.Register();
	}

	static HangingCreepvineSeedCluster()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		PrefabInfo val = PrefabInfo.WithTechType("HangingCreepvineSeedCluster", false, (Assembly)null);
		Info = (val).WithFileName("KallieʼsPropPack/Kelp/HangingCreepvineSeedCluster");
	}
}
