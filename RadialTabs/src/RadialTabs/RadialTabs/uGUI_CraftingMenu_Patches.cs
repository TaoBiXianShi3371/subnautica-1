using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace RadialTabs
{
    /// <summary>
    /// uGUI_CraftingMenu.Node is a private nested class, so the patches take it as object and read
    /// its two fields (and the private ActionAvailable) through cached reflection. These run only
    /// while the crafting menu is being built or clicked, never per frame.
    /// </summary>
    internal static class NodeAccess
    {
        private static readonly Type NodeType = typeof(uGUI_CraftingMenu).GetNestedType("Node", BindingFlags.NonPublic);
        private static readonly FieldInfo IconField = NodeType?.GetField("icon");
        private static readonly FieldInfo ExpandedField = NodeType?.GetField("expanded");
        private static readonly MethodInfo ActionAvailableMethod =
            typeof(uGUI_CraftingMenu).GetMethod("ActionAvailable", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly HarmonyLib.AccessTools.FieldRef<uGUI_CraftingMenu, bool> InteractableField =
            HarmonyLib.AccessTools.FieldRefAccess<uGUI_CraftingMenu, bool>("interactable");

        public static bool Ready => NodeType != null && IconField != null && ExpandedField != null && ActionAvailableMethod != null;

        public static uGUI_ItemIcon GetIcon(object node) => (uGUI_ItemIcon)IconField.GetValue(node);

        public static void SetIcon(object node, uGUI_ItemIcon icon) => IconField.SetValue(node, icon);

        public static bool GetExpanded(object node) => (bool)ExpandedField.GetValue(node);

        public static bool ActionAvailable(uGUI_CraftingMenu menu, object node) =>
            (bool)ActionAvailableMethod.Invoke(menu, new[] { node });

        public static bool GetInteractable(uGUI_CraftingMenu menu) => InteractableField(menu);
    }

    [HarmonyPatch]
    public static class uGUI_CraftingMenu_Patches
    {
        /// <summary>If the private layout ever changes, leave the vanilla grid in place instead of breaking the menu.</summary>
        [HarmonyPrepare]
        public static bool Prepare() => NodeAccess.Ready;

        [HarmonyPatch(typeof(uGUI_CraftingMenu), "IsGrid")]
        [HarmonyPrefix]
        public static bool IsGridPrefix(ref bool __result)
        {
            __result = false;
            return false;
        }

        [HarmonyPatch(typeof(uGUI_CraftingMenu), "CreateIcon")]
        [HarmonyPostfix]
        public static void CreateIconPostfix(uGUI_CraftingMenu __instance, object node)
        {
            var treeNode = (TreeNode)node;
            RadialCell radialCell = RadialCell.Create(treeNode);
            uGUI_ItemIcon icon = NodeAccess.GetIcon(node);
            Vector2 size = new Vector2(radialCell.size, radialCell.size);
            icon.SetBackgroundSize(size);
            icon.SetActiveSize(size);
            float foreground = radialCell.size * Settings.IconForegroundSizeMult.Value;
            icon.SetForegroundSize(foreground, foreground, true);
            icon.SetBackgroundRadius(radialCell.size / 2f);
            icon.rectTransform.SetParent(__instance.iconsCanvas);
            icon.SetPosition(radialCell.parent.Position);

            // An icon starts where its parent sits if the parent is still collapsed; otherwise at its own slot.
            Vector2 target;
            if (treeNode.isRoot)
            {
                target = radialCell.Position;
            }
            else
            {
                object parentNode = treeNode.parent;
                bool parentExpanded = parentNode != null && NodeAccess.GetExpanded(parentNode);
                target = parentExpanded ? radialCell.Position : radialCell.parent.Position;
            }

            float speed = (radialCell.radius + radialCell.size) * Settings.AnimationSpeedMult.Value;
            float fadeDistance = radialCell.size * Settings.AnimationFadeDistanceMult.Value;
            new IconMovingAnimation(speed, fadeDistance, target).Play(icon);
        }

        [HarmonyPatch(typeof(uGUI_CraftingMenu), "GetIconMetrics")]
        [HarmonyPrefix]
        private static void GetIconMetricsPrefix(object node)
        {
            uGUI_ItemIcon icon = NodeAccess.GetIcon(node);
            if (icon != null)
            {
                // The radial layout rebuilds every icon, so the previous one is discarded here rather than leaked.
                UnityEngine.Object.Destroy(icon.gameObject);
                NodeAccess.SetIcon(node, null);
            }
        }

        [HarmonyPatch(typeof(uGUI_CraftingMenu), "Action")]
        [HarmonyPostfix]
        public static void ActionPostfix(uGUI_CraftingMenu __instance, object sender)
        {
            bool hasClient = __instance.client != null;
            bool interactable = NodeAccess.GetInteractable(__instance);
            uGUI_ItemIcon icon = NodeAccess.GetIcon(sender);
            if ((!hasClient || !interactable || !NodeAccess.ActionAvailable(__instance, sender)) && icon != null)
            {
                float randomness = 1f + UnityEngine.Random.Range(-0.2f, 0.2f);
                icon.PunchScale(5f, 0.5f, randomness, 0f);
            }
        }
    }
}
