using System.Linq;
using System.Collections.Generic;

using UnityEngine;

namespace UITweaks.StorageTweaks
{
	internal abstract class StorageContentsListener : MonoBehaviour
	{
		protected record ItemCount(TechType techType, int count)
		{
			public string name => Language.main.Get(techType);
		}

		protected ItemsContainer container { get; private set; }

		protected abstract void onContentsChanged();
		void contentsListener(InventoryItem _) => onContentsChanged();

		protected virtual void Awake()
		{
			container = GetComponent<StorageContainer>()?.container;
			if (container == null)
				return;

			container.onAddItem += contentsListener;
			container.onRemoveItem += contentsListener;
		}

		protected virtual void OnDestroy()
		{
			if (container == null)
				return;

			container.onAddItem -= contentsListener;
			container.onRemoveItem -= contentsListener;
		}

		// get items in container ordered by descending count
		protected List<ItemCount> getItems()
		{
			if (container == null)
				return new List<ItemCount>();

			return container.GetItemTypes().
				Select(techType => new ItemCount(techType, container.GetCount(techType))).
				OrderByDescending(item => item.count).
				ToList();
		}
	}
}
