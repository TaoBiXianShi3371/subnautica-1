using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Nautilus.Assets;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using NautilusExpander;
using UnityEngine;

namespace SeamothEnergyShield;

internal class SeamothShieldPrefab : ModPrefab_Craftable
{
	public static TechType TechTypeID { get; private set; }

	[SetsRequiredMembers]
	internal SeamothShieldPrefab()
		: base("SeamothEnergyShield", "Seamoth Energy Shield", "Allows Seamoth to use a miniaturized Cyclops energy shield.", (TechType)2104, null, TechType.SeamothBlueprint, (TechGroup)6, (TechCategory)11, (EquipmentType)13, (QuickSlotType)6, (CraftData.BackgroundType)0, new Vector2int(1, 1), null)
	{
	}

	protected override void PrePatch()
	{
		Localization.Register(Main.modFolder);
	}

	protected override void PostPatch()
	{
		PrefabInfo info = ((CustomPrefab)this).Info;
		TechTypeID = info.TechType;

		// A save can unlock the Seamoth through either the blueprint entry (fragment scans) or the
		// vehicle tech itself, so both are treated as the unlock condition.
		KnownTechHandler.SetAnalysisTechEntry(TechType.Seamoth, new TechType[1] { TechTypeID }, UnlockMessage);
	}

	protected override RecipeData GetRecipe()
	{
		RecipeData val = new RecipeData();
		val.craftAmount = 1;
		val.Ingredients = new List<Ingredient>
		{
			new Ingredient(TechType.ComputerChip, 1),
			new Ingredient(TechType.AdvancedWiringKit, 1),
			new Ingredient(TechType.Lithium, 1),
			new Ingredient(TechType.Magnetite, 1),
			new Ingredient(TechType.Diamond, 5)
		};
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
			new CraftTreeType(CraftTree.Type.SeamothUpgrades, new string[1] { "SeamothModules" })
		};
		return crafTreeTypesData;
	}

	protected override TabNode GetTabNodeData()
	{
		return null;
	}

	protected override Sprite GetItemSprite()
	{
		return ImageUtils.LoadSpriteFromFile(Main.modFolder + "/Assets/SeamothEnergyShield.png", (TextureFormat)25);
	}
}
