using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TessopatherioIsReal;

[HarmonyPatch(typeof(PrefabListSpawner))]
internal class EssentialPatch
{
    [HarmonyPostfix]
    [HarmonyPatch("Awake")]
    public static void AwakePostfix(PrefabListSpawner __instance)
    {
        if (Object.FindObjectOfType<TessopatherioSpawnManager>() == null)
        {
            GameObject managerObject = new GameObject("TessopatherioSpawnManager");
            managerObject.AddComponent<TessopatherioSpawnManager>();
        }
    }
}
