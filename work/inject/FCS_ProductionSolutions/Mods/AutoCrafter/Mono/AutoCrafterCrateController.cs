using System;
using FCS_AlterraHub.Buildables;
using FCS_AlterraHub.Helpers;
using FCSCommon.Utilities;
using UnityEngine;

namespace FCS_ProductionSolutions.Mods.AutoCrafter.Mono
{
    internal class AutoCrafterCrateController : MonoBehaviour
    {
        // Array of waypoints to walk from one to the next one
        [SerializeField]
        private Transform[] waypoints;

        public Action OnPathComplete;


        private void SetIcon(TechType techType)
        {
            var canvas = gameObject.GetComponentInChildren<Canvas>();
            if (canvas != null)
            {
                foreach (Transform child in canvas.transform)
                {
                    var icon = child.gameObject.AddComponent<uGUI_Icon>();
                    icon.sprite = SpriteManager.Get(techType);
                }
            }
        }

        // Walk speed that can be set in Inspector
        [SerializeField]
        private float moveSpeed = .1f;

        // Index of current waypoint from which Enemy walks
        // to the next one
        private int waypointIndex = 0;
        private AutoCrafterController _controller;
        private TechType _techType;
        public int Amount { get; set; }


        // Use this for initialization
        internal void Initialize(Transform[] newWaypoints, AutoCrafterController controller, TechType techType)
        {
            _controller = controller;
            _techType = techType;
            waypoints = newWaypoints;
            SetIcon(techType);
            // Set position of Enemy as position of the first waypoint
            transform.localPosition = waypoints[waypointIndex].transform.localPosition;
            transform.localRotation = waypoints[waypointIndex].transform.localRotation;
            MaterialHelpers.ApplyShaderToMaterial(gameObject, AlterraHub.BaseDecalsExterior);
            //Shader shader = Shader.Find("MarmosetUBER");
            Renderer[] renderers = gameObject.GetComponentsInChildren<Renderer>();
            SkyApplier skyApplier = gameObject.EnsureComponent<SkyApplier>();
            skyApplier.renderers = renderers;
            skyApplier.SetSky(Skies.BaseInterior);

        }

        // Update is called once per frame

        private System.Collections.IEnumerator DeliverThenDestroy()
        {
            var techType = _techType;
            var req = CraftData.GetPrefabForTechTypeAsync(techType, false);
            yield return req;
            var prefab = req.GetResult();

            if (prefab != null)
            {
                var go = Instantiate(prefab);
                var pickupable = go.GetComponentInChildren<Pickupable>(true);
                if (pickupable != null)
                {
                    // Priority: the crafter's own storage (extended by the data disk),
                    // then the player's inventory, and only then the sea floor.
                    // The craft result is never destroyed.
                    bool stored = false;

                    var storage = _controller != null ? _controller.Storage : null;
                    if (storage != null && storage.container != null)
                    {
                        stored = storage.container.AddItem(pickupable) != null;
                    }

                    if (!stored && Inventory.main != null && Inventory.main.HasRoomFor(pickupable))
                    {
                        stored = Inventory.main.container.AddItem(pickupable) != null;
                    }

                    if (!stored)
                    {
                        pickupable.Drop(Player.main.transform.position + Player.main.transform.forward,
                            default, true);
                    }
                }
            }
            else
            {
                QuickLogger.Error($"[FCS] AutoCrafter output: no prefab for {techType}");
            }

            Destroy(gameObject);
        }

        private void Update()
        {
            if (waypoints == null) return;
            // Move Enemy
            Move();
        }

        // Method that actually make Enemy walk
        private void Move()
        {
            if (!_controller.IsBeltMoving()) return;
            // If Enemy didn't reach last waypoint it can move
            // If enemy reached last waypoint then it stops
            if (waypointIndex <= waypoints.Length - 1)
            {

                // Move Enemy from current waypoint to the next one
                // using MoveTowards method
                transform.localPosition = Vector3.MoveTowards(transform.localPosition,
                    waypoints[waypointIndex].transform.localPosition,
                    moveSpeed * Time.deltaTime);


                // If Enemy reaches position of waypoint he walked towards
                // then waypointIndex is increased by 1
                // and Enemy starts to walk to the next waypoint
                if (transform.localPosition == waypoints[waypointIndex].transform.localPosition)
                {
                    waypointIndex += 1;
                }
            }
            else
            {
                OnPathComplete?.Invoke();

                // Upstream just destroyed the crate, so everything the auto crafter
                // produced vanished when it reached the end of the belt.
                if (_techType != TechType.None)
                {
                    StartCoroutine(DeliverThenDestroy());
                }
                else
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}
