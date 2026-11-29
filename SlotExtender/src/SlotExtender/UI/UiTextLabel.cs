using TMPro;
using UnityEngine;

namespace SlotExtender
{
    /// <summary>
    /// Small TMP label used for the hotkey captions. Clones the hand reticle text when possible
    /// because it already carries the game's keyboard sprite sheet, which the
    /// GameInput.FormatButton rich text tags rely on.
    /// </summary>
    internal static class UiTextLabel
    {
        internal static readonly Color HudColor = new Color(0.68f, 0.97f, 1f, 1f);

        internal static TextMeshProUGUI Create(Transform parent, string text, string name)
        {
            TextMeshProUGUI label = InstantiateTemplate(parent);
            if (label == null)
            {
                return null;
            }

            label.gameObject.layer = parent.gameObject.layer;
            label.gameObject.name = name;
            label.transform.SetParent(parent, false);
            label.transform.localScale = Vector3.one;
            label.transform.SetAsLastSibling();
            label.text = text;
            label.fontSize = 17f;
            label.enableAutoSizing = false;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;
            label.alpha = 1f;

            if (label.font != null)
            {
                label.fontSharedMaterial = label.font.material;
            }

            RectTransform rect = label.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);

            label.gameObject.SetActive(true);
            label.enabled = true;
            return label;
        }

        private static TextMeshProUGUI InstantiateTemplate(Transform parent)
        {
            TextMeshProUGUI label;

            if (HandReticle.main != null && HandReticle.main.compTextHand != null)
            {
                label = Object.Instantiate(HandReticle.main.compTextHand);
            }
            else
            {
                var go = new GameObject("SlotExtenderLabel");
                go.layer = parent.gameObject.layer;
                label = go.AddComponent<TextMeshProUGUI>();
            }

            if (label.font == null)
            {
                label.font = TMP_Settings.defaultFontAsset;
            }

            if (label.font == null)
            {
                Object.Destroy(label.gameObject);
                return null;
            }

            return label;
        }
    }
}
