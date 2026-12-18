using System;
using System.Collections.Generic;
using Nautilus.Handlers;
using Nautilus.Options;

namespace ImprovedGravTrap;

internal class GravTrap_ModOptions : ModOptions
{
	private const string Section = "Improved Grav Trap";

	private static readonly string[] OptionIds =
	{
		Section + "_Use scroll wheel to advance types",
		Section + "_Enhanced grav trap range",
		Section + "_Attraction force",
		Section + "_Max mass stable",
		Section + "_Enhanced grav trap max objects",
		Section + "_Enhanced grav trap storage width",
		Section + "_Enhanced grav trap storage height",
		Section + "_Storage open distance",
		Section + "_Enhanced grav trap pickup distance",
		Section + "_The beacon type of the enhanced grav trap"
	};

	private static readonly PingType[] BeaconOptions =
	{
		PingType.Lifepod,
		PingType.Seamoth,
		PingType.Cyclops,
		PingType.Exosuit,
		PingType.Rocket,
		PingType.Beacon,
		PingType.Signal,
		PingType.MapRoomCamera,
		PingType.Sunbeam,
		PingType.ControlRoom
	};

	public static event EventHandler OnStorageSizeChange;

	public GravTrap_ModOptions()
		: base("Improved Grav Trap Mod Options")
	{
		OptionsPanelHandler.RegisterModOptions(this);
	}

	public override void BuildModOptions(uGUI_TabbedControlsPanel panel, int modsTabIndex, IReadOnlyCollection<OptionItem> options)
	{
		Name = Localization.Translate("Improved Grav Trap Mod Options");
		for (int i = 0; i < OptionIds.Length; i++)
		{
			RemoveItem(OptionIds[i]);
		}

		ModToggleOption scrollWheel = ModToggleOption.Create(OptionIds[0],
			Localization.Translate("Use scroll wheel to advance types"), Main_Plugin.UseScrollWheel.Value, null);
		scrollWheel.OnChanged += OnUseScrollWheelOptionChanged;
		AddItem(scrollWheel);

		ModSliderOption range = ModSliderOption.Create(OptionIds[1],
			Localization.Translate("Enhanced grav trap range"), 17f, 40f, Main_Plugin.EnhancedRange.Value, 30f, "{0:F0}", 1f,
			Localization.Translate("The range of the improved grav trap"));
		range.OnChanged += OnRangeOptionChanged;
		AddItem(range);

		ModSliderOption force = ModSliderOption.Create(OptionIds[2],
			Localization.Translate("Attraction force"), 15f, 30f, Main_Plugin.EnhancedMaxForce.Value, 20f, "{0}", 1f,
			Localization.Translate("The force of the improved grav trap"));
		force.OnChanged += OnForceOptionChanged;
		AddItem(force);

		ModSliderOption mass = ModSliderOption.Create(OptionIds[3],
			Localization.Translate("Max mass stable"), 15f, 200f, Main_Plugin.EnhancedMaxMassStable.Value, 150f, "{0}", 1f,
			Localization.Translate("The max stable mass of the improved grav trap"));
		mass.OnChanged += OnMassOptionChanged;
		AddItem(mass);

		ModSliderOption maxObjects = ModSliderOption.Create(OptionIds[4],
			Localization.Translate("Enhanced grav trap max objects"), 12f, 30f, Main_Plugin.EnhancedMaxObjects.Value, 20f, "{0:F0}", 1f,
			Localization.Translate("The max attracted objects of the improved grav trap"));
		maxObjects.OnChanged += OnMaxAmountOptionChanged;
		AddItem(maxObjects);

		ModSliderOption width = ModSliderOption.Create(OptionIds[5],
			Localization.Translate("Enhanced grav trap storage width"), 2f, 20f, Main_Plugin.GravTrapStorageWidth.Value, 6f, "{0:F0}", 1f,
			Localization.Translate("How many units wide the storage is (Requires restart)"));
		width.OnChanged += OnStorageWidthOptionChanged;
		AddItem(width);

		ModSliderOption height = ModSliderOption.Create(OptionIds[6],
			Localization.Translate("Enhanced grav trap storage height"), 2f, 30f, Main_Plugin.GravTrapStorageHeight.Value, 6f, "{0:F0}", 1f,
			Localization.Translate("How many units tall the storage is (Requires restart)"));
		height.OnChanged += OnStorageHeightOptionChanged;
		AddItem(height);

		ModSliderOption openDistance = ModSliderOption.Create(OptionIds[7],
			Localization.Translate("Storage open distance"), 2f, 6f, Main_Plugin.GravStorageOpenDistance.Value, 4f, "{0:F1}", 0.5f,
			Localization.Translate("How far you need to be before you can open the storage"));
		openDistance.OnChanged += OnStorageOpenDistOptionChanged;
		AddItem(openDistance);

		ModSliderOption pickupDistance = ModSliderOption.Create(OptionIds[8],
			Localization.Translate("Enhanced grav trap pickup distance"), 2f, 10f, Main_Plugin.GravStoragePickupDistance.Value, 5f, "{0}", 1f,
			Localization.Translate("How far an item needs to be from the grav trap before it's picked up"));
		pickupDistance.OnChanged += OnStoragePickupDistanceChanged;
		AddItem(pickupDistance);

		string[] display = new string[BeaconOptions.Length];
		for (int j = 0; j < BeaconOptions.Length; j++)
		{
			PingType type = BeaconOptions[j];
			display[j] = Localization.Translate("GravTrapPing_" + type, type.ToString());
		}
		int currentIndex = Array.IndexOf(BeaconOptions, Main_Plugin.GravTrapBeaconType.Value);
		if (currentIndex < 0)
		{
			currentIndex = Array.IndexOf(BeaconOptions, PingType.Beacon);
		}
		ModChoiceOption<string> beacon = ModChoiceOption<string>.Create(OptionIds[9],
			Localization.Translate("The beacon type of the enhanced grav trap"), display, display[currentIndex],
			Localization.Translate("Requires restart"));
		beacon.OnChanged += delegate(object sender, ChoiceChangedEventArgs<string> e)
		{
			int index = Array.IndexOf(display, e.Value);
			if (index >= 0)
			{
				Main_Plugin.GravTrapBeaconType.Value = BeaconOptions[index];
			}
		};
		AddItem(beacon);

		base.BuildModOptions(panel, modsTabIndex, options);
	}

