using System.Collections.Generic;
using Nautilus.Options;

namespace LightSaberModN;

/// <summary>
/// Mods page for the two tunables. Option ids are the cfg keys so existing cfg files keep working;
/// labels and tooltips are rebuilt on every draw because language lines are not loaded yet when
/// ModOptions is constructed. LightSaberPatch reads the entries when a saber is instantiated.
/// </summary>
internal sealed class LightSaberOptions : ModOptions
{
	internal LightSaberOptions()
		: base(Localization.OptionsTitle)
	{
		OnChanged += OnOptionChanged;
	}

	public override void BuildModOptions(uGUI_TabbedControlsPanel panel, int modsTabIndex, IReadOnlyCollection<OptionItem> options)
	{
		Name = Localization.Translate(Localization.OptionsTitle);
		RemoveItem(Plugin.SaberDamageKey);
		RemoveItem(Plugin.SaberDistanceKey);
		RemoveItem(Plugin.SaberSoundVolumeKey);
		RemoveItem(Plugin.SaberBrightnessKey);
		AddItem(ModSliderOption.Create(Plugin.SaberDamageKey,
			Localization.Translate(Plugin.SaberDamageKey), Plugin.MinMultiplier, Plugin.MaxMultiplier,
			Plugin.fSaberDamageMultiplier.Value, Plugin.DefaultMultiplier, "{0:F1}", 0.1f,
			Localization.Translate(Localization.DamageTooltip)));
		AddItem(ModSliderOption.Create(Plugin.SaberDistanceKey,
			Localization.Translate(Plugin.SaberDistanceKey), Plugin.MinMultiplier, Plugin.MaxMultiplier,
			Plugin.fSaberDistanceMultiplier.Value, Plugin.DefaultMultiplier, "{0:F1}", 0.1f,
			Localization.Translate(Localization.DistanceTooltip)));
		AddItem(ModSliderOption.Create(Plugin.SaberSoundVolumeKey,
			Localization.Translate(Plugin.SaberSoundVolumeKey), Plugin.MinSoundVolume, Plugin.MaxSoundVolume,
			Plugin.fSaberSoundVolume.Value, Plugin.DefaultSoundVolume, "{0:F2}", 0.05f,
			Localization.Translate(Localization.SoundVolumeTooltip)));
		AddItem(ModSliderOption.Create(Plugin.SaberBrightnessKey,
			Localization.Translate(Plugin.SaberBrightnessKey), Plugin.MinBrightness, Plugin.MaxBrightness,
			Plugin.fSaberBrightness.Value, Plugin.DefaultBrightness, "{0:F2}", 0.05f,
			Localization.Translate(Localization.BrightnessTooltip)));
		base.BuildModOptions(panel, modsTabIndex, options);
	}

	private void OnOptionChanged(object sender, OptionEventArgs eventArgs)
	{
		switch (eventArgs)
		{
			case SliderChangedEventArgs slider when slider.Id == Plugin.SaberDamageKey:
				Plugin.fSaberDamageMultiplier.Value = slider.Value;
				break;
			case SliderChangedEventArgs slider when slider.Id == Plugin.SaberDistanceKey:
				Plugin.fSaberDistanceMultiplier.Value = slider.Value;
				break;
			case SliderChangedEventArgs slider when slider.Id == Plugin.SaberSoundVolumeKey:
				Plugin.fSaberSoundVolume.Value = slider.Value;
				break;
			case SliderChangedEventArgs slider when slider.Id == Plugin.SaberBrightnessKey:
				Plugin.fSaberBrightness.Value = slider.Value;
				break;
		}
	}
}
