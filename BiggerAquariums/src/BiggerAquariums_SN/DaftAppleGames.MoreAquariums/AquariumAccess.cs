using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace DaftAppleGames.MoreAquariums;

/// <summary>
/// Aquarium.FishTrack and Aquarium.GetTrackByItem are private in the real game assembly.
/// Harmony patches and FishManager only need the track GameObject, so reflect once and cache.
/// </summary>
internal static class AquariumAccess
{
	private static readonly Type FishTrackType = AccessTools.Inner(typeof(Aquarium), "FishTrack");

	private static readonly MethodInfo GetTrackByItemMethod =
		AccessTools.Method(typeof(Aquarium), "GetTrackByItem", new[] { typeof(GameObject) });

	private static readonly FieldInfo TrackField =
		FishTrackType != null ? AccessTools.Field(FishTrackType, "track") : null;

	private static readonly MethodInfo SubscribeMethod =
		AccessTools.Method(typeof(Aquarium), "Subscribe", new[] { typeof(bool) });

	public static object GetTrackByItem(Aquarium aquarium, GameObject item)
	{
		if (aquarium == null || item == null || GetTrackByItemMethod == null)
		{
			return null;
		}
		return GetTrackByItemMethod.Invoke(aquarium, new object[] { item });
	}

	public static void Subscribe(Aquarium aquarium, bool state)
	{
		if (aquarium != null && SubscribeMethod != null)
		{
			SubscribeMethod.Invoke(aquarium, new object[] { state });
		}
	}

	public static GameObject GetTrack(object fishTrack)
	{
		if (fishTrack == null || TrackField == null)
		{
			return null;
		}
		return TrackField.GetValue(fishTrack) as GameObject;
	}
}
