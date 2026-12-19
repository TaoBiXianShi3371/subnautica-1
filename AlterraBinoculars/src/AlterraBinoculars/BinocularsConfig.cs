using System;
using BepInEx.Configuration;
using UnityEngine;

namespace AlterraBinoculars;

public sealed class BinocularsConfig
{
	public ConfigEntry<KeyCode> ZoomActivationKey { get; }

	public ConfigEntry<KeyCode> ZoomCycleKey { get; }

	public ConfigEntry<KeyCode> NightVisionKey { get; }

	public ConfigEntry<bool> ToggleZoomMode { get; }

	public ConfigEntry<float> ZoomLerpSpeed { get; }

	public ConfigEntry<float> MaxRangefinderDistance { get; }

	public ConfigEntry<float> NightVisionIntensity { get; }

	public ConfigEntry<bool> LowLightContrastTint { get; }

	public ConfigEntry<bool> ShowTargetName { get; }

	public ConfigEntry<bool> ShowScanAndThreatStatus { get; }

	public ConfigEntry<bool> ShowDepthAndCompass { get; }

	public ConfigEntry<bool> HideVanillaCrosshair { get; }

	public BinocularsConfig(ConfigFile config)
	{
		ZoomActivationKey = config.Bind("Controls", "ZoomActivationKey", KeyCode.Mouse1, "Key or mouse button used to enter/exit binoculars zoom while equipped (default: Mouse1 / Right Mouse Button).");
		ZoomCycleKey = config.Bind("Controls", "ZoomCycleKey", KeyCode.Mouse0, "Key or mouse button used to cycle zoom levels (2x -> 8x -> 16x) while zoomed in (default: Mouse0 / Left Mouse Button).");
		NightVisionKey = config.Bind("Controls", "NightVisionKey", KeyCode.Z, "Key used to toggle Night Vision mode while zoomed in (default: Z).");
		ToggleZoomMode = config.Bind("Controls", "ToggleZoomMode", true, "If true, pressing ZoomActivationKey toggles zoom on/off. If false, hold ZoomActivationKey to stay zoomed in.");
		ZoomLerpSpeed = config.Bind("Optics", "ZoomLerpSpeed", 10f, new ConfigDescription("Speed of smooth FOV interpolation when zooming.", new AcceptableValueRange<float>(2f, 25f), Array.Empty<object>()));
		MaxRangefinderDistance = config.Bind("Optics", "MaxRangefinderDistance", 500f, new ConfigDescription("Maximum laser rangefinder distance in meters.", new AcceptableValueRange<float>(100f, 1500f), Array.Empty<object>()));
		NightVisionIntensity = config.Bind("Optics", "NightVisionIntensity", 1.6f, new ConfigDescription("Brightness intensity of the binocular Night Vision optical amplifier.", new AcceptableValueRange<float>(0.5f, 3f), Array.Empty<object>()));
		LowLightContrastTint = config.Bind("Visuals", "LowLightContrastTint", true, "Enable subtle low-light optical contrast tint while zoomed in.");
		ShowTargetName = config.Bind("Visuals", "ShowTargetName", true, "Display identified object/creature name alongside distance in the rangefinder readout.");
		ShowScanAndThreatStatus = config.Bind("Visuals", "ShowScanAndThreatStatus", true, "Display [SCANNED]/[UNSCANNED] status and highlight hostile creatures in warning red-orange.");
		ShowDepthAndCompass = config.Bind("Visuals", "ShowDepthAndCompass", true, "Display live depth (m) and compass heading (degrees + cardinal) on the optical HUD.");
		HideVanillaCrosshair = config.Bind("Visuals", "HideVanillaCrosshair", true, "Temporarily hide Subnautica's center hand reticle while zoomed in so it does not overlap the optical crosshair.");
	}
}
