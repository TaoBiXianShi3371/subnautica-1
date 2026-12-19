using System;
using System.Collections.Generic;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Crafting;
using Nautilus.Utility;
using UnityEngine;
using Object = UnityEngine.Object;

namespace LightSaberModN.Items.Equipment;

internal class LightSaberPrefab
{
	public static CustomPrefab lightSaberPrefab;

	public static PrefabInfo lightSaberPrefabInfo;

	public static void Register()
	{
		lightSaberPrefabInfo = PrefabInfo.WithTechType(
			"LightSaber",
			"Ionic Light Saber",
			"A saber made of concentrated ionic energy, the high temperature and pressure of the blade make it able to slice through any solid matter.",
			"English",
			false,
			null).WithIcon(Plugin.lightSaberIcon);
		lightSaberPrefab = new CustomPrefab(lightSaberPrefabInfo);
		lightSaberPrefab.SetGameObject(delegate
		{
			GameObject saber = Object.Instantiate(Plugin.Lightsabervariant1);
			// Build the template while inactive so component setup cannot duplicate or run gameplay code.
			saber.SetActive(false);
			Radical.EnsureComponent<LightSaber>(saber);
			PrefabUtils.AddWorldForces(saber, 0.2f, 1f, 0f, true);
			Radical.EnsureComponent<Pickupable>(saber);
			PrefabUtils.AddBasicComponents(saber, "LightSaber", lightSaberPrefabInfo.TechType, LargeWorldEntity.CellLevel.Medium);
			return saber;
		});
		lightSaberPrefab.SetEquipment(EquipmentType.Hand);
		lightSaberPrefab.SetRecipe(new RecipeData
		{
			craftAmount = 1,
			Ingredients = new List<Ingredient>
			{
				new Ingredient(TechType.HeatBlade, 1),
				new Ingredient(TechType.Titanium, 2),
				new Ingredient(TechType.AdvancedWiringKit, 1),
				new Ingredient(TechType.ComputerChip, 1),
				new Ingredient(TechType.PrecursorIonCrystal, 2)
			}
		}).WithFabricatorType(CraftTree.Type.Workbench);
		lightSaberPrefab.SetUnlock(TechType.PrecursorIonCrystal, 1);
		lightSaberPrefab.SetPdaGroupCategory(TechGroup.Workbench, TechCategory.Workbench);
		lightSaberPrefab.Register();
	}
}
