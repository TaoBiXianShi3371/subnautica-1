using System;
using UnityEngine;

namespace MoonHarvestLeviathan.Assets;

internal static class TransformSearch
{
    public static Transform FindRequired(Transform root, string name)
    {
        Transform[] transforms = root.GetComponentsInChildren<Transform>(true);
        for (int i = 0; i < transforms.Length; i++)
        {
            if (string.Equals(transforms[i].name, name, StringComparison.Ordinal))
            {
                return transforms[i];
            }
        }
        throw new InvalidOperationException("Required transform '" + name + "' was not found below '" + root.name + "'.");
    }
}
