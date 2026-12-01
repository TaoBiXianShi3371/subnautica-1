using Common.Helpers;
using UnityEngine;

namespace LaserCannon;

/// <summary>
/// Typed view over <see cref="Settings"/> and <see cref="Localization"/>. Upstream read everything from
/// config.txt through this class, and the beam colour index was looked up from translated display names
/// (so "Lime green" and "Purple" silently fell back to green); the index now comes from the internal
/// colour name that is stored in the config.
/// </summary>
internal static class LaserCannonConfig
{
    public static bool OnlyHostile => Settings.OnlyHostile.Value;

    public static int BeamColorIndex => ColorHelper.GetColorInt(Settings.BeamColor.Value);

    /// <summary>Beam colour, shared by all three tiers and driven by the player's option.</summary>
    public static Color BeamColor => ColorHelper.Colors[BeamColorIndex];

    public static string LowPowerTitle => Localization.Translate(Localization.LowPowerTitle);

    public static string LowPowerMessage => Localization.Translate(Localization.LowPowerMessage);

    /// <summary>Beam colour names for the options dropdown, translated for the active language.</summary>
    public static string[] ColorDisplayNames()
    {
        string[] names = new string[ColorHelper.ColorNames.Length];
        for (int i = 0; i < names.Length; i++)
        {
            names[i] = Localization.Translate(ColorHelper.ColorNames[i]);
        }

        return names;
    }
}
