using IceDragon.MonoBehaviours;
using Nautilus.Assets;
using Nautilus.Handlers;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;

namespace IceDragon.Registration.Prefabs;

public static class FrozenBrineFragment
{
	public static PrefabInfo Info { get; }

	static FrozenBrineFragment()
	{
		Info = PrefabInfo.WithTechType("FrozenBrineFragment", false, null).WithIcon(ModRegistration.Assets.LoadAsset<Sprite>("FrozenBrineFragmentIcon"));
	}

	public static void Register()
	{
		CustomPrefab prefab = new CustomPrefab(Info);
		prefab.SetGameObject(GetPrefab);
		prefab.Register();
		CraftDataHandler.SetEatingSound(Info.TechType, "event:/player/eat");
	}

	private static GameObject GetPrefab()
	{
		GameObject prefab = Object.Instantiate(ModRegistration.Assets.LoadAsset<GameObject>("FrozenBrineFragment"));
		prefab.SetActive(false);
		PrefabUtils.AddBasicComponents(prefab, Info.ClassID, Info.TechType, LargeWorldEntity.CellLevel.Near);
		MaterialUtils.ApplySNShaders(prefab, 5.4f, 50f, 1.1f, new MaterialModifier[2]
		{
			new FresnelModifier(0.65f),
			new DoubleSidedModifier(new MaterialUtils.MaterialType[1] { MaterialUtils.MaterialType.Transparent })
		});
		prefab.AddComponent<Pickupable>();
		PrefabUtils.AddWorldForces(prefab, 10f, 1f, 1f, false);
		Eatable eatable = prefab.AddComponent<Eatable>();
		eatable.decomposes = false;
		eatable.foodValue = 6f;
		eatable.waterValue = -4f;
		prefab.AddComponent<FrozenBrineItem>();
		prefab.GetComponent<Rigidbody>().isKinematic = true;
		return prefab;
	}
}
