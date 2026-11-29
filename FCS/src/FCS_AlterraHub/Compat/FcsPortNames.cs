using System.Collections.Generic;
using FCS_AlterraHub.Configuration;

/// <summary>
/// Optional friendly names for drone ports. Keys are the UnitID shown in the
/// destination dialog (for example DPP001).
/// <para>
/// These used to live in Configurations/port-names.json. They are now stored in
/// the save file (FCSGamePlaySettings.PortNames) so the plugin ships without any
/// user-editable configuration file while the rename feature keeps working.
/// </para>
/// </summary>
public static class FcsPortNames
{
    public static void Set(string unitId, string name)
    {
        if (string.IsNullOrEmpty(unitId) || string.IsNullOrWhiteSpace(name)) return;

        FCSGamePlaySettings settings = Mod.GamePlaySettings;
        if (settings == null) return;

        if (settings.PortNames == null)
        {
            settings.PortNames = new Dictionary<string, string>();
        }

        settings.PortNames[unitId] = name.Trim();
        Mod.SaveGamePlaySettings();
    }

    public static string Get(string unitId)
    {
        if (string.IsNullOrEmpty(unitId)) return null;

        FCSGamePlaySettings settings = Mod.GamePlaySettings;
        if (settings?.PortNames == null) return null;

        return settings.PortNames.TryGetValue(unitId, out string name) && !string.IsNullOrEmpty(name)
            ? name
            : null;
    }
}
