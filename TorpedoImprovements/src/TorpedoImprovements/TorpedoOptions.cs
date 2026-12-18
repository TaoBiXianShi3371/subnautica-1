using System.Collections.Generic;
using Nautilus.Options;
using UnityEngine;

namespace TorpedoImprovements;

/// <summary>
/// Sliders are rebuilt on every draw because Nautilus turns option labels into menu text before the
/// game language is loaded. Labels and tooltips are plain language keys (see language/).
/// </summary>
internal sealed class TorpedoOptions : ModOptions
{
    private const string IdCooldown = nameof(Settings.TorpedoShotCooldown);
    private const string IdStorageWidth = nameof(Settings.TorpedoStorageWidth);
    private const string IdStorageHeight = nameof(Settings.TorpedoStorageHeight);
    private const string IdHudXOffset = nameof(Settings.HudXOffset);
    private const string IdHudXSpacing = nameof(Settings.HudXSpacing);
    private const string IdHudYOffset = nameof(Settings.HudYOffset);
    private const string IdHudYSpacing = nameof(Settings.HudYSpacing);
    private const string IdHudBackgroundAlpha = nameof(Settings.HudBackgroundAlpha);
    private const string IdHudIconYOffset = nameof(Settings.HudIconYOffset);

    internal TorpedoOptions() : base("Torpedo Improvements Options")
    {
        OnChanged += OnOptionChanged;
    }

    public override void BuildModOptions(uGUI_TabbedControlsPanel panel, int modsTabIndex, IReadOnlyCollection<OptionItem> options)
    {
        Name = Localization.Translate("Torpedo Improvements Options");

        RemoveItem(IdCooldown);
        RemoveItem(IdStorageWidth);
        RemoveItem(IdStorageHeight);
        RemoveItem(IdHudXOffset);
        RemoveItem(IdHudXSpacing);
        RemoveItem(IdHudYOffset);
        RemoveItem(IdHudYSpacing);
        RemoveItem(IdHudBackgroundAlpha);
        RemoveItem(IdHudIconYOffset);

        AddItem(ModSliderOption.Create(IdCooldown,
            Localization.Translate("Torpedo shot cooldown"),
            Settings.MinCooldown, Settings.MaxCooldown,
            Settings.TorpedoShotCooldown.Value, Settings.DefaultCooldown,
            "{0:F1}", 0.5f,
            Localization.Translate("Seconds between torpedo shots.")));

        AddItem(ModSliderOption.Create(IdStorageWidth,
            Localization.Translate("Torpedo storage width"),
            Settings.MinStorageSize, Settings.MaxStorageSize,
            Settings.TorpedoStorageWidth.Value, Settings.DefaultStorageWidth,
            "{0:F0}", 1f,
            Localization.Translate("Width of each torpedo bay inventory.")));

        AddItem(ModSliderOption.Create(IdStorageHeight,
            Localization.Translate("Torpedo storage height"),
            Settings.MinStorageSize, Settings.MaxStorageSize,
            Settings.TorpedoStorageHeight.Value, Settings.DefaultStorageHeight,
            "{0:F0}", 1f,
            Localization.Translate("Height of each torpedo bay inventory.")));

        AddItem(ModSliderOption.Create(IdHudXOffset,
            Localization.Translate("HUD horizontal offset"),
            Settings.MinHudXOffset, Settings.MaxHudXOffset,
            Settings.HudXOffset.Value, Settings.DefaultHudXOffset,
            "{0:F0}", 10f,
            Localization.Translate("Horizontal offset of the torpedo HUD from screen centre.")));

        AddItem(ModSliderOption.Create(IdHudXSpacing,
            Localization.Translate("HUD horizontal spacing"),
            Settings.MinHudXSpacing, Settings.MaxHudXSpacing,
            Settings.HudXSpacing.Value, Settings.DefaultHudXSpacing,
            "{0:F0}", 5f,
            Localization.Translate("Horizontal spacing adjustment for the two upper torpedo bays.")));

        AddItem(ModSliderOption.Create(IdHudYOffset,
            Localization.Translate("HUD vertical offset"),
            Settings.MinHudYOffset, Settings.MaxHudYOffset,
            Settings.HudYOffset.Value, Settings.DefaultHudYOffset,
            "{0:F0}", 10f,
            Localization.Translate("Vertical offset of the torpedo HUD from screen centre.")));

        AddItem(ModSliderOption.Create(IdHudYSpacing,
            Localization.Translate("HUD vertical spacing"),
            Settings.MinHudYSpacing, Settings.MaxHudYSpacing,
            Settings.HudYSpacing.Value, Settings.DefaultHudYSpacing,
            "{0:F0}", 5f,
            Localization.Translate("Vertical spacing between the lower and upper torpedo bays.")));

        AddItem(ModSliderOption.Create(IdHudBackgroundAlpha,
            Localization.Translate("HUD background opacity"),
            Settings.MinHudBackgroundAlpha, Settings.MaxHudBackgroundAlpha,
            Settings.HudBackgroundAlpha.Value, Settings.DefaultHudBackgroundAlpha,
            "{0:F2}", 0.05f,
            Localization.Translate("Opacity of the torpedo HUD background (0 transparent, 1 opaque).")));

        AddItem(ModSliderOption.Create(IdHudIconYOffset,
            Localization.Translate("HUD icon vertical offset"),
            Settings.MinHudIconYOffset, Settings.MaxHudIconYOffset,
            Settings.HudIconYOffset.Value, Settings.DefaultHudIconYOffset,
            "{0:F0}", 5f,
            Localization.Translate("Vertical offset of the active torpedo icon.")));

        base.BuildModOptions(panel, modsTabIndex, options);
    }

    private static void OnOptionChanged(object sender, OptionEventArgs eventArgs)
    {
        if (!(eventArgs is SliderChangedEventArgs slider))
        {
            return;
        }

        switch (slider.Id)
        {
            case IdCooldown:
                Settings.TorpedoShotCooldown.Value = slider.Value;
                break;
            case IdStorageWidth:
                Settings.TorpedoStorageWidth.Value = Mathf.RoundToInt(slider.Value);
                break;
            case IdStorageHeight:
                Settings.TorpedoStorageHeight.Value = Mathf.RoundToInt(slider.Value);
                break;
            case IdHudXOffset:
                Settings.HudXOffset.Value = Mathf.RoundToInt(slider.Value);
                break;
            case IdHudXSpacing:
                Settings.HudXSpacing.Value = Mathf.RoundToInt(slider.Value);
                break;
            case IdHudYOffset:
                Settings.HudYOffset.Value = Mathf.RoundToInt(slider.Value);
                break;
            case IdHudYSpacing:
                Settings.HudYSpacing.Value = Mathf.RoundToInt(slider.Value);
                break;
            case IdHudBackgroundAlpha:
                Settings.HudBackgroundAlpha.Value = slider.Value;
                break;
            case IdHudIconYOffset:
                Settings.HudIconYOffset.Value = Mathf.RoundToInt(slider.Value);
                break;
        }
    }
}
