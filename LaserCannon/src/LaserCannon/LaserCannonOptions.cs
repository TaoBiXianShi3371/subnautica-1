using System;
using System.Collections.Generic;
using Common.Helpers;
using Nautilus.Options;

namespace LaserCannon;

public class LaserCannonOptions : ModOptions
{
	private const string OnlyHostileId = "OnlyHostile";

	private const string BeamColorId = "BeamColor";

	public LaserCannonOptions()
		: base(Localization.OptionsTitle)
	{
		((ModOptions)this).OnChanged += GlobalOptions_Changed;
	}

	// Labels come from language/*.json and are only available once the game has loaded its language, and
	// OptionItem.Label is read-only, so the items are rebuilt here every time the Mods tab is drawn.
	// Damage is not an option any more: the base module is fixed at LaserVariant.BaseDamage and the
	// upgrades scale from it.
	public override void BuildModOptions(uGUI_TabbedControlsPanel panel, int modsTabIndex, IReadOnlyCollection<OptionItem> options)
	{
		Name = Localization.Translate(Localization.OptionsTitle);
		string[] colors = LaserCannonConfig.ColorDisplayNames();
		int colorIndex = IndexOfColor(colors);
		RemoveItem(OnlyHostileId);
		RemoveItem(BeamColorId);
		AddItem(ModToggleOption.Create(OnlyHostileId, Localization.Translate(Localization.OptionOnlyHostile), Settings.OnlyHostile.Value, (string)null));
		AddItem(ModChoiceOption<string>.Create(BeamColorId, Localization.Translate(Localization.OptionBeamColor), colors, colorIndex, (string)null));
		base.BuildModOptions(panel, modsTabIndex, options);
	}

	private static int IndexOfColor(string[] displayNames)
	{
		int index = Array.IndexOf(displayNames, Localization.Translate(ColorHelper.ColorNames[LaserCannonConfig.BeamColorIndex]));
		return index < 0 ? 0 : index;
	}

	private void GlobalOptions_Changed(object sender, OptionEventArgs eventArgs)
	{
		switch (eventArgs)
		{
		case ToggleChangedEventArgs toggle when toggle.Id == OnlyHostileId:
			Settings.OnlyHostile.Value = toggle.Value;
			break;
		case ChoiceChangedEventArgs<string> choice when choice.Id == BeamColorId:
			int index = Array.IndexOf(LaserCannonConfig.ColorDisplayNames(), choice.Value);
			Settings.BeamColor.Value = ColorHelper.ColorNames[index < 0 ? 0 : index];
			break;
		default:
			return;
		}

		Main.OnConfigChanged.Trigger(true);
	}
}
