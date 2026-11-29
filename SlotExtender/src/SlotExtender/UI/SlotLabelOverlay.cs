using TMPro;
using UnityEngine;

namespace SlotExtender
{
    /// <summary>
    /// Draws the hotkey above every module socket in the PDA equipment panel, the same way the
    /// original mod labelled its slots. Purely cosmetic - if the template text component is
    /// missing nothing breaks.
    ///
    /// The panel is activated once during uGUI setup and immediately hidden again, so the
    /// component is added to an object that goes dormant right after Awake. Labels are
    /// therefore built lazily on the first enable where the hand reticle (the text template)
    /// already exists, i.e. the first time the PDA actually opens.
    /// </summary>
    internal sealed class SlotLabelOverlay : MonoBehaviour
    {
        private const string LabelName = "SlotExtenderKeyLabel";

        private bool _built;

        private void OnEnable()
        {
            if (_built || HandReticle.main == null || HandReticle.main.compTextHand == null)
            {
                return;
            }

            _built = true;
            Build();
        }

        private void Build()
        {
            int created = 0;
            string sample = "none";

            foreach (UiSlot slot in SlotHelper.UiSlots)
            {
                string text = slot.Label ?? (slot.LabelIndex >= 0 ? SlotConfig.KeyLabel(slot.LabelIndex) : null);
                if (string.IsNullOrEmpty(text))
                {
                    continue;
                }

                Transform node = FindSlot(slot.SlotName);
                if (node == null)
                {
                    continue;
                }

                TextMeshProUGUI label = UiTextLabel.Create(node, text, LabelName);
                if (label == null)
                {
                    continue;
                }

                RectTransform rect = label.rectTransform;
                rect.sizeDelta = new Vector2(100f, 40f);
                rect.anchoredPosition = new Vector2(0f, 70f);
                label.color = SlotConfig.SlotTextColor;

                created++;
                if (created == 1)
                {
                    string sprites = label.spriteAsset != null ? label.spriteAsset.name : "null";
                    sample = $"{node.name}/{label.text} font={label.font.name} spriteAsset={sprites} " +
                             $"localScale={label.transform.localScale} panelScale={transform.lossyScale}";
                }
            }

            SlotExtenderPlugin.Log.LogInfo($"[SlotExtender] PDA slot labels: {created}; first: {sample}");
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
    }
}
