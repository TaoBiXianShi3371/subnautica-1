using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace CustomInventoryColors;

internal static class BackgroundTypeAssociations
{
	private static bool _initializedDictionary;

	private static Dictionary<TechType, string> _customCategorizations;

	public const string Category_Creatures = "Creatures";

	public const string Category_Precursor = "Precursor";

	public const string Category_Tools = "Tools";

	public const string Category_Equipment = "Equipment";

	public const string Category_Machines = "Machines";

	public const string Category_Food = "Food";

	public const string Category_Drinks = "Drinks";

	public const string Category_UpgradeModules = "Upgrade Modules";

	public const string Category_Vehicles = "Vehicles";

	public const string Category_Buildable = "Buildable";

	private static readonly BackgroundType CreatureBackgroundType = new BackgroundType(Category_Creatures);

	private static readonly BackgroundType PrecursorBackgroundType = new BackgroundType(Category_Precursor);

	private static readonly BackgroundType ToolsBackgroundType = new BackgroundType(Category_Tools);

	private static readonly BackgroundType EquipmentBackgroundType = new BackgroundType(Category_Equipment);

	private static readonly BackgroundType MachinesBackgroundType = new BackgroundType(Category_Machines);

	private static readonly BackgroundType FoodBackgroundType = new BackgroundType(Category_Food);

	private static readonly BackgroundType DrinksBackgroundType = new BackgroundType(Category_Drinks);

	private static readonly BackgroundType UpgradeModuleBackgroundType = new BackgroundType(Category_UpgradeModules);

	private static readonly BackgroundType VehiclesBackgroundType = new BackgroundType(Category_Vehicles);

	private static readonly BackgroundType BuildableBackgroundType = new BackgroundType(Category_Buildable);

	private static readonly int BackgroundTypeTechDataKey = TechData.PropertyToID("backgroundType");

	private const int LastVanillaBackgroundType = 6;

	private static readonly HashSet<TechGroup> BuildableTechGroups = new HashSet<TechGroup>
	{
		TechGroup.BasePieces,
		TechGroup.ExteriorModules,
		TechGroup.InteriorPieces,
		TechGroup.InteriorModules,
		TechGroup.Miscellaneous
	};

	// The upstream mod was compiled against a publicized game assembly and accessed these private fields directly.
	private static readonly FieldInfo BehaviourTypeListField = AccessTools.Field(typeof(CreatureData), "behaviourTypeList");

	private static readonly FieldInfo CraftGroupsField = AccessTools.Field(typeof(CraftData), "groups");

	private static readonly FieldInfo TechMappingField = AccessTools.Field(typeof(CraftData), "techMapping");

	private static readonly AccessTools.FieldRef<JsonValue, JsonValue.Type> JsonValueTypeRef =
		AccessTools.FieldRefAccess<JsonValue, JsonValue.Type>("propertyType");

	private const int SeamothTechType = 2000;

	private const int ExosuitTechType = 2001;

	private const int CyclopsTechType = 2003;

	private const int RocketBaseTechType = 5900;

	public static BackgroundType GetBackgroundType(TechType tech)
	{
		if (!_initializedDictionary)
		{
			PopulateDictionary();
		}
		if (HasCustomBackgroundSet(tech) || _customCategorizations == null || !_customCategorizations.TryGetValue(tech, out string value))
		{
			return new BackgroundType(TechData.GetBackgroundType(tech));
		}
		switch (value)
		{
			case Category_Creatures:
				return CreatureBackgroundType;
			case Category_Precursor:
				return PrecursorBackgroundType;
			case Category_Tools:
				return ToolsBackgroundType;
			case Category_Equipment:
				return EquipmentBackgroundType;
			case Category_Machines:
				return MachinesBackgroundType;
			case Category_Food:
				return FoodBackgroundType;
			case Category_Drinks:
				return DrinksBackgroundType;
			case Category_UpgradeModules:
				return UpgradeModuleBackgroundType;
			case Category_Vehicles:
				return VehiclesBackgroundType;
			case Category_Buildable:
				return BuildableBackgroundType;
			default:
				return new BackgroundType(TechData.GetBackgroundType(tech));
		}
	}

	private static bool HasCustomBackgroundSet(TechType techType)
	{
		if (!TechData.TryGetValue(techType, out JsonValue value) || value == null)
		{
			return false;
		}
		Dictionary<int, JsonValue>.KeyCollection keys = value.Keys;
		if (keys == null || !((ICollection<int>)keys).Contains(BackgroundTypeTechDataKey))
		{
			return false;
		}
		JsonValue val = value[BackgroundTypeTechDataKey];
		if (val == null || JsonValueTypeRef(val) != JsonValue.Type.Int)
		{
			return false;
		}
		return val.GetInt(0) > LastVanillaBackgroundType;
	}

	public static void RefreshAllBackgroundTypes()
	{
		PopulateDictionary();
	}

