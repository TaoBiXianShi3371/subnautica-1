using System;
using System.Collections.Generic;
using HullReinforcementFix;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;

namespace HullReinforcementFix.Craftables;

/// <summary>
/// The Mk 2 and Mk 3 hull reinforcements. Both clone the vanilla Hull Reinforcement (Vehicle Armor Plating)
/// and stack on top of it: Mk 1 keeps 90% of the incoming damage per module, Mk 2 keeps 85%, Mk 3 keeps 80%,
/// and every module also removes a flat 20% once the stacking is applied.
/// </summary>
internal static class UpgradedHullReinforcement
{
	internal static TechType Mk2TechType { get; private set; }

	internal static TechType Mk3TechType { get; private set; }

	internal const float Mk1Retention = 0.9f;

	internal const float Mk2Retention = 0.85f;

	internal const float Mk3Retention = 0.8f;

	/// <summary>Flat reduction applied to the stacked retention factor, per the original design.</summary>
	internal const float FlatReduction = 0.2f;

	internal static void Patch(int markNumber)
	{
		string classId = $"HullReinforcementMK{markNumber}";
		Sprite icon = ImageUtils.LoadSpriteFromFile(
			$"{MainPlugin.ModFolder}/Assets/hullReinforcementMK{markNumber}.png", (TextureFormat)25);

		PrefabInfo info = PrefabInfo
			.WithTechType(classId, $"Hull Reinforcement MK{markNumber}", "Gives even further damage reduction")
			.WithIcon(icon);

		if (markNumber == 2)
		{
			Mk2TechType = info.TechType;
		}
		else
		{
			Mk3TechType = info.TechType;
		}

		var prefab = new CustomPrefab(info);
		prefab.SetGameObject(new CloneTemplate(info, TechType.VehicleArmorPlating));

		TechType previousMark = markNumber > 2
			? (TechType)Enum.Parse(typeof(TechType), $"HullReinforcementMK{markNumber - 1}")
			: TechType.VehicleArmorPlating;

		// The recipe is only attached when the modules are enabled; otherwise they stay registered (so old
		// saves keep resolving the TechType) but cannot be crafted.
		prefab.SetUnlock(TechType.CyclopsHullModule1);
		prefab.SetEquipment(EquipmentType.VehicleModule).WithQuickSlotType(QuickSlotType.Passive);

		if (MainPlugin.EnableBetterUpgradeModules.Value)
		{
			prefab.SetRecipe(new RecipeData
				{
					craftAmount = 1,
					Ingredients = new List<Ingredient>
					{
						new Ingredient(previousMark, 1),
						new Ingredient(markNumber == 2 ? TechType.Nickel : TechType.Kyanite, markNumber == 2 ? 2 : 1),
						new Ingredient(markNumber == 2 ? TechType.AluminumOxide : TechType.EnameledGlass, 3),
						new Ingredient(markNumber == 2 ? TechType.Lithium : TechType.Diamond, 2)
					}
				})
				.WithFabricatorType(CraftTree.Type.SeamothUpgrades)
				.WithStepsToFabricatorTab("CommonModules")
				.WithCraftingTime(5f);
		}

		prefab.Register();

		if (MainPlugin.EnableBetterUpgradeModules.Value)
		{
			CraftDataHandler.RemoveFromGroup(TechGroup.Resources, TechCategory.BasicMaterials, info.TechType);
			CraftDataHandler.AddToGroup(TechGroup.VehicleUpgrades, TechCategory.VehicleUpgrades, info.TechType);
		}
	}
}
