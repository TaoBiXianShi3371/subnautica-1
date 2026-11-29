using System;
using FCS_AlterraHub.Buildables;
using FCS_AlterraHub.Helpers;
using FCS_AlterraHub.Managers;
using FCS_AlterraHub.Model;
using FCS_AlterraHub.Mono;
using FCS_AlterraHub.Mono.Controllers;
using FCS_AlterraHub.Registration;
using FCS_HomeSolutions.Configuration;
using FCS_HomeSolutions.Mods.QuantumTeleporter.Buildable;
using FCS_HomeSolutions.Mods.QuantumTeleporter.Enumerators;
using FCS_HomeSolutions.Mods.QuantumTeleporter.Interface;
using FCSCommon.Utilities;
using UnityEngine;

namespace FCS_HomeSolutions.Mods.QuantumTeleporter.Mono
{
    internal class QuantumTeleporterController: FcsDevice, IFCSSave<SaveData>,IQuantumTeleporter
    {
        private bool _runStartUpOnEnable;
        private QuantumTeleporterDataEntry _data;
        private bool _fromSave;
        private Constructable _buildable;
        private Transform _target;
        private string _linkedPortal;
        private bool _displayRefreshed;
        private GameObject _portal;
        private bool _notifyCreation;
        private ParticleSystem _portalFx;
        private ParticleSystem.TrailModule _trails;
        internal bool IsGlobal { get; set; }
        public override bool IsConstructed => _buildable != null && _buildable.constructed;
        public override bool IsInitialized { get; set; }
        internal NameController NameController { get; set; }
        internal QTDisplayManager DisplayManager { get; private set; }
        internal AudioManager AudioManager { get; private set; }
        public IQTPower PowerManager { get; set; }
        internal SubRoot SubRoot { get; set; }
        internal bool IsLinked { get; set; }
        public override bool IsOperational => IsConstructed && IsInitialized;
        public override bool IsVisible => GetIsGlobal();

        private void Start()
        {
            FCSAlterraHubService.PublicAPI.RegisterDevice(this, QuantumTeleporterBuildable.QuantumTeleporterTabID, Mod.ModPackID);

            // Start also runs on the prefab template, where nothing has been
            // initialized yet; dereferencing NameController there threw a
            // NullReferenceException on every load.
            if (!IsInitialized && IsConstructed)
            {
                Initialize();
            }

            if (NameController == null || DisplayManager == null) return;

            NameController.SetCurrentName(string.IsNullOrWhiteSpace(_data?.UnitName) ? GetNewName() : _data.UnitName, DisplayManager.GetNameTextBox());
            
            if (Manager != null)
            {
                Manager.OnPowerStateChanged += status => { TeleporterState(status != PowerSystem.Status.Offline); };
                
                if (_notifyCreation)
                {
                    QuickLogger.Debug("Notifying Creation on start",true);
                    Manager?.NotifyByID(QuantumTeleporterBuildable.QuantumTeleporterTabID, "RefreshDisplay");
                    _notifyCreation = false;
                }
            }
        }

        /// <summary>
        /// The portal surface is transparent, so it is depth-sorted against other
        /// transparent geometry. Subnautica's cloud layer sits at the default
        /// transparent queue and clipped the portal from some view angles; drawing
        /// the portal last keeps it intact without touching the cloud material.
        /// </summary>
        private void ApplyPortalRenderQueue()
        {
            if (_portal == null) return;
            try
            {
                int changed = 0;
                foreach (var renderer in _portal.GetComponentsInChildren<Renderer>(true))
                {
                    if (renderer == null) continue;
                    Material[] materials = renderer.materials;
                    for (int i = 0; i < materials.Length; i++)
                    {
                        Material material = materials[i];
                        if (material == null) continue;
                        if (material.renderQueue < 3000 || material.renderQueue >= 3990) continue;
                        material.renderQueue = 3990;
                        changed++;
                    }
                }

                if (changed > 0)
                {
                    QuickLogger.Info("[FCS] Portal render queue raised on " + changed + " material(s)");
                }
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Portal render queue skipped: " + ex.Message);
            }
        }

