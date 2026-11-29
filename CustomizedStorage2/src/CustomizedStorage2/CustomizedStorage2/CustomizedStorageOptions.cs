using Nautilus.Json;
using Nautilus.Options;

namespace CustomizedStorage2;

internal sealed class CustomizedStorageOptions : ModOptions
{
	internal CustomizedStorageOptions()
		: base(Localization.MenuTitle)
	{
		((ModOptions)this).OnChanged += OptionsChanged;
		AddSlider("InventoryWidth", Localization.InventoryWidth, 1f, 22f, Plugin.Settings.InventoryWidth, 8f);
		AddSlider("InventoryHeight", Localization.InventoryHeight, 1f, 22f, Plugin.Settings.InventoryHeight, 12f);
		AddSlider("SmallLockerWidth", Localization.SmallLockerWidth, 1f, 22f, Plugin.Settings.SmallLockerWidth, 6f);
		AddSlider("SmallLockerHeight", Localization.SmallLockerHeight, 1f, 22f, Plugin.Settings.SmallLockerHeight, 10f);
		AddSlider("LockerWidth", Localization.LockerWidth, 1f, 22f, Plugin.Settings.LockerWidth, 8f);
		AddSlider("LockerHeight", Localization.LockerHeight, 1f, 22f, Plugin.Settings.LockerHeight, 12f);
		AddSlider("EscapePodLockerWidth", Localization.EscapePodLockerWidth, 1f, 22f, Plugin.Settings.EscapePodLockerWidth, 6f);
		AddSlider("EscapePodLockerHeight", Localization.EscapePodLockerHeight, 1f, 22f, Plugin.Settings.EscapePodLockerHeight, 10f);
		AddSlider("CyclopsLockerWidth", Localization.CyclopsLockerWidth, 1f, 22f, Plugin.Settings.CyclopsLockerWidth, 4f);
		AddSlider("CyclopsLockerHeight", Localization.CyclopsLockerHeight, 1f, 22f, Plugin.Settings.CyclopsLockerHeight, 10f);
		AddSlider("WaterproofLockerWidth", Localization.WaterproofLockerWidth, 1f, 22f, Plugin.Settings.WaterproofLockerWidth, 5f);
		AddSlider("WaterproofLockerHeight", Localization.WaterproofLockerHeight, 1f, 22f, Plugin.Settings.WaterproofLockerHeight, 7f);
		AddSlider("CarryAllWidth", Localization.CarryAllWidth, 1f, 22f, Plugin.Settings.CarryAllWidth, 4f);
		AddSlider("CarryAllHeight", Localization.CarryAllHeight, 1f, 22f, Plugin.Settings.CarryAllHeight, 6f);
		AddSlider("SeamothStorageWidth", Localization.SeamothStorageWidth, 1f, 22f, Plugin.Settings.SeamothStorageWidth, 5f);
		AddSlider("SeamothStorageHeight", Localization.SeamothStorageHeight, 1f, 22f, Plugin.Settings.SeamothStorageHeight, 7f);
		AddSlider("ExosuitWidth", Localization.PrawnStorageWidth, 1f, 22f, Plugin.Settings.ExosuitWidth, 7f);
		AddSlider("ExosuitBaseHeight", Localization.PrawnBaseHeight, 1f, 22f, Plugin.Settings.ExosuitBaseHeight, 7f);
		AddSlider("ExosuitHeightPerStorageModule", Localization.PrawnHeightPerModule, 0f, 16f, Plugin.Settings.ExosuitHeightPerStorageModule, 2f);
		AddSlider("BioReactorWidth", Localization.BioReactorWidth, 1f, 22f, Plugin.Settings.BioReactorWidth, 5f);
		AddSlider("BioReactorHeight", Localization.BioReactorHeight, 1f, 22f, Plugin.Settings.BioReactorHeight, 7f);
		AddSlider("FiltrationMachineWidth", Localization.FiltrationMachineWidth, 1f, 22f, Plugin.Settings.FiltrationMachineWidth, 4f);
		AddSlider("FiltrationMachineHeight", Localization.FiltrationMachineHeight, 1f, 22f, Plugin.Settings.FiltrationMachineHeight, 6f);
		AddSlider("FiltrationMachineMaxSalt", Localization.MaximumSalt, 0f, 22f, Plugin.Settings.FiltrationMachineMaxSalt, 4f);
		AddSlider("FiltrationMachineMaxWater", Localization.MaximumWater, 0f, 22f, Plugin.Settings.FiltrationMachineMaxWater, 4f);
		// scrolling (from Advanced Inventory 2)
		AddSlider("MaxRows", Localization.MaxRows, 4f, 22f, Plugin.Settings.MaxRows, 10f);
		AddItem((OptionItem)ModToggleOption.Create("EnableScrolling", Localization.EnableScrolling, Plugin.Settings.EnableScrolling, (string)null));
	}

