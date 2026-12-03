using System.Collections.Generic;
using Nautilus.Options;

namespace HullReinforcementFix;

/// <summary>
/// Options for the module strength. Option ids are the config keys so existing cfg files keep working, and
/// the labels are rebuilt on every draw because Nautilus builds them before any language line is loaded.
/// </summary>
internal class HullModOptions : ModOptions
{
	internal HullModOptions() : base("Hull Reinforcement Fix Options")
	{
		OnChanged += OnOptionChanged;
	}

	public override void BuildModOptions(uGUI_TabbedControlsPanel panel, int modsTabIndex, IReadOnlyCollection<OptionItem> options)
	{
		Name = Localization.Translate("Hull Reinforcement Fix Options");

		RemoveItem("Write Logs");
		RemoveItem("Enable Mk 2 and 3 modules");
		RemoveItem("MK1 Damage Reduction Multiplier");
		RemoveItem("MK2 Damage Reduction Multiplier");
		RemoveItem("MK3 Damage Reduction Multiplier");

		AddItem(ModToggleOption.Create("Write Logs",
			Localization.Translate("Write Logs"), MainPlugin.WriteLogs.Value,
			Localization.Translate("Log every damage calculation that the modules affect.")));
		AddItem(ModToggleOption.Create("Enable Mk 2 and 3 modules",
			Localization.Translate("Enable Mk 2 and 3 modules"), MainPlugin.EnableBetterUpgradeModules.Value,
			Localization.Translate("Adds the Mk 2 and Mk 3 modules to the vehicle upgrade console. Requires a game restart.")));
		AddItem(ModSliderOption.Create("MK1 Damage Reduction Multiplier",
			Localization.Translate("MK1 Damage Reduction Multiplier"), 1f, 2.5f,
			MainPlugin.Mk1DamageReductionMultiplier.Value, 0.1f, "{0:F1}"));
		AddItem(ModSliderOption.Create("MK2 Damage Reduction Multiplier",
			Localization.Translate("MK2 Damage Reduction Multiplier"), 1f, 2.5f,
			MainPlugin.Mk2DamageReductionMultiplier.Value, 0.1f, "{0:F1}"));
		AddItem(ModSliderOption.Create("MK3 Damage Reduction Multiplier",
			Localization.Translate("MK3 Damage Reduction Multiplier"), 1f, 2.5f,
			MainPlugin.Mk3DamageReductionMultiplier.Value, 0.1f, "{0:F1}"));

		base.BuildModOptions(panel, modsTabIndex, options);
	}

	private void OnOptionChanged(object sender, OptionEventArgs eventArgs)
	{
		switch (eventArgs)
		{
			case ToggleChangedEventArgs toggle when toggle.Id == "Write Logs":
				MainPlugin.WriteLogs.Value = toggle.Value;
				break;
			case ToggleChangedEventArgs toggle when toggle.Id == "Enable Mk 2 and 3 modules":
				MainPlugin.EnableBetterUpgradeModules.Value = toggle.Value;
				break;
			case SliderChangedEventArgs slider when slider.Id == "MK1 Damage Reduction Multiplier":
				MainPlugin.Mk1DamageReductionMultiplier.Value = slider.Value;
				break;
			case SliderChangedEventArgs slider when slider.Id == "MK2 Damage Reduction Multiplier":
				MainPlugin.Mk2DamageReductionMultiplier.Value = slider.Value;
				break;
			case SliderChangedEventArgs slider when slider.Id == "MK3 Damage Reduction Multiplier":
				MainPlugin.Mk3DamageReductionMultiplier.Value = slider.Value;
				break;
		}
	}
}
