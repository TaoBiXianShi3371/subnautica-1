using System;
using System.Collections.Generic;
using System.Reflection;
using Common;
using CustomBatteries.Items;
using Nautilus.Assets;

namespace CustomBatteries.API;

public class CustomBatteriesService : ICustomBatteriesService
{
	public HashSet<TechType> GetAllBatteries()
	{
		return new HashSet<TechType>(CbDatabase.BatteryChargerCompatibleTech);
	}

	public HashSet<TechType> GetAllPowerCells()
	{
		return new HashSet<TechType>(CbDatabase.PowerCellChargerCompatibleTech);
	}

	[Obsolete("This is now an old API. Use the CbItem class instead.", false)]
	public CustomPack AddPluginPackFromMod(IModPluginPack modPluginPack)
	{
		ModPluginPack modPluginPack2 = new ModPluginPack(modPluginPack, ionCellSkin: false);
		modPluginPack2.Patch();
		return modPluginPack2;
	}

	[Obsolete("This is now an old API. Use the CbItem class instead.", false)]
	public CustomPack AddPluginPackFromMod(IModPluginPack modPluginPack, bool useIonCellSkins)
	{
		ModPluginPack modPluginPack2 = new ModPluginPack(modPluginPack, useIonCellSkins);
		modPluginPack2.Patch();
		return modPluginPack2;
	}

	public EquipmentType GetEquipmentType(TechType techType)
	{
		if (CbDatabase.BatteryChargerCompatibleTech.Contains(techType))
		{
			return (EquipmentType)11;
		}
		if (CbDatabase.PowerCellChargerCompatibleTech.Contains(techType))
		{
			return (EquipmentType)12;
		}
		if (CbDatabase.TrackItems.Contains(techType))
		{
			if (CbDatabase.BatteryItems.FindIndex(delegate(CbCore cb)
			{
				PrefabInfo info2 = cb.Info;
				return info2.TechType == techType;
			}) > -1)
			{
				return (EquipmentType)11;
			}
			if (CbDatabase.PowerCellItems.FindIndex(delegate(CbCore cb)
			{
				PrefabInfo info = cb.Info;
				return info.TechType == techType;
			}) > -1)
			{
				return (EquipmentType)12;
			}
		}
		return TechData.GetEquipmentType(techType);
	}
}
