using System.Collections;
using System.Collections.Generic;
using UWE;
using UnityEngine;

namespace DaftAppleGames.MoreAquariums;

public class BaseAquariumInventory : MonoBehaviour
{
	private StorageContainer storageContainer;

	internal void Initialize(StorageContainer targetStorageContainer)
	{
		storageContainer = targetStorageContainer;
		this.StartCoroutine(RestoreInventory());
	}

	private void OnDestroy()
	{
		if ((storageContainer != null) && storageContainer.container != null)
		{
			BaseAquariumPersistence.CaptureInventory(this);
		}
	}

	internal List<BaseAquariumStoredItem> CaptureInventory()
	{
		List<BaseAquariumStoredItem> list = new List<BaseAquariumStoredItem>();
		if (!(storageContainer != null) || storageContainer.container == null)
		{
			return list;
		}
		foreach (InventoryItem item in (IEnumerable<InventoryItem>)storageContainer.container)
		{
			if (item != null && (item.item != null))
			{
				string classIdForTechType = CraftData.GetClassIdForTechType(item.item.GetTechType());
				if (!string.IsNullOrEmpty(classIdForTechType))
				{
					list.Add(new BaseAquariumStoredItem(classIdForTechType));
				}
			}
		}
		return list;
	}

	private IEnumerator RestoreInventory()
	{
		BaseAquariumLocation location = BaseAquariumPersistence.GetLocation(this.transform.position);
		if (location == null || location.StoredItems == null || location.StoredItems.Count == 0)
		{
			yield break;
		}
		int restoredCount = 0;
		GameObject val = default(GameObject);
		foreach (BaseAquariumStoredItem storedItem in location.StoredItems)
		{
			if (storedItem == null || string.IsNullOrEmpty(storedItem.ClassId))
			{
				continue;
			}
			IPrefabRequest request = PrefabDatabase.GetPrefabAsync(storedItem.ClassId);
			yield return request;
			if (request == null || !request.TryGetPrefab(out val) || val == null)
			{
				MoreAquariumsPlugin.ModDebugLog.LogError("Could not restore aquarium item '" + storedItem.ClassId + "'.");
				continue;
			}
			GameObject val2 = Object.Instantiate<GameObject>(val);
			Pickupable component = val2.GetComponent<Pickupable>();
			if (!(component != null))
			{
				MoreAquariumsPlugin.ModDebugLog.LogError("Restored aquarium item '" + storedItem.ClassId + "' is not pickupable.");
				Object.Destroy(val2);
				continue;
			}
			component.Pickup(false);
			if (storageContainer.container.AddItem(component) == null)
			{
				MoreAquariumsPlugin.ModDebugLog.LogError("Could not add restored aquarium item '" + storedItem.ClassId + "'.");
				Object.Destroy(val2);
			}
			else
			{
				restoredCount++;
			}
		}
	}
}
