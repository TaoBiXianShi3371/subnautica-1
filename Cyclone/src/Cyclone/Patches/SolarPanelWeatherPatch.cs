using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Cyclone.Patches;

public static class SolarPanelWeatherPatch
{
	private static readonly Dictionary<int, float> _savedPowerRate = new Dictionary<int, float>();

	private static FieldInfo _powerRateField;

	public static bool TryApply(Harmony harmony)
	{
		Type type = AccessTools.TypeByName("SolarPanel") ?? AccessTools.TypeByName("UWE.SolarPanel");
		if (type == null)
		{
			CyclonePlugin.Log.LogWarning("[SolarPatch] SolarPanel type not found");
			return false;
		}
		string[] array = new string[4] { "GetRechargeScalar", "GetPowerScalar", "GetEfficiencyScalar", "GetCurrentScalar" };
		foreach (string text in array)
		{
			MethodInfo methodInfo = AccessTools.Method(type, text, (Type[])null, (Type[])null);
			if (methodInfo != null && methodInfo.ReturnType == typeof(float) && methodInfo.GetParameters().Length == 0)
			{
				harmony.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(SolarPanelWeatherPatch), "ScalarPostfix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				return true;
			}
		}
		MethodInfo methodInfo2 = AccessTools.Method(type, "Update", (Type[])null, (Type[])null);
		if (methodInfo2 != null)
		{
			_powerRateField = AccessTools.Field(type, "powerRate");
			harmony.Patch((MethodBase)methodInfo2, new HarmonyMethod(typeof(SolarPanelWeatherPatch), "UpdatePrefix", (Type[])null), new HarmonyMethod(typeof(SolarPanelWeatherPatch), "UpdatePostfix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			return true;
		}
		CyclonePlugin.Log.LogWarning("[SolarPatch] No suitable SolarPanel method found");
		return false;
	}

	public static void ScalarPostfix(ref float __result)
	{
		__result *= GetEfficiency();
	}

	public static void UpdatePrefix(object __instance)
	{
		if (__instance == null)
		{
			return;
		}
		try
		{
			FieldInfo fieldInfo = _powerRateField;
			if (!(fieldInfo == null) && !(fieldInfo.FieldType != typeof(float)))
			{
				int hashCode = __instance.GetHashCode();
				float value = (float)fieldInfo.GetValue(__instance);
				if (!_savedPowerRate.ContainsKey(hashCode))
				{
					_savedPowerRate[hashCode] = value;
				}
				float num = _savedPowerRate[hashCode];
				fieldInfo.SetValue(__instance, num * GetEfficiency());
			}
		}
		catch
		{
		}
	}

	public static void UpdatePostfix(object __instance)
	{
		if (__instance == null)
		{
			return;
		}
		try
		{
			FieldInfo fieldInfo = _powerRateField;
			if (!(fieldInfo == null) && !(fieldInfo.FieldType != typeof(float)))
			{
				int hashCode = __instance.GetHashCode();
				if (_savedPowerRate.TryGetValue(hashCode, out var value))
				{
					fieldInfo.SetValue(__instance, value);
				}
			}
		}
		catch
		{
		}
	}

	private static float GetEfficiency()
	{
		WeatherManager instance = WeatherManager.Instance;
		if (instance == (Object)null)
		{
			return 1f;
		}
		float num = Mathf.Clamp01(instance.CurrentIntensity / 3f);
		float num2 = ((ConfigManager.SunDimFactor != null) ? Mathf.Clamp01(ConfigManager.SunDimFactor.Value) : 0.1f);
		return Mathf.Lerp(1f, num2, num);
	}
}
