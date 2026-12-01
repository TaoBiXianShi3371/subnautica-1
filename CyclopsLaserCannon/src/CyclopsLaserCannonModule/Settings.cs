using BepInEx.Configuration;

namespace CyclopsLaserCannonModule;

/// <summary>
/// Tunables live in the BepInEx config (BepInEx/config/com.senna.cyclopslasercannon.cfg). Upstream kept
/// them in a config.txt next to the DLL that it generated on first run and rewrote on every change;
/// that file is no longer read or written.
/// </summary>
internal static class Settings
{
    private const string Section = "Cannon";

    public const float DefaultDamage = 50f;
    public const float DefaultSfxVolume = 10f;

    public static ConfigEntry<bool> OnlyHostile { get; private set; }
    public static ConfigEntry<float> Damage { get; private set; }
    public static ConfigEntry<float> SfxVolume { get; private set; }

    public static void Bind(ConfigFile config)
    {
        OnlyHostile = config.Bind(
            Section, nameof(OnlyHostile), false,
            new ConfigDescription("Only damage hostile creatures."));

        Damage = config.Bind(
            Section, nameof(Damage), DefaultDamage,
            new ConfigDescription(
                "Laser beam damage per hit.",
                new AcceptableValueRange<float>(1f, 100f)));

        SfxVolume = config.Bind(
            Section, nameof(SfxVolume), DefaultSfxVolume,
            new ConfigDescription(
                "Sound effect volume.",
                new AcceptableValueRange<float>(1f, 10f)));
    }
}
