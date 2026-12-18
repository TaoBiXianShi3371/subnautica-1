using BepInEx.Configuration;
using UnityEngine;

namespace MAC.WarpShield;

public static class WarpShieldConfig
{
    internal const string Section = "General";
    internal const string RequireKillKey = "Require Kill";
    internal const string RequireKillDescription =
        "Require killing or scanning a Warper to unlock the Phasic Stabilization Module. When disabled, the module is unlocked the first time a Warper's warp attack hits you.";

    private const string LegacyPrefKey = "warpshield_requireKill";

    public static ConfigEntry<bool> RequireKill { get; private set; }

    public static bool RequireKillValue => RequireKill == null || RequireKill.Value;

    internal static void Initialize(ConfigFile config)
    {
        var definition = new ConfigDefinition(Section, RequireKillKey);
        bool defaultValue = true;

        // Older releases stored this toggle in Unity PlayerPrefs; carry it over once.
        if (!config.ContainsKey(definition) && PlayerPrefs.HasKey(LegacyPrefKey))
        {
            defaultValue = PlayerPrefs.GetInt(LegacyPrefKey) != 0;
        }

        RequireKill = config.Bind(definition, defaultValue, new ConfigDescription(RequireKillDescription));
    }

    internal static void SetRequireKill(bool value)
    {
        if (RequireKill != null)
        {
            RequireKill.Value = value;
        }
    }
}
