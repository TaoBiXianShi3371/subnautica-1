using UnityEngine;

namespace CustomizedStorage2;

internal static class Localization
{
	private static bool Russian
	{
		get
		{
			if ((Object)(object)Language.main != (Object)null)
			{
				return Language.main.GetCurrentLanguage() == "Russian";
			}
			return false;
		}
	}

	internal static string MaxRows
	{
		get
		{
			if (!Russian)
			{
				return "Maximum Visible Rows";
			}
			return "Максимум видимых строк";
		}
	}

	internal static string EnableScrolling
	{
		get
		{
			if (!Russian)
			{
				return "Enable Scrolling";
			}
			return "Включить прокрутку";
		}
	}

	internal static string MenuTitle
	{
		get
		{
			if (!Russian)
			{
				return "Customized Storage 2";
			}
			return "Настраиваемое хранилище 2";
		}
	}

	internal static string InventoryWidth
	{
		get
		{
			if (!Russian)
			{
				return "Inventory Width";
			}
			return "Ширина инвентаря";
		}
	}

	internal static string InventoryHeight
	{
		get
		{
			if (!Russian)
			{
				return "Inventory Height";
			}
			return "Высота инвентаря";
		}
	}

	internal static string SmallLockerWidth
	{
		get
		{
			if (!Russian)
			{
				return "Small Locker Width";
			}
			return "Ширина маленького шкафчика";
		}
	}

	internal static string SmallLockerHeight
	{
		get
		{
			if (!Russian)
			{
				return "Small Locker Height";
			}
			return "Высота маленького шкафчика";
		}
	}

	internal static string LockerWidth
	{
		get
		{
			if (!Russian)
			{
				return "Locker Width";
			}
			return "Ширина шкафчика";
		}
	}

	internal static string LockerHeight
	{
		get
		{
			if (!Russian)
			{
				return "Locker Height";
			}
			return "Высота шкафчика";
		}
	}

	internal static string EscapePodLockerWidth
	{
		get
		{
			if (!Russian)
			{
				return "Escape Pod Locker Width";
			}
			return "Ширина хранилища спасательной капсулы";
		}
	}

	internal static string EscapePodLockerHeight
	{
		get
		{
			if (!Russian)
			{
				return "Escape Pod Locker Height";
			}
			return "Высота хранилища спасательной капсулы";
		}
	}

	internal static string CyclopsLockerWidth
	{
		get
		{
			if (!Russian)
			{
				return "Cyclops Locker Width";
			}
			return "Ширина шкафчика «Циклопа»";
		}
	}

	internal static string CyclopsLockerHeight
	{
		get
		{
			if (!Russian)
			{
				return "Cyclops Locker Height";
			}
			return "Высота шкафчика «Циклопа»";
		}
	}

	internal static string WaterproofLockerWidth
	{
		get
		{
			if (!Russian)
			{
				return "Waterproof Locker Width";
			}
			return "Ширина водонепроницаемого контейнера";
		}
	}

	internal static string WaterproofLockerHeight
	{
		get
		{
			if (!Russian)
			{
				return "Waterproof Locker Height";
			}
			return "Высота водонепроницаемого контейнера";
		}
	}

	internal static string CarryAllWidth
	{
		get
		{
			if (!Russian)
			{
				return "Carry-All Width";
			}
			return "Ширина сумки Carry-All";
		}
	}

	internal static string CarryAllHeight
	{
		get
		{
			if (!Russian)
			{
				return "Carry-All Height";
			}
			return "Высота сумки Carry-All";
		}
	}

	internal static string SeamothStorageWidth
	{
		get
		{
			if (!Russian)
			{
				return "Seamoth Storage Width";
			}
			return "Ширина хранилища «Мотылька»";
		}
	}

	internal static string SeamothStorageHeight
	{
		get
		{
			if (!Russian)
			{
				return "Seamoth Storage Height";
			}
			return "Высота хранилища «Мотылька»";
		}
	}

	internal static string PrawnStorageWidth
	{
		get
		{
			if (!Russian)
			{
				return "Prawn Suit Storage Width";
			}
			return "Ширина хранилища костюма «КРАБ»";
		}
	}

	internal static string PrawnBaseHeight
	{
		get
		{
			if (!Russian)
			{
				return "Prawn Suit Base Height";
			}
			return "Базовая высота хранилища костюма «КРАБ»";
		}
	}

	internal static string PrawnHeightPerModule
	{
		get
		{
			if (!Russian)
			{
				return "Prawn Suit Height Per Storage Module";
			}
			return "Дополнительная высота за модуль хранилища";
		}
	}

	internal static string BioReactorWidth
	{
		get
		{
			if (!Russian)
			{
				return "Bioreactor Width";
			}
			return "Ширина биореактора";
		}
	}

	internal static string BioReactorHeight
	{
		get
		{
			if (!Russian)
			{
				return "Bioreactor Height";
			}
			return "Высота биореактора";
		}
	}

	internal static string FiltrationMachineWidth
	{
		get
		{
			if (!Russian)
			{
				return "Filtration Machine Width";
			}
			return "Ширина фильтрационной установки";
		}
	}

	internal static string FiltrationMachineHeight
	{
		get
		{
			if (!Russian)
			{
				return "Filtration Machine Height";
			}
			return "Высота фильтрационной установки";
		}
	}

	internal static string MaximumSalt
	{
		get
		{
			if (!Russian)
			{
				return "Maximum Salt";
			}
			return "Максимум соли";
		}
	}

	internal static string MaximumWater
	{
		get
		{
			if (!Russian)
			{
				return "Maximum Water";
			}
			return "Максимум воды";
		}
	}
}
