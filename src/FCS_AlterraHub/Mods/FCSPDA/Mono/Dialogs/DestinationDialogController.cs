using System;
using System.Collections.Generic;
using FCS_AlterraHub.Configuration;
using FCSCommon.Utilities;
using FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono;
using FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem;
using FCS_AlterraHub.Registration;
using UnityEngine;
using UnityEngine.UI;

namespace FCS_AlterraHub.Mods.FCSPDA.Mono.Dialogs
{
    internal class DestinationDialogController : MonoBehaviour
    {
        private ToggleGroup _toggleGroup;
        private Transform _list;
        private readonly List<AlterraHubDepotItemController> _toggles = new List<AlterraHubDepotItemController>();
        private CheckOutPopupDialogWindow _checkoutWindow;
        public Action OnClose { get; set; }


        internal  void Initialize(CheckOutPopupDialogWindow checkoutWindow)
        {
            _checkoutWindow = checkoutWindow;
            var cancelBTN = gameObject.FindChild("Content").FindChild("GameObject").FindChild("CancelBTN")
                .GetComponent<Button>();
            cancelBTN.onClick.AddListener((() => { Close(true); }));

            var doneBTN = gameObject.FindChild("Content").FindChild("GameObject").FindChild("DoneBTN")
                .GetComponent<Button>();
            doneBTN.onClick.AddListener((() =>
            {
                if (_toggles.Count == 0)
                {
                    // Only station-owned pads exist; they cannot receive
                    // deliveries, so tell the player what to build instead of
                    // silently returning an empty destination.
                    QuickLogger.ModMessage(FcsLocalization.Localize(
                        "Station ports cannot receive deliveries. Build a drone pad on the same base as your depot."));
                    Close(true);
                    return;
                }
                foreach (AlterraHubDepotItemController toggle in _toggles)
                {
                    if (toggle.IsChecked)
                    {
                        _checkoutWindow.SelectedDestination = toggle.Destination;
                        break;
                    }
                }
                // The bundle's toggle graphic is a static dot, so a row can
                // look selected while isOn stayed false. Never let the player
                // reach checkout with an empty destination when rows exist.
                if (_checkoutWindow.SelectedDestination == null && _toggles.Count > 0)
                {
                    _checkoutWindow.SelectedDestination = _toggles[0].Destination;
                    QuickLogger.Info("[FCS] Destination defaulted to the first row");
                }
                QuickLogger.Info("[FCS] Destination done: rows=" + _toggles.Count
                    + ", selected=" + (_checkoutWindow.SelectedDestination != null));
                Close();
            }));

            _toggleGroup = gameObject.GetComponentInChildren<ToggleGroup>(true);
            _toggleGroup.allowSwitchOff = true;
            _list = _toggleGroup.gameObject.transform;
            FcsLocalization.LocalizeChildText(gameObject);
        }

        private void RefreshAlterraHubDepotList()
        {
            for (var i = _toggles.Count - 1; i >= 0; i--)
            {
                AlterraHubDepotItemController item = _toggles[i];
                item.UnRegisterAndDestroy();
                _toggles.Remove(item);
            }

            var ports = new System.Collections.Generic.List<AlterraDronePortController>();
            foreach (var fcsDevice in FCSAlterraHubService.PublicAPI.GetRegisteredDevicesOfId(Mod.DronePortPadHubNewTabID))
            {
                var port = fcsDevice.Value as AlterraDronePortController;
                if (port == null || IsStationOwnedPort(port)) continue;
                ports.Add(port);
            }
            // Station-owned pads must never appear: the delivery drone hands
            // the order back to the station when it docks there, which made it
            // bounce in and out forever. If no player pad is registered, look
            // for pads attached to the same base manager as a depot.
            if (ports.Count == 0)
            {
                foreach (var depot in FCSAlterraHubService.PublicAPI.GetRegisteredDevicesOfId(Mod.AlterraHubDepotTabID))
                {
                    var manager = depot.Value?.Manager;
                    if (manager == null) continue;
                    foreach (var device in manager.GetDevices(Mod.DronePortPadHubNewTabID))
                    {
                        var port = device as AlterraDronePortController;
                        if (port != null && !IsStationOwnedPort(port) && !ports.Contains(port))
                            ports.Add(port);
                    }
                }
            }
            QuickLogger.Info("[FCS] Player-owned destination ports: " + ports.Count);
            for (int i = 0; i < ports.Count; i++)
            {
                var depotPrefab = GameObject.Instantiate(Buildables.AlterraHub.AlterraHubDepotItemPrefab);
                var controller = depotPrefab.AddComponent<AlterraHubDepotItemController>();
                controller.OnSelectionChanged = OnRowSelected;
                if (controller.Initialize(ports[i], _toggleGroup, _list, i))
                {
                    _toggles.Add(controller);
                }
                else
                {
                    Destroy(depotPrefab);
                }
            }
            // Preselect the first port so the row highlight matches what the
            // checkout will actually use; clicking another row switches it.
            foreach (var toggle in _toggles) toggle.SetSelected(false);
            if (_toggles.Count > 0)
            {
                _toggles[0].SetSelected(true);
                _checkoutWindow.SelectedDestination = _toggles[0].Destination;
            }
            QuickLogger.Info("[FCS] Destinations: " + ports.Count
                + " port(s) found, " + _toggles.Count + " shown, default="
                + (_toggles.Count > 0));
        }
        
        private void OnRowSelected(AlterraHubDepotItemController item, bool selected)
        {
            if (!selected || item == null) return;
            _checkoutWindow.SelectedDestination = item.Destination;
            foreach (var other in _toggles)
            {
                if (other != item) other.SetSelected(false);
            }
            QuickLogger.Info("[FCS] Destination row clicked and stored");
        }

        private static bool IsStationOwnedPort(AlterraDronePortController port)
        {
            if (port == null) return false;
            try
            {
                if (port.GetComponentInParent<AlterraFabricatorStationController>() != null)
                    return true;
                var station = AlterraFabricatorStationController.Main;
                return station != null && station.IsStationPort(port);
            }
            catch (System.Exception ex)
            {
                QuickLogger.Debug("Station port check failed: " + ex.Message);
                return false;
            }
        }

        private void Close(bool isCancel = false)
        {
            if (isCancel)
            {
                _checkoutWindow.SelectedDestination = null;
            }
            OnClose?.Invoke();
            gameObject.SetActive(false);
        }

        internal void Open()
        {
            RefreshAlterraHubDepotList();
            gameObject.SetActive(true);
        }
    }
}