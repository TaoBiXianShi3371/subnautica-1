using UnityEngine;

namespace NautilusExpander;

/// <summary>
/// Replaces Utils.InstantiateDeactivated, which no longer exists in the current game assembly.
/// </summary>
internal static class PrefabUtils
{
    public static GameObject InstantiateDeactivated(GameObject prefab)
    {
        GameObject instance = Object.Instantiate(prefab);
        instance.SetActive(false);
        return instance;
    }
}
