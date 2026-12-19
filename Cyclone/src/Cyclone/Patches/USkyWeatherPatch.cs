using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Cyclone.Patches;

public static class USkyWeatherPatch
{
	private static bool _modified = false;

	private static bool _collected = false;

	private static Type _uSkyType;

	private static readonly List<FieldInfo> _floatFields = new List<FieldInfo>();

	private static readonly List<PropertyInfo> _floatProps = new List<PropertyInfo>();

	private static readonly List<FieldInfo> _colorFields = new List<FieldInfo>();

	private static readonly List<PropertyInfo> _colorProps = new List<PropertyInfo>();

	private static readonly List<FieldInfo> _vector3Fields = new List<FieldInfo>();

	private static readonly List<FieldInfo> _gradientFields = new List<FieldInfo>();

	private static readonly Dictionary<string, float> _origFloat = new Dictionary<string, float>();

	private static readonly Dictionary<string, Color> _origColor = new Dictionary<string, Color>();

	private static readonly Dictionary<string, Vector3> _origVector3 = new Dictionary<string, Vector3>();

	private static readonly Dictionary<string, Gradient> _origGradient = new Dictionary<string, Gradient>();

	private const BindingFlags FLAGS = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	private const float TARGET_RAYLEIGH = 0f;

	private const float TARGET_EXPOSURE = 0.18f;

	private const float TARGET_MIE = 0f;

	private const float TARGET_SKYCOLORMULT = 0f;

	private const float SKY_FOG_CLEAR = 0.0002f;

	private const float SKY_FOG_STORM = 0.008f;

	private const float TARGET_SUN_COLOR_MULT = 0.05f;

	private const float TARGET_SUN_SIZE = 0.25f;

	private const float TARGET_DIRECT_LIGHT = 0.2f;

	private static readonly Color TARGET_GREY = new Color(0.35f, 0.36f, 0.38f, 1f);

	private static readonly Vector3 TARGET_GREY_VEC = new Vector3(0.55f, 0.55f, 0.55f);

	public static bool TryApply(Harmony harmony)
	{
		_uSkyType = AccessTools.TypeByName("uSkyManager");
		if (_uSkyType == null)
		{
			CyclonePlugin.Log.LogDebug("[uSkyPatch] uSkyManager type not found - sky weather disabled");
			return false;
		}
		string[] obj = new string[4] { "SetVaryingMaterialProperties", "UpdateSky", "LateUpdate", "Update" };
		MethodInfo methodInfo = null;
		string[] array = obj;
		foreach (string text2 in array)
		{
			MethodInfo methodInfo2 = AccessTools.Method(_uSkyType, text2, (Type[])null, (Type[])null);
			if (methodInfo2 != null)
			{
				methodInfo = methodInfo2;
				break;
			}
		}
		if (methodInfo == null)
		{
			CyclonePlugin.Log.LogDebug("[uSkyPatch] No suitable uSkyManager method found");
			return false;
		}
		harmony.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(USkyWeatherPatch), "Postfix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		return true;
	}

	private static void Postfix(object __instance)
	{
		if (__instance == null)
		{
			return;
		}
		WeatherManager instance = WeatherManager.Instance;
		if (instance == (Object)null)
		{
			return;
		}
		if (!_collected)
		{
			_collected = true;
			CollectMembers(__instance.GetType());
		}
		float num = Mathf.Clamp01(instance.CurrentIntensity / 3f);
		if (num < 0.01f)
		{
			if (_modified)
			{
				RestoreOriginals(__instance);
				ClearCache();
				_modified = false;
			}
			return;
		}
		_modified = true;
		foreach (FieldInfo floatField in _floatFields)
		{
			ApplyFloatField(__instance, floatField, num);
		}
		foreach (PropertyInfo floatProp in _floatProps)
		{
			ApplyFloatProp(__instance, floatProp, num);
		}
		foreach (FieldInfo colorField in _colorFields)
		{
			ApplyColorField(__instance, colorField, num);
		}
		foreach (PropertyInfo colorProp in _colorProps)
		{
			ApplyColorProp(__instance, colorProp, num);
		}
		foreach (FieldInfo vector3Field in _vector3Fields)
		{
			ApplyVector3Field(__instance, vector3Field, num);
		}
		foreach (FieldInfo gradientField in _gradientFields)
		{
			ApplyGradientField(__instance, gradientField, num);
		}
	}

