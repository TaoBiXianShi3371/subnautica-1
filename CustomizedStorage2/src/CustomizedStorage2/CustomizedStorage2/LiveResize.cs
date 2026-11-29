using UnityEngine;
using Object = UnityEngine.Object;

namespace CustomizedStorage2;

internal static class LiveResize
{
	internal static void Apply(string setting)
	{
		if (setting == null)
		{
			return;
		}
		switch (setting.Length)
		{
		default:
			return;
		case 14:
		{
			char c = setting[0];
			if (c != 'C')
			{
				if (c != 'I' || !(setting == "InventoryWidth"))
				{
					return;
				}
				goto IL_02d2;
			}
			if (!(setting == "CarryAllHeight"))
			{
				return;
			}
			goto IL_02d8;
		}
		case 15:
		{
			char c = setting[0];
			if (c != 'B')
			{
				if (c != 'I' || !(setting == "InventoryHeight"))
				{
					return;
				}
				goto IL_02d2;
			}
			if (!(setting == "BioReactorWidth"))
			{
				return;
			}
			goto IL_02ea;
		}
		case 16:
		{
			char c = setting[0];
			if (c != 'B')
			{
				if (c != 'S' || !(setting == "SmallLockerWidth"))
				{
					return;
				}
				goto IL_02d8;
			}
			if (!(setting == "BioReactorHeight"))
			{
				return;
			}
			goto IL_02ea;
		}
		case 17:
		{
			char c = setting[0];
			if (c != 'E')
			{
				if (c != 'S' || !(setting == "SmallLockerHeight"))
				{
					return;
				}
				goto IL_02d8;
			}
			if (!(setting == "ExosuitBaseHeight"))
			{
				return;
			}
			goto IL_02de;
		}
		case 12:
		{
			char c = setting[0];
			if (c != 'E')
			{
				if (c != 'L' || !(setting == "LockerHeight"))
				{
					return;
				}
				goto IL_02d8;
			}
			if (!(setting == "ExosuitWidth"))
			{
				return;
			}
			goto IL_02de;
		}
		case 20:
		{
			char c = setting[0];
			if (c != 'E')
			{
				if (c != 'S' || !(setting == "SeamothStorageHeight"))
				{
					return;
				}
				goto IL_02e4;
			}
			if (!(setting == "EscapePodLockerWidth"))
			{
				return;
			}
			goto IL_02d8;
		}
		case 21:
			switch (setting[0])
			{
			default:
				return;
			case 'E':
				if (!(setting == "EscapePodLockerHeight"))
				{
					return;
				}
				break;
			case 'W':
				if (!(setting == "WaterproofLockerWidth"))
				{
					return;
				}
				break;
			}
			goto IL_02d8;
		case 19:
		{
			char c = setting[0];
			if (c != 'C')
			{
				if (c != 'S' || !(setting == "SeamothStorageWidth"))
				{
					return;
				}
				goto IL_02e4;
			}
			if (!(setting == "CyclopsLockerHeight"))
			{
				return;
			}
			goto IL_02d8;
		}
		case 22:
		{
			char c = setting[0];
			if (c != 'F')
			{
				if (c != 'W' || !(setting == "WaterproofLockerHeight"))
				{
					return;
				}
				goto IL_02d8;
			}
			if (!(setting == "FiltrationMachineWidth"))
			{
				return;
			}
			break;
		}
		case 11:
			if (!(setting == "LockerWidth"))
			{
				return;
			}
			goto IL_02d8;
		case 18:
			if (!(setting == "CyclopsLockerWidth"))
			{
				return;
			}
			goto IL_02d8;
		case 13:
			if (!(setting == "CarryAllWidth"))
			{
				return;
			}
			goto IL_02d8;
		case 29:
			if (!(setting == "ExosuitHeightPerStorageModule"))
			{
				return;
			}
			goto IL_02de;
		case 23:
			if (!(setting == "FiltrationMachineHeight"))
			{
				return;
			}
			break;
		case 24:
			if (!(setting == "FiltrationMachineMaxSalt"))
			{
				return;
			}
			break;
		case 25:
			if (!(setting == "FiltrationMachineMaxWater"))
			{
				return;
			}
			break;
		case 26:
		case 27:
		case 28:
			return;
			IL_02ea:
			ResizeBioReactors();
			return;
			IL_02d8:
			ResizeStorageContainers();
			return;
			IL_02d2:
			ResizeInventory();
			return;
			IL_02de:
			ResizePrawns();
			return;
			IL_02e4:
			ResizeSeamoths();
			return;
		}
		ResizeFiltrationMachines();
	}

	private static void ResizeInventory()
	{
		if ((Object)(object)Inventory.main != (Object)null)
		{
			StorageSizing.ApplyInventory(Inventory.main);
		}
	}

	private static void ResizeStorageContainers()
	{
		StorageContainer[] array = Object.FindObjectsOfType<StorageContainer>();
		for (int i = 0; i < array.Length; i++)
		{
			StorageSizing.ApplyStorageContainer(array[i]);
		}
	}

	private static void ResizePrawns()
	{
		Exosuit[] array = Object.FindObjectsOfType<Exosuit>();
		for (int i = 0; i < array.Length; i++)
		{
			StorageSizing.ApplyExosuit(array[i]);
		}
	}

	private static void ResizeSeamoths()
	{
		SeamothStorageContainer[] array = Object.FindObjectsOfType<SeamothStorageContainer>();
		for (int i = 0; i < array.Length; i++)
		{
			StorageSizing.ApplySeamoth(array[i]);
		}
	}

	private static void ResizeBioReactors()
	{
		BaseBioReactor[] array = Object.FindObjectsOfType<BaseBioReactor>();
		for (int i = 0; i < array.Length; i++)
		{
			StorageSizing.ApplyBioReactor(array[i]);
		}
	}

	private static void ResizeFiltrationMachines()
	{
		FiltrationMachine[] array = Object.FindObjectsOfType<FiltrationMachine>();
		for (int i = 0; i < array.Length; i++)
		{
			StorageSizing.ApplyFiltration(array[i]);
		}
	}
}
