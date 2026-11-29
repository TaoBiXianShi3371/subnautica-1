using Nautilus.Json;

namespace CustomizedStorage2;

internal sealed class Settings : ConfigFile
{
	public int InventoryWidth = 8;

	public int InventoryHeight = 12;

	public int SmallLockerWidth = 6;

	public int SmallLockerHeight = 10;

	public int LockerWidth = 8;

	public int LockerHeight = 12;

	public int EscapePodLockerWidth = 6;

	public int EscapePodLockerHeight = 10;

	public int CyclopsLockerWidth = 4;

	public int CyclopsLockerHeight = 10;

	public int WaterproofLockerWidth = 5;

	public int WaterproofLockerHeight = 7;

	public int CarryAllWidth = 4;

	public int CarryAllHeight = 6;

	public int SeamothStorageWidth = 5;

	public int SeamothStorageHeight = 7;

	public int ExosuitWidth = 7;

	public int ExosuitBaseHeight = 7;

	public int ExosuitHeightPerStorageModule = 2;

	public int BioReactorWidth = 5;

	public int BioReactorHeight = 7;

	public int FiltrationMachineWidth = 4;

	public int FiltrationMachineHeight = 6;

	public int FiltrationMachineMaxSalt = 4;

	public int FiltrationMachineMaxWater = 4;

	// from Advanced Inventory 2
	public int MaxRows = 10;

	public bool EnableScrolling = true;
}
