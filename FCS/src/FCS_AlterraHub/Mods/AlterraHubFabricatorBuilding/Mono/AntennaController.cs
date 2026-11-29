using System;
using System.Collections.Generic;
using System.Linq;
using FCS_AlterraHub.Buildables;
using FCS_AlterraHub.Configuration;
using FCS_AlterraHub.Helpers;
using FCS_AlterraHub.Model;
using FCS_AlterraHub.Mods.FCSPDA.Mono;
using FCS_AlterraHub.Mono;
using FCS_AlterraHub.Systems;
using FCSCommon.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono
{
    internal class AntennaController : MonoBehaviour
    {
        internal List<ElectricalBox> _electricalBoxes = new();
        private Text _information;
        private Button _reactiveBTN;
        private MotorHandler _antenna;
        private Image _powerIcon;
        private FCSMessageBox _messageBox;
        private SearchField _numberField;
        private bool _pinValid;
        private const string _accessCode = "1993";
        private const float SpeedIncrease = 16.666666666666666666666666666667f;
        public void Initialize(AlterraFabricatorStationController controller)
        {
            var electricalBoxes = GameObjectHelpers.FindGameObjects(controller.gameObject, "AlterraHubFabStationElectricalBox",SearchOption.StartsWith);
            var antennaSecurityScreen = GameObjectHelpers.FindGameObject(controller.gameObject, "AntennaSecurityScreen");

            for (int i = 0; i < electricalBoxes.Count(); i++)
            {
                var eBox = electricalBoxes.ElementAt(i).gameObject.AddComponent<ElectricalBox>();
                eBox.Initialize(this,i);
                _electricalBoxes.Add(eBox);
            }

            _numberField = GameObjectHelpers.FindGameObject(antennaSecurityScreen, "InputField").AddComponent<SearchField>();
            _numberField.HoverMessage = FcsLocalization.Localize("Enter Passcode");

            _messageBox = GameObjectHelpers.FindGameObject(antennaSecurityScreen, "MessageBox").AddComponent<FCSMessageBox>();

            _antenna = gameObject.EnsureComponent<MotorHandler>();
            _antenna.SetIncreaseRate(5);
            _antenna.Initialize(0);

            _powerIcon = GameObjectHelpers.FindGameObject(antennaSecurityScreen, "Image").GetComponent<Image>();

            _information = GameObjectHelpers.FindGameObject(antennaSecurityScreen, "Text").GetComponent<Text>();

            _reactiveBTN = antennaSecurityScreen.GetComponentInChildren<Button>();
            if (_reactiveBTN == null)
            {
                QuickLogger.Warning("[FCS] Antenna screen has no Button - activation is impossible");
            }
            else
            {
                QuickLogger.Info("[FCS] Antenna activation button bound: '" + _reactiveBTN.name +
                                 "' active=" + _reactiveBTN.gameObject.activeSelf +
                                 " interactable=" + _reactiveBTN.interactable);

                AddActivateLabel(_reactiveBTN);
                _reactiveBTN.onClick.AddListener(() =>
                {
                    var typed = _numberField != null ? _numberField.GetText() : null;
                    QuickLogger.Info("[FCS] Antenna activate clicked: typed='" + typed + "' expected='" +
                                     _accessCode + "' boxes=" + _electricalBoxes.Count(x => x.IsRepaired) + "/" +
                                     _electricalBoxes.Count);

                    if (!IsPinValid())
                    {
                        QuickLogger.Info("[FCS] Antenna pin rejected (length=" + (typed?.Length ?? -1) + ")");
                        _messageBox?.Show(AlterraHub.AntennaPinNeededMessage(), FCSMessageButton.OK, null);
                        return;
                    }

                    _pinValid = true;

                    // Spin the dish as soon as the section is live, not only when
                    // the last box happened to be repaired.
                    if (IsAllElectricalBoxesFixed())
                    {
                        _antenna.RPMByPass(66.666f);
                    }

                    // Persist it: _pinValid used to live only in memory, so every
                    // load required re-entering the code even though the antenna had
                    // already been activated.
                    try
                    {
                        Mod.GamePlaySettings.IsPDAUnlocked = true;
                        Mod.SaveGamePlaySettings();
                    }
                    catch (Exception ex)
                    {
                        QuickLogger.Warning("[FCS] Persisting antenna pin failed: " + ex.Message);
                    }

                    if (_numberField != null) _numberField.gameObject.SetActive(false);
                    QuickLogger.Info("[FCS] Antenna pin accepted - opening station PDA");

                    try
                    {
                        AlterraFabricatorStationController.Main.UpdateBeaconState(false);
                    }
                    catch (Exception ex)
                    {
                        QuickLogger.Warning("[FCS] UpdateBeaconState failed: " + ex.Message);
                    }

                    try
                    {
                        FCSPDAController.ForceOpen();
                    }
                    catch (Exception ex)
                    {
                        QuickLogger.Warning("[FCS] ForceOpen failed: " + ex.Message);
                    }
                });
            }
            
            InvokeRepeating(nameof(UpdateScreen),1f,1f);
        }

        /// <summary>
        /// The activation button in the prefab is an unlabelled colour block, so it
        /// reads as decoration rather than something to press. Put a localised
        /// caption on it, reusing the font of the screen's own status text so no
        /// extra asset lookup is needed.
        /// </summary>
        private void AddActivateLabel(Button button)
        {
            try
            {
                if (button == null || button.transform.Find("FCS_ActivateLabel") != null) return;

                var label = new GameObject("FCS_ActivateLabel", typeof(RectTransform));
                label.transform.SetParent(button.transform, false);

                var rect = label.GetComponent<RectTransform>();
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;

                var text = label.AddComponent<Text>();
                if (_information != null)
                {
                    text.font = _information.font;
                    text.fontSize = Mathf.Max(8, Mathf.RoundToInt(_information.fontSize * 0.75f));
                }

                text.text = FcsLocalization.Localize("Activate");
                text.alignment = TextAnchor.MiddleCenter;
                text.color = Color.black;
                text.raycastTarget = false;
                text.resizeTextForBestFit = true;
                text.resizeTextMinSize = 6;
                text.resizeTextMaxSize = text.fontSize;
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Activate label failed: " + ex.Message);
            }
        }

        private bool IsPinValid()
        {
            if (_numberField == null) return false;

            var text = _numberField.GetText();
            if (text == null) return false;

            // Trim: the InputField can carry a trailing space/newline that made a
            // correct code look wrong.
            text = text.Trim();
            if (text.Length == 4)
            {
                return text.Equals(_accessCode);
            }

            return false;
        }

        private void UpdateScreen()
        {
            var fixedBoxes = _electricalBoxes.Count(x => x.IsRepaired);

            // This screen reports the *antenna section*, not the whole station.
            // It used to require DetermineIfUnlocked() - which also needs every key
            // pad and the security gate - so a player who repaired all boxes and
            // entered the correct pin still saw a failure and assumed the
            // activation had been rejected.
            if (fixedBoxes >= _electricalBoxes.Count && _pinValid)
            {
                if (_numberField != null) _numberField.gameObject.SetActive(false);
                if (_reactiveBTN != null) _reactiveBTN.gameObject.SetActive(false);
                if (_powerIcon != null) _powerIcon.color = Color.green;
                _information.text = FcsLocalization.Localize("Connected");
                _information.color = Color.green;

                // The station-wide unlock state still matters, but only for the PDA.
                var station = AlterraFabricatorStationController.Main;
                if (station != null && !station.DetermineIfUnlocked())
                {
                    QuickLogger.Info("[FCS] Antenna section complete - station still needs the other doors");
                }

                CancelInvoke(nameof(UpdateScreen));
                return;
            }

            if (fixedBoxes >= _electricalBoxes.Count)
            {
                // The prefab ships this button disabled; only the old "connected"
                // branch ever hid it, so nothing turned it back on and the screen
                // looked like it simply refused to activate.
                if (!_reactiveBTN.gameObject.activeSelf)
                {
                    _reactiveBTN.gameObject.SetActive(true);
                }

                _reactiveBTN.interactable = true;
                _information.text = FcsLocalization.Localize(
                    "All electrical boxes repaired. Enter the 4 digit pin and press Activate.");
                _information.color = Color.white;
            }
            else
            {
                // Only a genuine "not ready yet" state shows as an error.
                _information.text = FcsLocalization.LocalizeFormat(
                    "Error: Please repair all electrical boxes {0}/{1} and enter 4 digit pin",
                    fixedBoxes, _electricalBoxes.Count);
            }
        }

        public void OnBoxFixed(int id)
        {
            QuickLogger.Debug("Box Fixed",true);

            OnBoxFixedAction?.Invoke(id);

            if (_electricalBoxes.Any(x => !x.IsRepaired) && LargeWorldStreamer.main.IsWorldSettled())
            {
                VoiceNotificationSystem.main.Play("ElectricalBoxesNeedFixing_key",
                    FcsLocalization.LocalizeFormat("Further electrical boxes in need of repair {0}/{1}", _electricalBoxes.Count(x => x.IsRepaired), _electricalBoxes.Count));
            }
            
            if (IsAllElectricalBoxesFixed())
            {
                _antenna.RPMByPass(66.666f);
                UnlockGateFromBoxes();
            }
        }

        /// <summary>
        /// Every electrical box repaired means the entrance section is live, so
        /// the welded security gate is repaired and unlocked together with them.
        /// The original demanded a separate weld pass on the gate, which reads as
        /// a bug ("I fixed the boxes but the gate still says Weld to Fix").
        /// </summary>
        private void UnlockGateFromBoxes()
        {
            try
            {
                AlterraFabricatorStationController.Main?.UnlockSecurityGateFromBoxes();
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Gate unlock from boxes failed: " + ex.Message);
            }
        }

        public Action<int> OnBoxFixedAction { get; set; }

        public void LoadSave()
        {
            foreach (int boxID in Mod.GamePlaySettings.FixedPowerBoxes)
            {
                var electricalBox = _electricalBoxes.FirstOrDefault(x => x.Id == boxID);
                electricalBox?.Fix(true);
            }

            _pinValid = Mod.GamePlaySettings.IsPDAUnlocked;

            // The motor was only spun up from OnBoxFixed, which never runs when
            // the boxes come back from a save - the dish stayed frozen even
            // though the screen said Connected. Restore the rotation too, and
            // keep the entrance gate repaired when every box is already fixed.
            if (IsAllElectricalBoxesFixed())
            {
                _antenna.RPMByPass(66.666f);
                UnlockGateFromBoxes();
            }
        }

        public IEnumerable<int> Save()
        {
            foreach (ElectricalBox electricalBox in _electricalBoxes)
            {
                if(!electricalBox.IsRepaired) continue;
                yield return electricalBox.Id;
            }
        }

        /// <summary>Re-applies a saved "repaired" state to one box (idempotent).</summary>
        internal void EnsureBoxFixed(int id)
        {
            var box = _electricalBoxes.FirstOrDefault(x => x.Id == id);
            if (box != null && !box.IsRepaired)
            {
                box.Fix(true);
            }
        }

        public bool IsAllElectricalBoxesFixed()
        {
            return _electricalBoxes.All(x => x.IsRepaired);
        }

        public bool IsUnlocked()
        {
            return _pinValid;
        }

        public void CompleteObjective()
        {
            foreach (ElectricalBox electricalBox in _electricalBoxes)
            {
                electricalBox.Fix(true);
            }

            _pinValid = true;

            // Keep the persisted flag in step: the PDA reads it to decide whether
            // to show the 404 panel.
            Mod.GamePlaySettings.IsPDAUnlocked = true;
        }

        public void MakeDirty()
        {
            foreach (ElectricalBox electricalBox in _electricalBoxes)
            {
                electricalBox.MakeDirty();
            }

            _antenna.RPMByPass(0f);
        }
    }
}