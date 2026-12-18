namespace CustomBatteries.API;

internal interface ITextPluginPack : IPluginPack
{
	string BatteryIconFile { get; }

	string PowerCellIconFile { get; }

	bool UseIonCellSkins { get; }
}
