using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EasyCraft
{
    /// <summary>Finds fabricators in range, which crafttree they serve and their power.</summary>
    public static class ClosestFabricators
    {
        private const float CacheDuration = 0.5f;
        private static float _cacheExpired;
        private static GhostCrafter[] _cached = new GhostCrafter[0];
        private static readonly Dictionary<CraftTree.Type, HashSet<TechType>> Craftable = new Dictionary<CraftTree.Type, HashSet<TechType>>();

        public static GhostCrafter[] Fabricators
        {
            get
            {
                if (_cacheExpired < Time.unscaledTime || _cacheExpired > Time.unscaledTime + CacheDuration)
                {
                    _cached = Find();
                    _cacheExpired = Time.unscaledTime + CacheDuration;
                }

                return _cached;
            }
        }

        /// <summary>Make sure the crafter the player is standing at counts even when lockers are off.</summary>
        public static void Add(GhostCrafter crafter)
        {
            if (crafter != null && !_cached.Contains(crafter))
            {
                Array.Resize(ref _cached, _cached.Length + 1);
                _cached[_cached.Length - 1] = crafter;
            }
        }

        private static GhostCrafter[] Find()
        {
            Player player = Player.main;
            if (player == null || Main.Settings.useStorage == NeighboringStorage.Off)
            {
                return new GhostCrafter[0];
            }

            var result = new List<GhostCrafter>();
            if (Main.Settings.useStorage == NeighboringStorage.Inside && player.IsInside())
            {
                if (player.currentEscapePod != null)
                {
                    result.AddRange(player.currentEscapePod.GetComponentsInChildren<GhostCrafter>());
                }
                else if (player.IsInSub() && player.currentSub != null)
                {
                    result.AddRange(player.currentSub.GetComponentsInChildren<GhostCrafter>());
                }
            }
            else if (Main.Settings.useStorage == NeighboringStorage.Range100)
            {
                if (EscapePod.main != null && (player.transform.position - EscapePod.main.transform.position).sqrMagnitude < 10000f)
                {
                    result.AddRange(EscapePod.main.GetComponentsInChildren<GhostCrafter>());
                }

                foreach (Vehicle vehicle in UnityEngine.Object.FindObjectsOfType<Vehicle>())
                {
                    if (vehicle.liveMixin != null && vehicle.liveMixin.IsAlive() && vehicle.GetDistanceToPlayer() < 100f)
                    {
                        result.AddRange(vehicle.GetComponentsInChildren<GhostCrafter>());
                    }
                }

                foreach (SubRoot subRoot in UnityEngine.Object.FindObjectsOfType<SubRoot>())
                {
                    if (subRoot.GetDistanceToPlayer() < 100f)
                    {
                        result.AddRange(subRoot.GetComponentsInChildren<GhostCrafter>());
                    }
                }
            }

            return result
                .Where(c => Main.IsAutoCraftTree(c.craftTree))
                .Where(c =>
                {
                    Constructable constructable = c.GetComponent<Constructable>();
                    return constructable == null || constructable.constructed;
                })
                .OrderBy(c => (player.transform.position - c.transform.position).sqrMagnitude)
                .ToArray();
        }

        private static void GenerateTechTypeList()
        {
            Craftable.Clear();
            foreach (CraftTree.Type tree in Enum.GetValues(typeof(CraftTree.Type)))
            {
                if (!Main.IsAutoCraftTree(tree))
                {
                    continue;
                }

                var list = new HashSet<TechType>();
                // Traverse() walks the whole tree; GetEnumerator() only returns direct children.
                using (IEnumerator<CraftNode> nodes = CraftTree.GetTree(tree).nodes.Traverse(true))
                {
                    while (nodes.MoveNext())
                    {
                        if (nodes.Current.action == TreeAction.Craft)
                        {
                            list.Add(nodes.Current.techType0);
                        }
                    }
                }

                Craftable.Add(tree, list);
            }
        }

        private static bool CraftableBy(GhostCrafter crafter, TechType techType)
        {
            if (Craftable.Count == 0)
            {
                GenerateTechTypeList();
            }

            return Craftable.TryGetValue(crafter.craftTree, out HashSet<TechType> list) && list.Contains(techType);
        }

        public static bool CanCraft(TechType techType)
        {
            return Fabricators.Any(c => CraftableBy(c, techType));
        }

        /// <summary>Checks that the fabricators in range hold enough energy for every sub-craft, without spending it.</summary>
        public static bool HasEnergy(Dictionary<TechType, int> crafted, out float needEnergy)
        {
            var reserved = new Dictionary<PowerRelay, float>();
            float missing = 0f;
            foreach (KeyValuePair<TechType, int> entry in crafted)
            {
                float need = EnergyCost(entry.Key) * entry.Value;
                foreach (GhostCrafter crafter in Fabricators)
                {
                    if (!CraftableBy(crafter, entry.Key))
                    {
                        continue;
                    }

                    PowerRelay relay = crafter.GetPowerRelay();
                    if (relay == null)
                    {
                        continue;
                    }

                    reserved.TryGetValue(relay, out float alreadyReserved);
                    float available = relay.GetPower() - alreadyReserved;
                    if (available >= need)
                    {
                        reserved.Inc(relay, need);
                        need = 0f;
                    }
                    else if (available > 0f)
                    {
                        reserved.Inc(relay, available);
                        need -= available;
                    }

                    if (need <= 0f)
                    {
                        break;
                    }
                }

                if (need > 0f)
                {
                    missing += need;
                }
            }

            needEnergy = missing;
            return missing <= 0f;
        }

        /// <summary>Spends the energy HasEnergy reserved. Returns false (and spends nothing further) when a relay runs dry.</summary>
        public static bool ConsumeEnergy(Dictionary<TechType, int> crafted, out float consumeEnergy)
        {
            consumeEnergy = 0f;
            foreach (KeyValuePair<TechType, int> entry in crafted)
            {
                float need = EnergyCost(entry.Key) * entry.Value;
                foreach (GhostCrafter crafter in Fabricators)
                {
                    if (!CraftableBy(crafter, entry.Key))
                    {
                        continue;
                    }

                    PowerRelay relay = crafter.GetPowerRelay();
                    if (relay == null)
                    {
                        continue;
                    }

                    float request = Mathf.Min(relay.GetPower(), need);
                    PowerSystem.ConsumeEnergy(relay, request, out float spent);
                    need -= spent;
                    consumeEnergy += spent;
                    if (need <= 0f)
                    {
                        break;
                    }
                }

                if (need > 0f)
                {
                    return false;
                }
            }

            return true;
        }

        private static float EnergyCost(TechType techType)
        {
            if (!TechData.GetEnergyCost(techType, out float cost))
            {
                cost = Main.DefaultRecipeEnergyCost;
            }

            return cost;
        }
    }
}
