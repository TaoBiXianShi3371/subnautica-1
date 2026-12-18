using System;
using HarmonyLib;

namespace VanillaExpandedLoreFriendly;

/// <summary>
/// Cached accessors for members that upstream reached through publicized game assemblies.
/// </summary>
internal static class GameAccess
{
	private static readonly Action<MainCameraControl> UpdateCamShakeDelegate =
		(Action<MainCameraControl>)Delegate.CreateDelegate(
			typeof(Action<MainCameraControl>),
			AccessTools.Method(typeof(MainCameraControl), "UpdateCamShake"));

	private static readonly AccessTools.FieldRef<PowerRelay, Constructable> PowerRelayConstructable =
		AccessTools.FieldRefAccess<PowerRelay, Constructable>("constructable");

	private static readonly AccessTools.FieldRef<PowerRelay, bool> PowerRelayLastCanConnect =
		AccessTools.FieldRefAccess<PowerRelay, bool>("lastCanConnect");

	public static void UpdateCamShake(MainCameraControl controller)
	{
		if (UpdateCamShakeDelegate != null && controller != null)
		{
			UpdateCamShakeDelegate(controller);
		}
	}

	public static void SetPowerRelayConstructable(PowerRelay relay, Constructable constructable)
	{
		if (PowerRelayConstructable != null && relay != null)
		{
			PowerRelayConstructable(relay) = constructable;
		}
	}

	public static void SetPowerRelayLastCanConnect(PowerRelay relay, bool value)
	{
		if (PowerRelayLastCanConnect != null && relay != null)
		{
			PowerRelayLastCanConnect(relay) = value;
		}
	}
}
