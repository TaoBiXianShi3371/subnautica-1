using HarmonyLib;

namespace QuickSlotsPlus
{
    /// <summary>
    /// Typed accessors for game members the upstream build wrote directly (it was compiled
    /// against a publicized Assembly-CSharp). Each one is a delegate compiled once.
    /// </summary>
    internal static class PrivateAccess
    {
        internal static readonly AccessTools.FieldRef<QuickSlots, InventoryItem[]> QuickSlotsBinding =
            AccessTools.FieldRefAccess<QuickSlots, InventoryItem[]>("binding");

        internal static readonly AccessTools.FieldRef<uGUI_QuickSlots, uGUI_ItemIcon[]> QuickSlotsIconsField =
            AccessTools.FieldRefAccess<uGUI_QuickSlots, uGUI_ItemIcon[]>("icons");

        internal static uGUI_ItemIcon[] QuickSlotsIcons(uGUI_QuickSlots ui) => QuickSlotsIconsField(ui);

        // Inventory.quickSlots is { get; private set; }; the setter is what Awake uses.
        internal static readonly AccessTools.FieldRef<Inventory, QuickSlots> InventoryQuickSlots =
            AccessTools.FieldRefAccess<Inventory, QuickSlots>("<quickSlots>k__BackingField");
    }
}
