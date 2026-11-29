using FCS_AlterraHub.Buildables;
using FCS_AlterraHub.Helpers;
using FCS_AlterraHub.Model;
using FCS_AlterraHub.Mono;
using FCS_AlterraHub.Registration;
using FCS_StorageSolutions.Configuration;
using FCSCommon.Utilities;
using UnityEngine;

namespace FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Terminal
{
    internal class DSSTerminalController : FcsDevice, IFCSSave<SaveData>
    {
        private bool _runStartUpOnEnable;
        private bool _fromSave;
        private DSSTerminalDataEntry _saveData;
        private DSSTerminalDisplayManager _display;
        public override bool IsOperational => IsInitialized && IsConstructed;
        public BulkMultipliers BulkMultiplier { get; set; } = BulkMultipliers.TimesOne;

        public override float GetPowerUsage()
        {
            if (Manager == null || Manager.GetBreakerState() || !IsConstructed) return 0f;

            return 0.01f;
        }

        private bool _setupComplete;

        private void Start()
        {
            FcsLocalization.LocalizeChildText(gameObject);
            FCSAlterraHubService.PublicAPI.RegisterDevice(this, Mod.DSSTerminalTabID, Mod.ModPackID);

            // A device restored from a save reports IsConstructed == false for a moment,
            // so RegisterDevice() returned early and Manager stayed null - the terminal
            // then came up with an empty base list until it was rebuilt.
            if (Manager == null)
            {
                EnsureRegisteredEventually(Mod.DSSTerminalTabID, Mod.ModPackID);
                StartCoroutine(CompleteSetupWhenReady());
                return;
            }

            CompleteSetup();
        }

        private System.Collections.IEnumerator CompleteSetupWhenReady()
        {
            for (int i = 0; i < 900 && Manager == null; i++)
            {
                yield return null;
            }

            QuickLogger.Info($"[FCS] Terminal late setup: manager={(Manager != null)} constructed={IsConstructed}");
            CompleteSetup();
        }

        private void CompleteSetup()
        {
            if (_setupComplete) return;
            _setupComplete = true;

            // OnEnable() only initialises when _runStartUpOnEnable is true, and that
            // flag is set from the deserialize callback - which a restored terminal
            // does not always receive. Without this the whole device stayed at
            // IsInitialized == false: colour manager missing (dark frame), button
            // list never bound (power/add-item/rename did nothing).
            if (!IsInitialized)
            {
                Initialize();
            }

            // Never rely on Initialize() having run first.
            if (_display == null)
            {
                _display = gameObject.EnsureComponent<DSSTerminalDisplayManager>();
            }

            QuickLogger.Info($"[FCS] Terminal setup: display={(_display != null)} " +
                             $"initialized={IsInitialized} manager={(Manager != null)} constructed={IsConstructed}");

            _display.Setup(this);

            if (Manager != null)
            {
                Manager.OnPowerStateChanged += OnPowerStateChanged;
                Manager.OnBreakerStateChanged += OnBreakerStateChanged;
                if (Manager.GetBreakerState())
                {
                    _display?.HibernateDisplay();
                }
            }

            UpdateScreenState();
            _display?.Refresh();
        }



        public override void OnDestroy()
        {
            if (Manager != null)
            {
                Manager.OnPowerStateChanged -= OnPowerStateChanged;
                Manager.OnBreakerStateChanged -= OnBreakerStateChanged;
            }
            base.OnDestroy();
        }

        private void OnBreakerStateChanged(bool isTripped)
        {
            if (!isTripped && Manager != null && Manager.GetPowerState() != PowerSystem.Status.Offline)
            {
                _display?.PowerOnDisplay();
            }
            else
            {
                _display?.HibernateDisplay();
            }
        }

        private void OnPowerStateChanged(PowerSystem.Status obj)
        {
            UpdateScreenState();
        }

