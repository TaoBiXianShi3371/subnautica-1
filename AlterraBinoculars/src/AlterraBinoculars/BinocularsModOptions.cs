using System.Collections.Generic;
using BepInEx.Configuration;
using Nautilus.Options;

namespace AlterraBinoculars;

public sealed class BinocularsModOptions : ModOptions
{
	private const string MenuTitle = "Alterra Binoculars";

	private static readonly string[] OptionKeys =
	{
		"ToggleZoomMode",
		"ZoomLerpSpeed",
		"MaxRangefinderDistance",
		"NightVisionIntensity",
		"LowLightContrastTint",
		"ShowTargetName",
		"ShowScanAndThreatStatus",
		"ShowDepthAndCompass",
		"HideVanillaCrosshair"
	};

	private readonly BinocularsConfig _cfg;

	public BinocularsModOptions(BinocularsConfig cfg)
		: base(MenuTitle)
	{
		_cfg = cfg;
	}

	private static string Id(ConfigEntryBase entry)
	{
		return "AlterraBinoculars_" + entry.Definition.Key;
	}

	public override void BuildModOptions(uGUI_TabbedControlsPanel panel, int modsTabIndex, IReadOnlyCollection<OptionItem> options)
	{
		Name = Localization.Translate(MenuTitle);
		for (int i = 0; i < OptionKeys.Length; i++)
		{
			RemoveItem("AlterraBinoculars_" + OptionKeys[i]);
		}

		AddToggle(_cfg.ToggleZoomMode, "Toggle zoom mode");
		AddSlider(_cfg.ZoomLerpSpeed, "Zoom lerp speed", 2f, 25f, 0.01f, "{0:F2}");
		AddSlider(_cfg.MaxRangefinderDistance, "Max rangefinder distance", 100f, 1500f, 0.01f, "{0:F2}");
		AddSlider(_cfg.NightVisionIntensity, "Night vision intensity", 0.5f, 3f, 0.01f, "{0:F2}");
		AddToggle(_cfg.LowLightContrastTint, "Low-light contrast tint");
		AddToggle(_cfg.ShowTargetName, "Show target name");
		AddToggle(_cfg.ShowScanAndThreatStatus, "Show scan and threat status");
		AddToggle(_cfg.ShowDepthAndCompass, "Show depth and compass");
		AddToggle(_cfg.HideVanillaCrosshair, "Hide vanilla crosshair");

		base.BuildModOptions(panel, modsTabIndex, options);
	}

	private void AddToggle(ConfigEntry<bool> entry, string labelKey)
	{
		ModToggleOption option = ModToggleOption.Create(Id(entry), Localization.Translate(labelKey), entry.Value, Localization.Translate(entry.Description.Description));
		option.OnChanged += delegate(object sender, ToggleChangedEventArgs e)
		{
			entry.Value = e.Value;
		};
		AddItem(option);
	}

	private void AddSlider(ConfigEntry<float> entry, string labelKey, float min, float max, float step, string format)
	{
		float defaultValue = entry.DefaultValue is float value ? value : entry.Value;
		ModSliderOption option = ModSliderOption.Create(Id(entry), Localization.Translate(labelKey), min, max, entry.Value, defaultValue, format, step, Localization.Translate(entry.Description.Description));
		option.OnChanged += delegate(object sender, SliderChangedEventArgs e)
		{
			entry.Value = e.Value;
		};
		AddItem(option);
	}
}
