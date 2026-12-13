using System;
using UnityEngine;
using VehicleFramework.Extensions;

namespace StealthModule;

public class StealthModule : MonoBehaviour
{
    public StealthQuality quality = StealthQuality.None;

    private static StealthQuality GetQuality(string name)
    {
        if (name.Contains("StealthModule1"))
        {
            return StealthQuality.Low;
        }
        if (name.Contains("StealthModule2"))
        {
            return StealthQuality.Medium;
        }
        if (name.Contains("StealthModule3"))
        {
            return StealthQuality.High;
        }
        if (name.Contains("StealthModule4"))
        {
            return StealthQuality.Higher;
        }
        if (name.Contains("StealthModule5"))
        {
            return StealthQuality.Highest;
        }
        return StealthQuality.None;
    }

    public void UpdateQuality()
    {
        StealthQuality val = StealthQuality.None;
        if (gameObject.GetComponent<Vehicle>() != null)
        {
            foreach (string currentUpgrade in gameObject.GetComponent<Vehicle>().GetCurrentUpgrades())
            {
                val = (StealthQuality)Math.Max((int)val, (int)GetQuality(currentUpgrade));
            }
        }
        else if (gameObject.GetComponent<SubRoot>() != null)
        {
            foreach (string currentUpgrade2 in gameObject.GetComponent<SubRoot>().GetCurrentUpgrades())
            {
                val = (StealthQuality)Math.Max((int)val, (int)GetQuality(currentUpgrade2));
            }
        }
        quality = val;
    }

    internal static float GetMaxRange(StealthQuality thisVehicleSQ)
    {
        return thisVehicleSQ switch
        {
            StealthQuality.None => float.MaxValue,
            StealthQuality.Low => 80f,
            StealthQuality.Medium => 60f,
            StealthQuality.High => 40f,
            StealthQuality.Higher => 20f,
            StealthQuality.Highest => 3f,
            StealthQuality.Debug => float.MinValue,
            _ => float.MaxValue,
        };
    }
}
