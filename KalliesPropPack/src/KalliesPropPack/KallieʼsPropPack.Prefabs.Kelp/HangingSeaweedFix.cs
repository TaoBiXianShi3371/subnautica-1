using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using UnityEngine;

namespace KallieʼsPropPack.Prefabs.Kelp;

public static class HangingSeaweedFix
{
	public static PrefabInfo Info { get; }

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
		val.SetGameObject((PrefabTemplate)new CloneTemplate(Info, "6c36eec6-b387-4288-9e94-fce73b7e9d8e")
		{
			ModifyPrefab = delegate(GameObject obj)
			{
				Material material = obj.GetComponentInChildren<Renderer>().material;
				material.SetFloat("_GlowStrength", 0f);
			}
		});
		val.Register();
	}

	static HangingSeaweedFix()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		PrefabInfo val = PrefabInfo.WithTechType("HangingSeaweedFixed", false, (Assembly)null);
		Info = (val).WithFileName("KallieʼsPropPack/Kelp/HangingSeaweedFixed");
	}
}
