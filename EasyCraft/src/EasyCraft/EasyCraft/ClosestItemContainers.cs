using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;

namespace EasyCraft
{
    /// <summary>Finds the lockers the player may pull ingredients from, cached for half a second.</summary>
    public static class ClosestItemContainers
    {
        private const float CacheDuration = 0.5f;
        private static float _cacheExpired;
        private static ItemsContainer[] _cached = new ItemsContainer[0];

        private static readonly FieldInfo LabelField = typeof(ItemsContainer).GetField("_label", BindingFlags.Instance | BindingFlags.NonPublic);

        private static ItemsContainer[] Containers
        {
            get
            {
                // Also refresh when time went backwards (new session / load).
                if (_cacheExpired < Time.unscaledTime || _cacheExpired > Time.unscaledTime + CacheDuration)
                {
                    _cached = Find();
                    _cacheExpired = Time.unscaledTime + CacheDuration;
                }

                return _cached;
            }
        }

        private static ItemsContainer[] Find()
        {
            var result = new List<ItemsContainer>();
            Player player = Player.main;
            if (player == null || Inventory.main == null)
            {
                return result.ToArray();
            }

            result.Add(Inventory.main.container);
            if (Main.Settings.useStorage == NeighboringStorage.Off)
            {
                return result.ToArray();
            }

            var storage = new List<StorageContainer>();
            if (Main.Settings.useStorage == NeighboringStorage.Inside && player.IsInside())
            {
                if (player.currentEscapePod != null)
                {
                    storage.AddRange(player.currentEscapePod.GetComponentsInChildren<StorageContainer>());
                }
                else if (player.IsInSub() && player.currentSub != null)
                {
                    storage.AddRange(player.currentSub.GetComponentsInChildren<StorageContainer>());
                }
            }
            else if (Main.Settings.useStorage == NeighboringStorage.Range100)
            {
                // 100 m radius (squared = 10000) around the player, plus the escape pod when close.
                if (EscapePod.main != null && (player.transform.position - EscapePod.main.transform.position).sqrMagnitude < 10000f)
                {
                    storage.AddRange(EscapePod.main.GetComponentsInChildren<StorageContainer>());
                }

                foreach (Vehicle vehicle in UnityEngine.Object.FindObjectsOfType<Vehicle>())
                {
                    if (vehicle.liveMixin != null && vehicle.liveMixin.IsAlive() && vehicle.GetDistanceToPlayer() < 100f)
                    {
                        storage.AddRange(vehicle.GetComponentsInChildren<StorageContainer>());
                    }
                }

                foreach (SubRoot subRoot in UnityEngine.Object.FindObjectsOfType<SubRoot>())
                {
                    if (subRoot.GetDistanceToPlayer() < 100f)
                    {
                        storage.AddRange(subRoot.GetComponentsInChildren<StorageContainer>());
                    }
                }

                // "SmallStorage" lockers are plain world objects; only the default container flavour is a real locker.
                foreach (SmallStorage small in UnityEngine.Object.FindObjectsOfType<SmallStorage>())
                {
                    StorageContainer component = small.GetComponent<StorageContainer>();
                    if (component != null && component.container != null
                        && component.container.containerType == ItemsContainerType.Default
                        && (player.transform.position - small.transform.position).sqrMagnitude < 10000f)
                    {
                        result.Add(component.container);
                    }
                }
            }

            foreach (StorageContainer container in storage)
            {
                if (container.container == null
                    || container.container.containerType != ItemsContainerType.Default
                    || container.storageLabel.StartsWith("Aquarium", StringComparison.Ordinal))
                {
                    continue;
                }

                // Lockers whose label ends with the invisible asterisk are excluded by the player.
                TextMeshProUGUI label = container.GetComponentInChildren<TextMeshProUGUI>();
                bool excluded = label != null && label.text.EndsWith("*\u200b", StringComparison.Ordinal);
                if (excluded)
                {
                    continue;
                }

                Constructable constructable = container.GetComponent<Constructable>();
                if (constructable == null || constructable.constructed)
                {
                    result.Add(container.container);
                }
            }

            return result.Distinct()
                .OrderBy(c => (player.transform.position - c.tr.position).sqrMagnitude)
                .ToArray();
        }

        public static int GetPickupCount(TechType techType)
        {
            return Containers.Sum(c => c.GetCount(techType));
        }

        /// <summary>Puts a freshly created item into one of the nearby containers (or the inventory).</summary>
        public static bool AddItem(TechType techType, int count = 1)
        {
            Player player = Player.main;
            if (player == null)
            {
                return false;
            }

            for (int i = 0; i < count; i++)
            {
                GameObject prefab = CraftData.InstantiateFromPrefab(null, techType, false);
                Pickupable pickupable = prefab != null ? prefab.GetComponent<Pickupable>() : null;
                if (pickupable == null)
                {
                    continue;
                }

                pickupable.Pickup(false);
                bool placed = false;

                if (Main.Settings.returnSurplus == ReturnSurplus.Lockers)
                {
                    // Prefer an autosorter when the player asked for "lockers".
                    foreach (ItemsContainer container in Containers)
                    {
                        if ((string)LabelField?.GetValue(container) == "Autosorter" && container.AddItem(pickupable) != null)
                        {
                            placed = true;
                            break;
                        }
                    }
                }

                if (!placed)
                {
                    foreach (ItemsContainer container in Containers)
                    {
                        bool skipInventory = Main.Settings.returnSurplus == ReturnSurplus.Lockers && container == Inventory.main.container;
                        if (!skipInventory && container.AddItem(pickupable) != null)
                        {
                            placed = true;
                            break;
                        }
                    }

                    if (!placed && Main.Settings.returnSurplus == ReturnSurplus.Lockers && Inventory.main.container.AddItem(pickupable) != null)
                    {
                        placed = true;
                    }
                }

                if (!placed)
                {
                    pickupable.Drop(player.transform.position + Vector3.down, Vector3.down, true);
                    QMod.Log.LogDebug($"Nowhere to put {techType}, dropped it");
                }
            }

            return true;
        }

        public static bool DestroyItem(TechType techType, int count = 1)
        {
            int destroyed = 0;
            foreach (ItemsContainer container in Containers)
            {
                for (int i = 0; i < count; i++)
                {
                    if (container.DestroyItem(techType))
                    {
                        destroyed++;
                    }

                    if (destroyed == count)
                    {
                        return true;
                    }
                }
            }

            QMod.Log.LogWarning($"Unable to remove {techType} x{count} from nearby lockers");
            return false;
        }
    }
}
