namespace CyclopsNuclearReactor
{
    using System.Collections.Generic;
    using System.Reflection;
    using HarmonyLib;

    /// <summary>
    /// The original mod was compiled against a publicized Assembly-CSharp and read
    /// uGUI_ItemsContainer.items directly. On the current game that field is private,
    /// so the overlay lookup is resolved through reflection instead.
    /// </summary>
    [HarmonyPatch(typeof(uGUI_InventoryTab))]
    [HarmonyPatch("OnOpenPDA")]
    internal class UGUI_InventoryTab_OnOpenPDA_Patcher
    {
        private static readonly FieldInfo ItemsField = typeof(uGUI_ItemsContainer).GetField(
            "items", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

        [HarmonyPostfix]
        internal static void Postfix(uGUI_InventoryTab __instance)
        {
            if (__instance == null || !CyNukeReactorMono.PdaIsOpen)
            {
                return;
            }

            var reactor = CyNukeReactorMono.OpenInPda;
            if (reactor == null || __instance.storage == null || ItemsField == null)
            {
                return;
            }

            var items = ItemsField.GetValue(__instance.storage) as Dictionary<InventoryItem, uGUI_ItemIcon>;
            if (items != null)
            {
                reactor.ConnectToContainer(items);
            }
        }
    }
}
