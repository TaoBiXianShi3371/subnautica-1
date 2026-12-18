using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using ECCLibrary;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TessopatherioIsReal;

[HarmonyPatch]
internal class VoidGhostLeviathansSpawnerPatch
{
    public static bool hasSpawnedTesso = false;

    public static readonly float tessoSpawnChance = 0.3f;

    public static GameObject tessoPrefab = null;

    public static MethodInfo TryGetSpawnPosition = AccessTools.Method(typeof(VoidGhostLeviathansSpawner), "TryGetSpawnPosition", (Type[])null, (Type[])null);

    public static MethodInfo CalculateTimeNextSpawn = AccessTools.Method(typeof(VoidGhostLeviathansSpawner), "CalculateTimeNextSpawn", (Type[])null, (Type[])null);

    public static MethodInfo IsVoidBiome = AccessTools.Method(typeof(VoidGhostLeviathansSpawner), "IsVoidBiome", (Type[])null, (Type[])null);

    public static FieldInfo timeNextSpawn = AccessTools.Field(typeof(VoidGhostLeviathansSpawner), "timeNextSpawn");

    public static FieldInfo playerIsInVoid = AccessTools.Field(typeof(VoidGhostLeviathansSpawner), "playerIsInVoid");

    public static FieldInfo spawnedCreatures = AccessTools.Field(typeof(VoidGhostLeviathansSpawner), "spawnedCreatures");

    [HarmonyPrefix]
    [HarmonyPatch(typeof(VoidGhostLeviathansSpawner), "Start")]
    public static void Start_Prefix(VoidGhostLeviathansSpawner __instance)
    {
        __instance.StartCoroutine(LoadTessoPrefab());
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(VoidGhostLeviathansSpawner), "UpdateSpawn")]
    public static bool UpdateSpawn_Prefix(VoidGhostLeviathansSpawner __instance)
    {
        if (TryGetSpawnPosition == null || CalculateTimeNextSpawn == null || IsVoidBiome == null
            || timeNextSpawn == null || playerIsInVoid == null || spawnedCreatures == null)
        {
            return true;
        }

        Player main = Player.main;
        if (main == null)
        {
            return false;
        }

        string biomeString = main.GetBiomeString();
        bool inVoidBiome = (bool)IsVoidBiome.Invoke(__instance, new object[1] { biomeString });
        if ((bool)playerIsInVoid.GetValue(__instance) != inVoidBiome)
        {
            playerIsInVoid.SetValue(__instance, inVoidBiome);
            timeNextSpawn.SetValue(__instance, (float)CalculateTimeNextSpawn.Invoke(__instance, null));
        }

        object[] array = new object[2]
        {
            main.transform.position,
            Vector3.zero
        };
        bool foundPosition = (bool)TryGetSpawnPosition.Invoke(__instance, array);
        Vector3 spawnPosition = (Vector3)array[1];
        if ((float)timeNextSpawn.GetValue(__instance) > 0f && Time.time > (float)timeNextSpawn.GetValue(__instance) && foundPosition)
        {
            bool isTesso = false;
            GameObject prefab;
            if (!hasSpawnedTesso && tessoPrefab != null && UnityEngine.Random.value <= tessoSpawnChance)
            {
                hasSpawnedTesso = true;
                prefab = tessoPrefab;
                isTesso = true;
            }
            else
            {
                prefab = __instance.ghostLeviathanPrefab;
            }

            GameObject spawned = Object.Instantiate(prefab, spawnPosition, Quaternion.identity);
            if (spawned == null)
            {
                if (isTesso)
                {
                    hasSpawnedTesso = false;
                }
                return false;
            }
            if (isTesso)
            {
                Radical.EnsureComponent<TessopatherioVoidBehavior>(spawned);
            }
            HashSet<GameObject> spawnedSet = (HashSet<GameObject>)spawnedCreatures.GetValue(__instance);
            spawnedSet?.Add(spawned);
            timeNextSpawn.SetValue(__instance, (float)CalculateTimeNextSpawn.Invoke(__instance, null));
        }
        return false;
    }

    private static IEnumerator LoadTessoPrefab()
    {
        CoroutineTask<GameObject> task = CraftData.GetPrefabForTechTypeAsync(Plugin.TessoPrefab.TechType, true);
        yield return task;
        tessoPrefab = task.GetResult();
    }
}