        internal void ChangeTrailColor()
        {
            var index = QPatch.Configuration.QuantumTeleporterPortalTrailBrightness;
            _trails.colorOverLifetime =  new Color(index, index, index);
        }

        public override Vector3 GetPosition()
        {
            return transform.position;
        }

        private void TeleporterState(bool isOn)
        {
            if (isOn)
            {
                _portal.SetActive(true);
                DisplayManager.ChangeScreenVisiblity(true);
            }
            else
            {
                _portal.SetActive(false);
                DisplayManager.ChangeScreenVisiblity(false);
            }
        }

        private void Update()
        {
            // A device loaded from a save never receives OnConstructedChanged when
            // Constructable restores its state before this component starts, so it
            // stayed uninitialised and its portal was never switched on - which
            // looked like the teleporter vanishing after every load.
            if (!IsInitialized)
            {
                if (_buildable == null)
                {
                    _buildable = GetComponentInParent<Constructable>() ?? GetComponent<Constructable>();
                }
                if (_buildable == null || !_buildable.constructed) return;

                IsConstructed = true;
                if (Manager == null) Manager = BaseManager.FindManager(gameObject);
                string parentName = transform.parent != null ? transform.parent.name : "none";
                QuickLogger.Info($"[FCS] QuantumTeleporter restored at {transform.position} parent={parentName}");
                FCSAlterraHubService.PublicAPI.RegisterDevice(this,
                    QuantumTeleporterBuildable.QuantumTeleporterTabID, Mod.ModPackID);
                Initialize();

                if (_portal != null && !_portal.activeSelf) _portal.SetActive(true);
                if (DisplayManager != null) DisplayManager.ChangeScreenVisiblity(true);
                return;
            }

            if (!_displayRefreshed && IsInitialized && LargeWorldStreamer.main.IsWorldSettled())
            {
                DisplayManager.RefreshTabs();
                _displayRefreshed = true;
            }
        }

        private void OnEnable()
        {
            if (!_runStartUpOnEnable) return;

            if (!IsInitialized)
            {
                Initialize();
            }

            if (_data == null)
            {
                ReadySaveData();
            }

            if (_fromSave)
            {
                NameController.SetCurrentName(_data.UnitName);
                IsGlobal = _data.IsGlobal;
                _colorManager.LoadTemplate(_data.ColorTemplate);
                DisplayManager.Load(_data);
                _linkedPortal = _data.LinkedPortal;
                IsLinked = _data.IsLinked;
                _fromSave = false;
            }
        }

        public override void OnDestroy()
        {
            base.OnDestroy();
            Manager?.NotifyByID(QuantumTeleporterBuildable.QuantumTeleporterTabID, "RefreshDisplay");
        }

        public override void Initialize()
        {
            _target = gameObject.FindChild("Target").transform;

            _portal = GameObjectHelpers.FindGameObject(gameObject, "Rings");
            _portalFx = _portal.GetComponentInChildren<ParticleSystem>();
            _trails = _portalFx.trails;
            ApplyPortalRenderQueue();
            ChangeTrailColor();

            // Fade the halo down when the player stands at the panel; otherwise
            // the additive glow washes out the whole screen.
            if (_portal.GetComponent<PortalGlowDimmer>() == null)
            {
                _portal.AddComponent<PortalGlowDimmer>();
            }

            if (_target == null)
            {
                QuickLogger.Error("Cant find trigger targetPos");
                return;
            }

            if (_buildable == null)
                _buildable = GetComponentInParent<Constructable>() ?? GetComponent<Constructable>();

            if (_colorManager == null)
                _colorManager = gameObject.AddComponent<ColorManager>();

            _colorManager.Initialize(gameObject, AlterraHub.BasePrimaryCol);

            if (NameController == null)
                NameController = gameObject.EnsureComponent<NameController>();
            
            if (DisplayManager == null)
                DisplayManager = gameObject.AddComponent<QTDisplayManager>();

            if (AudioManager == null)
                AudioManager = new AudioManager(gameObject.GetComponent<FMOD_CustomLoopingEmitter>());

            AudioManager.LoadFModAssets("{b39da9ff-1a97-48e6-a1b6-4cafcd6abadb}", "event:/env/use_teleporter_use_loop");

            if (PowerManager == null)
            {
                PowerManager = new QTPowerManager(this);
            }

            IPCMessage += message =>
            {
                if (message.Equals("RefreshDisplay") && DisplayManager != null)
                {
                    DisplayManager.RefreshTabs();
                }

                if (message.Equals("UpdateTeleporterEffects"))
                {
                    ChangeTrailColor();
                }
            };

            DisplayManager.Setup(this);

            MaterialHelpers.ChangeEmissionColor(AlterraHub.BaseLightsEmissiveController, gameObject, Color.green);

            NameController.Initialize(AuxPatchers.Submit(), QuantumTeleporterBuildable.QuantumTeleporterFriendly);
            NameController.OnLabelChanged += OnLabelChanged;
            
            IsInitialized = true;
        }

