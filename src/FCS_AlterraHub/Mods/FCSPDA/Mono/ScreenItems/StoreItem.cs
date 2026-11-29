using System;
using System.Text;
using FCS_AlterraHub.Enumerators;
using FCS_AlterraHub.Helpers;
using FCS_AlterraHub.Model;
using FCS_AlterraHub.Structs;
using FCSCommon.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace FCS_AlterraHub.Mods.FCSPDA.Mono.ScreenItems
{
    internal class StoreItem : MonoBehaviour
    {
        private decimal _price;
        private int _returnAmount;
        private bool _forceUnlock;

        internal bool CheckIsUnlocked()
        {
            if (TechType == TechType.None) return false;
            if (_forceUnlock) return true;
            // Nautilus-registered TechTypes are not present in CrafterLogic's
            // unlocked-recipe table on current game builds. Every entry in the
            // FCS catalogue is meant to be purchasable, so treat our own kits
            // as unlocked instead of hiding 50+ items from the store.
            try
            {
                if (FCS_AlterraHub.Registration.FCSAlterraHubService.PublicAPI
                    .GetRegisteredKits().ContainsKey(TechType)) return true;
            }
            catch (System.Exception ex)
            {
                QuickLogger.Debug("Store catalogue lookup failed: " + ex.Message);
            }
            bool isUnlocked = CrafterLogic.IsCraftRecipeUnlocked(TechType);
            QuickLogger.Debug($"Checking if {Language.main.Get(TechType)} is unlocked: {isUnlocked}");
            return isUnlocked;
        }

        public TechType TechType { get; set; }
        public bool IsVisibleForced { get; set; }

        internal void Initialize(FCSStoreEntry storeEntry, Action<TechType, TechType,int> callback, StoreCategory category, Func<bool> toolTipPermission)
        {
            _forceUnlock = storeEntry.ForcedUnlock;
            IsVisibleForced = storeEntry.ForcedUnlock;

            _price = storeEntry.Cost;

            TechType = storeEntry.TechType;

            _returnAmount = storeEntry.ReturnAmount;
            
            var costObj = GameObjectHelpers.FindGameObject(gameObject, "ItemAmount").GetComponent<Text>();
            costObj.text = _price.ToString("n0");

            var addToCartBTN = gameObject.GetComponentInChildren<Button>();
            addToCartBTN.onClick.AddListener(() =>
            {
                callback?.Invoke(TechType, storeEntry.ReceiveTechType, _returnAmount);
            });

            var icon = GameObjectHelpers.FindGameObject(gameObject, "Icon");
            
            var returnAmountObj = GameObjectHelpers.FindGameObject(gameObject, "ReturnAmount");
            var returnToolTip = returnAmountObj.AddComponent<FCSToolTip>();
            returnToolTip.Tooltip = $"{Buildables.AlterraHub.Bulk()}: {_returnAmount} {Language.main.Get(storeEntry.ReceiveTechType)}";
            returnToolTip.RequestPermission = toolTipPermission;


            if (_returnAmount > 1)
            {
                returnAmountObj.SetActive(true);
            }

            var returnAmountText = returnAmountObj.GetComponentInChildren<Text>();
            if (returnAmountText != null)
            {
                returnAmountText.text = $"x{_returnAmount}";
            }

            var toolTip = icon.AddComponent<FCSToolTip>();
            toolTip.Tooltip = ToolTipFormat(TechType, LanguageHelpers.GetLanguage(TechType));
            toolTip.RequestPermission = toolTipPermission;

            var uGUIIcon = icon.AddComponent<uGUI_Icon>();
            uGUIIcon.sprite = SpriteManager.Get(TechType);

        }

        private string ToolTipFormat(TechType techType,string objectName)
        {
            StringBuilder sb = new StringBuilder();
            string title = FcsLocalization.Localize(objectName ?? string.Empty);
            string description = string.Empty;
            try
            {
                string key = TooltipFactory.techTypeTooltipStrings.Get(techType);
                description = FcsLocalization.Localize(Language.main.Get(key));
            }
            catch (System.Exception ex)
            {
                QuickLogger.Debug("Tooltip description lookup failed: " + ex.Message);
            }
            FcsLegacy.Invoke(typeof(TooltipFactory), "WriteTitle", sb, title);
            FcsLegacy.Invoke(typeof(TooltipFactory), "WriteDescription", sb, description);
            // TooltipFactory adds rich-text tags; translate any remaining
            // English phrase inside the assembled caption as a final pass.
            return FcsLocalization.LocalizeEmbedded(sb.ToString());
        }

        public override string ToString()
        {
            return $"Store Item: {Language.main.Get(TechType)}";
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
        public void Show()
        {
            if (CheckIsUnlocked() || _forceUnlock)
            {
                gameObject.SetActive(true);
            }
            else
            {
                Hide();
            }
        }
    }
}
