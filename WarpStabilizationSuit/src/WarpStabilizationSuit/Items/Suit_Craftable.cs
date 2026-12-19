using System;
using IndigocoderLib;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;

namespace WarpStabilizationSuit.Items;

internal static class Suit_Craftable
{
	public static Color WarpColor = new Color(176f / 255f, 99f / 255f, 213f / 255f);

	public static TechType techType { get; private set; }

	public static void Patch()
	{
		Sprite sprite = ImageHelper.GetSpriteFromAssetsFolder("warpStabilizationSuit.png");
		PrefabInfo prefabInfo = PrefabInfo.WithTechType("WarpStabilizationSuit", "Warp Stabilization Suit", "Protects you from being displaced by teleportation technology")
			.WithIcon(sprite)
			.WithSizeInInventory(new Vector2int(2, 2));
		techType = prefabInfo.TechType;

		CustomPrefab prefab = new CustomPrefab(prefabInfo);
		CloneTemplate cloneTemplate = new CloneTemplate(prefabInfo, TechType.ReinforcedDiveSuit);
		cloneTemplate.ModifyPrefab += delegate(GameObject gameObject)
		{
			Renderer renderer = gameObject.GetComponentInChildren<Renderer>();
			if (renderer == null)
			{
				return;
			}
			Material[] materials = renderer.materials;
			if (materials.Length > 0)
			{
				materials[0].SetTexture("_MainTex", Main_Plugin.warpSuitMain);
				materials[0].SetTexture(ShaderPropertyID._SpecTex, Main_Plugin.warpSuitSpec);
			}
			if (materials.Length > 1)
			{
				materials[1].SetTexture("_MainTex", Main_Plugin.warpArmsMain);
				materials[1].SetTexture(ShaderPropertyID._SpecTex, Main_Plugin.warpArmsSpec);
			}
		};

		prefab.SetGameObject(cloneTemplate);
		prefab.SetUnlock(TechType.Warper, 1).WithAnalysisTech(null, null, null);
		prefab.SetEquipment(EquipmentType.Body);

		RecipeData recipe = (Main_Plugin.UseHardRecipe != null && Main_Plugin.UseHardRecipe.Value) ? Main_Plugin.hardSuitRecipe : Main_Plugin.easySuitRecipe;
		if (recipe == null)
		{
			recipe = Main_Plugin.easySuitRecipe;
		}
		if (recipe != null)
		{
			prefab.SetRecipe(recipe)
				.WithFabricatorType(CraftTree.Type.Workbench)
				.WithCraftingTime(6f);
		}
		else
		{
			Main_Plugin.logger?.LogError("No recipe data loaded for WarpStabilizationSuit; the item will be registered without a crafting recipe.");
		}

		prefab.SetPdaGroupCategory(TechGroup.Workbench, TechCategory.Workbench);
		prefab.Register();
	}
}
