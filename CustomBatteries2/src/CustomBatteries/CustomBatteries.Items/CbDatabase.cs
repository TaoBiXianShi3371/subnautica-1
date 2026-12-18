using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx.Bootstrap;
using CustomBatteries.API;
using HarmonyLib;

namespace CustomBatteries.Items;

internal static class CbDatabase
{
	public const string BatteryCraftTab = "BatteryTab";

	public const string PowCellCraftTab = "PowCellTab";

	public const string ElecCraftTab = "Electronics";

	public const string ResCraftTab = "Resources";

	public static readonly string[] BatteryCraftPath = new string[2] { "Resources", "BatteryTab" };

	public static readonly string[] PowCellCraftPath = new string[2] { "Resources", "PowCellTab" };

	private static bool? _placeBatteriesFeatureEnabled = null;

	public static string ExecutingFolder { get; } = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);


	public static List<CbCore> BatteryItems { get; } = new List<CbCore>();


	public static List<CbCore> PowerCellItems { get; } = new List<CbCore>();


	public static Dictionary<TechType, CBModelData> BatteryModels { get; } = new Dictionary<TechType, CBModelData>();


	public static Dictionary<TechType, CBModelData> PowerCellModels { get; } = new Dictionary<TechType, CBModelData>();


	public static HashSet<TechType> TrackItems { get; } = new HashSet<TechType>();


	private static readonly AccessTools.FieldRef<HashSet<TechType>> BatteryChargerCompatible =
		AccessTools.StaticFieldRefAccess<HashSet<TechType>>(AccessTools.Field(typeof(BatteryCharger), "compatibleTech"));

	private static readonly AccessTools.FieldRef<HashSet<TechType>> PowerCellChargerCompatible =
		AccessTools.StaticFieldRefAccess<HashSet<TechType>>(AccessTools.Field(typeof(PowerCellCharger), "compatibleTech"));

	public static HashSet<TechType> BatteryChargerCompatibleTech => BatteryChargerCompatible();

	public static HashSet<TechType> PowerCellChargerCompatibleTech => PowerCellChargerCompatible();

	public static bool PlaceBatteriesFeatureEnabled
	{
		get
		{
			if (!_placeBatteriesFeatureEnabled.HasValue && Chainloader.PluginInfos.TryGetValue("com.osubmarin.decorationsmod", out var value))
			{
				Type type = ((object)value).GetType().Assembly.GetType("DecorationsMod.ConfigSwitcher", throwOnError: false);
				if (type != null)
				{
					FieldInfo field = type.GetField("EnablePlaceBatteries", BindingFlags.Static | BindingFlags.Public);
					if (field != null)
					{
						_placeBatteriesFeatureEnabled = (bool)field.GetValue(null);
					}
				}
			}
			return _placeBatteriesFeatureEnabled.HasValue && _placeBatteriesFeatureEnabled.Value;
		}
	}
}
