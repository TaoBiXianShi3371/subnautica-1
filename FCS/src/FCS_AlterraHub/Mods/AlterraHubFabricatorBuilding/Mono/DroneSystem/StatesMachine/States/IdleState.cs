using System;
using System.Collections.Generic;
using FCS_AlterraHub.Configuration;
using FCS_AlterraHub.Helpers;
using FCS_AlterraHub.Mono;
using FCS_AlterraHub.Registration;
using FCSCommon.Utilities;
using UnityEngine;

namespace FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.StatesMachine.States
{
    internal class IdleState : BaseState
    {
        private readonly DroneController _drone;
        private float _timeRemaining = 5f;
        public override string Name => "Idle";

        public IdleState()
        {
            
        }

        internal IdleState(DroneController drone) : base(drone.gameObject)
        {
            _drone = drone;
        }

        public override Type Tick()
        {
            //QuickLogger.Debug("Idle Tick",true);

            // Saved transforms predate the station rotation fix and some pads
            // initialize after the drone loads. Keep an idle drone parked on
            // the station's own dock instead of leaving it beside the base.
            try
            {
                var dock = AlterraFabricatorStationController.Main?.GetStationPort()?.GetParkTransform();
                if (dock != null && Vector3.Distance(transform.position, dock.position) > 3f)
                {
                    transform.position = dock.position;
                    transform.rotation = dock.rotation;
                }
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Idle dock correction skipped: " + ex.Message);
            }

            if (_drone.GetCurrentPort() == null)
            {
                var devices = FCSAlterraHubService.PublicAPI.GetRegisteredDevicesOfId(Mod.DronePortPadHubNewTabID);
                if (devices != null)
                {
                    List<Transform> processList = new();
                    foreach (KeyValuePair<string, FcsDevice> device in devices)
                    {
                        processList.Add(device.Value.transform);
                    }
                    var platform = WorldHelpers.FindNearestObject(processList, transform);
                    _drone.SetDeparturePort(platform.GetComponent<AlterraDronePortController>());
                }
            }

            if (!AlterraFabricatorStationController.Main.IsStationPort(_drone.GetCurrentPort()))
            {
                // An idle drone already seated on the station dock must stay
                // there; dispatching it again is what left it beside the base.
                var dock = AlterraFabricatorStationController.Main?.GetStationPort()?.GetParkTransform();
                if (dock != null && Vector3.Distance(transform.position, dock.position) < 3f)
                {
                    _drone.SetDeparturePort(AlterraFabricatorStationController.Main.GetStationPort());
                    return null;
                }
                QuickLogger.Debug("Getting port from station", true);
                _drone.ShipOrder(AlterraFabricatorStationController.Main.GetOpenPort());
            }

            return null;
        }
    }
}
