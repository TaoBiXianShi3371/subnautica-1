using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace SlotExtender
{
    /// <summary>
    /// Draws the hotkey above every module socket in the PDA equipment panel, the same way the
    /// original mod labelled its slots. Purely cosmetic - if the template text component is
    /// missing nothing breaks.
    /// </summary>
    internal sealed class SlotLabelOverlay : MonoBehaviour
    {
        private const string LabelName = "SlotExtenderKeyLabel";

        private readonly List<TextMeshProUGUI> _labels = new List<TextMeshProUGUI>();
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
                _labels.Add(label);
            }

            StartCoroutine(LogScaleNextFrame());
        }

        /// <summary>
        /// The PDA panel is scaled from zero while it animates open, so a label created in the
        /// first frame reports a zero world scale. Re-assert the local scale afterwards and log
        /// what the hierarchy really looks like once the animation is done.
        /// </summary>
        private IEnumerator LogScaleNextFrame()
        {
            yield return null;
            yield return null;

            for (int i = 0; i < _labels.Count; i++)
            {
                if (_labels[i] != null)
                {
                    _labels[i].transform.localScale = Vector3.one;
                }
            }

            if (_labels.Count > 0 && _labels[0] != null)
            {
                TextMeshProUGUI first = _labels[0];
                string sprites = first.spriteAsset != null ? first.spriteAsset.name : "null";
                SlotExtenderPlugin.Log.LogInfo(
                    $"[SlotExtender] PDA labels {_labels.Count}; first '{first.text}' under " +
                    $"{first.transform.parent.name} scale={first.transform.lossyScale} " +
                    $"active={first.gameObject.activeInHierarchy} spriteAsset={sprites}");
            }
            else
            {
                SlotExtenderPlugin.Log.LogInfo($"[SlotExtender] PDA labels {_labels.Count}");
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
    }
}
