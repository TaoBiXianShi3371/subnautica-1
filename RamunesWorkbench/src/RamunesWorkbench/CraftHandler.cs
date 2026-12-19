using Nautilus.Handlers;
using RamuneLib.Utils;
using UnityEngine;

namespace Ramune.RamunesWorkbench;

public static class CraftHandler
{
	public static bool IsInitialized;

	public static void Initialize()
	{
		AddTab("Tools", Localization.TabName("ramune.rw.tab.tools", "Tools"), ImageUtils.GetSprite("TabTools"));
		AddTab("Equipment", Localization.TabName("ramune.rw.tab.equipment", "Equipment"), ImageUtils.GetSprite("TabEquipment"));
		AddTab("Consumables", Localization.TabName("ramune.rw.tab.consumables", "Consumables"), ImageUtils.GetSprite("TabConsumables"));
		AddTab("Power", Localization.TabName("ramune.rw.tab.power", "Power"), ImageUtils.GetSprite("TabPower"));
		AddTab("Batteries", Localization.TabName("ramune.rw.tab.batteries", "Batteries"), ImageUtils.GetSprite(TechType.Battery), "Power");
		AddTab("PowerCells", Localization.TabName("ramune.rw.tab.powercells", "Power cells"), ImageUtils.GetSprite(TechType.PowerCell), "Power");
		AddTab("Modules", Localization.TabName("ramune.rw.tab.modules", "Modules"), ImageUtils.GetSprite("TabModules"));
		AddTab("Seamoth", Localization.TabName("ramune.rw.tab.seamoth", "Seamoth"), ImageUtils.GetSprite(TechType.Seamoth), "Modules");
		AddTab("Prawn suit", Localization.TabName("ramune.rw.tab.prawnsuit", "Prawn suit"), ImageUtils.GetSprite(TechType.Exosuit), "Modules");
		AddTab("Cyclops", Localization.TabName("ramune.rw.tab.cyclops", "Cyclops"), ImageUtils.GetSprite(TechType.Cyclops), "Modules");
		IsInitialized = true;
	}

	public static void AddCraft(string techType)
	{
		if (EnumHandler.TryGetValue(techType, out TechType value))
		{
			CraftTreeHandler.AddCraftingNode(Prefabs.Buildables.RamunesWorkbench.craftTreeType, value);
		}
	}

	public static void AddCraft(TechType techType)
	{
		CraftTreeHandler.AddCraftingNode(Prefabs.Buildables.RamunesWorkbench.craftTreeType, techType);
	}

	public static void AddCraft(string techType, params string[] stepsToTab)
	{
		if (EnumHandler.TryGetValue(techType, out TechType value))
		{
			CraftTreeHandler.AddCraftingNode(Prefabs.Buildables.RamunesWorkbench.craftTreeType, value, stepsToTab);
		}
	}

	public static void AddCraft(TechType techType, params string[] stepsToTab)
	{
		CraftTreeHandler.AddCraftingNode(Prefabs.Buildables.RamunesWorkbench.craftTreeType, techType, stepsToTab);
	}

	public static void AddTab(string name, Sprite sprite)
	{
		CraftTreeHandler.AddTabNode(Prefabs.Buildables.RamunesWorkbench.craftTreeType, name, name, sprite);
	}

	public static void AddTab(string name, TechType techType)
	{
		CraftTreeHandler.AddTabNode(Prefabs.Buildables.RamunesWorkbench.craftTreeType, name, name, ImageUtils.GetSprite(techType));
	}

	public static void AddTab(string name, Sprite sprite, params string[] stepsToTab)
	{
		CraftTreeHandler.AddTabNode(Prefabs.Buildables.RamunesWorkbench.craftTreeType, name, name, sprite, stepsToTab);
	}

	public static void AddTab(string name, TechType techType, params string[] stepsToTab)
	{
		CraftTreeHandler.AddTabNode(Prefabs.Buildables.RamunesWorkbench.craftTreeType, name, name, ImageUtils.GetSprite(techType), stepsToTab);
	}

	public static void AddTab(string id, string name, Sprite sprite, params string[] stepsToTab)
	{
		CraftTreeHandler.AddTabNode(Prefabs.Buildables.RamunesWorkbench.craftTreeType, id, name, sprite, stepsToTab);
	}

	public static void AddTab(string id, string name, TechType techType, params string[] stepsToTab)
	{
		CraftTreeHandler.AddTabNode(Prefabs.Buildables.RamunesWorkbench.craftTreeType, id, name, ImageUtils.GetSprite(techType), stepsToTab);
	}
}