        private void UpdateScreenState()
        {
            if (Manager == null) return;

            if (Manager.GetPowerState() == PowerSystem.Status.Offline)
            {
                _display?.TurnOffDisplay();
                return;
            }
            _display?.TurnOnDisplay();
        }

        private void OnEnable()
        {
            if (!_runStartUpOnEnable) return;

            if (!IsInitialized)
            {
                Initialize();
            }

            if (_saveData == null)
            {
                ReadySaveData();
            }

            if (_fromSave)
            {
                _colorManager.LoadTemplate(_saveData.ColorTemplate);
                _fromSave = false;
            }
        }

        private void ReadySaveData()
        {
            QuickLogger.Debug("In OnProtoDeserialize");
            var prefabIdentifier = GetComponentInParent<PrefabIdentifier>() ?? GetComponent<PrefabIdentifier>();
            var id = prefabIdentifier?.Id ?? string.Empty;
            _saveData = Mod.GetDSSTerminalSaveData(id);
        }

        public override void Initialize()
        {
            // Guard: CompleteSetup now calls this as a fallback, and OnEnable may
            // have run it already - re-entering would double-subscribe IPC handlers
            // and InvokeRepeating.
            if (IsInitialized) return;

            if (_colorManager == null)
            {
                _colorManager = gameObject.EnsureComponent<ColorManager>();
                _colorManager.Initialize(gameObject, AlterraHub.BasePrimaryCol, AlterraHub.BaseSecondaryCol);
            }

            if (_display == null)
            {
                _display = gameObject.EnsureComponent<DSSTerminalDisplayManager>();
            }

            IPCMessage += s =>
            {
                QuickLogger.Debug($"[Terminal - {UnitID}] IPCMessage: {s}",true);

                if (s.Equals("ItemUpdateDisplay"))
                {
                    _display.Refresh();
                }

                //if (s.Equals("DeviceBuiltUpdate"))
                //{
                //    _display.Refresh();
                //    _display.RefreshCraftingGrid();
                //}

                //if (s.Equals("RefreshCraftingGrid"))
                //{
                //    _display.RefreshCraftingGrid();
                //}
            };
            MaterialHelpers.ChangeEmissionColor(AlterraHub.BaseDecalsEmissiveController, gameObject, Color.cyan);

            InvokeRepeating(nameof(UpdateScreenState), 1, 1);
            IsInitialized = true;

            QuickLogger.Debug($"Initialized");
        }

        public override void OnProtoSerialize(ProtobufSerializer serializer)
        {
            if (!Mod.IsSaving())
            {
                QuickLogger.Info($"Saving {Mod.DSSTerminalFriendlyName}");
                Mod.Save(serializer);
                QuickLogger.Info($"Saved {Mod.DSSTerminalFriendlyName}");
            }
        }

        public override void OnProtoDeserialize(ProtobufSerializer serializer)
        {
            _fromSave = true;
        }

        public void Save(SaveData newSaveData, ProtobufSerializer serializer = null)
        {
            var prefabIdentifier = GetComponent<PrefabIdentifier>();
            var id = prefabIdentifier.Id;

            if (_saveData == null)
            {
                _saveData = new DSSTerminalDataEntry();
            }
            _saveData.ID = id;
            _saveData.ColorTemplate = _colorManager.SaveTemplate();

            newSaveData.DSSTerminalDataEntries.Add(_saveData);
        }

        public override bool ChangeBodyColor(ColorTemplate template)
        {
            return _colorManager.ChangeColor(template);
        }

        public override bool CanDeconstruct(out string reason)
        {
            reason = string.Empty;
            return true;
        }

        public override void OnConstructedChanged(bool constructed)
        {
            IsConstructed = constructed;

            if (constructed)
            {

                if (isActiveAndEnabled)
                {
                    if (!IsInitialized)
                    {
                        Initialize();
                    }
                }
                else
                {
                    _runStartUpOnEnable = true;
                }
            }
        }

        public void ShowMessage(string message)
        {
            _display.ShowMessage(message);
        }
    }
}