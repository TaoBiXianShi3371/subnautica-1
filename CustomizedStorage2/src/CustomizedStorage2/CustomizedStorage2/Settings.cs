using Nautilus.Json;

namespace CustomizedStorage2;

internal sealed class Settings : ConfigFile
{
	public int InventoryWidth = 10;

	public int InventoryHeight = 12;

	public int SmallLockerWidth = 8;

	public int SmallLockerHeight = 10;

	public int LockerWidth = 10;

	public int LockerHeight = 12;

	public int EscapePodLockerWidth = 8;

	public int EscapePodLockerHeight = 10;

	public int CyclopsLockerWidth = 6;

	public int CyclopsLockerHeight = 10;

	public int WaterproofLockerWidth = 7;

	public int WaterproofLockerHeight = 7;

	public int CarryAllWidth = 6;

	public int CarryAllHeight = 6;

	public int SeamothStorageWidth = 7;

	public int SeamothStorageHeight = 7;

	public int ExosuitWidth = 9;

	public int ExosuitBaseHeight = 7;

	public int ExosuitHeightPerStorageModule = 4;

	public int BioReactorWidth = 7;

	public int BioReactorHeight = 7;

	public int FiltrationMachineWidth = 6;

	public int FiltrationMachineHeight = 6;

	public int FiltrationMachineMaxSalt = 6;

	public int FiltrationMachineMaxWater = 6;

	// from Advanced Inventory 2
	public int MaxRows = 10;

	public bool EnableScrolling = true;
}
