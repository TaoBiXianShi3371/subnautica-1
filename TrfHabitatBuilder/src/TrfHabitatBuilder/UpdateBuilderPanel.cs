using System;

namespace TrfHabitatBuilder;

/// <summary>
/// Refreshes the open builder menu when the blueprint-limiting settings change (replaces the upstream
/// Config.Field.IAction callback).
/// </summary>
internal static class UpdateBuilderPanel
{
    public static void Refresh()
    {
        try
        {
            if (!ModConfig.LimitBlueprints.Value)
            {
                uGUIBuilderMenu_Show_Patch.enableAllTabs();
                GameAccess.UpdateItems(GameAccess.GetBuilderMenu());
            }
            else
            {
                uGUIBuilderMenu_Show_Patch.applyLockedTabs(GameAccess.GetBuilderMenu());
            }
        }
        catch (Exception e)
        {
            Main.Log?.LogWarning("Failed to refresh the builder menu: " + e.Message);
        }
    }
}
