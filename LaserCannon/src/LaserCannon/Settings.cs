using BepInEx.Configuration;

namespace LaserCannon;

/// <summary>
/// Tunables live in the BepInEx config (BepInEx/config/com.senna.lasercannon.cfg). Upstream kept them in
/// a config.txt next to the DLL, generated on first run and rewritten on every change; that file is no
/// longer read or written.
/// </summary>
internal static class Settings
{
    private const string Section = "Cannon";

    public const string DefaultBeamColor = "LightBlue";

    public static ConfigEntry<bool> OnlyHostile { get; private set; }
    public static ConfigEntry<string> BeamColor { get; private set; }

    public static void Bind(ConfigFile config)
    {
        OnlyHostile = config.Bind(
            Section, nameof(OnlyHostile), false,
            new ConfigDescription("Only damage hostile creatures."));

        BeamColor = config.Bind(
            Section, nameof(BeamColor), DefaultBeamColor,
            new ConfigDescription(
                "Beam colour of the base module; MK2 and MK3 have their own colours."));
    }
}
