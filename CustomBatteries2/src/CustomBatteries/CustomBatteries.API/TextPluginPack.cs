using CustomBatteries.PackReading;

namespace CustomBatteries.API;

internal class TextPluginPack : CustomPack
{
	internal TextPluginPack(IParsedPluginPack pluginPack)
		: base(pluginPack, pluginPack.UseIonCellSkins, customSkin: false)
	{
		_customBattery.PluginFolder = pluginPack.PluginPackFolder;
		_customBattery.IconFileName = pluginPack.BatteryIconFile;
		_customPowerCell.PluginFolder = pluginPack.PluginPackFolder;
		_customPowerCell.IconFileName = pluginPack.PowerCellIconFile;
	}
}
