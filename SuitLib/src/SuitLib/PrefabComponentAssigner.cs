using System;
using UnityEngine;

namespace SuitLib;

public static class PrefabComponentAssigner
{
    public static void EnsureStillsuitConfigured(ref GameObject prefab)
    {
        if (prefab == null)
        {
            return;
        }
        Stillsuit stillsuit = Radical.EnsureComponent<Stillsuit>(prefab);
        // Do not overwrite an existing water prefab with null if SuitLib has not finished loading yet.
        if (Main.WaterPrefab != null)
        {
            stillsuit.waterPrefab = Main.WaterPrefab;
        }
    }

    [Obsolete("This method is not implemented as of now. It will be added once the Deathrun API is released")]
    public static void EnsureDeathrunComponent(ref GameObject prefab)
    {
    }
}
