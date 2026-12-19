using System;
using System.Reflection;
using HarmonyLib;

namespace TimeControlSuit;

/// <summary>
/// StasisSphere keeps radius, time and fieldEnergy private and enables/cancels its field through
/// private methods. The upstream binary was built against a publicized Assembly-CSharp and touched
/// them directly; the real game assembly needs cached reflection instead.
/// </summary>
internal static class SphereAccess
{
	private static readonly FieldInfo RadiusField = AccessTools.Field(typeof(StasisSphere), "radius");

	private static readonly FieldInfo TimeField = AccessTools.Field(typeof(StasisSphere), "time");

	private static readonly FieldInfo FieldEnergyField = AccessTools.Field(typeof(StasisSphere), "fieldEnergy");

	private static readonly MethodInfo EnableFieldMethod = AccessTools.Method(typeof(StasisSphere), "EnableField");

	private static readonly MethodInfo CancelAllMethod = AccessTools.Method(typeof(StasisSphere), "CancelAll");

	private static bool warned;

	public static void Enable(StasisSphere sphere, float radius, float time)
	{
		if (sphere == null)
		{
			return;
		}

		if (RadiusField == null || TimeField == null || FieldEnergyField == null || EnableFieldMethod == null)
		{
			if (!warned)
			{
				warned = true;
				QMod.logger?.LogError("StasisSphere internals changed; the Time Suit field cannot be enabled.");
			}
			return;
		}

		try
		{
			RadiusField.SetValue(sphere, radius);
			TimeField.SetValue(sphere, time);
			FieldEnergyField.SetValue(sphere, 1f);
			EnableFieldMethod.Invoke(sphere, null);
		}
		catch (Exception ex)
		{
			QMod.logger?.LogWarning("Could not enable the Time Suit field: " + ex.Message);
		}
	}

	public static void Cancel(StasisSphere sphere)
	{
		if (sphere == null || CancelAllMethod == null)
		{
			return;
		}

		try
		{
			CancelAllMethod.Invoke(sphere, null);
		}
		catch (Exception ex)
		{
			QMod.logger?.LogWarning("Could not cancel the Time Suit field: " + ex.Message);
		}
	}
}
