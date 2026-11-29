using FCS_AlterraHub.Mono;
using FCSCommon.Utilities;
using HarmonyLib;
using UnityEngine;

namespace FCS_AlterraHub.Patches
{
    [HarmonyPatch(typeof(SubRoot))]
    [HarmonyPatch("Awake")]
    internal class SubRoot_Awake
    {
        [HarmonyPostfix]
        public static void Postfix(ref SubRoot __instance)
        {
            if (__instance == null) return;

            if (__instance.gameObject.activeSelf && __instance.transform.position != Vector3.zero)
            {
                BaseManager.FindManager(__instance);
                return;
            }

            // A base restored from a save can still sit at the origin while Awake
            // runs. Skipping FindManager here meant no BaseManager was ever created,
            // which surfaced as: renamed base was reset, the global network list was
            // empty and every terminal button threw (NameController was null).
            UWE.CoroutineHost.StartCoroutine(RetryFindManager(__instance));
        }

        private static System.Collections.IEnumerator RetryFindManager(SubRoot root)
        {
            for (int i = 0; i < 900; i++)
            {
                if (root == null) yield break;

                if (root.gameObject.activeSelf && root.transform.position != Vector3.zero)
                {
                    var manager = BaseManager.FindManager(root);
                    if (manager != null)
                    {
                        QuickLogger.Debug($"[FCS] BaseManager created late for {root.name} (frame {i})");
                        yield break;
                    }
                }

                yield return null;
            }
        }
    }

    [HarmonyPatch(typeof(SubRoot))]
    [HarmonyPatch("OnKill")]
    internal class SubRoot_OnKill
    {
        [HarmonyPostfix]
        public static void Postfix(ref SubRoot __instance)
        {
            QuickLogger.Debug("On Kill",true);
            //var manager = BaseManager.FindManager(__instance);
        }
    }
}
