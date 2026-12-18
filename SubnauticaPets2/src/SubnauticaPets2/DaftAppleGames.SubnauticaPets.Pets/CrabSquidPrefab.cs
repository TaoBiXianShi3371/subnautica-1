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

internal static class CrabSquidPrefab
{
	private const string ClassId = "CrabSquidPet";

	private const string IconTextureAssetName = "CrabSquidIcon_Small.png";

	private const string CloneClassId = "4c2808fe-e051-44d2-8e64-120ddcdc8abb";

	internal static PrefabInfo Info;

	internal static void Register()
	{
		PrefabInfo val = PrefabInfo.WithTechType("CrabSquidPet", (string)null, (string)null, "English", true, (Assembly)null);
		Object objectFromAssetBundle = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Sprite>("CrabSquidIcon_Small.png", activeState: true);
		Info = val.WithIcon((Sprite)(object)((objectFromAssetBundle is Sprite) ? objectFromAssetBundle : null));
		CustomPrefab val2 = new CustomPrefab(Info);
		CloneTemplate val3 = new CloneTemplate(Info, "4c2808fe-e051-44d2-8e64-120ddcdc8abb");
		val3.ModifyPrefab = (Action<GameObject>)Delegate.Combine(val3.ModifyPrefab, (Action<GameObject>)delegate(GameObject obj)
		{
			obj.SetActive(false);
			PetPrefabConfigUtils.AddTechTag(obj, Info.TechType);
			obj.DestroyComponentsInChildren<LargeWorldEntity>();
			GameObject gameObject = ((Component)obj.GetComponentInChildren<Animator>(true)).gameObject;
			PetPrefabConfigUtils.AddVFXFabricating(obj, null, -0.2f, 1.2f, Vector3.zero, 0.07f, Vector3.zero);
			PrefabUtils.AddConstructable(obj, Info.TechType, (ConstructableFlags)24, gameObject);
			obj.DestroyComponentsInChildren<Pickupable>();
			obj.DestroyComponentsInChildren<EMPAttack>();
			obj.DestroyComponentsInChildren<AggressiveWhenSeeTarget>();
			obj.DestroyComponentsInChildren<MeleeAttack>();
			PetPrefabConfigUtils.AddPetHandTarget(obj);
			PetPrefabConfigUtils.ConfigureSkyApplier(obj);
			PetPrefabConfigUtils.ConfigureAnimator(obj, isEnabled: false);
			PetPrefabConfigUtils.AddScaleOnStart(obj, 0.07f);
			PetPrefabConfigUtils.AddPetComponent(obj);
			((Object)obj).name = "CrabSquidPet";
			obj.SetActive(false);
			SubnauticaPetsPlugin.ModDebugLog.LogDebug($"Done modifying {Info.TechType}");
		});
		val2.SetGameObject(val3);
		RecipeData val4 = ((SubnauticaPetsPlugin.ConfigFile.ModMode == ModMode.Adventure) ? new RecipeData((Ingredient[])(object)new Ingredient[4]
		{
			new Ingredient(TechType.Gold, 1),
			new Ingredient(TechType.JellyPlant, 1),
			new Ingredient(TechType.Salt, 1),
			new Ingredient(PetDnaPrefabs.CrabSquidDnaPrefab.Info.TechType, 3)
		}) : new RecipeData((Ingredient[])(object)new Ingredient[1]
		{
			new Ingredient(TechType.Titanium, 1)
		}));
		GadgetExtensions.SetRecipe((ICustomPrefab)(object)val2, val4);
		val2.Register();
	}
}
