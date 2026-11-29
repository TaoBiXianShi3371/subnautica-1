using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace DeExtinction
{
    /// <summary>
    /// Accessors for game members that are private. Upstream compiled against a publicized
    /// Assembly-CSharp and read them directly; with the real assemblies they need reflection.
    /// Each one is compiled to a delegate once, at first use of this class.
    /// </summary>
    internal static class GameAccess
    {
        private static readonly AccessTools.FieldRef<Creature, float> CreatureLastUpdateTime =
            AccessTools.FieldRefAccess<Creature, float>("lastUpdateTime");

        private static readonly AccessTools.FieldRef<Creature, CreatureAction> CreatureLastAction =
            AccessTools.FieldRefAccess<Creature, CreatureAction>("lastAction");

        private static readonly AccessTools.FieldRef<Vehicle, GameObject[]> VehicleCollisionModel =
            AccessTools.FieldRefAccess<Vehicle, GameObject[]>("collisionModel");

        private static readonly MethodInfo UpdateBehaviourMethod =
            AccessTools.Method(typeof(Creature), "UpdateBehaviour", new[] { typeof(float), typeof(float) });

        public static float LastUpdateTime(Creature creature) => CreatureLastUpdateTime(creature);

        public static CreatureAction LastAction(Creature creature) => CreatureLastAction(creature);

        public static GameObject[] CollisionModel(Vehicle vehicle) => VehicleCollisionModel(vehicle);

        public static bool CanDrive => UpdateBehaviourMethod != null;

        public static void UpdateBehaviour(Creature creature, float time, float deltaTime)
        {
            UpdateBehaviourMethod?.Invoke(creature, new object[] { time, deltaTime });
        }
    }
}
