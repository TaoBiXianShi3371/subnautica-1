using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BepInEx.Logging;
using HarmonyLib;
using MoreModifiedItems.BasicEquipment;
using Nautilus.Assets;
using UnityEngine;

namespace MoreModifiedItems.Patchers;

[HarmonyPatch(typeof(Player))]
internal static class PlayerPatcher
{
	private const string tankSlot = "Tank";

	private static bool equipped = false;

	private static readonly List<Oxygen> sources = new List<Oxygen>();

	public static OxygenManager OxygenManager { get; private set; }

	public static ItemsContainer Container { get; private set; }

	public static Equipment Equipment { get; private set; }

	[HarmonyPatch("Start")]
	[HarmonyPostfix]
	internal static void Player_Start_Postfix(Player __instance)
	{
		OxygenManager = __instance.oxygenMgr;
		Container = Inventory.main.container;
		Equipment = Inventory.main.equipment;
		List<InventoryItem> items = new List<InventoryItem>();
		foreach (TechType type in Container.GetItemTypes())
		{
			items.AddRange(Container.GetItems(type));
		}
		foreach (InventoryItem item in items)
		{
			Oxygen component = item.item.gameObject.GetComponent<Oxygen>();
			if (component != null)
			{
				sources.Add(component);
			}
		}
		Container.onAddItem += OnAddItem;
		Container.onRemoveItem += OnRemoveItem;
		Equipment.onEquip += OnEquip;
		Equipment.onUnequip += OnUnequip;
		TechType techTypeInSlot = Equipment.GetTechTypeInSlot("Tank");
		PrefabInfo info = ScubaManifold.Instance.Info;
		equipped = techTypeInSlot == info.TechType;
		ManualLogSource log = Plugin.Log;
		object arg = techTypeInSlot;
		info = ScubaManifold.Instance.Info;
		log.LogDebug($"Equipped: {arg} == {info.TechType}? {equipped}");
		if (equipped)
		{
			foreach (Oxygen oxygenSource in sources) OxygenManager.RegisterSource(oxygenSource);
		}
	}

	private static void OnUnequip(string slot, InventoryItem item)
	{
		if (!(slot != "Tank") && equipped)
		{
			equipped = false;
			foreach (Oxygen oxygenSource in sources) OxygenManager.UnregisterSource(oxygenSource);
		}
	}

	private static void OnEquip(string slot, InventoryItem item)
	{
		if (!(slot != "Tank"))
		{
			TechType? obj;
			if (item == null)
			{
				obj = null;
			}
			else
			{
				Pickupable item2 = item.item;
				obj = ((item2 != null) ? new TechType?(item2.GetTechType()) : null);
			}
			TechType? val = obj;
			TechType? val2 = val;
			PrefabInfo info = ScubaManifold.Instance.Info;
			equipped = val2 == (TechType?)info.TechType;
			ManualLogSource log = Plugin.Log;
			object arg = val;
			info = ScubaManifold.Instance.Info;
			log.LogDebug($"Equipped: {arg} == {info.TechType}? {equipped}");
			if (equipped)
			{
				foreach (Oxygen oxygenSource in sources) OxygenManager.RegisterSource(oxygenSource);
			}
			else
			{
				foreach (Oxygen oxygenSource in sources) OxygenManager.UnregisterSource(oxygenSource);
			}
		}
	}

	private static void OnRemoveItem(InventoryItem item)
	{
		object obj;
		if (item == null)
		{
			obj = null;
		}
		else
		{
			Pickupable item2 = item.item;
			if (item2 == null)
			{
				obj = null;
			}
			else
			{
				GameObject gameObject = item2.gameObject;
				obj = ((gameObject != null) ? gameObject.GetComponent<Oxygen>() : null);
			}
		}
		Oxygen val = (Oxygen)obj;
		if (val != null)
		{
			sources.Remove(val);
			if (equipped)
			{
				OxygenManager.UnregisterSource(val);
			}
		}
	}

	private static void OnAddItem(InventoryItem item)
	{
		object obj;
		if (item == null)
		{
			obj = null;
		}
		else
		{
			Pickupable item2 = item.item;
			if (item2 == null)
			{
				obj = null;
			}
			else
			{
				GameObject gameObject = item2.gameObject;
				obj = ((gameObject != null) ? gameObject.GetComponent<Oxygen>() : null);
			}
		}
		Oxygen val = (Oxygen)obj;
		if (val != null)
		{
			sources.Add(val);
			if (equipped)
			{
				OxygenManager.RegisterSource((IOxygenSource)(object)val);
			}
		}
	}
}
