using System;
using System.Collections.Generic;
using BepInEx;
using BepInEx.Bootstrap;
using Common;
using CustomBatteries.Items;
using CustomBatteries.PackReading;
using CustomBatteries.Patchers;
using CustomBatteries.Patches;
using HarmonyLib;
using Nautilus.Assets;
using Nautilus.Handlers;
using UnityEngine;

namespace CustomBatteries;

[BepInPlugin("com.mrpurple6411.CustomBatteries", "Custom Batteries (Purple Edition)", "1.0.3")]
[BepInDependency("com.snmodding.nautilus", "1.0.0.56")]
[BepInIncompatibility("com.ahk1221.smlhelper")]
[BepInProcess("Subnautica.exe")]
public class Plugin : BaseUnityPlugin
{
	private void Awake()
	{
		Localization.Register();
		try
		{
			PatchCraftingTabs();
		}
		catch (Exception ex)
		{
			QuickLogger.Error("Failed to patch crafting tabs.", ex);
		}
		try
		{
			PackReader.PatchTextPacks();
		}
		catch (Exception ex)
		{
			QuickLogger.Error("Failed to load text packs.", ex);
		}
		try
		{
			Harmony harmony = new Harmony("com.mrpurple6411.CustomBatteries");
			EnergyMixinPatcher.Patch(harmony);
			ChargerPatcher.Patch(harmony);
			LegacyUnlockPatch.Patch(harmony);
		}
		catch (Exception ex)
		{
			QuickLogger.Error("Failed to apply Harmony patches.", ex);
		}
		QuickLogger.Info("Custom Batteries ready: " + CbDatabase.BatteryItems.Count + " battery type(s), " + CbDatabase.PowerCellItems.Count + " power cell type(s).");
	}

	internal static void PatchCraftingTabs()
	{
		CraftTreeHandler.RemoveNode(CraftTree.Type.Fabricator, "Resources", "Electronics", TechType.Battery.ToString());
		CraftTreeHandler.RemoveNode(CraftTree.Type.Fabricator, "Resources", "Electronics", TechType.PrecursorIonBattery.ToString());
		CraftTreeHandler.RemoveNode(CraftTree.Type.Fabricator, "Resources", "Electronics", TechType.PowerCell.ToString());
		CraftTreeHandler.RemoveNode(CraftTree.Type.Fabricator, "Resources", "Electronics", TechType.PrecursorIonPowerCell.ToString());
		if (Chainloader.PluginInfos.ContainsKey("com.github.tinyhoot.DeathrunRemade"))
		{
			if (EnumHandler.TryGetValue<TechType>("deathrunremade_acidbattery", out TechType acidBattery))
			{
				CraftTreeHandler.RemoveNode(CraftTree.Type.Fabricator, "Resources", "Electronics", acidBattery.ToString());
				CraftTreeHandler.AddCraftingNode(CraftTree.Type.Fabricator, acidBattery, CbDatabase.BatteryCraftPath);
			}
			if (EnumHandler.TryGetValue<TechType>("deathrunremade_acidpowercell", out TechType acidPowerCell))
			{
				CraftTreeHandler.RemoveNode(CraftTree.Type.Fabricator, "Resources", "Electronics", acidPowerCell.ToString());
				CraftTreeHandler.AddCraftingNode(CraftTree.Type.Fabricator, acidPowerCell, CbDatabase.PowCellCraftPath);
			}
		}
		CraftTreeHandler.AddTabNode(CraftTree.Type.Fabricator, "BatteryTab", "Batteries", SpriteManager.Get(TechType.Battery), "Resources");
		CraftTreeHandler.AddTabNode(CraftTree.Type.Fabricator, "PowCellTab", "Power Cells", SpriteManager.Get(TechType.PowerCell), "Resources");
		CraftTreeHandler.AddCraftingNode(CraftTree.Type.Fabricator, TechType.Battery, CbDatabase.BatteryCraftPath);
		CraftTreeHandler.AddCraftingNode(CraftTree.Type.Fabricator, TechType.PrecursorIonBattery, CbDatabase.BatteryCraftPath);
		CraftTreeHandler.AddCraftingNode(CraftTree.Type.Fabricator, TechType.PowerCell, CbDatabase.PowCellCraftPath);
		CraftTreeHandler.AddCraftingNode(CraftTree.Type.Fabricator, TechType.PrecursorIonPowerCell, CbDatabase.PowCellCraftPath);
	}

	public void Start()
	{
		UpdateCollection(CbDatabase.BatteryChargerCompatibleTech, CbDatabase.BatteryItems);
		UpdateCollection(CbDatabase.PowerCellChargerCompatibleTech, CbDatabase.PowerCellItems);
	}

	private static void UpdateCollection(HashSet<TechType> compatibleTech, List<CbCore> toBeAdded)
	{
		if (toBeAdded.Count == 0)
		{
			return;
		}
		for (int num = toBeAdded.Count - 1; num >= 0; num--)
		{
			CbCore cbCore = toBeAdded[num];
			TechType techType = cbCore.Info.TechType;
			if (!compatibleTech.Contains(techType))
			{
				compatibleTech.Add(techType);
			}
		}
	}
}