	private void OnUseScrollWheelOptionChanged(object sender, ToggleChangedEventArgs e)
	{
		Main_Plugin.UseScrollWheel.Value = e.Value;
	}

	private void OnRangeOptionChanged(object sender, SliderChangedEventArgs e)
	{
		Main_Plugin.EnhancedRange.Value = (int)e.Value;
	}

	private void OnForceOptionChanged(object sender, SliderChangedEventArgs e)
	{
		Main_Plugin.EnhancedMaxForce.Value = e.Value;
	}

	private void OnMassOptionChanged(object sender, SliderChangedEventArgs e)
	{
		Main_Plugin.EnhancedMaxMassStable.Value = e.Value;
	}

	private void OnMaxAmountOptionChanged(object sender, SliderChangedEventArgs e)
	{
		Main_Plugin.EnhancedMaxObjects.Value = (int)e.Value;
	}

	private void OnStorageWidthOptionChanged(object sender, SliderChangedEventArgs e)
	{
		Main_Plugin.GravTrapStorageWidth.Value = (int)e.Value;
		OnStorageSizeChange?.Invoke(this, EventArgs.Empty);
	}

	private void OnStorageHeightOptionChanged(object sender, SliderChangedEventArgs e)
	{
		Main_Plugin.GravTrapStorageHeight.Value = (int)e.Value;
		OnStorageSizeChange?.Invoke(this, EventArgs.Empty);
	}

	private void OnStorageOpenDistOptionChanged(object sender, SliderChangedEventArgs e)
	{
		Main_Plugin.GravStorageOpenDistance.Value = e.Value;
	}

	private void OnStoragePickupDistanceChanged(object sender, SliderChangedEventArgs e)
	{
		Main_Plugin.GravStoragePickupDistance.Value = e.Value;
	}
}
