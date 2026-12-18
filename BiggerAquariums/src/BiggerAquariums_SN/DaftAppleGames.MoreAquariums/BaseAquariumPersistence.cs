using System;
using System.Collections.Generic;
using Nautilus.Handlers;
using Nautilus.Json;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.MoreAquariums;

internal static class BaseAquariumPersistence
{
	private const float PositionToleranceSqr = 0.25f;

	private static readonly List<BaseAquariumLocation> Locations = new List<BaseAquariumLocation>();

	internal static void Initialize()
	{
		BaseAquariumSaveData baseAquariumSaveData = SaveDataHandler.RegisterSaveDataCache<BaseAquariumSaveData>();
		baseAquariumSaveData.OnStartedSaving = (EventHandler<JsonFileEventArgs>)Delegate.Combine(baseAquariumSaveData.OnStartedSaving, (EventHandler<JsonFileEventArgs>)delegate(object sender, JsonFileEventArgs eventArgs)
		{
			if (eventArgs.Instance is BaseAquariumSaveData baseAquariumSaveData3)
			{
				CaptureInventories();
				baseAquariumSaveData3.Locations = new List<BaseAquariumLocation>(Locations);
			}
		});
		baseAquariumSaveData.OnFinishedLoading = (EventHandler<JsonFileEventArgs>)Delegate.Combine(baseAquariumSaveData.OnFinishedLoading, (EventHandler<JsonFileEventArgs>)delegate(object sender, JsonFileEventArgs eventArgs)
		{
			BaseAquariumSaveData baseAquariumSaveData2 = eventArgs.Instance as BaseAquariumSaveData;
			Locations.Clear();
			if (baseAquariumSaveData2?.Locations != null)
			{
				Locations.AddRange(baseAquariumSaveData2.Locations);
			}
		});
	}

	internal static void AddLocation(Vector3 position)
	{
		if (!ContainsLocation(position))
		{
			Locations.Add(new BaseAquariumLocation(position));
		}
	}

	internal static bool ContainsLocation(Vector3 position)
	{
		return GetLocation(position) != null;
	}

	internal static BaseAquariumLocation GetLocation(Vector3 position)
	{
		foreach (BaseAquariumLocation location in Locations)
		{
			Vector3 val = location.ToVector3() - position;
			if (val.sqrMagnitude <= 0.25f)
			{
				return location;
			}
		}
		return null;
	}

	private static void CaptureInventories()
	{
		BaseAquariumInventory[] array = Object.FindObjectsOfType<BaseAquariumInventory>();
		for (int i = 0; i < array.Length; i++)
		{
			CaptureInventory(array[i]);
		}
	}

	internal static void CaptureInventory(BaseAquariumInventory inventory)
	{
		if ((inventory != null))
		{
			BaseAquariumLocation location = GetLocation(inventory.transform.position);
			if (location != null)
			{
				location.StoredItems = inventory.CaptureInventory();
			}
		}
	}

	internal static void RemoveLocation(Vector3 position)
	{
		for (int num = Locations.Count - 1; num >= 0; num--)
		{
			Vector3 val = Locations[num].ToVector3() - position;
			if (val.sqrMagnitude <= 0.25f)
			{
				Locations.RemoveAt(num);
			}
		}
	}
}
