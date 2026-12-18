using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using UnityEngine;

namespace KallieʼsPropPack.Prefabs.Precursor;

public static class AnimatedLightObelisk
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
		val.SetGameObject((PrefabTemplate)new CloneTemplate(Info, "02e525a1-dc51-4401-8caa-237eae0e32b8")
		{
			ModifyPrefab = delegate(GameObject obj)
			{
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				PrecursorActivatedPillar[] components = obj.GetComponents<PrecursorActivatedPillar>();
				Object.DestroyImmediate((Object)(object)components[0]);
				components[1].extendedY = 0f;
				((Component)obj.transform.Find("precursor_deco_props_02 (1)")).gameObject.SetActive(false);
				obj.transform.Find("precursor_deco_props_02").localPosition = Vector3.zero;
			}
		});
		val.Register();
	}

	static AnimatedLightObelisk()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		PrefabInfo val = PrefabInfo.WithTechType("Obelisk_AnimatedLight", false, (Assembly)null);
		Info = (val).WithFileName("KallieʼsPropPack/Precursor/Obelisk_AnimatedLight");
	}
}
