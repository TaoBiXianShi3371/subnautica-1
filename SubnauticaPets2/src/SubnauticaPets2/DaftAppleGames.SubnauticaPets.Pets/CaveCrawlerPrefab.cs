using System;
using System.Reflection;
using DaftAppleGames.ModTools.Extensions;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Utility;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.Pets;

internal static class CaveCrawlerPrefab
{
	private const string ClassId = "CaveCrawlerPet";

	private const string IconTextureAssetName = "CaveCrawlerIcon_Small.png";

	private const string CloneClassId = "3e0a11f1-e2b2-4c4f-9a8e-0b0a77dcc065";

	internal static PrefabInfo Info;

	internal static void Register()
	{
		PrefabInfo val = PrefabInfo.WithTechType("CaveCrawlerPet", (string)null, (string)null, "English", true, (Assembly)null);
		Object objectFromAssetBundle = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Sprite>("CaveCrawlerIcon_Small.png", activeState: true);
		Info = val.WithIcon((Sprite)(object)((objectFromAssetBundle is Sprite) ? objectFromAssetBundle : null));
		CustomPrefab val2 = new CustomPrefab(Info);
		CloneTemplate val3 = new CloneTemplate(Info, "3e0a11f1-e2b2-4c4f-9a8e-0b0a77dcc065");
		val3.ModifyPrefab = (Action<GameObject>)Delegate.Combine(val3.ModifyPrefab, (Action<GameObject>)delegate(GameObject obj)
		{
			obj.SetActive(false);
			PetPrefabConfigUtils.AddTechTag(obj, Info.TechType);
			obj.DestroyComponentsInChildren<LargeWorldEntity>();
			GameObject gameObject = ((Component)obj.GetComponentInChildren<Animator>(true)).gameObject;
			PetPrefabConfigUtils.AddVFXFabricating(obj, null, -0.2f, 0.5f, Vector3.zero, 1f, Vector3.zero);
			PrefabUtils.AddConstructable(obj, Info.TechType, (ConstructableFlags)24, gameObject);
			PetPrefabConfigUtils.AddPetHandTarget(obj);
			obj.DestroyComponentsInChildren<Pickupable>();
			PetPrefabConfigUtils.ConfigureSkyApplier(obj);
			PetPrefabConfigUtils.ConfigureAnimator(obj, isEnabled: false);
			PetPrefabConfigUtils.AddPetComponent(obj);
			((Object)obj).name = "CaveCrawlerPet";
			obj.SetActive(false);
			SubnauticaPetsPlugin.ModDebugLog.LogDebug($"Done modifying {Info.TechType}");
		});
		val2.SetGameObject(val3);
		RecipeData val4 = ((SubnauticaPetsPlugin.ConfigFile.ModMode == ModMode.Adventure) ? new RecipeData((Ingredient[])(object)new Ingredient[4]
		{
			new Ingredient(TechType.Gold, 1),
			new Ingredient(TechType.Sulphur, 1),
			new Ingredient(TechType.Salt, 1),
			new Ingredient(PetDnaPrefabs.CaveCrawlerDnaPrefab.Info.TechType, 3)
		}) : new RecipeData((Ingredient[])(object)new Ingredient[1]
		{
			new Ingredient(TechType.Titanium, 1)
		}));
		GadgetExtensions.SetRecipe((ICustomPrefab)(object)val2, val4);
		val2.Register();
	}
}
