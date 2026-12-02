using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Nautilus.Assets;
using Nautilus.Crafting;
using Nautilus.Utility;
using NautilusExpander;
using UnityEngine;

namespace RepairModule;

internal class RepairModulePrefab : ModPrefab_Craftable
{
	public static TechType TechTypeID { get; private set; }

	[SetsRequiredMembers]
	internal RepairModulePrefab()
		: base(techTypeName: "RepairModule",
			friendlyName: "Repair Module",
			description: "Allows to repair damaged Vehicles from inside.",
			template: TechType.SeamothSonarModule,
			gamerResourceFileName: null,
			requiredAnalysis: TechType.BaseUpgradeConsole,
			groupForPDA: TechGroup.VehicleUpgrades,
			categoryForPDA: TechCategory.VehicleUpgrades,
			equipmentType: EquipmentType.VehicleModule,
			quickSlotType: QuickSlotType.Toggleable,
			backgroundType: CraftData.BackgroundType.Normal,
			itemSize: new Vector2int(1, 1),
			fragment: null)
	{
	}

	protected override void PrePatch()
	{
	}

	protected override void PostPatch()
	{
		PrefabInfo info = ((CustomPrefab)this).Info;
		TechTypeID = info.TechType;
	}

	protected override RecipeData GetRecipe()
	{
		return new RecipeData
		{
			craftAmount = 1,
			Ingredients = new List<Ingredient>
			{
				new Ingredient(TechType.Welder, 1),
				new Ingredient(TechType.AdvancedWiringKit, 1)
			}
		};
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
		return new CrafTreeTypesData
		{
			TreeTypes = new List<CraftTreeType>
			{
				new CraftTreeType(CraftTree.Type.SeamothUpgrades, new[] { "CommonModules" })
			}
		};
	}

	protected override TabNode GetTabNodeData()
	{
		return null;
	}

	protected override Sprite GetItemSprite()
	{
		return ImageUtils.LoadSpriteFromFile(Main.modFolder + "/Assets/RepairModule.png", (TextureFormat)25);
	}
}
