using System.Collections.Generic;
using Nautilus.Json;

namespace CustomInventoryColors;

internal class SaveOptions : ConfigFile
{
	public Dictionary<string, int> BackgroundColorChoices = new Dictionary<string, int>
	{
		{ "NormalColor", 4 },
		{ "ExosuitArmColor", 3 },
		{ "PlantWaterColor", 5 },
		{ "PlantWaterSeedColor", 6 },
		{ "PlantAirColor", 7 },
		{ "PlantAirSeedColor", 8 },
		{ "CreaturesColor", 8 },
		{ "PrecursorColor", 9 },
		{ "ToolsColor", 10 },
		{ "EquipmentColor", 11 },
		{ "VehiclesColor", 12 },
		{ "Upgrade ModulesColor", 13 },
		{ "BuildableColor", 14 },
		{ "MachinesColor", 15 },
		{ "FoodColor", 16 },
		{ "DrinksColor", 17 }
	};

	public int GetBackgroundColorChoice(string backgroundTypeID)
	{
		if (BackgroundColorChoices.TryGetValue(backgroundTypeID, out int value))
		{
			return value;
		}
		return 0;
	}
}
