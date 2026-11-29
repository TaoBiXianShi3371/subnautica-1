using System;
using System.Collections.Generic;
using System.Reflection;
using UWE;
using UnityEngine;

namespace EasyCraft
{
    /// <summary>
    /// Game members the mod has to reach through reflection. Every lookup is done once
    /// and cached; the upstream build re-resolved all of them on every craft (and four
    /// times per frame while a building was under construction).
    /// </summary>
    internal static class Reflection
    {
        private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        // GhostCrafter (powerRelay / spawnAnimation* are protected, state lives on Crafter)
        internal static readonly FieldInfo GhostPowerRelay = typeof(GhostCrafter).GetField("powerRelay", Any);
        internal static readonly FieldInfo GhostSpawnDelay = typeof(GhostCrafter).GetField("spawnAnimationDelay", Any);
        internal static readonly FieldInfo GhostSpawnDuration = typeof(GhostCrafter).GetField("spawnAnimationDuration", Any);
        internal static readonly PropertyInfo CrafterState = typeof(Crafter).GetProperty("state", Any);
        internal static readonly MethodInfo GhostOnCraftingBegin = typeof(GhostCrafter).GetMethod("OnCraftingBegin", Any);

        // ConstructorInput
        internal static readonly MethodInfo ConstructorOnCraftingBegin = typeof(ConstructorInput).GetMethod("OnCraftingBegin", Any);
        internal static readonly MethodInfo ConstructorValidPosition = typeof(ConstructorInput).GetMethod("ReturnValidCraftingPosition", Any);

        // Constructable
        internal static readonly FieldInfo ConstructableResourceMap = typeof(Constructable).GetField("resourceMap", Any);
        internal static readonly MethodInfo ConstructableGetResourceId = typeof(Constructable).GetMethod("GetResourceID", Any);
        internal static readonly MethodInfo ConstructableUpdateMaterial = typeof(Constructable).GetMethod("UpdateMaterial", Any);
        internal static readonly MethodInfo ConstructableGetInterval = typeof(Constructable).GetMethod("GetConstructInterval", Any);

        /// <summary>True when every member above was found; false means the game changed and the related feature must back off.</summary>
        internal static bool Validate()
        {
            bool ok = GhostPowerRelay != null && GhostSpawnDelay != null && GhostSpawnDuration != null
                      && CrafterState != null && GhostOnCraftingBegin != null
                      && ConstructorOnCraftingBegin != null && ConstructorValidPosition != null
                      && ConstructableResourceMap != null && ConstructableGetResourceId != null
                      && ConstructableUpdateMaterial != null && ConstructableGetInterval != null;
            if (!ok)
            {
                QMod.Log.LogError("Game members missing; EasyCraft will leave crafting untouched.");
            }

            return ok;
        }

        internal static PowerRelay GetPowerRelay(this GhostCrafter crafter)
        {
            return (PowerRelay)GhostPowerRelay?.GetValue(crafter);
        }
    }

    public static class Helpers
    {
        public static void Inc<T>(this Dictionary<T, int> dictionary, T key, int value = 1)
        {
            dictionary.TryGetValue(key, out int current);
            dictionary[key] = current + value;
        }

        public static void Inc<T>(this Dictionary<T, float> dictionary, T key, float value = 1f)
        {
            dictionary.TryGetValue(key, out float current);
            dictionary[key] = current + value;
        }

        /// <summary>net472 has no CollectionExtensions.GetValueOrDefault.</summary>
        public static TValue GetValueOrDefault<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, TKey key)
        {
            dictionary.TryGetValue(key, out TValue value);
            return value;
        }

        /// <summary>Distance from the player to the nearest cell of a base (handles large bases better than a centre point).</summary>
        public static float GetDistanceToPlayer(this BaseRoot baseRoot)
        {
            Int3 playerCell = baseRoot.baseComp.WorldToGrid(Player.main.transform.position);
            int best = int.MaxValue;
            Int3 bestCell = default;
            bool found = false;
            foreach (Int3 cell in baseRoot.baseComp.AllCells)
            {
                int distance = (playerCell - cell).SquareMagnitude();
                if (distance < best)
                {
                    bestCell = cell;
                    best = distance;
                    found = true;
                }
            }

            if (!found)
            {
                return Vector3.Distance(Player.main.transform.position, ((Component)baseRoot).transform.position);
            }

            baseRoot.baseComp.GridToWorld(bestCell, UWE.Utils.half3, out Vector3 world);
            return Vector3.Distance(Player.main.transform.position, world);
        }

        public static float GetDistanceToPlayer(this Vehicle vehicle)
        {
            Vector3 player = Player.main.transform.position;
            Vector3 centre = vehicle.useRigidbody != null
                ? vehicle.transform.TransformPoint(vehicle.useRigidbody.centerOfMass)
                : vehicle.transform.position;
            return Vector3.Distance(player, centre);
        }

        public static float GetDistanceToPlayer(this SubRoot subRoot)
        {
            if (subRoot is BaseRoot baseRoot)
            {
                return baseRoot.GetDistanceToPlayer();
            }

            return Vector3.Distance(Player.main.transform.position, subRoot.GetWorldCenterOfMass());
        }
    }
}
