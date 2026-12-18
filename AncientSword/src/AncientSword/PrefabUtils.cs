using UnityEngine;

namespace NautilusExpander;

/// <summary>
/// Same result as the game's UWE.Utils.InstantiateDeactivated(prefab, null, Vector3.zero, Quaternion.identity):
/// instantiate at the origin without a parent and leave the clone inactive until the game spawns it.
/// </summary>
internal static class PrefabUtils
{
    public static GameObject InstantiateDeactivated(GameObject prefab)
    {
        GameObject instance = Object.Instantiate(prefab, Vector3.zero, Quaternion.identity, null);
        instance.SetActive(false);
        return instance;
    }
}
