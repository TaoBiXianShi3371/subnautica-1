using UnityEngine;
using Object = UnityEngine.Object;

namespace NautilusExpander;

/// <summary>Replaces Utils.InstantiateDeactivated, which no longer exists in the current game assembly.</summary>
internal static class PrefabUtils
{
    public static GameObject InstantiateDeactivated(GameObject prefab)
    {
        GameObject instance = Object.Instantiate(prefab);
        instance.SetActive(false);
        return instance;
    }

    public static GameObject InstantiateDeactivated(GameObject prefab, Transform parent, Vector3 position, Quaternion rotation)
    {
        GameObject instance = Object.Instantiate(prefab, position, rotation);
        instance.SetActive(false);
        return instance;
    }
}
