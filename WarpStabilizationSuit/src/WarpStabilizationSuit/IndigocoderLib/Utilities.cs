using System;
using System.Reflection;
using HarmonyLib;

namespace IndigocoderLib;

public static class Utilities
{
	public static void PatchIfExists(Harmony harmony, string assemblyName, string typeName, string methodName, HarmonyMethod prefix, HarmonyMethod postfix, HarmonyMethod transpiler)
	{
		Type type = FindType(assemblyName, typeName);
		if (type == null)
		{
			return;
		}
		MethodInfo methodInfo = AccessTools.Method(type, methodName);
		if (methodInfo != null)
		{
			harmony.Patch(methodInfo, prefix, postfix, transpiler, null, null);
		}
	}

	public static Type FindType(string assemblyName, string typeName)
	{
		Assembly assembly = FindAssembly(assemblyName);
		if (assembly == null)
		{
			return null;
		}
		return assembly.GetType(typeName);
	}

	public static Assembly FindAssembly(string assemblyName)
	{
		foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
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
		const string cloneSuffix = "(Clone)";
		if (name == null || !name.Contains(cloneSuffix))
		{
			return name;
		}
		return name.Substring(0, name.Length - cloneSuffix.Length);
	}
}
