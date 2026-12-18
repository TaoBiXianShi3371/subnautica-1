using System;
using System.Reflection;
using HarmonyLib;

namespace PersistentCommands;

/// <summary>
/// The fast-cheat flags on <see cref="NoCostConsoleCommand"/> expose private setters in the real
/// game assembly (the upstream DLL was compiled against a publicized Assembly-CSharp). Resolve
/// each setter once and cache it as a typed delegate.
/// </summary>
internal static class FastCheatAccess
{
	private static readonly Action<NoCostConsoleCommand, bool> SetFastBuild = CreateSetter("fastBuildCheat");
	private static readonly Action<NoCostConsoleCommand, bool> SetFastGrow = CreateSetter("fastGrowCheat");
	private static readonly Action<NoCostConsoleCommand, bool> SetFastHatch = CreateSetter("fastHatchCheat");
	private static readonly Action<NoCostConsoleCommand, bool> SetFastScan = CreateSetter("fastScanCheat");

	public static void SetFastBuildCheat(NoCostConsoleCommand instance, bool value)
	{
		SetFastBuild?.Invoke(instance, value);
	}

	public static void SetFastGrowCheat(NoCostConsoleCommand instance, bool value)
	{
		SetFastGrow?.Invoke(instance, value);
	}

	public static void SetFastHatchCheat(NoCostConsoleCommand instance, bool value)
	{
		SetFastHatch?.Invoke(instance, value);
	}

	public static void SetFastScanCheat(NoCostConsoleCommand instance, bool value)
	{
		SetFastScan?.Invoke(instance, value);
	}

	private static Action<NoCostConsoleCommand, bool> CreateSetter(string propertyName)
	{
		try
		{
			MethodInfo setter = AccessTools.PropertySetter(typeof(NoCostConsoleCommand), propertyName);
			if (setter == null)
			{
				Main.Log?.LogWarning("Persistent Commands: could not find NoCostConsoleCommand." + propertyName + " setter.");
				return null;
			}
			return (Action<NoCostConsoleCommand, bool>)Delegate.CreateDelegate(typeof(Action<NoCostConsoleCommand, bool>), setter);
		}
		catch (Exception ex)
		{
			Main.Log?.LogWarning("Persistent Commands: could not bind NoCostConsoleCommand." + propertyName + " setter: " + ex.Message);
			return null;
		}
	}
}
