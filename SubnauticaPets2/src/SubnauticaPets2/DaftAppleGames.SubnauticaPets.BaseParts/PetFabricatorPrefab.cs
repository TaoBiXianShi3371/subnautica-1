using System;
using System.Reflection;
using DaftAppleGames.ModTools.Extensions;
using DaftAppleGames.SubnauticaPets.Pets;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;
using Model = Nautilus.Assets.PrefabTemplates.FabricatorTemplate.Model;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.BaseParts;

internal static class PetFabricatorPrefab
{
	public static PrefabInfo Info;

	private const string ClassId = "PetFabricator";

	private const string IconAssetName = "PetFabricatorIconTexture.png";

	private const string EncPath = "Tech/Habitats";

	private const string DatabankPopupImageAssetName = "PetFabricatorDataBankPopupImageTexture.png";

	private const string DatabankMainImageAssetName = "PetFabricatorDataBankMainImageTexture.png";

	public static void Register()
	{
		PrefabInfo val = PrefabInfo.WithTechType("PetFabricator", (string)null, (string)null, "English", false, (Assembly)null);
		Object objectFromAssetBundle = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Sprite>("PetFabricatorIconTexture.png", activeState: true);
		Info = val.WithIcon((Sprite)(object)((objectFromAssetBundle is Sprite) ? objectFromAssetBundle : null));
		CustomPrefab val2 = new CustomPrefab(Info);
		CraftTree.Type val3 = default(CraftTree.Type);
		FabricatorGadget val4 = GadgetExtensions.CreateFabricator((ICustomPrefab)(object)val2, out val3).AddCraftNode(AlienRobotPrefab.Info.TechType, (string)null).AddCraftNode(BloodCrawlerPrefab.Info.TechType, (string)null)
			.AddCraftNode(CaveCrawlerPrefab.Info.TechType, (string)null)
			.AddCraftNode(CrabSquidPrefab.Info.TechType, (string)null);
		if (SubnauticaPetsPlugin.ConfigFile.EnableBonusPets)
		{
			val4.AddCraftNode(CustomPetPrefabs.CatPetPrefab.Info.TechType, (string)null).AddCraftNode(CustomPetPrefabs.DogPetPrefab.Info.TechType, (string)null).AddCraftNode(CustomPetPrefabs.RabbitPetPrefab.Info.TechType, (string)null)
				.AddCraftNode(CustomPetPrefabs.SealPetPrefab.Info.TechType, (string)null)
				.AddCraftNode(CustomPetPrefabs.WalrusPetPrefab.Info.TechType, (string)null)
				.AddCraftNode(CustomPetPrefabs.FoxPetPrefab.Info.TechType, (string)null);
		}
		FabricatorTemplate gameObject = new FabricatorTemplate(Info, val3)
		{
			FabricatorModel = (Model)2,
			ModifyPrefab = delegate(GameObject obj)
			{
				obj.SetActive(false);
				obj.AddComponent<PetFabricator>();
				obj.ApplyNewMeshTexture("PetFabricatorTexture", "", SubnauticaPetsPlugin.ModAssetUtils);
				obj.SetActive(false);
			}
		};
		val2.SetGameObject(gameObject);
		RecipeData val5 = null;
		val5 = ((SubnauticaPetsPlugin.ConfigFile.ModMode != 0) ? new RecipeData((Ingredient[])(object)new Ingredient[1]
		{
			new Ingredient(TechType.Titanium, 1)
		}) : new RecipeData((Ingredient[])(object)new Ingredient[7]
		{
			new Ingredient(TechType.Titanium, 5),
			new Ingredient(TechType.ComputerChip, 1),
			new Ingredient(TechType.CopperWire, 2),
			new Ingredient(PetDnaPrefabs.CrabSquidDnaPrefab.Info.TechType, 1),
			new Ingredient(PetDnaPrefabs.AlienRobotDnaPrefab.Info.TechType, 1),
			new Ingredient(PetDnaPrefabs.BloodCrawlerDnaPrefab.Info.TechType, 1),
			new Ingredient(PetDnaPrefabs.CaveCrawlerDnaPrefab.Info.TechType, 1)
		}));
		GadgetExtensions.SetRecipe((ICustomPrefab)(object)val2, val5);
		ScanningGadget val6 = GadgetExtensions.SetUnlock((ICustomPrefab)(object)val2, Info.TechType, 3).WithPdaGroupCategory(TechGroup.InteriorModules, TechCategory.InteriorModule);
		Object objectFromAssetBundle2 = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Sprite>("PetFabricatorDataBankPopupImageTexture.png", activeState: true);
		ScanningGadget val7 = val6.WithAnalysisTech((Sprite)((objectFromAssetBundle2 is Sprite) ? objectFromAssetBundle2 : null), (FMODAsset)null, (string)null);
		Sprite popupSprite = (Sprite)((objectFromAssetBundle2 is Sprite) ? objectFromAssetBundle2 : null);
		Object objectFromAssetBundle3 = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Texture2D>("PetFabricatorDataBankMainImageTexture.png", activeState: true);
		val7.WithEncyclopediaEntry("Tech/Habitats", popupSprite, (Texture2D)(object)((objectFromAssetBundle3 is Texture2D) ? objectFromAssetBundle3 : null), (FMODAsset)null, (FMODAsset)null);
		val2.Register();
	}
}
