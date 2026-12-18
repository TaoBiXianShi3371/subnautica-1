using System.Collections.Generic;
using HarmonyLib;

namespace TrfHabitatBuilder;

// Locks blueprints in the builder menu based on the held builder.
// Upstream used a fragile IL transpiler over UpdateItems; the current game changed that method's IL,
// so the same result is achieved by a postfix that greys out and disables the locked icons.
[HarmonyPatch(typeof(uGUI_BuilderMenu), "UpdateItems")]
internal static class uGUIBuilderMenu_UpdateItems_Patch
{
    [HarmonyPostfix]
    private static void Postfix(uGUI_BuilderMenu __instance)
    {
        if (!ModConfig.LimitBlueprints.Value)
        {
            return;
        }

        List<TechType> lockedBlueprints = ModConfig.GetLockedBlueprints(GameAccess.GetHeldToolType());
        if (lockedBlueprints == null || lockedBlueprints.Count == 0)
        {
            return;
        }

        Dictionary<string, TechType> items = GameAccess.GetBuilderMenuItems(__instance);
        if (items == null || __instance.iconGrid == null)
        {
            return;
        }

        foreach (KeyValuePair<string, TechType> item in items)
        {
            if (!lockedBlueprints.Contains(item.Value))
            {
                continue;
            }

            uGUI_ItemIcon icon = __instance.iconGrid.GetIcon(item.Key);
            if (icon == null)
            {
                continue;
            }

            icon.SetChroma(0f);
            icon.manager = null;
        }
    }
}
