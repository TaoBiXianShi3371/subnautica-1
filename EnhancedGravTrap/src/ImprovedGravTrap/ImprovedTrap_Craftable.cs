using System;
using System.Collections.Generic;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;

namespace ImprovedGravTrap;

internal static class ImprovedTrap_Craftable
{
	public static TechType techType;

	public static void Patch()
	{
		Sprite sprite = IndigocoderLib.ImageHelper.GetSpriteFromAssetsFolder("EnhancedGravTrap.png");
		PrefabInfo info = PrefabInfo
			.WithTechType("EnhancedGravSphere", "Enhanced Grav Trap", "It's a better grav trap!", "English", false, null)
			.WithIcon(sprite)
			.WithSizeInInventory(new Vector2int(2, 2));
		techType = info.TechType;
		CustomPrefab prefab = new CustomPrefab(info);
		CloneTemplate template = new CloneTemplate(info, TechType.Gravsphere);
		template.ModifyPrefab += delegate(GameObject gameObject)
		{
			Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer in componentsInChildren)
			{
				Color color = new Color(11f / 51f, 0.69803923f, 0.83137256f);
				renderer.material.color = color;
				renderer.material.SetColor("_SpecColor", color);
			}
			EnhancedGravSphere enhancedGravSphere = Radical.EnsureComponent<EnhancedGravSphere>(gameObject);
			gameObject.GetComponent<LiveMixin>().invincible = true;
			PingInstance pingInstance = Radical.EnsureComponent<PingInstance>(gameObject);
			pingInstance.SetType(Main_Plugin.GravTrapBeaconType.Value);
			pingInstance.origin = gameObject.transform;
			pingInstance.visible = true;
			Transform child = gameObject.transform.GetChild(0);
			ChildObjectIdentifier childId = child != null ? Radical.EnsureComponent<ChildObjectIdentifier>(child.gameObject) : null;
			if (childId != null)
			{
				gameObject.SetActive(false);
				childId.ClassId = "EnhancedGravTrapStorage";
				StorageContainer storage = Radical.EnsureComponent<StorageContainer>(childId.gameObject);
				storage.prefabRoot = gameObject;
				storage.storageRoot = childId;
				storage.width = Main_Plugin.GravTrapStorageWidth.Value;
				storage.height = Main_Plugin.GravTrapStorageHeight.Value;
				storage.storageLabel = Localization.Translate("Grav trap");
				storage.errorSound = null;
				gameObject.SetActive(true);
				enhancedGravSphere.storageContainer = storage;
				PickupableStorage pickupableStorage = Radical.EnsureComponent<PickupableStorage>(childId.gameObject);
				pickupableStorage.pickupable = gameObject.GetComponent<Pickupable>();
			}
			else
			{
				Main_Plugin.logger.LogError("Failed to add COI. Unable to attach storage!");
			}
			gameObject.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
			// Keep the template inactive for Nautilus' template cache (avoids "adding prefab to cache while active").
			gameObject.SetActive(false);
		};
		RecipeData recipe = new RecipeData
		{
			craftAmount = 1
		};
		recipe.Ingredients.Add(new Ingredient(TechType.Gravsphere, 1));
		recipe.Ingredients.Add(new Ingredient(TechType.Polyaniline, 2));
		recipe.Ingredients.Add(new Ingredient(TechType.AdvancedWiringKit, 1));
		recipe.Ingredients.Add(new Ingredient(TechType.ComputerChip, 1));
		prefab.SetGameObject(template);
		prefab.SetUnlock(TechType.Gravsphere, 1);
		prefab.SetEquipment(EquipmentType.Hand);
		prefab.SetRecipe(recipe).WithFabricatorType(CraftTree.Type.Workbench).WithCraftingTime(5f);
		prefab.SetPdaGroupCategory(TechGroup.Workbench, TechCategory.Workbench);
		prefab.Register();
	}
}