	private static void RestoreOriginals(object inst)
	{
		foreach (FieldInfo floatField in _floatFields)
		{
			try
			{
				if (_origFloat.TryGetValue(floatField.Name, out var value))
				{
					floatField.SetValue(inst, value);
				}
			}
			catch
			{
			}
		}
		foreach (PropertyInfo floatProp in _floatProps)
		{
			try
			{
				if (_origFloat.TryGetValue("P_" + floatProp.Name, out var value2))
				{
					floatProp.SetValue(inst, value2);
				}
			}
			catch
			{
			}
		}
		foreach (FieldInfo colorField in _colorFields)
		{
			try
			{
				if (_origColor.TryGetValue(colorField.Name, out var value3))
				{
					colorField.SetValue(inst, value3);
				}
			}
			catch
			{
			}
		}
		foreach (PropertyInfo colorProp in _colorProps)
		{
			try
			{
				if (_origColor.TryGetValue("P_" + colorProp.Name, out var value4))
				{
					colorProp.SetValue(inst, value4);
				}
			}
			catch
			{
			}
		}
		foreach (FieldInfo vector3Field in _vector3Fields)
		{
			try
			{
				if (_origVector3.TryGetValue(vector3Field.Name, out var value5))
				{
					vector3Field.SetValue(inst, value5);
				}
			}
			catch
			{
			}
		}
		foreach (FieldInfo gradientField in _gradientFields)
		{
			try
			{
				if (_origGradient.TryGetValue(gradientField.Name, out var value6))
				{
					gradientField.SetValue(inst, value6);
				}
			}
			catch
			{
			}
		}
	}

	private static void ClearCache()
	{
		if (_origFloat.Count > 0)
		{
			_origFloat.Clear();
		}
		if (_origColor.Count > 0)
		{
			_origColor.Clear();
		}
		if (_origVector3.Count > 0)
		{
			_origVector3.Clear();
		}
		if (_origGradient.Count > 0)
		{
			_origGradient.Clear();
		}
	}

