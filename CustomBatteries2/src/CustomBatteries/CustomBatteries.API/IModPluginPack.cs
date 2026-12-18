using UnityEngine;

namespace CustomBatteries.API;

public interface IModPluginPack : IPluginPack
{
	Sprite BatteryIcon { get; }

	Sprite PowerCellIcon { get; }
}
