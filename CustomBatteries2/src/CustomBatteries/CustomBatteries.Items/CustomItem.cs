using System.Collections.Generic;
using CustomBatteries.API;
using Nautilus.Assets;

namespace CustomBatteries.Items;

internal class CustomItem : CbCore
{
	public ItemTypes ItemType { get; }

	public CbItem PackItem { get; }

	protected override TechType PrefabType => (TechType)((ItemType != ItemTypes.Battery) ? (base.UsingIonCellSkins ? 4209 : 43) : (base.UsingIonCellSkins ? 4210 : 504));

	protected override EquipmentType ChargerType => (ItemType == ItemTypes.Battery) ? EquipmentType.BatteryCharger : EquipmentType.PowerCellCharger;

	protected override string[] StepsToFabricatorTab => (ItemType == ItemTypes.Battery) ? CbDatabase.BatteryCraftPath : CbDatabase.PowCellCraftPath;

	public CustomItem(CbItem packItem, ItemTypes itemType)
		: base(packItem)
	{
		PackItem = packItem;
		ItemType = itemType;
	}

	protected override void AddToList()
	{
		if (ItemType == ItemTypes.Battery)
		{
			CbDatabase.BatteryItems.Add(this);
		}
		else
		{
			CbDatabase.PowerCellItems.Add(this);
		}
		HashSet<TechType> trackItems = CbDatabase.TrackItems;
		PrefabInfo info = base.Info;
		trackItems.Add(info.TechType);
	}
}
