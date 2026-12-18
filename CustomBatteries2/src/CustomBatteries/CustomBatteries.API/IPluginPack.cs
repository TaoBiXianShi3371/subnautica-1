using System.Collections.Generic;

namespace CustomBatteries.API;

public interface IPluginPack
{
	string PluginPackName { get; }

	int BatteryCapacity { get; }

	TechType UnlocksWith { get; }

	string BatteryID { get; }

	string BatteryName { get; }

	string BatteryFlavorText { get; }

	IList<TechType> BatteryParts { get; }

	string PowerCellID { get; }

	string PowerCellName { get; }

	string PowerCellFlavorText { get; }

	IList<TechType> PowerCellAdditionalParts { get; }
}