        private void ReadySaveData()
        {
            QuickLogger.Debug("In OnProtoDeserialize");
            var prefabIdentifier = GetComponentInParent<PrefabIdentifier>() ?? GetComponent<PrefabIdentifier>();
            var id = prefabIdentifier?.Id ?? string.Empty;
            _data = Mod.GetQuantumTeleporterSaveData(id);
        }

        public void Save(SaveData saveData, ProtobufSerializer serializer)
        {
            var prefabIdentifier = GetComponent<PrefabIdentifier>();
            var id = prefabIdentifier.Id;

            if (_data == null)
            {
                _data = new QuantumTeleporterDataEntry();
            }

            _data.Id = id;
            _data.ColorTemplate = _colorManager.SaveTemplate();
            _data.UnitName = NameController.GetCurrentName();
            _data.IsGlobal = IsGlobal;
            _data.SelectedTab = DisplayManager.GetSelectedTab();
            _data.IsLinked = IsLinked;
            _data.LinkedPortal = _linkedPortal;
            saveData.QuantumTeleporterEntries.Add(_data);
        }

        public override void OnProtoSerialize(ProtobufSerializer serializer)
        {
            if (!Mod.IsSaving())
            {
                QuickLogger.Info($"Saving {QuantumTeleporterBuildable.QuantumTeleporterFriendly}");
                Mod.Save(serializer);
                QuickLogger.Info($"Saved {QuantumTeleporterBuildable.QuantumTeleporterFriendly}");
            }
        }

        public override void OnProtoDeserialize(ProtobufSerializer serializer)
        {
            _fromSave = true;
        }

        public override bool CanDeconstruct(out string reason)
        {
            reason = string.Empty;

            return true;
        }

        public override void OnConstructedChanged(bool constructed)
        {
            if (constructed)
            {
                if (isActiveAndEnabled)
                {
                    if (!IsInitialized)
                    {
                        Initialize();
                    }

                    _notifyCreation = true;
                }
                else
                {
                    _runStartUpOnEnable = true;
                }
            }
        }
        
        private void OnLabelChanged(string obj, NameController nameController)
        {
            DisplayManager?.RefreshBaseName(GetName());
            Manager?.NotifyByID(QuantumTeleporterBuildable.QuantumTeleporterTabID, "RefreshDisplay");
        }
        
        public string GetName()
        {
            return NameController.GetCurrentName();
        }

        private string GetNewName()
        {
            return UnitID;
        }

        internal bool GetIsGlobal()
        {
            return IsGlobal;
        }

        public Transform GetTarget(TeleportItemType sender,string senderID)
        {
            return _target;
        }

        public void ToggleIsGlobal()
        {
            IsGlobal = !IsGlobal;
            BaseManager.GlobalNotifyByID(QuantumTeleporterBuildable.QuantumTeleporterTabID, "RefreshDisplay");
        }

        public override bool ChangeBodyColor(ColorTemplate template)
        {
            return _colorManager.ChangeColor(template);
        }
    }
}