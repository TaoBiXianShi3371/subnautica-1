using System;
using System.Collections.Generic;

namespace CustomBatteries.API;

public interface ICustomBatteriesService
{
	HashSet<TechType> GetAllBatteries();

	HashSet<TechType> GetAllPowerCells();

	[Obsolete("This is now an old API. Use the CbItem class instead.", false)]
	CustomPack AddPluginPackFromMod(IModPluginPack modPluginPack);

	[Obsolete("This is now an old API. Use the CbItem class instead.", false)]
	CustomPack AddPluginPackFromMod(IModPluginPack modPluginPack, bool useIonCellSkins);

	EquipmentType GetEquipmentType(TechType techType);
}