	private void AddSlider(string id, string label, float min, float max, float value, float defaultValue)
	{
		((ModOptions)this).AddItem((OptionItem)(object)ModSliderOption.Create(id, label, min, max, value, (float?)defaultValue, "{0:F0}", 1f, (string)null));
	}

	private static void OptionsChanged(object sender, OptionEventArgs e)
	{
		if (e is ToggleChangedEventArgs toggle)
		{
			if (toggle.Id == "EnableScrolling")
			{
				Plugin.Settings.EnableScrolling = toggle.Value;
				((ConfigFile)Plugin.Settings).Save();
			}
			return;
		}
		SliderChangedEventArgs val = (SliderChangedEventArgs)(object)((e is SliderChangedEventArgs) ? e : null);
		if (val != null)
		{
			int num = (int)((ConfigOptionEventArgs<float>)(object)val).Value;
			switch (((OptionEventArgs)val).Id)
			{
			case "InventoryWidth":
				Plugin.Settings.InventoryWidth = num;
				break;
			case "InventoryHeight":
				Plugin.Settings.InventoryHeight = num;
				break;
			case "SmallLockerWidth":
				Plugin.Settings.SmallLockerWidth = num;
				break;
			case "SmallLockerHeight":
				Plugin.Settings.SmallLockerHeight = num;
				break;
			case "LockerWidth":
				Plugin.Settings.LockerWidth = num;
				break;
			case "LockerHeight":
				Plugin.Settings.LockerHeight = num;
				break;
			case "EscapePodLockerWidth":
				Plugin.Settings.EscapePodLockerWidth = num;
				break;
			case "EscapePodLockerHeight":
				Plugin.Settings.EscapePodLockerHeight = num;
				break;
			case "CyclopsLockerWidth":
				Plugin.Settings.CyclopsLockerWidth = num;
				break;
			case "CyclopsLockerHeight":
				Plugin.Settings.CyclopsLockerHeight = num;
				break;
			case "WaterproofLockerWidth":
				Plugin.Settings.WaterproofLockerWidth = num;
				break;
			case "WaterproofLockerHeight":
				Plugin.Settings.WaterproofLockerHeight = num;
				break;
			case "CarryAllWidth":
				Plugin.Settings.CarryAllWidth = num;
				break;
			case "CarryAllHeight":
				Plugin.Settings.CarryAllHeight = num;
				break;
			case "SeamothStorageWidth":
				Plugin.Settings.SeamothStorageWidth = num;
				break;
			case "SeamothStorageHeight":
				Plugin.Settings.SeamothStorageHeight = num;
				break;
			case "ExosuitWidth":
				Plugin.Settings.ExosuitWidth = num;
				break;
			case "ExosuitBaseHeight":
				Plugin.Settings.ExosuitBaseHeight = num;
				break;
			case "ExosuitHeightPerStorageModule":
				Plugin.Settings.ExosuitHeightPerStorageModule = num;
				break;
			case "BioReactorWidth":
				Plugin.Settings.BioReactorWidth = num;
				break;
			case "BioReactorHeight":
				Plugin.Settings.BioReactorHeight = num;
				break;
			case "FiltrationMachineWidth":
				Plugin.Settings.FiltrationMachineWidth = num;
				break;
			case "FiltrationMachineHeight":
				Plugin.Settings.FiltrationMachineHeight = num;
				break;
			case "FiltrationMachineMaxSalt":
				Plugin.Settings.FiltrationMachineMaxSalt = num;
				break;
			case "FiltrationMachineMaxWater":
				Plugin.Settings.FiltrationMachineMaxWater = num;
				break;
			case "MaxRows":
				Plugin.Settings.MaxRows = num;
				break;
			}
			((ConfigFile)Plugin.Settings).Save();
			if (((OptionEventArgs)val).Id != "MaxRows")
			{
				LiveResize.Apply(((OptionEventArgs)val).Id);
			}
		}
	}
}