	private static void PopulateDictionary()
	{
		_customCategorizations ??= new Dictionary<TechType, string>();

		if (BehaviourTypeListField?.GetValue(null) is Dictionary<TechType, BehaviourType> behaviourTypeList)
		{
			foreach (KeyValuePair<TechType, BehaviourType> behaviourType in behaviourTypeList)
			{
				TechType key = behaviourType.Key;
				int id = (int)key;
				if (id == SeamothTechType || id == ExosuitTechType || id == CyclopsTechType || id == RocketBaseTechType)
				{
					continue;
				}
				_customCategorizations[behaviourType.Key] = Category_Creatures;
			}
		}

		if (CraftGroupsField?.GetValue(null) is Dictionary<TechGroup, Dictionary<TechCategory, List<TechType>>> groups)
		{
			foreach (KeyValuePair<TechGroup, Dictionary<TechCategory, List<TechType>>> group in groups)
			{
				if (group.Value.TryGetValue(TechCategory.Equipment, out List<TechType> equipment))
				{
					equipment.ForEach(delegate(TechType tt)
					{
						_customCategorizations[tt] = Category_Equipment;
					});
				}
				if (group.Value.TryGetValue(TechCategory.Tools, out List<TechType> tools))
				{
					tools.ForEach(delegate(TechType tt)
					{
						_customCategorizations[tt] = Category_Tools;
					});
				}
				if (group.Value.TryGetValue(TechCategory.Machines, out List<TechType> machines))
				{
					machines.ForEach(delegate(TechType tt)
					{
						_customCategorizations[tt] = Category_Machines;
					});
				}
				if (group.Value.TryGetValue(TechCategory.CookedFood, out List<TechType> cooked))
				{
					cooked.ForEach(delegate(TechType tt)
					{
						_customCategorizations[tt] = Category_Food;
					});
				}
				if (group.Value.TryGetValue(TechCategory.CuredFood, out List<TechType> cured))
				{
					cured.ForEach(delegate(TechType tt)
					{
						_customCategorizations[tt] = Category_Food;
					});
				}
				if (group.Value.TryGetValue(TechCategory.Water, out List<TechType> water))
				{
					water.ForEach(delegate(TechType tt)
					{
						_customCategorizations[tt] = Category_Drinks;
					});
				}
				if (group.Value.TryGetValue(TechCategory.MapRoomUpgrades, out List<TechType> mapRoomUpgrades))
				{
					mapRoomUpgrades.ForEach(delegate(TechType tt)
					{
						_customCategorizations[tt] = Category_UpgradeModules;
					});
				}
				if (group.Value.TryGetValue(TechCategory.Workbench, out List<TechType> workbench))
				{
					workbench.ForEach(delegate(TechType tt)
					{
						string category = Category_Equipment;
						EquipmentType equipmentType = TechData.GetEquipmentType(tt);
						if (equipmentType == EquipmentType.Hand)
						{
							category = Category_Tools;
						}
						if (IsUpgradeModuleEquipment(equipmentType))
						{
							category = Category_UpgradeModules;
						}
						_customCategorizations[tt] = category;
					});
				}
				if (!BuildableTechGroups.Contains(group.Key))
				{
					continue;
				}
				foreach (KeyValuePair<TechCategory, List<TechType>> item in group.Value)
				{
					item.Value.ForEach(delegate(TechType tt)
					{
						_customCategorizations[tt] = Category_Buildable;
					});
				}
			}
		}

		if (TechMappingField?.GetValue(null) is Dictionary<TechType, string> techMapping)
		{
			foreach (KeyValuePair<TechType, string> item in techMapping)
			{
				AutomaticallyCategorize(item.Key);
			}
		}
		_initializedDictionary = true;
	}

	// Compiler-generated unsigned range checks from the upstream DLL:
	// (uint)(equipmentType - 8) <= 1 covers CyclopsModule/VehicleModule, (uint)(equipmentType - 13) <= 1 covers SeamothModule/ExosuitModule.
	private static bool IsUpgradeModuleEquipment(EquipmentType equipmentType)
	{
		int value = (int)equipmentType;
		return (uint)(value - 8) <= 1u || (uint)(value - 13) <= 1u;
	}

	// (uint)(equipmentType - 2) <= 5 covers Head..Chip, plus DecoySlot.
	private static bool IsEquipmentSlot(EquipmentType equipmentType)
	{
		int value = (int)equipmentType;
		return (uint)(value - 2) <= 5u || equipmentType == EquipmentType.DecoySlot;
	}

	private static void AutomaticallyCategorize(TechType techType)
	{
		if ((int)techType == 0)
		{
			return;
		}
		string text = techType.ToString();
		if (text.StartsWith("cooked", StringComparison.OrdinalIgnoreCase) || text.StartsWith("cured", StringComparison.OrdinalIgnoreCase))
		{
			_customCategorizations[techType] = Category_Food;
			return;
		}
		if (text.StartsWith("precursorkey_", StringComparison.OrdinalIgnoreCase))
		{
			_customCategorizations[techType] = Category_Precursor;
			return;
		}
		if (text.StartsWith("precursorion", StringComparison.OrdinalIgnoreCase))
		{
			_customCategorizations[techType] = Category_Precursor;
			return;
		}
		if (text.EndsWith("torpedo", StringComparison.OrdinalIgnoreCase))
		{
			_customCategorizations[techType] = Category_UpgradeModules;
			return;
		}
		EquipmentType equipmentType = TechData.GetEquipmentType(techType);
		if (IsUpgradeModuleEquipment(equipmentType))
		{
			_customCategorizations[techType] = Category_UpgradeModules;
		}
		if (IsEquipmentSlot(equipmentType))
		{
			_customCategorizations[techType] = Category_Equipment;
		}
		if (GetIsVehicle(techType))
		{
			_customCategorizations[techType] = Category_Vehicles;
		}
	}

	private static bool GetIsVehicle(TechType techType)
	{
		CraftTree tree = CraftTree.GetTree(CraftTree.Type.Constructor);
		if (tree == null)
		{
			return false;
		}
		foreach (CraftNode node in tree.nodes)
		{
			if (GetIsVehicle(techType, node))
			{
				return true;
			}
		}
		return false;
	}

	private static bool GetIsVehicle(TechType techType, CraftNode root)
	{
		foreach (CraftNode item in root)
		{
			if (item.techType0 == techType)
			{
				return true;
			}
			if (GetIsVehicle(techType, item))
			{
				return true;
			}
		}
		return false;
	}
}
