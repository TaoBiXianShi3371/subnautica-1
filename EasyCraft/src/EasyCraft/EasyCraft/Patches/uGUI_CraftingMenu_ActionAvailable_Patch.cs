using System;
using System.Reflection;
using HarmonyLib;

namespace EasyCraft
{
    /// <summary>
    /// Greys out a recipe only when it cannot be made from lockers + auto-crafting, instead of
    /// requiring every ingredient in the inventory. Vanilla UI only reads the inventory count.
    /// </summary>
    [HarmonyPatch]
    internal class uGUI_CraftingMenu_ActionAvailable_Patch
    {
        private static readonly Type NodeType = typeof(uGUI_CraftingMenu).GetNestedType("Node", BindingFlags.NonPublic);
        private static readonly FieldInfo IdField = typeof(uGUI_CraftingMenu).GetField("id", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo ActionField = NodeType?.GetField("action");
        private static readonly FieldInfo TechTypeField = NodeType?.GetField("techType");

        /// <summary>If the private layout changed, skip this patch instead of breaking the crafting menu.</summary>
        private static bool Prepare()
        {
            bool ok = NodeType != null && IdField != null && ActionField != null && TechTypeField != null;
            if (!ok)
            {
                QMod.Log.LogWarning("uGUI_CraftingMenu layout not recognised; recipe availability stays vanilla");
            }

            return ok;
        }

        private static MethodInfo TargetMethod()
        {
            return typeof(uGUI_CraftingMenu).GetMethod("ActionAvailable", BindingFlags.Instance | BindingFlags.NonPublic);
        }

        private static bool Prefix(uGUI_CraftingMenu __instance, ref bool __result, object sender)
        {
            // Centrifuge and rocket keep their own rules.
            if (IdField.GetValue(__instance) as string == "Centrifuge"
                || IdField.GetValue(__instance) as string == "Rocket")
            {
                return true;
            }

            try
            {
                var action = (TreeAction)ActionField.GetValue(sender);
                TechType techType = (TechType)TechTypeField.GetValue(sender);
                __result = action == TreeAction.Expand
                          || (action == TreeAction.Craft
                              && CrafterLogic.IsCraftRecipeUnlocked(techType)
                              && Main.IsCraftRecipeFulfilledAdvanced(techType));
                return false;
            }
            catch (Exception ex)
            {
                QMod.Log.LogError(ex);
                return true;
            }
        }
    }
}
