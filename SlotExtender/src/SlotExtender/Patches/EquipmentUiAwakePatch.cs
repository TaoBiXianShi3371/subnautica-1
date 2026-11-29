using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace SlotExtender.Patches
{
    /// <summary>
    /// Adds the extra icons to the PDA equipment panel. uGUI_Equipment.Awake collects every
    /// uGUI_EquipmentSlot below itself, so the clones have to exist before the original body
    /// runs - hence a prefix that only instantiates and positions, never removes anything.
    /// Lookups go through uGUI_EquipmentSlot.slot (a stable vanilla string) instead of
    /// GameObject names, so a renamed node cannot break the layout.
    /// </summary>
    [HarmonyPatch(typeof(uGUI_Equipment), "Awake")]
    internal static class EquipmentUiAwakePatch
    {
        [HarmonyPrefix]
        private static void Prefix(uGUI_Equipment __instance)
        {
            Transform root = __instance.transform;
            var existing = new Dictionary<string, uGUI_EquipmentSlot>();

            foreach (uGUI_EquipmentSlot slot in root.GetComponentsInChildren<uGUI_EquipmentSlot>(true))
            {
                if (!string.IsNullOrEmpty(slot.slot) && !existing.ContainsKey(slot.slot))
                {
                    existing.Add(slot.slot, slot);
                }
            }

            int found = existing.Count;
            int cloned = 0;

            foreach (UiSlot definition in SlotHelper.UiSlots)
            {
                uGUI_EquipmentSlot component;

                if (!existing.TryGetValue(definition.SlotName, out component))
                {
                    if (!definition.Clone)
                    {
                        continue;
                    }

                    GameObject template = FindTemplate(existing, definition.Template);
                    if (template == null)
                    {
                        continue;
                    }

                    GameObject clone = Object.Instantiate(template, root, false);
                    clone.name = definition.NodeName;

                    component = clone.GetComponent<uGUI_EquipmentSlot>();
                    if (component == null)
                    {
                        Object.Destroy(clone);
                        continue;
                    }

                    component.slot = definition.SlotName;
                    existing.Add(definition.SlotName, component);
                    cloned++;
                }

                component.rectTransform.anchoredPosition = definition.Position;
            }

            SlotExtenderPlugin.Log.LogInfo(
                $"[SlotExtender] equipment panel '{root.name}': {found} vanilla sockets, {cloned} cloned");

            MoveVehicleImage(root, "SeamothModule1/Seamoth");
            MoveVehicleImage(root, "ExosuitModule1/Exosuit");

            if (SlotConfig.CyclopsExtraSlots)
            {
                MoveVehicleImage(root, "CyclopsModule1/Cyclops");
            }
        }

        [HarmonyPostfix]
        private static void Postfix(uGUI_Equipment __instance)
        {
            if (__instance.GetComponent<SlotLabelOverlay>() == null)
            {
                __instance.gameObject.AddComponent<SlotLabelOverlay>();
            }
        }

        private static GameObject FindTemplate(Dictionary<string, uGUI_EquipmentSlot> existing, SlotTemplate template)
        {
            string key;
            switch (template)
            {
                case SlotTemplate.Chip:
                    key = "Chip1";
                    break;
                case SlotTemplate.ArmLeft:
                    key = "ExosuitArmLeft";
                    break;
                case SlotTemplate.ArmRight:
                    key = "ExosuitArmRight";
                    break;
                default:
                    // Any of the vanilla module sockets shares the same visual layout.
                    key = "SeamothModule2";
                    break;
            }

            return existing.TryGetValue(key, out uGUI_EquipmentSlot slot) ? slot.gameObject : null;
        }

        private static void MoveVehicleImage(Transform root, string path)
        {
            Transform image = root.Find(path);
            if (image != null)
            {
                image.localPosition = SlotLayouts.VehicleImage;
            }
        }
    }
}
