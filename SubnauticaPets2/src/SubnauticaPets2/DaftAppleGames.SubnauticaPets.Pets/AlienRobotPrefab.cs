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

internal static class AlienRobotPrefab
{
	private const string ClassId = "AlienRobotPet";

	private const string IconTextureAssetName = "AlienRobotIcon_Small.png";

	private const string CloneClassId = "4fae8fa4-0280-43bd-bcf1-f3cba97eed77";

	internal static PrefabInfo Info;

	internal static void Register()
	{
		PrefabInfo val = PrefabInfo.WithTechType("AlienRobotPet", (string)null, (string)null, "English", true, (Assembly)null);
		Object objectFromAssetBundle = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Sprite>("AlienRobotIcon_Small.png", activeState: true);
		Info = val.WithIcon((Sprite)(object)((objectFromAssetBundle is Sprite) ? objectFromAssetBundle : null));
		CustomPrefab val2 = new CustomPrefab(Info);
		CloneTemplate val3 = new CloneTemplate(Info, "4fae8fa4-0280-43bd-bcf1-f3cba97eed77");
		val3.ModifyPrefab = (Action<GameObject>)Delegate.Combine(val3.ModifyPrefab, (Action<GameObject>)delegate(GameObject obj)
		{
			obj.SetActive(false);
			PetPrefabConfigUtils.AddTechTag(obj, Info.TechType);
			obj.DestroyComponentsInChildren<LargeWorldEntity>();
			GameObject gameObject = ((Component)obj.GetComponentInChildren<Animator>(true)).gameObject;
			PetPrefabConfigUtils.AddVFXFabricating(obj, null, -0.2f, 1.2f, Vector3.zero, 1f, Vector3.zero);
			PrefabUtils.AddConstructable(obj, Info.TechType, (ConstructableFlags)24, gameObject);
			PetPrefabConfigUtils.AddPetHandTarget(obj);
			obj.DestroyComponentsInChildren<Pickupable>();
			PetPrefabConfigUtils.ConfigureSkyApplier(obj);
			PetPrefabConfigUtils.ConfigureAnimator(obj, isEnabled: false);
			PetPrefabConfigUtils.AddPetComponent(obj);
			((Object)obj).name = "AlienRobotPet";
			obj.SetActive(false);
			SubnauticaPetsPlugin.ModDebugLog.LogDebug($"Done modifying {Info.TechType}");
		});
		val2.SetGameObject(val3);
		RecipeData val4 = ((SubnauticaPetsPlugin.ConfigFile.ModMode == ModMode.Adventure) ? new RecipeData((Ingredient[])(object)new Ingredient[5]
		{
			new Ingredient(TechType.Gold, 1),
			new Ingredient(TechType.CopperWire, 1),
			new Ingredient(TechType.ComputerChip, 1),
			new Ingredient(TechType.Titanium, 2),
			new Ingredient(PetDnaPrefabs.AlienRobotDnaPrefab.Info.TechType, 3)
		}) : new RecipeData((Ingredient[])(object)new Ingredient[1]
		{
			new Ingredient(TechType.Titanium, 1)
		}));
		GadgetExtensions.SetRecipe((ICustomPrefab)(object)val2, val4);
		val2.Register();
	}
}
