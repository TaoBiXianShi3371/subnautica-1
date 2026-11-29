using System;
using System.Collections.Generic;
using FCSCommon.Utilities;
using UnityEngine;

/// <summary>
/// Optional (off by default) removal of the HabitatPlatform rocket constructor pad.
///
/// The platform is assembled from the vanilla rocket-platform prefab:
///   Base/rocketship_platform/...        -> the deck the player stands on
///   Base/RocketConstructorPlatform      -> the raised launch pad on top of it
///
/// Only the second path is touched - matching "rocketship_platform*" by name (an
/// earlier attempt) also removed the deck, which is why the platform lost its
/// model and the generated floor showed through.
/// </summary>
public static class FcsPlatformCleaner
{
    private const float CheckInterval = 5f;
    private const int MaxIdleChecks = 8;

    private static float _nextCheck;
    private static int _idleChecks;
    private static bool _done;

    public static void Tick()
    {
        if (_done) return;
        if (Time.time < _nextCheck) return;
        _nextCheck = Time.time + CheckInterval;

        try
        {
            FcsVisualTuning.EnsureLoaded();
            if (!FcsVisualTuning.HidePlatformRocket)
            {
                _done = true;
                return;
            }

            if (LargeWorldStreamer.main == null || !LargeWorldStreamer.main.IsWorldSettled()) return;

            int removed = 0;
            foreach (Component platform in FindPlatforms())
            {
                if (platform == null) continue;
                removed += Strip(platform.transform);
            }

            if (removed > 0)
            {
                QuickLogger.Info("[FCS] HabitatPlatform: hid " + removed + " rocket constructor pad(s)");
                _done = true;
                return;
            }

            if (++_idleChecks >= MaxIdleChecks)
            {
                _done = true;
                QuickLogger.Info("[FCS] HabitatPlatform: no rocket constructor pad found");
            }
        }
        catch (Exception ex)
        {
            _done = true;
            QuickLogger.Warning("[FCS] Platform cleanup skipped: " + ex.Message);
        }
    }

    private static IEnumerable<Component> FindPlatforms()
    {
        var found = new List<Component>();

        Type tagType = null;
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            string name = assembly.GetName().Name;
            if (name.IndexOf("HabitatPlatform", StringComparison.OrdinalIgnoreCase) < 0) continue;
            tagType = assembly.GetType("HabitatPlatform.HabitatPlatformTag", false);
            if (tagType != null) break;
        }

        if (tagType != null)
        {
            try
            {
                foreach (UnityEngine.Object obj in Resources.FindObjectsOfTypeAll(tagType))
                {
                    if (obj is Component component)
                    {
                        found.Add(component);
                    }
                }
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Platform tag lookup failed: " + ex.Message);
            }
        }

        if (found.Count == 0)
        {
            foreach (GameObject root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root != null && root.name.StartsWith("HabitatPlatform", StringComparison.OrdinalIgnoreCase))
                {
                    found.Add(root.transform);
                }
            }
        }

        return found;
    }

    private static int Strip(Transform root)
    {
        if (root == null) return 0;

        Transform pad = root.Find("Base/RocketConstructorPlatform");
        if (pad == null || !pad.gameObject.activeSelf) return 0;

        pad.gameObject.SetActive(false);
        return 1;
    }
}
