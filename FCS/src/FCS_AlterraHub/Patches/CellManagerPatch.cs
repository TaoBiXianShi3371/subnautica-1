using System.Collections;
using System.Collections.Generic;
using HarmonyLib;
using UWE;
using UnityEngine;

namespace FCS_AlterraHub.Patches
{
    /// <summary>
    /// CellManager.RegisterGlobalEntity parents the entity to the streamer's global
    /// root. While the save is still being loaded that root does not exist yet, so
    /// the method threw a NullReferenceException and aborted LargeWorldEntity.Start
    /// (one error per load for the FCS station, which is a global entity spawned
    /// without a parent). Defer the parenting until the root is available.
    /// </summary>
    [HarmonyPatch(typeof(CellManager), "RegisterGlobalEntity")]
    internal static class CellManager_RegisterGlobalEntity_Patch
    {
        private static readonly HashSet<int> Pending = new HashSet<int>();

        private static bool Prefix(GameObject ent)
        {
            try
            {
                var streamer = LargeWorldStreamer.main;
                if (streamer == null || streamer.globalRoot != null) return true;

                if (ent == null) return false;

                int id = ent.GetInstanceID();
                if (!Pending.Add(id)) return false;

                CoroutineHost.StartCoroutine(DeferredParent(ent, id));
                return false;
            }
            catch
            {
                // Never block the vanilla path because of a guard failure.
                return true;
            }
        }

        private static IEnumerator DeferredParent(GameObject ent, int id)
        {
            float deadline = Time.realtimeSinceStartup + 30f;
            while (ent != null && Time.realtimeSinceStartup < deadline &&
                   (LargeWorldStreamer.main == null || LargeWorldStreamer.main.globalRoot == null))
            {
                yield return null;
            }

            Pending.Remove(id);

            if (ent == null) yield break;

            var streamer = LargeWorldStreamer.main;
            var root = streamer != null ? streamer.globalRoot : null;
            if (root == null)
            {
                Debug.LogWarning("[FCS] Global entity root never became available for " + ent.name);
                yield break;
            }

            ent.transform.parent = root.transform;
        }
    }
}
