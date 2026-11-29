using System;
using System.Collections;
using System.Collections.Generic;
using FCSCommon.Utilities;
using UnityEngine;
using UWE;
using Object = UnityEngine.Object;

namespace FCS_AlterraHub.Helpers
{
    public static class SpawnHelper
    {
        private static Dictionary<string, string> PlantResourceDictionary = new Dictionary<string, string>
        {
            {"[CORAL_REEF_PLANT_MIDDLE]", "WorldEntities/Doodads/Coral_reef/coral_reef_plant_middle_03"},
            {"[CORAL_REEF_G3]", "WorldEntities/Doodads/Coral_reef/coral_reef_grass_03"},
            {"[CORAL_REEF_SMALL_DECO]", "WorldEntities/Doodads/Coral_reef/coral_reef_small_deco_14"},
            {"[PURPLE_FAN]", "WorldEntities/Doodads/Coral_reef/Coral_reef_purple_fan"},
        };

        private static Dictionary<UWEPrefabID, string> UWEClassIDDictionary = new Dictionary<UWEPrefabID, string>
        {
            {UWEPrefabID.UnderwaterElecSourceMedium, "ff8e782e-e6f3-40a6-9837-d5b6dcce92bc"},
            {UWEPrefabID.FloatingPapers, "b4ec5044-5519-4743-b61b-92a8b6fe4a32"},
            {UWEPrefabID.BubbleColumnSmall, "5ec8b8a6-b9b1-412b-9048-62701346cca2"},
            {UWEPrefabID.BubbleColumnBig, "0dbd3431-62cc-4dd2-82d5-7d60c71a9edf"},
            {UWEPrefabID.StarshipGirder10, "99c0da07-a612-4cb7-9e16-e2e6bd3d6207"},
            {UWEPrefabID.DataBoxLight, "08e6c2a8-76df-41de-87fd-5cba315a8aa4"},
            {UWEPrefabID.Platform, "e9b75112-f920-45a9-97cc-838ee9b389bb"}
        };

        public static bool ContainsPlant(string plantKey)
        {
            return PlantResourceDictionary.ContainsKey(plantKey);
        }

#if SUBNAUTICA_STABLE
        public static IEnumerator SpawnPrefabByClassID(string classId,Transform transform)
        {
            IPrefabRequest request = PrefabDatabase.GetPrefabAsync(classId);
            yield return request;
            GameObject prefab;

            if (!request.TryGetPrefab(out prefab))
            {
                Debug.LogErrorFormat("FindPrefab", "Failed to request prefab for '{0}'", new object[]
                {
                    classId
                });
                //Destroy(base.gameObject);
                yield break;
            }

            GameObject go;
            try
            {
                go = Object.Instantiate(prefab, transform.parent, false);
                go.transform.localPosition = transform.localPosition;
                go.transform.localRotation = transform.localRotation;
                go.transform.localScale = transform.localScale;
                go.SetActive(true);
                FcsVisualTuning.ClampLights(go);
            }
            catch (Exception ex)
            {
                QuickLogger.Error("SpawnPrefabByClassID failed: " + ex.Message);
            }
            //Destroy(base.gameObject);
            yield break;
        }
#endif

        public static IEnumerator SpawnUWEPrefab(UWEPrefabID uwePrefab, Transform transform,
            Action<GameObject> callBack = null, bool removeComponents = true)
        {
            IPrefabRequest request = PrefabDatabase.GetPrefabAsync(UWEClassIDDictionary[uwePrefab]);
            yield return request;
            GameObject prefab;

            if (!request.TryGetPrefab(out prefab))
            {
                Debug.LogErrorFormat("FindPrefab", "Failed to request prefab for '{0}'", new object[]
                {
                    UWEClassIDDictionary[uwePrefab]
                });
                //Destroy(base.gameObject);
                yield break;
            }

#if SUBNAUTICA_STABLE
            GameObject result;
            try
            {
                result = Object.Instantiate(prefab, transform.parent, false);
                result.transform.localPosition = transform.localPosition;
                result.transform.localRotation = transform.localRotation;
                result.transform.localScale = transform.localScale;
                result.SetActive(true);
                FcsVisualTuning.ClampLights(result);
                if (removeComponents)
                {
                    Object.DestroyImmediate(result.GetComponent<PrefabIdentifier>());
                    Object.DestroyImmediate(result.GetComponent<LargeWorldEntity>());
                }
                callBack?.Invoke(result);
            }
            catch (Exception ex)
            {
                QuickLogger.Error("SpawnUWEPrefab failed: " + ex.Message);
            }
#endif
            yield break;
        }

#if SUBNAUTICA_STABLE
        public static IEnumerator SpawnUWEPrefab(UWEPrefabID uwePrefab, Vector3 position, Quaternion rotation, bool removeComponents
 = true)
        {
            IPrefabRequest request = PrefabDatabase.GetPrefabAsync(UWEClassIDDictionary[uwePrefab]);
            yield return request;
            GameObject prefab;

            if (!request.TryGetPrefab(out prefab))
            {
                Debug.LogErrorFormat("FindPrefab", "Failed to request prefab for '{0}'", new object[]
                {
                    UWEClassIDDictionary[uwePrefab]
                });
                //Destroy(base.gameObject);
                yield break;
            }

            GameObject result;
            try
            {
                result = Object.Instantiate(prefab, position, rotation);
                result.SetActive(true);
                FcsVisualTuning.ClampLights(result);
                if (removeComponents)
                {
                    Object.DestroyImmediate(result.GetComponent<PrefabIdentifier>());
                    Object.DestroyImmediate(result.GetComponent<LargeWorldEntity>());
                }
            }
            catch (Exception ex)
            {
                QuickLogger.Error("SpawnUWEPrefab failed: " + ex.Message);
            }
            yield break;
        }
#endif

#if SUBNAUTICA_STABLE
        public static GameObject SpawnTechType(TechType techType, Vector3 position, Quaternion rotation, bool spawnGlobal
 = false, bool registerWorld = true)
        {
            // CraftData.IsAllowed() is a gameplay gate (tech known / unlocked). For
            // our own TechTypes it can be false even though the prefab is perfectly
            // available, which silently skipped the station's blueprint boxes on a
            // fresh save. Log it, but only the missing prefab is fatal.
            if (!CraftData.IsAllowed(techType))
            {
                QuickLogger.Info("[FCS] " + techType + " is not marked as allowed - spawning anyway");
            }

            GameObject prefabForTechType = FCSCompat.GetPrefabForTechType(techType);
            if (prefabForTechType == null)
            {
                QuickLogger.Warning("[FCS] No prefab found for " + techType + " - spawn skipped");
                return null;
            }

            return SpawnTechType(techType, position, rotation, spawnGlobal, registerWorld, prefabForTechType, out var o) ? o : null;
        }

