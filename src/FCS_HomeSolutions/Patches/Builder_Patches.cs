using System;
using System.Collections.Generic;
using FCS_AlterraHub.Extensions;
using FCS_HomeSolutions.Configuration;
using HarmonyLib;
using UnityEngine;

namespace FCS_HomeSolutions.Patches
{
    internal class Builder_Patches
    {
        public static List<TechType> acceptableColliders = new List<TechType>() { TechType.BaseRoom, TechType.BaseMoonpool, TechType.BaseReinforcement, TechType.BaseCorridor, TechType.BaseCorridorGlass };

        // Current game builds replaced the Vector3 extents overload with
        // List<OrientedBounds> localBounds. Patching the removed signature made
        // Harmony skip this class, so curtains could not be placed on windows.
        [HarmonyPatch(typeof(Builder), nameof(Builder.CheckSpace), new Type[]
        {
            typeof(Vector3), typeof(Quaternion), typeof(List<OrientedBounds>), typeof(int), typeof(Collider)
        })]
        internal class Builder_CheckSpace_Patch
        {
            [HarmonyPostfix]
            public static void Postfix(List<OrientedBounds> localBounds, Collider allowedCollider, ref bool __result)
            {
                if (!__result && IsWallMountedFcsItem() && IsBaseWall(allowedCollider))
                {
                    __result = true;
                    return;
                }

                if (__result || FcsLegacy.GetAs<TechType>(typeof(Builder), "constructableTechType") != Mod.CurtainTechType)
                    return;
                if (localBounds == null || localBounds.Count == 0 || allowedCollider == null)
                    return;

                var allowedDeconstructable = allowedCollider.gameObject.GetComponentInParent<BaseDeconstructable>();
                if (allowedDeconstructable == null
                    || FcsLegacy.GetAs<TechType>(allowedDeconstructable, "recipe") != TechType.BaseWindow)
                    return;

                var colliders = FcsLegacy.Get(typeof(Builder), "sColliders") as Array;
                if (colliders == null || colliders.Length == 0) return;

                var deconstructables = new List<BaseDeconstructable>();
                foreach (object raw in colliders)
                {
                    Collider collider = raw as Collider;
                    if (collider == null) continue;
                    var found = collider.gameObject.GetComponentInParent<BaseDeconstructable>();
                    if (found != null && !deconstructables.Contains(found))
                    {
                        deconstructables.Add(found);
                    }
                }

                if (deconstructables.Count == 1
                    && !deconstructables.Contains(allowedDeconstructable)
                    && acceptableColliders.Contains(FcsLegacy.GetAs<TechType>(deconstructables[0], "recipe")))
                {
                    __result = true;
                }
            }
        }

