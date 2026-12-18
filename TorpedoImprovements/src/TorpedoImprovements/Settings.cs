using BepInEx.Configuration;

namespace TorpedoImprovements;

/// <summary>
/// Tunables live in the BepInEx config (BepInEx/config/TorpedoImprovements.cfg). The key names and
/// defaults match the Config block of the upstream mod.json so existing values carry over unchanged.
/// </summary>
internal static class Settings
{
    private const string Section = "General";

    internal const float DefaultCooldown = 3f;
    internal const int DefaultStorageWidth = 6;
    internal const int DefaultStorageHeight = 2;
    internal const int DefaultHudXOffset = 200;
    internal const int DefaultHudXSpacing = -30;
    internal const int DefaultHudYOffset = -480;
    internal const int DefaultHudYSpacing = 70;
    internal const float DefaultHudBackgroundAlpha = 0.9f;
    internal const int DefaultHudIconYOffset = -60;

    internal const float MinCooldown = 0.5f;
    internal const float MaxCooldown = 30f;
    internal const int MinStorageSize = 1;
    internal const int MaxStorageSize = 10;
    internal const int MinHudXOffset = 0;
    internal const int MaxHudXOffset = 800;
    internal const int MinHudXSpacing = -100;
    internal const int MaxHudXSpacing = 100;
    internal const int MinHudYOffset = -1000;
    internal const int MaxHudYOffset = 0;
    internal const int MinHudYSpacing = 0;
    internal const int MaxHudYSpacing = 200;
    internal const float MinHudBackgroundAlpha = 0f;
    internal const float MaxHudBackgroundAlpha = 1f;
    internal const int MinHudIconYOffset = -200;
    internal const int MaxHudIconYOffset = 200;

    internal static ConfigEntry<float> TorpedoShotCooldown { get; private set; }
    internal static ConfigEntry<int> TorpedoStorageWidth { get; private set; }
    internal static ConfigEntry<int> TorpedoStorageHeight { get; private set; }
    internal static ConfigEntry<int> HudXOffset { get; private set; }
    internal static ConfigEntry<int> HudXSpacing { get; private set; }
    internal static ConfigEntry<int> HudYOffset { get; private set; }
    internal static ConfigEntry<int> HudYSpacing { get; private set; }
    internal static ConfigEntry<float> HudBackgroundAlpha { get; private set; }
    internal static ConfigEntry<int> HudIconYOffset { get; private set; }

    internal static void Bind(ConfigFile config)
    {
        TorpedoShotCooldown = config.Bind(Section, nameof(TorpedoShotCooldown), DefaultCooldown,
            new ConfigDescription("Seconds between torpedo shots.",
                new AcceptableValueRange<float>(MinCooldown, MaxCooldown)));

        TorpedoStorageWidth = config.Bind(Section, nameof(TorpedoStorageWidth), DefaultStorageWidth,
            new ConfigDescription("Width of each torpedo bay inventory.",
                new AcceptableValueRange<int>(MinStorageSize, MaxStorageSize)));

        TorpedoStorageHeight = config.Bind(Section, nameof(TorpedoStorageHeight), DefaultStorageHeight,
            new ConfigDescription("Height of each torpedo bay inventory.",
                new AcceptableValueRange<int>(MinStorageSize, MaxStorageSize)));

        HudXOffset = config.Bind(Section, nameof(HudXOffset), DefaultHudXOffset,
            new ConfigDescription("Horizontal offset of the torpedo HUD from screen centre.",
                new AcceptableValueRange<int>(MinHudXOffset, MaxHudXOffset)));

        HudXSpacing = config.Bind(Section, nameof(HudXSpacing), DefaultHudXSpacing,
            new ConfigDescription("Horizontal spacing adjustment for the two upper torpedo bays.",
                new AcceptableValueRange<int>(MinHudXSpacing, MaxHudXSpacing)));

        HudYOffset = config.Bind(Section, nameof(HudYOffset), DefaultHudYOffset,
            new ConfigDescription("Vertical offset of the torpedo HUD from screen centre.",
                new AcceptableValueRange<int>(MinHudYOffset, MaxHudYOffset)));

        HudYSpacing = config.Bind(Section, nameof(HudYSpacing), DefaultHudYSpacing,
            new ConfigDescription("Vertical spacing between the lower and upper torpedo bays.",
                new AcceptableValueRange<int>(MinHudYSpacing, MaxHudYSpacing)));

        HudBackgroundAlpha = config.Bind(Section, nameof(HudBackgroundAlpha), DefaultHudBackgroundAlpha,
            new ConfigDescription("Opacity of the torpedo HUD background (0 transparent, 1 opaque).",
                new AcceptableValueRange<float>(MinHudBackgroundAlpha, MaxHudBackgroundAlpha)));

        HudIconYOffset = config.Bind(Section, nameof(HudIconYOffset), DefaultHudIconYOffset,
            new ConfigDescription("Vertical offset of the active torpedo icon.",
                new AcceptableValueRange<int>(MinHudIconYOffset, MaxHudIconYOffset)));
    }
}
