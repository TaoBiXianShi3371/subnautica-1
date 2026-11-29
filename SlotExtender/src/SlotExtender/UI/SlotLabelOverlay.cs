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
        private bool _built;

        private void Awake()
        {
            Build();
        }

        private void OnEnable()
        {
            // Awake is deferred while the panel is inactive; make sure the labels also appear
            // if the component was added to an already-awake object.
            Build();
        }

        private void Build()
        {
            if (_built)
            {
                return;
            }

            _built = true;

            int created = 0;
            string sample = "none";

            foreach (UiSlot slot in SlotHelper.UiSlots)
            {
                if (slot.LabelIndex < 0)
                {
                    continue;
                }

                Transform node = FindSlot(slot.SlotName);
                if (node == null)
                {
                    continue;
                }

                TextMeshProUGUI label = AddLabel(node, SlotConfig.KeyLabel(slot.LabelIndex));
                if (label == null)
                {
                    continue;
                }

                created++;
                if (created == 1)
                {
                    RectTransform rect = label.rectTransform;
                    sample = $"{node.name}/{label.text} size={rect.rect.size} scale={label.transform.lossyScale} " +
                             $"font={(label.font != null ? label.font.name : "null")} alpha={label.alpha} " +
                             $"pos={rect.anchoredPosition} parentActive={node.gameObject.activeSelf}";
                }
            }

            SlotExtenderPlugin.Log.LogInfo($"[SlotExtender] slot labels created: {created}; first: {sample}");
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

        private static TextMeshProUGUI AddLabel(Transform parent, string text)
        {
            TextMeshProUGUI label = CreateLabel(parent);
            if (label == null)
            {
                return null;
            }

            label.gameObject.layer = parent.gameObject.layer;
            label.gameObject.name = "SlotKeyLabel";
            label.transform.SetParent(parent, false);
            label.transform.localScale = Vector3.one;
            label.transform.SetAsLastSibling();
            label.text = text;
            label.fontSize = 17f;
            label.enableAutoSizing = false;
            label.color = SlotConfig.SlotTextColor;

            // The hand reticle fades its text through the alpha property; a clone made while
            // nothing is hovered inherits alpha 0 and would never show up.
            label.alpha = 1f;

            if (label.font != null)
            {
                label.fontSharedMaterial = label.font.material;
            }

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
            return label;
        }

        private static TextMeshProUGUI CreateLabel(Transform parent)
        {
            TextMeshProUGUI label;

            if (HandReticle.main != null && HandReticle.main.compTextHand != null)
            {
                label = Object.Instantiate(HandReticle.main.compTextHand);
            }
            else
            {
                var go = new GameObject("SlotKeyLabel");
                go.layer = parent.gameObject.layer;
                label = go.AddComponent<TextMeshProUGUI>();
            }

            if (label.font == null)
            {
                label.font = TMP_Settings.defaultFontAsset;
            }

            return label.font != null ? label : null;
        }
    }
}
