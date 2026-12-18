using System;
using System.Reflection;
using HarmonyLib;

namespace IndigocoderLib;

public static class Utilities
{
	public static void PatchIfExists(Harmony harmony, string assemblyName, string typeName, string methodName, HarmonyMethod prefix, HarmonyMethod postfix, HarmonyMethod transpiler)
	{
		Type type = FindType(assemblyName, typeName);
		MethodInfo methodInfo = AccessTools.Method(type, methodName, (Type[])null, (Type[])null);
		if (methodInfo != null)
		{
			harmony.Patch((MethodBase)methodInfo, prefix, postfix, transpiler, (HarmonyMethod)null, (HarmonyMethod)null);
			return;
		}
		Console.WriteLine("Was not able to patch " + typeName + "." + methodName + " because it doesn't exist!");
	}

	public static Type FindType(string assemblyName, string typeName)
	{
		Assembly assembly = FindAssembly(assemblyName);
		if (assembly == null)
		{
			return null;
		}
		Type type = assembly.GetType(typeName);
		if (type == null)
		{
			return null;
		}
		return type;
	}

	public static Assembly FindAssembly(string assemblyName)
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			if (assembly.FullName.StartsWith(assemblyName + ","))
			{
				return assembly;
			}
		}
		return null;
	}

	public static string GetNameWithCloneRemoved(string name)
	{
		if (!name.Contains("(Clone)"))
		{
			return name;
		}
		string text = "(Clone)";
		int length = name.Length - text.Length;
		return name.Substring(0, length);
	}
}
