using System.Collections;
using ECCLibrary.Data;
using IceDragon.MonoBehaviours.IceFruit;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Handlers;
using Nautilus.Utility;
using UWE;
using UnityEngine;

namespace IceDragon.Registration.Prefabs;

public static class IceFruitTree
{
	public static TechType TechType { get; private set; }

	private static GameObject growingModel { get; set; }

	public static void Register()
	{
		PrefabInfo info = PrefabInfo.WithTechType("IceFruitTree", false, null);
		info = info.WithSizeInInventory(new Vector2int(2, 2));
		PrefabInfo infoWithIcon = info.WithIcon(SpriteManager.Get(TechType.HangingFruitTree));
		TechType = infoWithIcon.TechType;
		CloneTemplate template = new CloneTemplate(infoWithIcon, TechType.HangingFruitTree);
		template.ModifyPrefabAsync = ModifyPrefabAsync;
		CustomPrefab prefab = new CustomPrefab(infoWithIcon);
		prefab.SetGameObject(template);
		prefab.Register();
		PDAScanner.EntryData entryData = new PDAScanner.EntryData
		{
			key = TechType,
			encyclopedia = "IceFruitTree",
			scanTime = 4f
		};
		PDAHandler.AddCustomScannerEntry(entryData);
		PDAHandler.AddEncyclopediaEntry("IceFruitTree", "Lifeforms/Flora/Exploitable", null, null, ModRegistration.Assets.LoadAsset<Texture2D>("IceFruitTreeEncyFramed"), ModRegistration.Assets.LoadAsset<Sprite>("IceFruitTreePopup"), null, null);
	}

	private static IEnumerator ModifyPrefabAsync(GameObject gameObject)
	{
		Texture2D mainTexture = null;
		Texture2D leafFruitMainTexture = null;
		Texture2D leafFruitSpecTexture = null;
		Texture2D leafFruitIllumTexture = null;
		yield return ModRegistration.LoadTexture("iceTreeMainTexture", delegate(Texture2D texture2d)
		{
			mainTexture = texture2d;
		});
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
		Transform modelsRoot = gameObject.transform.Find("farming_plant_03");
		foreach (Transform child in modelsRoot)
		{
			if (child.name != "farming_plant_03")
			{
				Material fruitMaterial = child.GetComponent<MeshRenderer>().material;
				IceFruit.ModifyFruitMaterial(fruitMaterial, leafFruitMainTexture, leafFruitSpecTexture, leafFruitIllumTexture);
				child.GetComponent<PickPrefab>().pickTech = IceFruit.TechType;
			}
		}
		GameObject treeModel = modelsRoot.Find("farming_plant_03").gameObject;
		Material trunkMaterial = treeModel.GetComponent<MeshRenderer>().material;
		trunkMaterial.SetTexture(ShaderPropertyID._MainTex, mainTexture);
		trunkMaterial.SetTexture(ShaderPropertyID._SpecTex, mainTexture);
		Material leafMaterial = treeModel.GetComponent<MeshRenderer>().materials[1];
		leafMaterial.SetTexture(ShaderPropertyID._MainTex, leafFruitMainTexture);
		leafMaterial.SetTexture(ShaderPropertyID._SpecTex, leafFruitSpecTexture);
		leafMaterial.SetTexture(ShaderPropertyID._Illum, leafFruitIllumTexture);
		leafMaterial.DisableKeyword("MARMO_EMISSION");
		Radical.EnsureComponent<FruitPlantTemperatureRequirement>(gameObject);
	}

	public static IEnumerator getGrowingModel(GameObject original, IOut<GameObject> model)
	{
		if (growingModel != null)
		{
			model.Set(growingModel);
		}
		growingModel = UWE.Utils.InstantiateDeactivated(original);
		GrowingPlant growingPlant = growingModel.GetComponent<GrowingPlant>();
		GameAccess.SetGrowingPlantTechType(growingPlant, TechType);
		GameAccess.SetGrowingPlantGrownModelPrefab(growingPlant, new CustomGameObjectReference("IceFruitTree"));
		yield return ModifyPrefabAsync(growingModel.transform.Find("farming_plant_03").gameObject);
		model.Set(growingModel);
	}
}
