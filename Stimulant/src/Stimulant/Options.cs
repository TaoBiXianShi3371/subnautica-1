using System.Collections.Generic;
using Nautilus.Options;

namespace StimulantMod;

/// <summary>
/// Mods page entries backed by the existing BepInEx ConfigFile keys (General/Enabled,
/// Integration/FatigueRelief) so existing cfg files keep working. Labels and tooltips are
/// rebuilt on every draw because Nautilus builds the options before the language lines load.
/// </summary>
internal sealed class StimulantOptions : ModOptions
{
	private const string EnabledId = "General_Enabled";
	private const string FatigueReliefId = "Integration_FatigueRelief";

	internal StimulantOptions() : base("Stimulant")
	{
		OnChanged += OnOptionChanged;
	}

	public override void BuildModOptions(uGUI_TabbedControlsPanel panel, int modsTabIndex, IReadOnlyCollection<OptionItem> options)
	{
		Name = Localization.Translate("Stimulant");
		RemoveItem(EnabledId);
		RemoveItem(FatigueReliefId);

		AddItem(ModToggleOption.Create(
			EnabledId,
			Localization.Translate("Enable Stimulant"),
			StimulantPlugin.CfgEnabled != null && StimulantPlugin.CfgEnabled.Value,
			Localization.Translate("Enables the Stimulant item and its effect.")));

		float value = StimulantPlugin.CfgFatigueRelief != null ? StimulantPlugin.CfgFatigueRelief.Value : 10f;
		AddItem(ModSliderOption.Create(
			FatigueReliefId,
			Localization.Translate("Fatigue Relief"),
			0f,
			100f,
			value,
			10f,
			"{0:F0}",
			1f,
			Localization.Translate("How much FatigueSystem fatigue is reduced when using the stimulant (0-100 scale). Stamina is fully restored.")));

		base.BuildModOptions(panel, modsTabIndex, options);
	}

	private void OnOptionChanged(object sender, OptionEventArgs eventArgs)
	{
		if (eventArgs is ToggleChangedEventArgs toggle && toggle.Id == EnabledId)
		{
			if (StimulantPlugin.CfgEnabled != null)
			{
				StimulantPlugin.CfgEnabled.Value = toggle.Value;
			}
		}
		else if (eventArgs is SliderChangedEventArgs slider && slider.Id == FatigueReliefId)
		{
			if (StimulantPlugin.CfgFatigueRelief != null)
			{
				StimulantPlugin.CfgFatigueRelief.Value = slider.Value;
			}
		}
	}
}
