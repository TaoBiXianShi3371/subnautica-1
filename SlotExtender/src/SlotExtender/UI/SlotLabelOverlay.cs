using TMPro;
using UnityEngine;

namespace SlotExtender
{
    /// <summary>
    /// Draws the hotkey above every module socket, the same way the original mod labelled its
    /// extra slots. Purely cosmetic - if the template text component is missing nothing breaks.
    /// </summary>
    internal sealed class SlotLabelOverlay : MonoBehaviour
    {
        private void Awake()
        {
            foreach (UiSlot slot in SlotHelper.UiSlots)
            {
                if (slot.LabelIndex < 0)
                {
                    continue;
                }

                Transform node = FindSlot(slot.SlotName);
                if (node != null)
                {
                    AddLabel(node, SlotConfig.KeyLabel(slot.LabelIndex));
                }
            }
        }

        private Transform FindSlot(string slotName)
        {
            foreach (uGUI_EquipmentSlot slot in GetComponentsInChildren<uGUI_EquipmentSlot>(true))
            {
                if (slot.slot == slotName)
                {
                    return slot.transform;
                }
            }

            return null;
        }

        private static void AddLabel(Transform parent, string text)
        {
            TextMeshProUGUI label = CreateLabel();
            if (label == null)
            {
                return;
            }

            label.gameObject.layer = parent.gameObject.layer;
            label.gameObject.name = "SlotKeyLabel";
            label.transform.SetParent(parent, false);
            label.transform.localScale = Vector3.one;
            label.text = text;
            label.fontSize = 17f;
            label.color = SlotConfig.SlotTextColor;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;

            RectTransform rect = label.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(100f, 40f);
            rect.anchoredPosition = new Vector2(0f, 70f);

            label.gameObject.SetActive(true);
            label.enabled = true;
        }

        private static TextMeshProUGUI CreateLabel()
        {
            if (HandReticle.main != null && HandReticle.main.compTextHand != null)
            {
                return Object.Instantiate(HandReticle.main.compTextHand);
            }

            var go = new GameObject("SlotKeyLabel");
            var label = go.AddComponent<TextMeshProUGUI>();
            if (TMP_Settings.defaultFontAsset != null)
            {
                label.font = TMP_Settings.defaultFontAsset;
            }

            return label;
        }
    }
}
