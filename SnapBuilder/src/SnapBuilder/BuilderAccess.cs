using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace Tobey.SnapBuilder
{
    /// <summary>
    /// The upstream build compiled against a publicized Assembly-CSharp and touched private Builder /
    /// PlaceTool / PlayerTool members directly. Against the real assemblies those go through
    /// AccessTools delegates, created once at class load.
    /// </summary>
    internal static class BuilderAccess
    {
        public static readonly AccessTools.FieldRef<GameObject> GhostModel =
            AccessTools.StaticFieldRefAccess<GameObject>(AccessTools.Field(typeof(Builder), "ghostModel"));

        public static readonly AccessTools.FieldRef<GameObject> Prefab =
            AccessTools.StaticFieldRefAccess<GameObject>(AccessTools.Field(typeof(Builder), "prefab"));

        public static readonly AccessTools.FieldRef<bool> RotationEnabled =
            AccessTools.StaticFieldRefAccess<bool>(AccessTools.Field(typeof(Builder), "rotationEnabled"));

        public static readonly AccessTools.FieldRef<bool> ForceUpright =
            AccessTools.StaticFieldRefAccess<bool>(AccessTools.Field(typeof(Builder), "forceUpright"));

        public static readonly AccessTools.FieldRef<float> PlaceMaxDistance =
            AccessTools.StaticFieldRefAccess<float>(AccessTools.Field(typeof(Builder), "placeMaxDistance"));

        public static readonly AccessTools.FieldRef<float> PlaceDefaultDistance =
            AccessTools.StaticFieldRefAccess<float>(AccessTools.Field(typeof(Builder), "placeDefaultDistance"));

        public static readonly AccessTools.FieldRef<LayerMask> PlaceLayerMask =
            AccessTools.StaticFieldRefAccess<LayerMask>(AccessTools.Field(typeof(Builder), "placeLayerMask"));

        public static readonly AccessTools.FieldRef<Material> GhostStructureMaterial =
            AccessTools.StaticFieldRefAccess<Material>(AccessTools.Field(typeof(Builder), "ghostStructureMaterial"));

        public static readonly AccessTools.FieldRef<TechType> ConstructableTechType =
            AccessTools.StaticFieldRefAccess<TechType>(AccessTools.Field(typeof(Builder), "constructableTechType"));

        private static readonly System.Reflection.FieldInfo AllowedSurfaceTypesField =
            AccessTools.Field(typeof(Builder), "allowedSurfaceTypes");

        /// <summary>Read-only; plain reflection because Harmony's static ref variants do not resolve for List&lt;T&gt;.</summary>
        public static List<SurfaceType> AllowedSurfaceTypes() => (List<SurfaceType>)AllowedSurfaceTypesField.GetValue(null);

        private static readonly System.Reflection.FieldInfo BoundsField =
            AccessTools.Field(typeof(Builder), "bounds");

        /// <summary>Read-only; plain reflection because Harmony's static ref variants do not resolve for List&lt;T&gt;.</summary>
        public static List<OrientedBounds> Bounds() => (List<OrientedBounds>)BoundsField.GetValue(null);

        public static readonly AccessTools.FieldRef<PlaceTool, GameObject> PlaceToolGhostModel =
            AccessTools.FieldRefAccess<PlaceTool, GameObject>("ghostModel");

        public static readonly AccessTools.FieldRef<PlayerTool, Player> UsingPlayer =
            AccessTools.FieldRefAccess<PlayerTool, Player>("usingPlayer");
    }
}