	private static void CollectMembers(Type t)
	{
		FieldInfo[] fields = t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			string ln = fieldInfo.Name.ToLowerInvariant();
			if (fieldInfo.FieldType == typeof(float) && IsKnownFloat(ln))
			{
				_floatFields.Add(fieldInfo);
			}
			else if (fieldInfo.FieldType == typeof(Color) && IsKnownColor(ln))
			{
				_colorFields.Add(fieldInfo);
			}
			else if (fieldInfo.FieldType == typeof(Vector3) && IsKnownVector3(ln))
			{
				_vector3Fields.Add(fieldInfo);
			}
			else if (fieldInfo.FieldType == typeof(Gradient) && IsKnownGradient(ln))
			{
				_gradientFields.Add(fieldInfo);
			}
		}
		PropertyInfo[] properties = t.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (PropertyInfo propertyInfo in properties)
		{
			string ln2 = propertyInfo.Name.ToLowerInvariant();
			if (propertyInfo.PropertyType == typeof(float) && propertyInfo.CanWrite && IsKnownFloat(ln2))
			{
				_floatProps.Add(propertyInfo);
			}
			else if (propertyInfo.PropertyType == typeof(Color) && propertyInfo.CanWrite && IsKnownColor(ln2))
			{
				_colorProps.Add(propertyInfo);
			}
		}
	}

	private static bool IsKnownFloat(string ln)
	{
		if (!ln.Contains("rayleigh") && !ln.Contains("exposure") && !ln.Contains("fogdensity") && !ln.Contains("skybright") && !ln.Contains("skyintens") && !ln.Contains("skymult") && !ln.Contains("brightness") && !ln.Contains("clouddensity") && !ln.Contains("cloudopacity") && !ln.Contains("mie") && !ln.Contains("skycolormultiplier") && !ln.Contains("suncolormultiplier") && !ln.Contains("cloudsattenuation") && !ln.Contains("cloudsscattering") && !ln.Contains("sunsize") && !ln.Contains("directlight") && !ln.Contains("indirectlight") && !ln.Contains("sunbright"))
		{
			return ln.Contains("sunanisotropy");
		}
		return true;
	}

	private static bool IsKnownColor(string ln)
	{
		if (!ln.Contains("skycolor") && !ln.Contains("skytint") && !ln.Contains("skytop") && !ln.Contains("skybottom") && !ln.Contains("skyground") && !ln.Contains("groundcolor") && !ln.Contains("nighthorizon"))
		{
			return ln.Contains("nightzenith");
		}
		return true;
	}

	private static bool IsKnownVector3(string ln)
	{
		if (!ln.Contains("wavelength") && !ln.Contains("skymultiplier"))
		{
			return ln.Contains("bottomtint");
		}
		return true;
	}

	private static bool IsKnownGradient(string ln)
	{
		if (!ln.Contains("meanskycolor") && !ln.Contains("skyfogcolor"))
		{
			return ln.Contains("nightzenithcolor");
		}
		return true;
	}

	private static float GetTargetFor(string ln)
	{
		if (ln.Contains("rayleigh"))
		{
			return 0f;
		}
		if (ln.Contains("exposure"))
		{
			return 0.18f;
		}
		if (ln.Contains("brightness"))
		{
			return 0.18f;
		}
		if (ln.Contains("mie"))
		{
			return 0f;
		}
		if (ln.Contains("skycolormultiplier"))
		{
			return 0f;
		}
		if (ln.Contains("suncolormultiplier"))
		{
			return 0.05f;
		}
		if (ln.Contains("sunsize"))
		{
			return 0.25f;
		}
		if (ln.Contains("directlight"))
		{
			return 0.2f;
		}
		if (ln.Contains("indirectlight"))
		{
			return 0.2f;
		}
		if (ln.Contains("cloudopacity"))
		{
			return 0.95f;
		}
		if (ln.Contains("clouddensity"))
		{
			return 1.5f;
		}
		if (ln.Contains("skybright") || ln.Contains("skyintens") || ln.Contains("skymult"))
		{
			return -2f;
		}
		return -1f;
	}

	private static void ApplyFloatField(object inst, FieldInfo f, float k)
	{
		try
		{
			string text = f.Name.ToLowerInvariant();
			if (!_origFloat.TryGetValue(f.Name, out var value))
			{
				value = (float)f.GetValue(inst);
				_origFloat[f.Name] = value;
			}
			if (text.Contains("fogdensity"))
			{
				float num = Mathf.Lerp(0.0002f, 0.008f, k);
				f.SetValue(inst, num);
				return;
			}
			float num2 = GetTargetFor(text);
			if (num2 < -1f)
			{
				num2 = value * 0.15f;
			}
			if (!(num2 < -0.5f))
			{
				f.SetValue(inst, Mathf.Lerp(value, num2, k));
			}
		}
		catch
		{
		}
	}

	private static void ApplyFloatProp(object inst, PropertyInfo p, float k)
	{
		try
		{
			string text = p.Name.ToLowerInvariant();
			string key = "P_" + p.Name;
			if (!_origFloat.TryGetValue(key, out var value))
			{
				value = (float)p.GetValue(inst);
				_origFloat[key] = value;
			}
			if (text.Contains("fogdensity"))
			{
				float num = Mathf.Lerp(0.0002f, 0.008f, k);
				p.SetValue(inst, num);
				return;
			}
			float num2 = GetTargetFor(text);
			if (num2 < -1f)
			{
				num2 = value * 0.15f;
			}
			if (!(num2 < -0.5f))
			{
				p.SetValue(inst, Mathf.Lerp(value, num2, k));
			}
		}
		catch
		{
		}
	}

	private static void ApplyColorField(object inst, FieldInfo f, float k)
	{
		try
		{
			if (!_origColor.TryGetValue(f.Name, out var value))
			{
				value = (Color)f.GetValue(inst);
				_origColor[f.Name] = value;
			}
			Color val = default(Color);
			val = new Color(TARGET_GREY.r, TARGET_GREY.g, TARGET_GREY.b, value.a);
			f.SetValue(inst, Color.Lerp(value, val, k));
		}
		catch
		{
		}
	}

	private static void ApplyColorProp(object inst, PropertyInfo p, float k)
	{
		try
		{
			string key = "P_" + p.Name;
			if (!_origColor.TryGetValue(key, out var value))
			{
				value = (Color)p.GetValue(inst);
				_origColor[key] = value;
			}
			Color val = default(Color);
			val = new Color(TARGET_GREY.r, TARGET_GREY.g, TARGET_GREY.b, value.a);
			p.SetValue(inst, Color.Lerp(value, val, k));
		}
		catch
		{
		}
	}

	private static void ApplyVector3Field(object inst, FieldInfo f, float k)
	{
		try
		{
			if (!_origVector3.TryGetValue(f.Name, out var value))
			{
				value = (Vector3)f.GetValue(inst);
				_origVector3[f.Name] = value;
			}
			string text = f.Name.ToLowerInvariant();
			Vector3 val = ((!text.Contains("wavelength") && !text.Contains("skymultiplier") && !text.Contains("bottomtint")) ? value : TARGET_GREY_VEC);
			f.SetValue(inst, Vector3.Lerp(value, val, k));
		}
		catch
		{
		}
	}

	private static void ApplyGradientField(object inst, FieldInfo f, float k)
	{
		try
		{
			if (!_origGradient.TryGetValue(f.Name, out var value))
			{
				value = (Gradient)f.GetValue(inst);
				_origGradient[f.Name] = value;
			}
			Gradient val = new Gradient();
			GradientColorKey[] array = (GradientColorKey[])(object)new GradientColorKey[value.colorKeys.Length];
			Color val2 = default(Color);
			for (int i = 0; i < array.Length; i++)
			{
				Color color = value.colorKeys[i].color;
				val2 = new Color(TARGET_GREY.r, TARGET_GREY.g, TARGET_GREY.b);
				array[i] = new GradientColorKey(Color.Lerp(color, val2, k), value.colorKeys[i].time);
			}
			val.SetKeys(array, value.alphaKeys);
			f.SetValue(inst, val);
		}
		catch
		{
		}
	}
}
