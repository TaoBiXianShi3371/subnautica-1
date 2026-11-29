using Nautilus.Json;

namespace CustomizedStorage2;

internal sealed class Settings : ConfigFile
{
	public int InventoryWidth = 8;

	public int InventoryHeight = 10;

	public int SmallLockerWidth = 6;

	public int SmallLockerHeight = 8;

	public int LockerWidth = 8;

	public int LockerHeight = 10;

	public int EscapePodLockerWidth = 6;

	public int EscapePodLockerHeight = 8;

	public int CyclopsLockerWidth = 4;

	public int CyclopsLockerHeight = 8;

	public int WaterproofLockerWidth = 5;

	public int WaterproofLockerHeight = 5;

	public int CarryAllWidth = 4;

	public int CarryAllHeight = 4;

	public int SeamothStorageWidth = 5;

	public int SeamothStorageHeight = 5;

	public int ExosuitWidth = 7;

	public int ExosuitBaseHeight = 5;

	public int ExosuitHeightPerStorageModule = 2;

	public int BioReactorWidth = 5;

	public int BioReactorHeight = 5;

	public int FiltrationMachineWidth = 4;

	public int FiltrationMachineHeight = 4;

	public int FiltrationMachineMaxSalt = 4;

	public int FiltrationMachineMaxWater = 4;

	// from Advanced Inventory 2
	public int MaxRows = 8;

	public bool EnableScrolling = true;
}
