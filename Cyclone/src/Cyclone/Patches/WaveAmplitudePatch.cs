using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Cyclone.Patches;

public static class WaveAmplitudePatch
{
	public static bool TryApply(Harmony harmony)
	{
		MethodInfo methodInfo = AccessTools.Method(typeof(WaterSurface), "GetHeight", new Type[1] { typeof(Vector3) }, (Type[])null);
		if (methodInfo == null)
		{
			CyclonePlugin.Log.LogDebug("[WavePatch] WaterSurface.GetHeight(Vector3) not found - waves won't be amplified");
			return false;
		}
		HarmonyMethod val = new HarmonyMethod(typeof(WaveAmplitudePatch), "Postfix", (Type[])null);
		harmony.Patch((MethodBase)methodInfo, (HarmonyMethod)null, val, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		return true;
	}

	public static void Postfix(Vector3 worldPos, ref float __result)
	{
		WeatherManager instance = WeatherManager.Instance;
		if (!(instance == (Object)null) && instance.TodayWeather == WeatherState.Storm)
		{
			float value = ConfigManager.WaveAmplitude.Value;
			__result *= value;
		}
	}
}
