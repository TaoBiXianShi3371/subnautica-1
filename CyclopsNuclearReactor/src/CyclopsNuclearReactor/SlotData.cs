namespace CyclopsNuclearReactor
{
    using MoreCyclopsUpgrades.API;
    using UnityEngine;
    using UnityEngine.UI;

    internal class SlotData
    {
        // The legacy "Arial.ttf" builtin font was removed in newer Unity runtimes and
        // "LegacyRuntime.ttf" renders garbled glyphs through uGUI.Text. A dynamic OS
        // font is used instead so both digits and Chinese labels render correctly.
        private static Font _labelFont;
        private static bool _fontAttempted;

        private static Font LabelFont
        {
            get
            {
                if (_fontAttempted)
                {
                    return _labelFont;
                }

                _fontAttempted = true;
                try
                {
                    _labelFont = Font.CreateDynamicFontFromOSFont(
                        new[] { "Microsoft YaHei", "Arial", "Segoe UI" }, 16);
                }
                catch
                {
                    _labelFont = null;
                }

                if (_labelFont == null)
                {
                    try
                    {
                        _labelFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                    }
                    catch
                    {
                        _labelFont = null;
                    }
                }

                return _labelFont;
            }
        }

        internal const float EmptySlotCharge = -1f;

        internal TechType TechTypeID;
        internal float Charge;
        internal Pickupable Item;
        internal Text InfoDisplay;

        public SlotData()
        {
            TechTypeID = TechType.None;
            Charge = EmptySlotCharge;
            Item = null;
            InfoDisplay = null;
        }

        public SlotData(float charge, Pickupable pickupable)
        {
            TechTypeID = pickupable.GetTechType();
            Charge = charge;
            Item = pickupable;
            InfoDisplay = null;
        }

        public bool HasPower()
        {
            return TechTypeID == TechType.ReactorRod &&
                   Charge > MCUServices.MinimalPowerValue;
        }

        /// <summary>
        /// Creates the PDA energy label once per slot. Re-opening the PDA reuses the
        /// existing Text instead of stacking another one on top of the icon.
        /// </summary>
        public void AddDisplayText(uGUI_ItemIcon icon)
        {
            if (icon == null)
            {
                return;
            }

            if (InfoDisplay != null)
            {
                InfoDisplay.transform.SetParent(icon.transform, false);
                return;
            }

            Font font = LabelFont;
            if (font == null)
            {
                return;
            }

            var textGO = new GameObject("EnergyLabel");
            textGO.transform.SetParent(icon.transform, false);

            var rect = textGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(120f, 24f);
            rect.anchoredPosition = new Vector2(0f, -30f);
            rect.localScale = Vector3.one;

            var text = textGO.AddComponent<Text>();
            text.font = font;
            text.text = string.Empty;
            text.fontSize = 15;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.raycastTarget = false;
            text.supportRichText = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;

            var outline = textGO.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.9f);
            outline.effectDistance = new Vector2(1f, -1f);

            InfoDisplay = text;
        }

        internal void ClearDisplayText()
        {
            if (InfoDisplay == null)
            {
                return;
            }

            Object.Destroy(InfoDisplay.gameObject);
            InfoDisplay = null;
        }
    }
}
