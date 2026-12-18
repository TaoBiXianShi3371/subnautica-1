using System.Collections.Generic;
using HarmonyLib;

namespace TrfHabitatBuilder;

// Locks builder menu tabs based on the held builder (patched on Open, which is called by Show).
[HarmonyPatch(typeof(uGUI_BuilderMenu), "Open")]
internal static class uGUIBuilderMenu_Show_Patch
{
    private static void setLocked(uGUI_ItemIcon icon, uGUI_Toolbar toolbar, bool locked)
    {
        if (locked)
        {
            icon.OnLock();
            icon.manager = null;
        }
        else
        {
            icon.OnUnlock();
            icon.manager = toolbar;
        }
    }

    public static void enableAllTabs()
    {
        uGUI_BuilderMenu menu = GameAccess.GetBuilderMenu();
        if (menu == null)
        {
            return;
        }

        uGUI_Toolbar toolbar = menu.toolbar;
        List<uGUI_ItemIcon> icons = GameAccess.GetToolbarIcons(toolbar);
        if (icons == null)
        {
            return;
        }

        for (int i = 0; i < icons.Count; i++)
        {
            if (icons[i] != null)
            {
                setLocked(icons[i], toolbar, false);
            }
        }
    }

    public static void applyLockedTabs(uGUI_BuilderMenu menu)
    {
        if (menu == null)
        {
            return;
        }

        uGUI_Toolbar toolbar = menu.toolbar;
        List<uGUI_ItemIcon> icons = GameAccess.GetToolbarIcons(toolbar);
        if (icons == null)
        {
            return;
        }

        List<int> locked = ModConfig.GetLockedTabs(GameAccess.GetHeldToolType());
        int firstUnlocked = -1;
        for (int i = 0; i < icons.Count; i++)
        {
            bool isLocked = locked.Contains(i);
            if (icons[i] != null)
            {
                setLocked(icons[i], toolbar, isLocked);
            }
            if (!isLocked && firstUnlocked == -1)
            {
                firstUnlocked = i;
            }
        }

        if (locked.Contains(menu.TabOpen))
        {
            if (firstUnlocked >= 0)
            {
                GameAccess.SetCurrentTab(menu, firstUnlocked);
            }
        }
        else
        {
            GameAccess.UpdateItems(menu);
        }
    }

    [HarmonyPrefix]
    private static void Prefix(uGUI_BuilderMenu __instance)
    {
        if (!ModConfig.LimitBlueprints.Value)
        {
            return;
        }

        applyLockedTabs(__instance);
    }
}