        /// <summary>
        /// Wall mounted FCS items (curtains, the wall TV) are thin and their
        /// bounds sit slightly outside the wall plane. On some walls the builder
        /// rejected the surface and never even showed a ghost, so the item could
        /// only be placed on one side of a room.
        /// </summary>
        private static bool IsWallMountedFcsItem()
        {
            TechType techType = FcsLegacy.GetAs<TechType>(typeof(Builder), "constructableTechType");
            if (techType == Mod.CurtainTechType) return true;

            TechType tv = "mountSmartTV".ToTechType();
            if (tv != TechType.None && techType == tv) return true;

            // Fallback by prefab ClassID: ToTechType() depends on the modded
            // techtype registry being populated, and when it returned None every
            // wall patch silently became a no-op (the TV could still only be
            // placed on interior walls).
            string classId = GetBuildingClassId();
            if (string.IsNullOrEmpty(classId)) return false;

            return classId.Equals("mountSmartTV", StringComparison.OrdinalIgnoreCase)
                   || classId.IndexOf("curtain", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string GetBuildingClassId()
        {
            try
            {
                var prefab = FcsLegacy.Get(typeof(Builder), "prefab") as GameObject;
                if (prefab == null) return null;
                var identifier = prefab.GetComponent<PrefabIdentifier>();
                return identifier != null ? identifier.ClassId : null;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Last resort for thin wall decor: if the ghost still fails validation
        /// inside a habitat (outer wall cells report as obstacles / outside), let
        /// it be placed. Without this the TV simply refused to appear on one side
        /// of the room no matter which individual check was relaxed.
        /// </summary>
        [HarmonyPatch(typeof(Builder), "UpdateAllowed")]
        internal class Builder_UpdateAllowed_Patch
        {
            [HarmonyPostfix]
            public static void Postfix(ref bool __result)
            {
                if (__result) return;
                if (!IsWallMountedFcsItem()) return;
                if (!NearBase()) return;

                __result = true;
            }

            /// <summary>
            /// True when the player stands inside a habitat or the ghost hovers next
            /// to one. Standing on a modded platform next to the room is common, and
            /// there IsInBase() is false even though the wall is a real base wall.
            /// </summary>
            private static bool NearBase()
            {
                var player = Player.main;
                if (player != null && (player.IsInBase() || player.IsInSub())) return true;

                try
                {
                    if (FcsLegacy.Get(typeof(Builder), "placePosition") is Vector3 position)
                    {
                        var hits = Physics.OverlapSphere(position, 2.5f, ~0, QueryTriggerInteraction.Collide);
                        foreach (var hit in hits)
                        {
                            if (hit != null && hit.GetComponentInParent<Base>() != null) return true;
                        }
                    }
                }
                catch
                {
                    // Fall through to the player check.
                }

                return false;
            }
        }

        private static bool IsBaseWall(Collider collider)
        {
            if (collider == null) return false;
            return collider.gameObject.GetComponentInParent<BaseCell>() != null
                   || collider.gameObject.GetComponentInParent<BaseDeconstructable>() != null;
        }

        [HarmonyPatch(typeof(Builder), "CheckTag")]
        internal class Builder_CheckTag_Patch
        {
            [HarmonyPostfix]
            public static void Postfix(Collider c, ref bool __result)
            {
                if (!__result && IsWallMountedFcsItem() && IsBaseWall(c))
                {
                    __result = true;
                    return;
                }

                if (FcsLegacy.GetAs<TechType>(typeof(Builder), "constructableTechType") == Mod.CurtainTechType
                    && FcsLegacy.GetAs<TechType>(c?.gameObject?.GetComponentInParent<BaseDeconstructable>(), "recipe") == TechType.BaseWindow)
                {
                    __result = true;
                }
            }
        }

        /// <summary>
        /// The builder validates the ghost through the overload that fills an
        /// obstacle list, NOT the bool overload patched above. On an outer wall
        /// the wall cells themselves end up in that list, so the ghost was
        /// rejected and the TV could only be placed on interior walls.
        /// Wall mounted FCS decor is thin enough to ignore structural cells;
        /// other buildables are still respected.
        /// </summary>
        [HarmonyPatch(typeof(Builder), nameof(Builder.CheckSpace), new Type[]
        {
            typeof(Vector3), typeof(Quaternion), typeof(List<OrientedBounds>), typeof(int), typeof(Collider),
            typeof(List<GameObject>)
        })]
        internal class Builder_CheckSpace_Obstacles_Patch
        {
            [HarmonyPostfix]
            public static void Postfix(List<GameObject> obstacles)
            {
                if (obstacles == null || obstacles.Count == 0) return;
                if (!IsWallMountedFcsItem()) return;

                for (int i = obstacles.Count - 1; i >= 0; i--)
                {
                    GameObject obstacle = obstacles[i];
                    if (obstacle == null)
                    {
                        obstacles.RemoveAt(i);
                        continue;
                    }

                    // Keep real furniture: anything the player placed keeps a
                    // Constructable. Base cells / modules do not.
                    if (obstacle.GetComponentInParent<Constructable>() == null)
                    {
                        obstacles.RemoveAt(i);
                    }
                }
            }
        }
    }
}
