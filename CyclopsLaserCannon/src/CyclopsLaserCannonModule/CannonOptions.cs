using System;
using System.Collections.Generic;
using Nautilus.Options;

namespace CyclopsLaserCannonModule;

public class CannonOptions : ModOptions
{
	private const string OnlyHostileId = "OnlyHostile";

	private const string DamageId = "Damage";

	private const string SfxVolumeId = "SFX_Volume";

	public CannonOptions()
		: base(Localization.OptionsTitle)
	{
		((ModOptions)this).OnChanged += GlobalOptions_Changed;
	}

	// Labels are English keys translated through language/*.json, and Nautilus only hands those lines
	// to the game once the language is loaded, long after plugins awake. OptionItem.Label is read-only,
	// so the items are rebuilt here, each time the Mods tab is drawn, from the current config values.
	public override void BuildModOptions(uGUI_TabbedControlsPanel panel, int modsTabIndex, IReadOnlyCollection<OptionItem> options)
	{
		Name = Localization.Translate(Localization.OptionsTitle);
		RemoveItem(OnlyHostileId);
		RemoveItem(DamageId);
		RemoveItem(SfxVolumeId);
		AddItem(ModToggleOption.Create(OnlyHostileId, Localization.Translate(Localization.OptionOnlyHostile), Settings.OnlyHostile.Value, (string)null));
		AddItem(ModSliderOption.Create(DamageId, Localization.Translate(Localization.OptionDamage), 1f, 100f, Settings.Damage.Value, 50f, "{0:F0}", 1f, (string)null));
		AddItem(ModSliderOption.Create(SfxVolumeId, Localization.Translate(Localization.OptionSfxVolume), 1f, 10f, Settings.SfxVolume.Value, 5f, "{0:F0}", 1f, (string)null));
		base.BuildModOptions(panel, modsTabIndex, options);
	}

	private void GlobalOptions_Changed(object sender, OptionEventArgs eventArgs)
	{
		string id;
		switch (eventArgs)
		{
		case ToggleChangedEventArgs toggle:
			if (!(toggle.Id == OnlyHostileId))
			{
				return;
			}
			Settings.OnlyHostile.Value = toggle.Value;
			id = OnlyHostileId;
			break;
		case SliderChangedEventArgs slider:
			if (slider.Id == DamageId)
			{
				Settings.Damage.Value = slider.Value;
				id = DamageId;
			}
			else if (slider.Id == SfxVolumeId)
			{
				Settings.SfxVolume.Value = slider.Value;
				id = SfxVolumeId;
			}
			else
			{
				return;
			}
			break;
		default:
			return;
		}
		Main.onConfigurationChanged.Trigger(id);
	}
}
