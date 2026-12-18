using System.Collections;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;

namespace IceDragon.Registration.Prefabs;

public static class IceFruit
{
	public static TechType TechType { get; private set; }

	public static void Register()
	{
		PrefabInfo info = PrefabInfo.WithTechType("IceFruit", false, null);
		info = info.WithSizeInInventory(new Vector2int(2, 2));
		PrefabInfo infoWithIcon = info.WithIcon(ModRegistration.Assets.LoadAsset<Sprite>("IceFruitIcon"));
		CraftDataHandler.SetBackgroundType(infoWithIcon.TechType, CraftData.BackgroundType.PlantAir);
		TechType = infoWithIcon.TechType;
		CloneTemplate template = new CloneTemplate(infoWithIcon, TechType.HangingFruit);
		template.ModifyPrefabAsync = ModifyPrefabAsync;
		CustomPrefab prefab = new CustomPrefab(infoWithIcon);
		prefab.SetGameObject(template);
		prefab.Register();
	}

	private static IEnumerator ModifyPrefabAsync(GameObject gameObject)
	{
		Texture2D leafFruitMainTexture = null;
		Texture2D leafFruitSpecTexture = null;
		Texture2D leafFruitIllumTexture = null;
		yield return ModRegistration.LoadTexture("iceTreeFruitLeafMain", delegate(Texture2D texture2d)
		{
			leafFruitMainTexture = texture2d;
		});
		yield return ModRegistration.LoadTexture("iceTreeFruitLeafMainSpec", delegate(Texture2D texture2d)
		{
			leafFruitSpecTexture = texture2d;
		});
		yield return ModRegistration.LoadTexture("iceTreeFruitLeafMainIllum", delegate(Texture2D texture2d)
		{
			leafFruitIllumTexture = texture2d;
		});
		Material fruitMaterial = gameObject.transform.Find("Fruit_03").GetComponent<MeshRenderer>().material;
		ModifyFruitMaterial(fruitMaterial, leafFruitMainTexture, leafFruitSpecTexture, leafFruitIllumTexture);
		Eatable eatable = gameObject.GetComponent<Eatable>();
		eatable.waterValue = 15f;
		eatable.foodValue = 3f;
		eatable.kDecayRate = 0.001f;
		Plantable plantable = gameObject.GetComponent<Plantable>();
		plantable.plantTechType = IceFruitTree.TechType;
		TaskResult<GameObject> instResult = new TaskResult<GameObject>();
		yield return IceFruitTree.getGrowingModel(plantable.model, instResult);
		plantable.model = instResult.Get();
	}

	internal static void ModifyFruitMaterial(Material mat, Texture2D main, Texture2D spec, Texture2D illum)
	{
		mat.SetTexture(ShaderPropertyID._MainTex, main);
		mat.SetTexture(ShaderPropertyID._SpecTex, spec);
		mat.SetTexture(ShaderPropertyID._Illum, illum);
		mat.SetFloat(ShaderPropertyID._GlowStrength, 2.5f);
		mat.SetFloat(ShaderPropertyID._GlowStrengthNight, 2.5f);
	}
}
