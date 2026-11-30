namespace AlienRifle;

/// <summary>
/// Single source of truth for the plugin identity. GUID and name are kept from the upstream
/// binary so the existing BepInEx config file and any dependency on the plugin keep working.
/// </summary>
public static class PluginInfo
{
    public const string PLUGIN_GUID = "com.kaithebat.alienrifle";

    public const string PLUGIN_NAME = "Alien Rifle Mod";

    public const string PLUGIN_VERSION = "2.7.0";
}
