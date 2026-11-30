using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace AlienRifle;

/// <summary>
/// Access to game members the upstream binary touched directly (it was compiled against a publicized
/// assembly). Each accessor is resolved once; if the game layout ever changes, the accessor is null
/// and the caller skips the step instead of throwing.
/// </summary>
internal static class GameAccess
{
    private static FieldInfo languageStringsField;
    private static FieldInfo bannedTechField;

    static GameAccess()
    {
        try
        {
            languageStringsField = AccessTools.Field(typeof(Language), "strings");
        }
        catch (Exception ex)
        {
            Plugin.Logger.LogWarning($"Could not resolve Language.strings: {ex.Message}");
        }

        try
        {
            bannedTechField = AccessTools.Field(typeof(PropulsionCannon), "bannedTech");
        }
        catch (Exception ex)
        {
            Plugin.Logger.LogWarning($"Could not resolve PropulsionCannon.bannedTech: {ex.Message}");
        }
    }

    public static void EnsureLoaded()
    {
    }

    /// <summary>Current language table, or null if unavailable.</summary>
    public static Dictionary<string, string> LanguageStrings(Language language)
    {
        EnsureLoaded();
        if (language == null || languageStringsField == null)
        {
            return null;
        }

        return languageStringsField.GetValue(language) as Dictionary<string, string>;
    }

    /// <summary>Stops the propulsion/repulsion cannons from grabbing this item. Best effort.</summary>
    public static void BanFromCannons(TechType techType)
    {
        EnsureLoaded();
        try
        {
            if (bannedTechField != null && bannedTechField.GetValue(null) is HashSet<TechType> banned)
            {
                banned.Add(techType);
            }
        }
        catch (Exception ex)
        {
            Plugin.Logger.LogWarning($"Could not ban {techType} from the cannons: {ex.Message}");
        }
    }
}
