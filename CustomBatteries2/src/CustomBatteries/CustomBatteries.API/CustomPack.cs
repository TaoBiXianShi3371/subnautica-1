using System.Reflection;
using Common;
using CustomBatteries.Items;
using Nautilus.Assets;

namespace CustomBatteries.API;

public abstract class CustomPack
{
	internal readonly CustomBattery _customBattery;

	internal readonly CustomPowerCell _customPowerCell;

	public IPluginPack OriginalPlugInPack { get; }

	public PrefabInfo CustomBattery => _customBattery.Info;

	public PrefabInfo CustomPowerCell => _customPowerCell.Info;

	public bool IsPatched => _customBattery.IsPatched && _customPowerCell.IsPatched;

	public bool UsingIonCellSkins { get; protected set; }

	public bool UsingCustomTextures { get; protected set; }

	internal CustomPack(IPluginPack pluginPack, bool ionCellSkins, bool customSkin)
	{
		OriginalPlugInPack = pluginPack;
		UsingIonCellSkins = ionCellSkins;
		UsingCustomTextures = customSkin;
		_customBattery = new CustomBattery(pluginPack.BatteryID, ionCellSkins)
		{
			Info = PrefabInfo.WithTechType(pluginPack.BatteryID, pluginPack.BatteryName, pluginPack.BatteryFlavorText, "English", (int)pluginPack.UnlocksWith == 0, (Assembly)null),
			PluginPackName = pluginPack.PluginPackName,
			FriendlyName = pluginPack.BatteryName,
			Description = pluginPack.BatteryFlavorText,
			PowerCapacity = pluginPack.BatteryCapacity,
			RequiredForUnlock = pluginPack.UnlocksWith,
			Parts = pluginPack.BatteryParts
		};
		_customPowerCell = new CustomPowerCell(pluginPack.PowerCellID, ionCellSkins, _customBattery)
		{
			Info = PrefabInfo.WithTechType(pluginPack.PowerCellID, pluginPack.PowerCellName, pluginPack.PowerCellFlavorText, "English", (int)pluginPack.UnlocksWith == 0, (Assembly)null),
			PluginPackName = pluginPack.PluginPackName,
			FriendlyName = pluginPack.PowerCellName,
			Description = pluginPack.PowerCellFlavorText,
			PowerCapacity = (float)pluginPack.BatteryCapacity * 2f,
			RequiredForUnlock = pluginPack.UnlocksWith,
			Parts = pluginPack.PowerCellAdditionalParts
		};
	}

	internal void Patch()
	{
		_customBattery.Patch();
		_customPowerCell.Patch();
	}
}
