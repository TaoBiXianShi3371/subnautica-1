using System.Collections.Generic;
using HarmonyLib;

namespace TrfHabitatBuilder;

[HarmonyPatch]
internal static class LockedTabsPatches
{
    private static bool isActive => ModConfig.LimitBlueprints.Value && ModConfig.TabLockFix.Value;

    // locking tabs for hotkeys
    [HarmonyPatch(typeof(uGUI_BuilderMenu), "SetCurrentTab")]
    [HarmonyPrefix]
    private static bool uGUI_BuilderMenu_SetCurrentTab_Prefix(int index)
    {
        if (!isActive)
        {
            return true;
        }

        List<int> locked = ModConfig.GetLockedTabs(GameAccess.GetHeldToolType());
        return !locked.Contains(index);
    }

    // locking tabs for gamepad
    [HarmonyPatch(typeof(uGUI_BuilderMenu), "OnButtonDown")]
    [HarmonyPrefix]
    private static bool uGUI_BuilderMenu_OnButtonDown_Prefix(uGUI_BuilderMenu __instance, GameInput.Button button)
    {
        if (!isActive)
        {
            return true;
        }

        int dir;
        switch (button)
        {
            case GameInput.Button.UIPrevTab:
                dir = -1;
                break;
            case GameInput.Button.UINextTab:
                dir = 1;
                break;
            default:
                return true;
        }

        int tabCount = __instance.TabCount;
        if (tabCount <= 0)
        {
            return false;
        }

        int nextTab = __instance.TabOpen;
        List<int> locked = ModConfig.GetLockedTabs(GameAccess.GetHeldToolType());
        int attempts = 0;
        do
        {
            nextTab = (tabCount + nextTab + dir) % tabCount;
            attempts++;
        }
        while (locked.Contains(nextTab) && attempts <= tabCount);

        GameAccess.SetCurrentTab(__instance, nextTab);
        return false;
    }
}
