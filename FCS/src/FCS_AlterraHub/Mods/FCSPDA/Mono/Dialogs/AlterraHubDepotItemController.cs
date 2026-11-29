using System;
using FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem;
using FCSCommon.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FCS_AlterraHub.Mods.FCSPDA.Mono.Dialogs
{
    internal class AlterraHubDepotItemController : MonoBehaviour, IPointerClickHandler
    {
        internal AlterraDronePortController Destination { get; set; }
        internal bool IsChecked => _toggle != null && _toggle.isOn;
        internal Toggle Toggle => _toggle;
        internal Action<AlterraHubDepotItemController, bool> OnSelectionChanged;

        private Toggle _toggle;
        private ToggleGroup _toggleGroup;
        private Text _label;
        private Image _dot;
        private int _index = -1;

        internal bool Initialize(AlterraDronePortController depot, ToggleGroup toggleGroup,
            Transform list, int index)
        {
            try
            {
                if (depot == null || toggleGroup == null || list == null) return false;

                Destination = depot;
                _index = index;
                string baseName = BuildDisplayName(depot, index);
                string status;
                try { status = depot.GetStatus(); }
                catch (System.Exception) { status = FcsLocalization.Localize("Ready"); }
                _label = gameObject.FindChild("ItemName").GetComponent<Text>();
                _label.text = FcsLocalization.LocalizeFormat("Name: {0}\nStatus: {1}", baseName, status);
                _toggleGroup = toggleGroup;
                _toggle = gameObject.GetComponentInChildren<Toggle>();
                _toggle.group = toggleGroup;
                // The bundle prefab ships with isOn = true and its blue dot is
                // a static graphic, so the dot cannot be trusted as the only
                // selection feedback. Reset the state and tint the row text.
                _toggle.isOn = false;
                _toggle.onValueChanged.RemoveAllListeners();
                _toggle.onValueChanged.AddListener(value =>
                {
                    ApplySelectionTint(value);
                    if (value) OnSelectionChanged?.Invoke(this, true);
                });
                _dot = FindSelectionDot();
                QuickLogger.Info("[FCS] Destination row " + index + " dot=" +
                    (_dot != null ? _dot.gameObject.name : "none"));
                ApplySelectionTint(false);
                QuickLogger.Info("[FCS] Destination row " + index + ": toggle=" + (_toggle != null)
                    + ", group=" + (_toggle != null && _toggle.group == toggleGroup)
                    + ", allowSwitchOff=" + toggleGroup.allowSwitchOff
                    + ", isOn=" + (_toggle != null && _toggle.isOn));
                bool isFull = false;
                try { isFull = depot.Manager != null && depot.IsFull; }
                catch (System.Exception) { isFull = false; }
                if (isFull)
                {
                    _toggle.enabled = false;
                    _toggle.isOn = false;
                }
                gameObject.transform.localScale = Vector3.one;
                gameObject.transform.SetParent(list, false);
                return true;
            }
            catch (Exception e)
            {
                QuickLogger.Error(e.Message);
                QuickLogger.Error(e.StackTrace);
                return false;
            }
        }

        // Clicking anywhere on the row (including the caption text) selects
        // it; the bundle's Toggle only covers the small dot area.
        public void OnPointerClick(PointerEventData eventData)
        {
            if (_toggle == null) return;
            if (_toggle.isOn) OnSelectionChanged?.Invoke(this, true);
            else _toggle.isOn = true;
        }

        private static string BuildDisplayName(AlterraDronePortController depot, int index)
        {
            string custom = FcsPortNames.Get(depot.UnitID);
            if (!string.IsNullOrEmpty(custom)) return custom;

            string name = depot.Manager != null
                ? depot.Manager.GetBaseName()
                : FcsLocalization.Localize("AlterraHub Drone Port");
            if (index >= 0) name = name + " " + (index + 1);
            if (!string.IsNullOrEmpty(depot.UnitID)) name = name + " (" + depot.UnitID + ")";
            return name;
        }

        internal void SetSelected(bool value)
        {
            if (_toggle != null) _toggle.isOn = value;
            ApplySelectionTint(value);
        }

        private Image FindSelectionDot()
        {
            // The blue dot in the bundle prefab is a plain Image, not the
            // Toggle's checkmark, so it never followed isOn. Find it by name
            // and tint it manually.
            foreach (var image in gameObject.GetComponentsInChildren<Image>(true))
            {
                string name = image.gameObject.name.ToLowerInvariant();
                if (name.Contains("check") || name.Contains("dot") || name.Contains("mark"))
                    return image;
            }
            if (_toggle != null)
            {
                var graphic = _toggle.graphic as Image;
                if (graphic != null) return graphic;
            }
            return null;
        }

        private void ApplySelectionTint(bool selected)
        {
            if (_label != null)
            {
                _label.color = selected
                    ? new Color(0.35f, 1f, 1f, 1f)
                    : new Color(1f, 1f, 1f, 1f);
            }
            if (_dot != null)
            {
                _dot.color = selected
                    ? new Color(0.05f, 0.55f, 1f, 1f)
                    : new Color(1f, 1f, 1f, 1f);
            }
        }

        public void UnRegisterAndDestroy()
        {
            _toggleGroup.UnregisterToggle(_toggle);
            Destroy(gameObject);
        }

        internal void Refresh()
        {
            string baseName = BuildDisplayName(Destination, _index);
            string status;
            try { status = Destination.GetStatus(); }
            catch (System.Exception) { status = FcsLocalization.Localize("Ready"); }
            gameObject.FindChild("ItemName").GetComponent<Text>().text =
                FcsLocalization.LocalizeFormat("Name: {0}\nStatus: {1}", baseName, status);
        }
    }
}