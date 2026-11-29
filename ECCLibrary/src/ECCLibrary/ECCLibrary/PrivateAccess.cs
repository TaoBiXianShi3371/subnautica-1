using System.Collections.Generic;
using HarmonyLib;
using Nautilus.Assets;
using UnityEngine;

namespace ECCLibrary
{
    /// <summary>
    /// Strongly-typed accessors for game members that are private. The upstream build was compiled
    /// against a publicized Assembly-CSharp and wrote those fields directly in IL (Unity's Mono does
    /// not enforce access there). Compiling against the real assemblies needs these accessors;
    /// AccessTools.FieldRef compiles each one into a delegate, so the cost is the same as a field write.
    /// </summary>
    internal static class PrivateAccess
    {
        internal static readonly AccessTools.FieldRef<Creature, Animator> CreatureTraitsAnimator =
            AccessTools.FieldRefAccess<Creature, Animator>("traitsAnimator");

        internal static readonly AccessTools.FieldRef<CreatureDeath, GameObject> CreatureDeathRespawnerPrefab =
            AccessTools.FieldRefAccess<CreatureDeath, GameObject>("respawnerPrefab");

        internal static readonly AccessTools.FieldRef<AggressiveWhenSeeTarget, Creature> AggressiveWhenSeeTargetCreature =
            AccessTools.FieldRefAccess<AggressiveWhenSeeTarget, Creature>("creature");

        internal static readonly AccessTools.FieldRef<Scareable, CreatureAction> ScareableFleeAction =
            AccessTools.FieldRefAccess<Scareable, CreatureAction>("fleeAction");

        internal static readonly AccessTools.FieldRef<FleeWhenScared, CreatureTrait> FleeWhenScaredExhausted =
            AccessTools.FieldRefAccess<FleeWhenScared, CreatureTrait>("exhausted");

        internal static readonly AccessTools.FieldRef<FleeWhenScared, float> FleeWhenScaredSwimInterval =
            AccessTools.FieldRefAccess<FleeWhenScared, float>("swimInterval");

        internal static readonly AccessTools.FieldRef<FleeWhenScared, int> FleeWhenScaredAvoidanceIterations =
            AccessTools.FieldRefAccess<FleeWhenScared, int>("avoidanceIterations");

        internal static readonly AccessTools.FieldRef<FleeWhenScared, float> FleeWhenScaredSwimTiredness =
            AccessTools.FieldRefAccess<FleeWhenScared, float>("swimTiredness");

        internal static readonly AccessTools.FieldRef<FleeWhenScared, float> FleeWhenScaredTiredVelocity =
            AccessTools.FieldRefAccess<FleeWhenScared, float>("tiredVelocity");

        internal static readonly AccessTools.FieldRef<FleeWhenScared, float> FleeWhenScaredSwimExhaustion =
            AccessTools.FieldRefAccess<FleeWhenScared, float>("swimExhaustion");

        internal static readonly AccessTools.FieldRef<FleeWhenScared, float> FleeWhenScaredExhaustedVelocity =
            AccessTools.FieldRefAccess<FleeWhenScared, float>("exhaustedVelocity");

        internal static readonly AccessTools.FieldRef<CreatureAction, float> CreatureActionMinCheckInterval =
            AccessTools.FieldRefAccess<CreatureAction, float>("minActionCheckInterval");

        internal static readonly AccessTools.FieldRef<SwimInSchool, float> SwimInSchoolBreakDistance =
            AccessTools.FieldRefAccess<SwimInSchool, float>("kBreakDistance");

        internal static readonly AccessTools.FieldRef<SwimInSchool, float> SwimInSchoolFindLeaderRespond =
            AccessTools.FieldRefAccess<SwimInSchool, float>("percentFindLeaderRespond");

        internal static readonly AccessTools.FieldRef<SwimInSchool, float> SwimInSchoolChanceLoseLeader =
            AccessTools.FieldRefAccess<SwimInSchool, float>("chanceLoseLeader");

        internal static readonly AccessTools.FieldRef<CreatureFlinch, Animator> CreatureFlinchAnimator =
            AccessTools.FieldRefAccess<CreatureFlinch, Animator>("animator");

        internal static readonly AccessTools.FieldRef<AggressiveToPilotingVehicle, float> AggressiveToPilotingUpdateInterval =
            AccessTools.FieldRefAccess<AggressiveToPilotingVehicle, float>("updateAggressionInterval");

        internal static readonly AccessTools.FieldRef<WaterParkCreature, WaterParkCreatureData> WaterParkCreatureData =
            AccessTools.FieldRefAccess<WaterParkCreature, WaterParkCreatureData>("data");

        // static fields
        internal static readonly Dictionary<TechType, BehaviourType> CreatureBehaviourTypeList =
            AccessTools.StaticFieldRefAccess<Dictionary<TechType, BehaviourType>>(typeof(CreatureData), "behaviourTypeList");

        internal static readonly Dictionary<TechType, float> BaseBioReactorCharge =
            AccessTools.StaticFieldRefAccess<Dictionary<TechType, float>>(typeof(BaseBioReactor), "charge");

        internal static readonly string TechDataDefaultSoundPickup =
            AccessTools.StaticFieldRefAccess<string>(typeof(TechData), "defaultSoundPickup");

        internal static readonly string TechDataDefaultSoundDrop =
            AccessTools.StaticFieldRefAccess<string>(typeof(TechData), "defaultSoundDrop");

        internal static readonly string TechDataDefaultSoundUse =
            AccessTools.StaticFieldRefAccess<string>(typeof(TechData), "defaultSoundUse");
    }
}