                private static bool SpawnTechType(TechType techType, Vector3 position, Quaternion rotation, bool spawnGlobal,
            bool registerWorld, GameObject prefabForTechType, out GameObject o)
        {
            if (prefabForTechType != null)
            {
                GameObject gameObject = Utils.CreatePrefab(prefabForTechType);
                // Spawnable prefabs are returned inactive (Nautilus must never
                // cache an active object), and Utils.CreatePrefab copies that
                // state - so the instance stayed inactive: LargeWorldEntity.Start
                // never ran, the object was never registered, it was invisible in
                // the world and never written to the save (the station's
                // blueprint boxes vanished on every reload).
                gameObject.SetActive(true);
                if (registerWorld)
                {
                    RegisterWorldEntity(gameObject);
                }
                CrafterLogic.NotifyCraftEnd(gameObject, techType);
                gameObject.SendMessage("StartConstruction", SendMessageOptions.DontRequireReceiver);
                gameObject.transform.position = position;
                gameObject.transform.localRotation = rotation;
                if (spawnGlobal) gameObject.transform.parent = null;
                {
                    o = gameObject;
                    return true;
                }
            }

            ErrorMessage.AddDebug("Could not find prefab for TechType = " + techType);
            o = null;
            return false;
        }
#else
        public static IEnumerator SpawnTechTypeAsync(TechType techType, Vector3 position, Quaternion rotation,
            bool spawnGlobal, IOut<GameObject> gameObject)
        {
            CoroutineTask<GameObject> request = CraftData.GetPrefabForTechTypeAsync(techType, true);
            yield return request;

            if (request.GetResult() != null)
            {
                GameObject go = Utils.CreatePrefab(request.GetResult());
                go.SetActive(true);
                RegisterWorldEntity(go);
                CrafterLogic.NotifyCraftEnd(go, techType);
                go.SendMessage("StartConstruction", SendMessageOptions.DontRequireReceiver);
                go.transform.position = position;
                go.transform.localRotation = rotation;
                if (spawnGlobal) go.transform.parent = null;

                gameObject.Set(go);
                yield break;
            }

            ErrorMessage.AddDebug("Could not find prefab for TechType = " + techType);
            gameObject.Set(null);
        }
#endif


        /// <summary>
        /// LargeWorldEntity.Register talks to CellManager, which does not exist yet
        /// while the world is still streaming in. Calling it too early throws a
        /// NullReferenceException inside CellManager.RegisterGlobalEntity and aborts
        /// the caller (this is what used to kill the station's Start coroutine and
        /// leave its beacon, gates and save data uninitialised).
        /// </summary>
        private static void RegisterWorldEntity(GameObject go)
        {
            if (go == null || go.GetComponent<LargeWorldEntity>() == null) return;

            if (LargeWorldStreamer.main != null && LargeWorldStreamer.main.IsWorldSettled())
            {
                try
                {
                    LargeWorldEntity.Register(go);
                    return;
                }
                catch (Exception ex)
                {
                    QuickLogger.Debug("[FCS] World entity registration deferred: " + ex.Message);
                }
            }

            CoroutineHost.StartCoroutine(RegisterWorldEntityAsync(go));
        }

        private static IEnumerator RegisterWorldEntityAsync(GameObject go)
        {
            while (go != null && (LargeWorldStreamer.main == null || !LargeWorldStreamer.main.IsWorldSettled()))
            {
                yield return null;
            }

            if (go == null) yield break;

            try
            {
                LargeWorldEntity.Register(go);
            }
            catch (Exception ex)
            {
                QuickLogger.Debug("[FCS] World entity registration skipped: " + ex.Message);
            }
        }

        public static GameObject SpawnPrefab(GameObject prefab, Vector3 position, Quaternion rotation,
            bool spawnGlobal = false)
        {
            if (prefab != null)
            {
                GameObject gameObject = Utils.CreatePrefab(prefab);
                LargeWorldEntity.Register(gameObject);
                gameObject.SendMessage("StartConstruction", SendMessageOptions.DontRequireReceiver);
                gameObject.transform.position = position;
                gameObject.transform.localRotation = rotation;
                if (spawnGlobal) gameObject.transform.parent = null;
                return gameObject;
            }

            return null;
        }
    }

    public enum UWEPrefabID
    {
        UnderwaterElecSourceMedium = 0,
        FloatingPapers = 1,
        BubbleColumnSmall = 2,
        BubbleColumnBig = 3,
        StarshipGirder10 = 4,
        DataBoxLight = 5,
        Platform = 6
    }
}
