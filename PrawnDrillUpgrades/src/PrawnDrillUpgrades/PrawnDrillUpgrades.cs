using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Handlers;

namespace PrawnDrillArmUpgrades;

[BepInPlugin("de.cracky.prawndrillarmupgrades", "Prawn Drill Arm Upgrades", "0.9.3")]
[BepInDependency("com.snmodding.nautilus")]
[BepInProcess("Subnautica.exe")]
public class PrawnDrillArmUpgrades : BaseUnityPlugin
{
	internal static ManualLogSource Log;

	internal static TechType DrillMk2TechType;

	internal static TechType DrillMk3TechType;

	internal static ConfigEntry<float> Mk2SpeedMultiplier;

	internal static ConfigEntry<float> Mk3SpeedMultiplier;

	internal static ConfigEntry<bool> Mk3UltraMode50x;

	internal static ConfigEntry<float> Mk2YieldBonusPercent;

	internal static ConfigEntry<float> Mk3YieldBonusPercent;

	internal const float Mk3UltraDivider = 50f;

	internal const string WorkbenchTabId = "PDAU_Tab";

	private void Awake()
	{
		Log = Logger;
		BindConfigs();
		Localization.Register();
		new PrawnDrillArmUpgradesOptions();
		CraftTreeHandler.AddTabNode(CraftTree.Type.Workbench, WorkbenchTabId, "Prawn Drill Arm Upgrades", SpriteManager.Get(TechType.Exosuit));
		RegisterArms();
		ApplyPatches();
		Log.LogInfo("Prawn Drill Arm Upgrades 0.9.3 loaded.");
	}

	private void BindConfigs()
	{
		const string section = "Prawn Drill Arm Upgrades";

		Mk2SpeedMultiplier = Config.Bind(section, "MK2 speed multiplier", 5f,
			new ConfigDescription("Mining speed multiplier for the MK2 drill arm. Higher values mine resource deposits faster.",
				new AcceptableValueRange<float>(1f, 10f)));
		Mk3SpeedMultiplier = Config.Bind(section, "MK3 speed multiplier", 10f,
			new ConfigDescription("Mining speed multiplier for the MK3 drill arm. Higher values mine resource deposits faster.",
				new AcceptableValueRange<float>(1f, 10f)));
		Mk3UltraMode50x = Config.Bind(section, "MK3 Ultra Mode (50x)", false,
			new ConfigDescription("Overrides MK3 speed multiplier with 50x. Restart recommended."));
		Mk2YieldBonusPercent = Config.Bind(section, "MK2 ore yield bonus (%)", 25f,
			new ConfigDescription("Percentage bonus to ore yielded from deposits mined with the MK2 drill arm.",
				new AcceptableValueRange<float>(0f, 200f)));
		Mk3YieldBonusPercent = Config.Bind(section, "MK3 ore yield bonus (%)", 50f,
			new ConfigDescription("Percentage bonus to ore yielded from deposits mined with the MK3 drill arm.",
				new AcceptableValueRange<float>(0f, 200f)));
	}

	private void RegisterArms()
	{
		PrefabInfo mk2Info = PrefabInfo.WithTechType(
				"PrawnDrillArmMK2",
				"Prawn Drill Arm MK2",
				"Upgraded Prawn drill arm with increased drilling efficiency.",
				"English")
			.WithIcon(SpriteManager.Get(TechType.ExosuitDrillArmModule));
		DrillMk2TechType = mk2Info.TechType;

		CustomPrefab mk2 = new CustomPrefab(mk2Info);
		mk2.SetGameObject(new CloneTemplate(mk2Info, TechType.ExosuitDrillArmModule));
		mk2.SetEquipment(EquipmentType.ExosuitArm).WithQuickSlotType(QuickSlotType.Selectable);
		mk2.SetUnlock(TechType.ExosuitDrillArmModule, 1)
			.WithPdaGroupCategory(TechGroup.VehicleUpgrades, TechCategory.VehicleUpgrades);
		mk2.SetRecipe(new RecipeData
			{
				craftAmount = 1,
				Ingredients = new List<Ingredient>
				{
					new Ingredient(TechType.ExosuitDrillArmModule, 1),
					new Ingredient(TechType.PlasteelIngot, 5),
					new Ingredient(TechType.Diamond, 4),
					new Ingredient(TechType.Nickel, 4)
				}
			})
			.WithFabricatorType(CraftTree.Type.Workbench)
			.WithStepsToFabricatorTab(WorkbenchTabId)
			.WithCraftingTime(5f);
		mk2.Register();

		PrefabInfo mk3Info = PrefabInfo.WithTechType(
				"PrawnDrillArmMK3",
				"Prawn Drill Arm MK3",
				"Extreme end-game drill arm with massively increased power.",
				"English")
			.WithIcon(SpriteManager.Get(TechType.ExosuitDrillArmModule));
		DrillMk3TechType = mk3Info.TechType;

		CustomPrefab mk3 = new CustomPrefab(mk3Info);
		mk3.SetGameObject(new CloneTemplate(mk3Info, TechType.ExosuitDrillArmModule));
		mk3.SetEquipment(EquipmentType.ExosuitArm).WithQuickSlotType(QuickSlotType.Selectable);
		mk3.SetUnlock(DrillMk2TechType, 1)
			.WithPdaGroupCategory(TechGroup.VehicleUpgrades, TechCategory.VehicleUpgrades);
		mk3.SetRecipe(new RecipeData
			{
				craftAmount = 1,
				Ingredients = new List<Ingredient>
				{
					new Ingredient(DrillMk2TechType, 1),
					new Ingredient(TechType.PrecursorIonCrystal, 4),
					new Ingredient(TechType.AdvancedWiringKit, 4),
					new Ingredient(TechType.Kyanite, 5)
				}
			})
			.WithFabricatorType(CraftTree.Type.Workbench)
			.WithStepsToFabricatorTab(WorkbenchTabId)
			.WithCraftingTime(5f);
		mk3.Register();
	}

	private void ApplyPatches()
	{
		Harmony harmony = new Harmony("de.cracky.prawndrillarmupgrades");
		foreach (Type type in Assembly.GetExecutingAssembly().GetTypes())
		{
			if (type.GetCustomAttributes(typeof(HarmonyPatch), true).Length == 0)
			{
				continue;
			}

			try
			{
				harmony.CreateClassProcessor(type).Patch();
			}
			catch (Exception ex)
			{
				Logger.LogWarning("Prawn Drill Arm Upgrades: failed to apply patch " + type.Name + ": " + ex.Message);
			}
		}
	}

	internal static bool IsUpgradedDrill(TechType techType)
	{
		return techType != TechType.None && (techType == DrillMk2TechType || techType == DrillMk3TechType);
	}
}
