using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace LaserCutterImprovements;

/// <summary>
/// Accessors for LaserCutter members that are private in the real Assembly-CSharp.
/// Upstream compiled against a publicized assembly and accessed them directly.
/// </summary>
internal static class GameAccess
{
	public static readonly AccessTools.FieldRef<LaserCutter, float> LightIntensity =
		AccessTools.FieldRefAccess<LaserCutter, float>("lightIntensity");

	public static readonly AccessTools.FieldRef<LaserCutter, Color> LightbarColor =
		AccessTools.FieldRefAccess<LaserCutter, Color>("lightbarColor");

	public static readonly AccessTools.FieldRef<LaserCutter, bool> FxIsPlaying =
		AccessTools.FieldRefAccess<LaserCutter, bool>("fxIsPlaying");

	public static readonly AccessTools.FieldRef<LaserCutter, AimIKTarget> PlayerIKTarget =
		AccessTools.FieldRefAccess<LaserCutter, AimIKTarget>("playerIKTarget");

	public static readonly Action<LaserCutter> LaserCut = CreateAction("LaserCut");

	public static readonly Action<LaserCutter> StartLaserCuttingFX = CreateAction("StartLaserCuttingFX");

	private static Action<LaserCutter> CreateAction(string methodName)
	{
		MethodInfo method = AccessTools.Method(typeof(LaserCutter), methodName, Type.EmptyTypes);
		if (method == null)
		{
			return null;
		}

		try
		{
			return AccessTools.MethodDelegate<Action<LaserCutter>>(method, null, false);
		}
		catch (Exception)
		{
			// Fall through to the plain reflection delegate below.
		}

		try
		{
			return (Action<LaserCutter>)Delegate.CreateDelegate(typeof(Action<LaserCutter>), method);
		}
		catch (Exception)
		{
			// Fall through to a cached MethodInfo invocation.
		}

		return delegate(LaserCutter cutter)
		{
			method.Invoke(cutter, null);
		};
	}
}
