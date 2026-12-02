using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Nautilus.Assets;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using NautilusExpander;
using UnityEngine;

namespace ScannerModule;

internal class ScannerModulePrefab : ModPrefab_Craftable
{
	public static TechType TechTypeID { get; private set; }

[SetsRequiredMembers]
	internal ScannerModulePrefab()
		: base("ScannerModule", "Scanner Module", "Enables scanning of objects from inside vehicles.", (TechType)2110, null, (TechType)5522, (TechGroup)6, (TechCategory)11, (EquipmentType)9, (QuickSlotType)3, (CraftData.BackgroundType)0, new Vector2int(1, 1), null)
	{
	}


	protected override void PrePatch()
	{
		Localization.Register(Main.modFolder);
	}

	protected override void PostPatch()
	{
		TechTypeID = Info.TechType;
	}

	protected override RecipeData GetRecipe()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		RecipeData val = new RecipeData();
		val.craftAmount = 1;
		val.Ingredients = new List<Ingredient>((IEnumerable<Ingredient>)(object)new Ingredient[2]
		{
			new Ingredient((TechType)523, 1),
			new Ingredient((TechType)34, 1)
		});
		return val;
	}

	protected override EncyData GetEncyclopediaData()
	{
		return null;
	}

	protected override IEnumerator ModifyGameObjectAsync(IOut<bool> success)
	{
		success.Set(true);
		yield break;
	}

	protected override CrafTreeTypesData GetCraftTreeTypesData()
	{
		CrafTreeTypesData crafTreeTypesData = new CrafTreeTypesData();
		crafTreeTypesData.TreeTypes = new List<CraftTreeType>
		{
			new CraftTreeType((CraftTree.Type)6, new string[1] { "CommonModules" })
		};
		return crafTreeTypesData;
	}

	protected override TabNode GetTabNodeData()
	{
		return null;
	}

	protected override Sprite GetItemSprite()
	{
		return ImageUtils.LoadSpriteFromFile(Main.modFolder + "/Assets/ScannerModule.png", (TextureFormat)25);
	}
}
