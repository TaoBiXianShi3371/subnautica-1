using System;
using System.Collections.Generic;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using SeamothAirBladder.Mono;
using SeamothAirBladder.Utilities;
using UnityEngine;

namespace SeamothAirBladder.Items;

public class SeamothAirBladderModule
{
	public static string ClassID = "SeamothAirBladderModule";

	public static TechType TechType { get; private set; } = TechType.None;

	public PrefabInfo Info { get; private set; }

	public SeamothAirBladderModule()
	{
		Sprite icon = ResourceHandler.LoadSpriteFromFile("Assets/Sprite/seamothairbladder.png");
		if (icon != null)
		{
			icon.name = "seamothairbladder";
		}
		else
		{
			Plugin.Log?.LogError("Failed to load Seamoth Air Bladder module icon sprite.");
		}

		PrefabInfo info = PrefabInfo.WithTechType(
			ClassID,
			"Seamoth air bladder",
			"A module that increases the Seamoth's buoyancy, allowing it to ascend quickly.",
			"English",
			false,
			Assembly.GetExecutingAssembly());
		info = info.WithSizeInInventory(new Vector2int(1, 1));
		Info = info.WithIcon(icon);
		TechType = Info.TechType;
	}

	public void Patch()
	{
		RecipeData recipe = new RecipeData
		{
			craftAmount = 1,
			Ingredients = new List<Ingredient>(3)
			{
				new Ingredient(TechType.WiringKit, 1),
				new Ingredient(TechType.Silicone, 4),
				new Ingredient(TechType.Bladderfish, 4)
			}
		};

		CustomPrefab prefab = new CustomPrefab(Info);
		CloneTemplate template = new CloneTemplate(Info, TechType.SeamothTorpedoModule);
		prefab.SetGameObject(template);

		prefab.SetUnlock(TechType.WiringKit, 1)
			.WithPdaGroupCategoryAfter(TechGroup.VehicleUpgrades, TechCategory.VehicleUpgrades, TechType.SeamothSonarModule)
			.WithCompoundTechsForUnlock(new List<TechType>
			{
				TechType.Silicone,
				TechType.Bladderfish
			});

		prefab.SetVehicleUpgradeModule(EquipmentType.SeamothModule, QuickSlotType.Selectable)
			.WithEnergyCost(0.0)
			.WithOnModuleAdded(OnModuleAdded)
			.WithOnModuleRemoved(OnModuleRemoved)
			.WithOnModuleUsed(OnModuleUsed);

		prefab.SetRecipe(recipe)
			.WithCraftingTime(2.5f)
			.WithFabricatorType(CraftTree.Type.SeamothUpgrades)
			.WithStepsToFabricatorTab("SeamothModules");

		prefab.Register();
	}

	private void OnModuleAdded(Vehicle vehicle, int slotID)
	{
		SeamothAirBladderBehavior behavior = vehicle.gameObject.GetComponent<SeamothAirBladderBehavior>();
		if (behavior == null)
		{
			behavior = Radical.EnsureComponent<SeamothAirBladderBehavior>(vehicle.gameObject);
		}

		behavior?.RefreshBarPosition();
	}

	private void OnModuleRemoved(Vehicle vehicle, int slotID)
	{
		if (vehicle.gameObject.TryGetComponent<SeamothAirBladderBehavior>(out SeamothAirBladderBehavior behavior))
		{
			behavior?.RefreshBarPosition();
		}
	}

	private void OnModuleUsed(Vehicle vehicle, int slotID, float charge, float chargeScalar)
	{
		SeamothAirBladderBehavior behavior = vehicle.gameObject.GetComponent<SeamothAirBladderBehavior>();
		if (behavior == null)
		{
			behavior = Radical.EnsureComponent<SeamothAirBladderBehavior>(vehicle.gameObject);
		}

		try
		{
			if (behavior.IsInflated)
			{
				behavior.Deflate();
			}
			else
			{
				behavior.Inflate();
			}
		}
		catch (Exception ex)
		{
			Plugin.Log?.LogError("Error while using seamoth air bladder module: " + ex.Message + "\n" + ex.StackTrace);
		}
	}
}
