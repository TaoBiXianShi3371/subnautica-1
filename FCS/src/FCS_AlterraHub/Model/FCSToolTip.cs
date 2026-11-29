using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace FCS_AlterraHub.Model
{
    public class FCSToolTip : MonoBehaviour, ITooltip
    {
        public string Tooltip;
        public Func<string> ToolTipStringDelegate;
        public TechType TechType { get; set; }
        public Func<bool> RequestPermission { get; set; }
        public bool Description { get; set; } = false;
        void Awake() => Destroy(GetComponent<LayoutElement>());

#if SUBNAUTICA
        public bool showTooltipOnDrag => true;

        public void GetTooltip(TooltipData tooltip)
        {
            tooltip.prefix.Append(FcsLocalization.LocalizeEmbedded(Tooltip ?? string.Empty));
        }
#else
        public void GetTooltip(out string tooltipText, List<TooltipIcon> tooltipIcons)
        {
            var result = RequestPermission?.Invoke() ?? false;
            
            if (ToolTipStringDelegate != null)
            {
                Tooltip = ToolTipStringDelegate?.Invoke();
            }

            if(TechType != TechType.None)
            {
                if (Description)
                {
                    Tooltip = InventoryItemView(TechType);
                }
                else
                {
                    bool locked = !CrafterLogic.IsCraftRecipeUnlocked(TechType);
                    TooltipFactory.BuildTech(TechType, locked, out Tooltip, tooltipIcons);
                }
            }

            tooltipText = result ? Tooltip : string.Empty;
        }
#endif

        public static string InventoryItemView(TechType techType)
        {
            FcsLegacy.Invoke(typeof(TooltipFactory), "Initialize");
            StringBuilder stringBuilder = new StringBuilder();
            FcsLegacy.Invoke(typeof(TooltipFactory), "WriteTitle", stringBuilder,
                FcsLocalization.Localize(Language.main.Get(techType)));
            string descKey = TooltipFactory.techTypeTooltipStrings.Get(techType);
            FcsLegacy.Invoke(typeof(TooltipFactory), "WriteDescription", stringBuilder,
                FcsLocalization.Localize(Language.main.Get(descKey)));
            return FcsLocalization.LocalizeEmbedded(stringBuilder.ToString());
        }
    }
}
