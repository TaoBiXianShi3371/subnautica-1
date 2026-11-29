using System;
using FCS_AlterraHub.Helpers;
using FCSCommon.Utilities;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace FCS_EnergySolutions.Mods.TelepowerPylon.Mono
{
    /// <summary>
    /// Keeps the original click-to-use behaviour (camera moves in front of the
    /// screen) and adds the two things it always missed: the player is frozen
    /// while the panel is open, and an "Exit Panel" button sits in the top-right
    /// corner so leaving the view is discoverable.
    /// </summary>
    [HarmonyPatch(typeof(TelepowerPylonController))]
    internal static class TelepowerPylonPanelExtras
    {
        private static readonly AccessTools.FieldRef<TelepowerPylonController, bool> IsInUse =
            AccessTools.FieldRefAccess<TelepowerPylonController, bool>("_isInUse");

        private static readonly AccessTools.FieldRef<TelepowerPylonController, GameObject> CanvasField =
            AccessTools.FieldRefAccess<TelepowerPylonController, GameObject>("_canvas");

        private static readonly System.Collections.Generic.HashSet<int> BuiltButtons =
            new System.Collections.Generic.HashSet<int>();

        [HarmonyPatch("OnHandClick")]
        [HarmonyPostfix]
        private static void OnHandClick_Postfix(TelepowerPylonController __instance)
        {
            try
            {
                if (!IsInUse(__instance)) return;

                if (Player.main != null && Player.main.playerController != null)
                {
                    Player.main.playerController.inputEnabled = false;
                }

                EnsureExitButton(__instance);
            }
            catch (Exception e)
            {
                QuickLogger.Warning("[FCS] Pylon panel lock failed: " + e.Message);
            }
        }

        [HarmonyPatch("ExitDisplay")]
        [HarmonyPostfix]
        private static void ExitDisplay_Postfix(TelepowerPylonController __instance)
        {
            try
            {
                if (Player.main != null && Player.main.playerController != null)
                {
                    Player.main.playerController.inputEnabled = true;
                }
            }
            catch (Exception e)
            {
                QuickLogger.Warning("[FCS] Pylon panel unlock failed: " + e.Message);
            }
        }

        private static void EnsureExitButton(TelepowerPylonController instance)
        {
            if (!BuiltButtons.Add(instance.GetInstanceID())) return;

            GameObject parent = GameObjectHelpers.FindGameObject(instance.gameObject, "Background")
                                ?? CanvasField(instance);
            if (parent == null) return;

            Canvas canvas = parent.GetComponentInParent<Canvas>();
            if (canvas != null && canvas.GetComponent<GraphicRaycaster>() == null)
            {
                canvas.gameObject.AddComponent<GraphicRaycaster>();
            }

            var go = new GameObject("FCS_ExitPanelButton",
                typeof(RectTransform), typeof(Image), typeof(Button));

            var rect = go.GetComponent<RectTransform>();
            rect.SetParent(parent.transform, false);
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = new Vector2(-70f, -42f);
            rect.sizeDelta = new Vector2(170f, 50f);

            var image = go.GetComponent<Image>();
            image.color = new Color(0.05f, 0.8f, 0.95f, 0.6f);

            var button = go.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => InvokeExit(instance));

            var labelGo = new GameObject("Label", typeof(RectTransform), typeof(Text));
            var labelRect = labelGo.GetComponent<RectTransform>();
            labelRect.SetParent(go.transform, false);
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            var label = labelGo.GetComponent<Text>();
            label.text = FcsLocalization.Localize("Exit Panel");
            label.alignment = TextAnchor.MiddleCenter;
            label.color = new Color(0.04f, 0.1f, 0.14f, 1f);
            label.fontSize = 22;
            label.raycastTarget = false;
            label.font = UiFont();

            QuickLogger.Info("[FCS] Exit panel button created");
        }

        private static void InvokeExit(TelepowerPylonController instance)
        {
            try
            {
                AccessTools.Method(typeof(TelepowerPylonController), "ExitDisplay")
                    ?.Invoke(instance, null);
            }
            catch (Exception e)
            {
                QuickLogger.Warning("[FCS] Exit panel failed: " + e.Message);
            }
        }

        private static Font _uiFont;

        private static Font UiFont()
        {
            if (_uiFont != null) return _uiFont;
            try
            {
                _uiFont = Font.CreateDynamicFontFromOSFont(
                    new[] { "Microsoft YaHei", "SimHei", "Arial" }, 32);
            }
            catch
            {
                _uiFont = null;
            }
            return _uiFont;
        }
    }
}
