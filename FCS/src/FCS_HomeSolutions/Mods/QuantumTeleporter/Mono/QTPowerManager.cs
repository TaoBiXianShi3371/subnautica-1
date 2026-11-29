using FCS_HomeSolutions.Mods.QuantumTeleporter.Enumerators;
using FCS_HomeSolutions.Mods.QuantumTeleporter.Interface;
using FCSCommon.Utilities;
using UnityEngine;

namespace FCS_HomeSolutions.Mods.QuantumTeleporter.Mono
{
    internal class QTPowerManager : IQTPower
    {
        private readonly float _interPowerUsage = QPatch.Configuration.QuantumTeleporterGlobalTeleportPowerUsage;
        private readonly float _intraPowerUsage = QPatch.Configuration.QuantumTeleporterInternalTeleportPowerUsage;
        private PowerRelay _connectedRelay;
        private readonly QuantumTeleporterController _mono;

        private PowerRelay ConnectedRelay
        {
            get
            {
                // This used to be `while (_connectedRelay == null) UpdatePowerRelay();`
                // which is an infinite loop whenever the device has no power relay
                // (e.g. built on a HabitatPlatform). Opening the global network tab
                // then froze the whole game.
                if (_connectedRelay == null) UpdatePowerRelay();
                return _connectedRelay;
            }
        }

        public QTPowerManager(QuantumTeleporterController mono)
        {
            _mono = mono;
            UpdatePowerRelay();
        }

        private void UpdatePowerRelay()
        {
            PowerRelay relay = PowerSource.FindRelay(_mono.transform);
            if (relay != null && relay != _connectedRelay)
            {
                _connectedRelay = relay;
                QuickLogger.Debug("PowerRelay found at last!");
            }
            else
            {
                _connectedRelay = null;
            }
        }
        
        public bool TakePower(QTTeleportTypes type)
        {
            QuickLogger.Debug($"Available power {ConnectedRelay?.GetPower()}",true);

            // No relay means nothing to drain; do not block the teleport.
            if (ConnectedRelay == null) return HasEnoughPower(type);

            if (HasEnoughPower(type))
            {
                float amountConsumed = 0;
                switch (type)
                {
                    case QTTeleportTypes.Global:
                        ConnectedRelay.ConsumeEnergy(_interPowerUsage, out amountConsumed);
                        QuickLogger.Debug($"Consumed {amountConsumed} amount of power for this operation", true);

                        return true;
                    case QTTeleportTypes.Intra:
                        ConnectedRelay.ConsumeEnergy(_intraPowerUsage, out amountConsumed);
                        QuickLogger.Debug($"Consumed {amountConsumed} amount of power for this operation", true);
                        return true;
                }
            }

            return false;
        }

        public bool HasEnoughPower(QTTeleportTypes type)
        {
            bool requiresEnergy = GameModeUtils.RequiresPower();

            if (!requiresEnergy) return true;

            float required = type == QTTeleportTypes.Global ? _interPowerUsage : _intraPowerUsage;

            if (ConnectedRelay != null)
            {
                return ConnectedRelay.GetPower() >= required;
            }

            // Devices built on a HabitatPlatform (or any modded base) have no
            // PowerRelay at all, so the vanilla check always failed and every
            // teleport click was silently ignored. BaseManager already reports
            // Normal power for such devices.
            var manager = _mono?.Manager;
            return manager == null || manager.GetPowerState() != PowerSystem.Status.Offline;
        }

        public float PowerAvailable()
        {
            return _connectedRelay == null ? 0f : Mathf.RoundToInt(_connectedRelay.GetPower());
        }

        public void FullReCharge()
        {
            
        }

        public void SetCharge(float charge)
        {
            
        }

        public void ModifyCharge(float amount)
        {
            
        }

        public bool IsFull()
        {
            return false;
        }
    }
}
