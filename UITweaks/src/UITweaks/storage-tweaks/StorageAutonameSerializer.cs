using System.Collections.Generic;

using UnityEngine;

namespace UITweaks.StorageTweaks
{
	using Common;
	using Common.GameSerialization;

	internal partial class StorageAutoname
	{
		class Serializer : MonoBehaviour
		{
			const string saveName = "storage-autoname";

			class SaveData
			{
				public HashSet<string> storages;
			}

			static GameObject go;

			SaveLoadHelper helper;

			public static void init()
			{
				go ??= UnityHelper.createPersistentGameObject<Serializer>("UITweaks.Serializer");
			}

			void Awake()
			{
				helper = new SaveLoadHelper(onLoad, onSave);
			}

			void Update()
			{
				helper?.update();
			}

			void onLoad()
			{
				var data = SaveLoad.load<SaveData>(saveName);
				managedStorages = data?.storages ?? new();
			}

			void onSave()
			{
				managedStorages.RemoveWhere(id => !UniqueIdentifier.TryGetIdentifier(id, out _));
				SaveLoad.save(saveName, new SaveData { storages = managedStorages });
			}
		}
	}
}
