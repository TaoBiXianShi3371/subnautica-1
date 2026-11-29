using System.Collections.Generic;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace SlotExtender.Patches
{
    /// <summary>
    /// The vanilla quickslot bar has no key captions at all; the keyboard glyphs under the
    /// icons in the original mod's screenshots are drawn by the mod itself. uGUI_QuickSlots
    /// rebuilds its icon row whenever the target changes (enter/leave vehicle, open PDA), so
    /// the captions are rebuilt in the same place.
    /// </summary>
    [HarmonyPatch(typeof(uGUI_QuickSlots), "Init")]
    internal static class QuickSlotsKeyLabelPatch
    {
        private const string LabelName = "SlotExtenderQuickKey";

        /// <summary>Vanilla uGUI_QuickSlots.iconStep: distance between two slot centres.</summary>
        private const float IconStepY = 58f;

        /// <summary>
        /// Where the key glyph sits below the ring: glyph centre = ring bottom + this value.
        /// 6 keeps a 17pt glyph just clear of the ring while staying above the screen edge.
        /// </summary>
        private const float GlyphCentreBelowRing = 6f;

        private const float LabelHeight = 24f;

        /// <summary>
        /// Screen pixels kept between the label box and the screen bottom. The box is a few
        /// pixels taller than the glyph itself, so 1px still leaves the glyph fully visible.
        /// </summary>
        private const float BottomMarginPx = 1f;

        private static float LabelOffsetY => -(IconStepY * 0.5f + GlyphCentreBelowRing);

        /// <summary>Vehicle instances whose captions were already reported, keeps the log quiet.</summary>
        private static readonly HashSet<int> Reported = new HashSet<int>();

        [HarmonyPostfix]
        private static void Postfix(uGUI_QuickSlots __instance, IQuickSlots newTarget)
        {
            try
            {
                Rebuild(__instance, newTarget);
            }
            catch (System.Exception e)
            {
                SlotExtenderPlugin.Log.LogError($"[SlotExtender] quickslot captions failed: {e}");
            }
        }

        private static void Rebuild(uGUI_QuickSlots quickSlots, IQuickSlots target)
        {
            Clear(quickSlots.transform);

            var vehicle = target as Vehicle;
            if (vehicle == null)
            {
                return;
            }

            TechType[] binding = target.GetSlotBinding();
            int count = binding?.Length ?? 0;
            if (count <= SlotConfig.VanillaSlotButtons)
            {
                return;
            }

            Canvas canvas = quickSlots.GetComponentInParent<Canvas>();
            bool exosuit = vehicle is Exosuit;
            int created = 0;
            float shift = 0f;

            for (int i = 0; i < count; i++)
            {
                string text = SlotConfig.QuickSlotLabel(exosuit, i);
                if (string.IsNullOrEmpty(text))
                {
                    continue;
                }

                uGUI_ItemIcon icon = quickSlots.GetIcon(i);
                if (icon == null)
                {
                    continue;
                }

                TextMeshProUGUI label = UiTextLabel.Create(quickSlots.transform, text, LabelName);
                if (label == null)
                {
                    continue;
                }

                label.color = UiTextLabel.HudColor;

                RectTransform rect = label.rectTransform;
                rect.sizeDelta = new Vector2(70f, LabelHeight);
                Vector2 position = icon.rectTransform.anchoredPosition;
                rect.anchoredPosition = new Vector2(position.x, LabelOffsetY);
                shift = Mathf.Max(shift, KeepOnScreen(rect, canvas));
                created++;
            }

            // The bar is rebuilt on every PDA open/close and vehicle enter/exit; report once per vehicle.
            if (created > 0 && Reported.Add(vehicle.GetInstanceID()))
            {
                SlotExtenderPlugin.Log.LogInfo(
                    $"[SlotExtender] quickslot captions: {created} under {vehicle.GetName()}, " +
                    $"offset y={LabelOffsetY:F0}, screen-edge shift {shift:F0} canvas units");
            }
        }

        /// <summary>
        /// Everything here is in canvas units, which the CanvasScaler already stretches with
        /// the resolution, so the base offset needs no percentage maths. The only thing that
        /// depends on the actual window is the screen bottom edge: on short / wide viewports
        /// the glyph can still poke below it, so measure it in screen pixels and lift the
        /// label just enough. Returns the applied lift.
        /// </summary>
        private static float KeepOnScreen(RectTransform rect, Canvas canvas)
        {
            if (canvas == null || canvas.scaleFactor <= 0f)
            {
                return 0f;
            }

            Vector3[] corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            Camera camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            Vector2 bottom = RectTransformUtility.WorldToScreenPoint(camera, corners[0]);
            float overflow = BottomMarginPx - bottom.y;

            if (overflow <= 0f)
            {
                return 0f;
            }

            float lift = overflow / canvas.scaleFactor;
            rect.anchoredPosition += new Vector2(0f, lift);
            return lift;
        }

        private static void Clear(Transform root)
        {
            for (int i = root.childCount - 1; i >= 0; i--)
            {
                Transform child = root.GetChild(i);
                if (child.name == LabelName)
                {
                    Object.Destroy(child.gameObject);
                }
            }
        }
    }

    /// <summary>Seamoth arm modules use the modded equipment type 100: give them the arm icon.</summary>
    [HarmonyPatch(typeof(uGUI_QuickSlots), "SetBackground")]
    internal static class QuickSlotsArmBackgroundPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(uGUI_QuickSlots __instance, uGUI_ItemIcon icon, TechType techType)
        {
            if (icon == null || techType == TechType.None
                || TechData.GetEquipmentType(techType) != SlotHelper.SeamothArmEquipmentType)
            {
                return true;
            }

            icon.SetBackgroundSprite(__instance.spriteExosuitArm);
            return false;
        }
    }
}
