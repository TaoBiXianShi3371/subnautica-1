namespace CustomBatteries.API;

internal class ModPluginPack : CustomPack
{
	internal ModPluginPack(IModPluginPack pluginPack, bool ionCellSkin)
		: base(pluginPack, ionCellSkin, customSkin: false)
	{
		_customBattery.Sprite = pluginPack.BatteryIcon;
		_customPowerCell.Sprite = pluginPack.PowerCellIcon;
	}
}
