using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Cyclone.Patches;

public static class InputBlocker
{
	public static bool Applied { get; private set; }

	public static void Apply(Harmony harmony)
	{
		if (Applied)
		{
			return;
		}
		PatchKey(harmony, "GetKey");
		PatchKey(harmony, "GetKeyDown");
		PatchKey(harmony, "GetKeyUp");
		PatchAxis(harmony, "GetAxis");
		PatchAxis(harmony, "GetAxisRaw");
		PatchMouse(harmony, "GetMouseButton");
		PatchMouse(harmony, "GetMouseButtonDown");
		PatchMouse(harmony, "GetMouseButtonUp");
		PatchButton(harmony, "GetButton");
		PatchButton(harmony, "GetButtonDown");
		PatchButton(harmony, "GetButtonUp");
		Applied = true;
	}

	private static int PatchKey(Harmony h, string name)
	{
		MethodInfo methodInfo = AccessTools.Method(typeof(Input), name, new Type[1] { typeof(KeyCode) }, (Type[])null);
		if (methodInfo == null)
		{
			return 0;
		}
		h.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(InputBlocker), "KeyPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		return 1;
	}

	private static int PatchAxis(Harmony h, string name)
	{
		MethodInfo methodInfo = AccessTools.Method(typeof(Input), name, new Type[1] { typeof(string) }, (Type[])null);
		if (methodInfo == null)
		{
			return 0;
		}
		h.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(InputBlocker), "AxisPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		return 1;
	}

	private static int PatchMouse(Harmony h, string name)
	{
		MethodInfo methodInfo = AccessTools.Method(typeof(Input), name, new Type[1] { typeof(int) }, (Type[])null);
		if (methodInfo == null)
		{
			return 0;
		}
		h.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(InputBlocker), "MousePrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		return 1;
	}

	private static int PatchButton(Harmony h, string name)
	{
		MethodInfo methodInfo = AccessTools.Method(typeof(Input), name, new Type[1] { typeof(string) }, (Type[])null);
		if (methodInfo == null)
		{
			return 0;
		}
		h.Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(InputBlocker), "ButtonPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		return 1;
	}

	public static bool KeyPrefix(KeyCode key, ref bool __result)
	{
		if (MenuOpen())
		{
			if ((int)key == 127)
			{
				return true;
			}
			__result = false;
			return false;
		}
		return true;
	}

	public static bool AxisPrefix(string axisName, ref float __result)
	{
		if (MenuOpen())
		{
			if (axisName == "Mouse ScrollWheel")
			{
				return true;
			}
			__result = 0f;
			return false;
		}
		return true;
	}

	public static bool MousePrefix(ref bool __result)
	{
		if (MenuOpen())
		{
			__result = false;
			return false;
		}
		return true;
	}

	public static bool ButtonPrefix(string buttonName, ref bool __result)
	{
		if (MenuOpen())
		{
			__result = false;
			return false;
		}
		return true;
	}

	private static bool MenuOpen()
	{
		ConfigManager instance = ConfigManager.Instance;
		if (instance != (Object)null)
		{
			return instance.IsOpen;
		}
		return false;
	}
}
