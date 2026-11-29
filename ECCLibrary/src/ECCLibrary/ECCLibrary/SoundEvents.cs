using ECCLibrary.Data;

namespace ECCLibrary;

internal static class SoundEvents
{
	public static string GetPickupSoundEvent(ItemSoundsType soundType)
	{
		return soundType switch
		{
			ItemSoundsType.AirBladder => "event:/tools/airbladder/airbladder_pickup", 
			ItemSoundsType.Light => "event:/tools/lights/pick_up", 
			ItemSoundsType.Egg => "event:/loot/pickup_egg", 
			ItemSoundsType.Fins => "event:/loot/pickup_fins", 
			ItemSoundsType.Floater => "event:/loot/floater/floater_pickup", 
			ItemSoundsType.Suit => "event:/loot/pickup_suit", 
			ItemSoundsType.Tank => "event:/loot/pickup_tank", 
			ItemSoundsType.Organic => "event:/loot/pickup_organic", 
			ItemSoundsType.Fish => "event:/loot/pickup_fish", 
			_ => PrivateAccess.TechDataDefaultSoundPickup, 
		};
	}

	public static string GetDropSoundEvent(ItemSoundsType soundType)
	{
		if (soundType != ItemSoundsType.Floater)
		{
			return PrivateAccess.TechDataDefaultSoundDrop;
		}
		return "event:/loot/floater/floater_place";
	}

	public static string GetEatSoundEvent(ItemSoundsType soundType)
	{
		return soundType switch
		{
			ItemSoundsType.Water => "event:/player/drink", 
			ItemSoundsType.FirstAidKit => "event:/player/use_first_aid", 
			ItemSoundsType.StillSuitWater => "event:/player/drink_stillsuit", 
			_ => PrivateAccess.TechDataDefaultSoundUse, 
		};
	}
}
