using UnityEngine;
using Object = UnityEngine.Object;

namespace CustomizedStorage2;

internal static class StorageSizing
{
	internal static void ApplyInventory(Inventory inventory)
	{
		if (inventory?.container != null)
		{
			inventory.container.Resize(Plugin.Settings.InventoryWidth, Plugin.Settings.InventoryHeight);
		}
	}

	internal static void ApplyBioReactor(BaseBioReactor reactor)
	{
		if (reactor != null && StorageAccess.BioReactorContainer(reactor) != null)
		{
			StorageAccess.BioReactorContainer(reactor).Resize(Plugin.Settings.BioReactorWidth, Plugin.Settings.BioReactorHeight);
		}
	}

	internal static void ApplyExosuit(Exosuit exosuit)
	{
		if (!((Object)(object)exosuit?.storageContainer == (Object)null) && ((Vehicle)exosuit).modules != null)
		{
			int count = ((Vehicle)exosuit).modules.GetCount((TechType)2103);
			int num = Plugin.Settings.ExosuitBaseHeight + Plugin.Settings.ExosuitHeightPerStorageModule * count;
			exosuit.storageContainer.Resize(Plugin.Settings.ExosuitWidth, num);
		}
	}

	internal static void ApplyFiltration(FiltrationMachine machine)
	{
		if (!((Object)(object)machine?.storageContainer == (Object)null))
		{
			machine.maxSalt = Plugin.Settings.FiltrationMachineMaxSalt;
			machine.maxWater = Plugin.Settings.FiltrationMachineMaxWater;
			machine.storageContainer.Resize(Plugin.Settings.FiltrationMachineWidth, Plugin.Settings.FiltrationMachineHeight);
		}
	}

	internal static void ApplySeamoth(SeamothStorageContainer storage)
	{
		if (!((Object)(object)storage == (Object)null))
		{
			storage.width = Plugin.Settings.SeamothStorageWidth;
			storage.height = Plugin.Settings.SeamothStorageHeight;
		}
	}

	internal static void ApplyStorageContainer(StorageContainer storage)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Invalid comparison between Unknown and I4
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Invalid comparison between Unknown and I4
		if ((Object)(object)storage == (Object)null)
		{
			return;
		}
		if (IsCyclopsLocker(storage))
		{
			storage.Resize(Plugin.Settings.CyclopsLockerWidth, Plugin.Settings.CyclopsLockerHeight);
			return;
		}
		TechType techType = CraftData.GetTechType(((Component)storage).gameObject);
		if ((int)techType <= 759)
		{
			if ((int)techType != 511)
			{
				if ((int)techType == 759)
				{
					storage.Resize(Plugin.Settings.WaterproofLockerWidth, Plugin.Settings.WaterproofLockerHeight);
				}
			}
			else
			{
				storage.Resize(Plugin.Settings.EscapePodLockerWidth, Plugin.Settings.EscapePodLockerHeight);
			}
		}
		else if ((int)techType != 1504)
		{
			if ((int)techType != 1524)
			{
				if ((int)techType == 1807)
				{
					storage.Resize(Plugin.Settings.CarryAllWidth, Plugin.Settings.CarryAllHeight);
				}
			}
			else
			{
				storage.Resize(Plugin.Settings.SmallLockerWidth, Plugin.Settings.SmallLockerHeight);
			}
		}
		else
		{
			storage.Resize(Plugin.Settings.LockerWidth, Plugin.Settings.LockerHeight);
		}
	}

	internal static void ApplyLoadedStorageContainers()
	{
		StorageContainer[] array = Object.FindObjectsOfType<StorageContainer>();
		for (int i = 0; i < array.Length; i++)
		{
			ApplyStorageContainer(array[i]);
		}
	}

	internal static void ApplyLoadedExosuits()
	{
		Exosuit[] array = Object.FindObjectsOfType<Exosuit>();
		for (int i = 0; i < array.Length; i++)
		{
			ApplyExosuit(array[i]);
		}
	}

	internal static void ApplyLoadedBioReactors()
	{
		BaseBioReactor[] array = Object.FindObjectsOfType<BaseBioReactor>();
		for (int i = 0; i < array.Length; i++)
		{
			ApplyBioReactor(array[i]);
		}
	}

	internal static void ApplyLoadedFiltrationMachines()
	{
		FiltrationMachine[] array = Object.FindObjectsOfType<FiltrationMachine>();
		for (int i = 0; i < array.Length; i++)
		{
			ApplyFiltration(array[i]);
		}
	}

	private static bool IsCyclopsLocker(StorageContainer storage)
	{
		Transform val = ((Component)storage).transform;
		while ((Object)(object)val != (Object)null)
		{
			if (((Object)val).name.StartsWith("submarine_locker_01_"))
			{
				return true;
			}
			val = val.parent;
		}
		return false;
	}
}
