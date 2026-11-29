using System.Collections.Generic;
using FCS_AlterraHub.Configuration;
using FCS_AlterraHub.Helpers;
using FCS_AlterraHub.Model;
using FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono;
using FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem;
using FCS_AlterraHub.Mods.FCSPDA.Mono.ScreenItems;
using FCS_AlterraHub.Systems;
using FCSCommon.Utilities;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Button = UnityEngine.UI.Button;

namespace FCS_AlterraHub.Mods.FCSPDA.Mono.Dialogs
{
    internal class CheckOutPopupDialogWindow : MonoBehaviour
    {
        private Text _accountBalance;
        private Text _total;
        private Text _newBalance;

        private bool _isInitialized;
        private FCSPDAController _mono;
        private CardSystem cardSystem => CardSystem.main;

        public CartDropDownHandler _cart;
        public UnityEvent onCheckOutPopupDialogClosed = new UnityEvent();
        private DestinationDialogController _destinationDialogController;
        private Text _destinationText;
        internal AlterraDronePortController SelectedDestination { get; set; }

        private void Initialize(FCSPDAController mono)
        {
            if (_isInitialized) return;

            _mono = mono;

            _accountBalance = GameObjectHelpers.FindGameObject(gameObject, "AccountBalance").GetComponent<Text>();

            _total = GameObjectHelpers.FindGameObject(gameObject, "Total").GetComponent<Text>();
            _newBalance = GameObjectHelpers.FindGameObject(gameObject, "NewBalance").GetComponent<Text>();
            _destinationText = GameObjectHelpers.FindGameObject(gameObject, "Destination").GetComponent<Text>();
            FcsLocalization.LocalizeChildText(gameObject);

            // Purchases are handed straight to the player's inventory, so the
            // destination row (label + button) no longer means anything. Hiding the
            // container removes the label, the button and the strip behind them.
            _destinationText.gameObject.SetActive(false);
            
            CreatePurchaseButton();
            CreatePurchaseExitButton();
            CreateDestinationPopup();

            var destinationButton = GameObjectHelpers.FindGameObject(gameObject, "DestinationBTN").GetComponent<Button>();
            destinationButton.onClick.AddListener((() =>
            {
                _destinationDialogController.Open();
            }));
            var backBtn = GameObjectHelpers.FindGameObject(gameObject, "CloseBTN").GetComponent<Button>();
            backBtn.onClick.AddListener(HideDialog);

            CardSystem.main.onBalanceUpdated += UpdateScreen;
            //_mono.AlterraHubTrigger.onTriggered += value => { UpdateScreen(); };
            
            _isInitialized = true;
        }

        private void CreatePurchaseButton()
        {
            var purchaseBTN = GameObjectHelpers.FindGameObject(gameObject, "PurchaseBTN").GetComponent<Button>();
            purchaseBTN.onClick.AddListener(() =>
            {
                QuickLogger.Debug("Purchase Button Clicked",true);
                MakePurchase();
            });
        }

        private bool MakePurchase()
        {
            // The accumulated item-size list was dead code (the HasRoomFor
            // check below is commented out) and called a CraftData overload
            // removed in current builds, raising RuntimeBinderException on
            // every purchase click. Inventory space is validated by the game
            // itself when the ordered items are delivered.
            // Orders are handed straight to the player now, so no destination is
            // required any more (the drone delivery path stays available for the
            // station's own shipments).

            if (!CardSystem.main.HasBeenRegistered())
            {
                MessageBoxHandler.main.Show(Buildables.AlterraHub.AccountNotFoundFormat(),FCSMessageButton.OK);
                return false;
            }

            if (Inventory.main.container.GetCount(Mod.DebitCardTechType) <= 0)
            {
                MessageBoxHandler.main.Show(Buildables.AlterraHub.CardNotDetected(),FCSMessageButton.OK);
                return false;
            }

            if (CardSystem.main.HasEnough(_cart.GetTotal()))
            {
                // giveToPlayer: items go into the player's inventory, the purchase
                // is refused when the inventory cannot hold everything.
                if (!_mono.MakeAPurchase(_cart, null, true))
                {
                    MessageBoxHandler.main.Show(
                        FcsLocalization.Localize("Your inventory is full - the purchase was cancelled."),
                        FCSMessageButton.OK);
                    return false;
                }
                _cart.TransactionComplete();
                HideDialog();
                return true;
            }

            MessageBoxHandler.main.Show(Buildables.AlterraHub.NotEnoughMoneyOnAccount(),FCSMessageButton.OK);
            return false;
        }

        private void CreatePurchaseExitButton()
        {
            var purchaseBTN = GameObjectHelpers.FindGameObject(_mono.ui.gameObject, "PurchaseExitBTN").GetComponent<Button>();
            purchaseBTN.onClick.AddListener(() =>
            {
                QuickLogger.Debug("Purchase Button Clicked", true);
                if (MakePurchase())
                {
                    _mono.ExitStore();
                }
            });
        }

        private void CreateDestinationPopup()
        {
            var destinationPopDiag = GameObjectHelpers.FindGameObject(_mono.ui.gameObject, "DestinationPopUp");
            _destinationDialogController = destinationPopDiag.AddComponent<DestinationDialogController>();
            _destinationDialogController.Initialize(this);
            _destinationDialogController.OnClose += () =>
            {
                string name = SelectedDestination != null && SelectedDestination.Manager != null
                    ? SelectedDestination.Manager.GetBaseName()
                    : string.Empty;
                _destinationText.text = FcsLocalization.Localize("Destination:") + " " + name;
            };
        }

        private void UpdateScreen()
        {
            QuickLogger.Debug("Updating Screen", true);
            if (!PlayerInteractionHelper.HasCard())
            {
                _accountBalance.text = Buildables.AlterraHub.AccountBalanceFormat(0);
                _total.text = Buildables.AlterraHub.CheckOutTotalFormat(_cart?.GetTotal() ?? 0);
                _newBalance.text = Buildables.AlterraHub.AccountNewBalanceFormat(0);
            }
            else
            {
                _accountBalance.text = Buildables.AlterraHub.AccountBalanceFormat(CardSystem.main.GetAccountBalance());
                _total.text = Buildables.AlterraHub.CheckOutTotalFormat(_cart.GetTotal());
                _newBalance.text = Buildables.AlterraHub.AccountNewBalanceFormat(CardSystem.main.GetAccountBalance() - _cart.GetTotal());
            }
        }

        internal void ShowDialog(FCSPDAController mono, CartDropDownHandler cart)
        {
            Initialize(mono);
            ResetScreen();
            _cart = cart;
            UpdateScreen();
            gameObject.SetActive(true);
        }

        /// <summary>
        /// CardSystem is static, so a checkout panel destroyed on quit would stay
        /// subscribed and throw from a stale reference on the next payout.
        /// </summary>
        private void OnDestroy()
        {
            CardSystem.main.onBalanceUpdated -= UpdateScreen;
        }

        internal void HideDialog()
        {
            gameObject.SetActive(false);
            ResetScreen();
            onCheckOutPopupDialogClosed?.Invoke();
        }

        internal void ResetScreen()
        {
            _accountBalance.text = Buildables.AlterraHub.AccountBalanceFormat(0);
            _total.text = Buildables.AlterraHub.CheckOutTotalFormat(0);
            _newBalance.text = Buildables.AlterraHub.CheckOutTotalFormat(0);
            _destinationText.text = FcsLocalization.Localize("Destination:");
            SelectedDestination = null;
        }
    }
}
