namespace CustomInventoryColors;

internal static class BackgroundDataManager
{
	public static BackgroundData[] BackgroundsDatas = new BackgroundData[17]
	{
		new BackgroundData(new BackgroundType(CraftData.BackgroundType.Normal), "Normal"),
		new BackgroundData(new BackgroundType(CraftData.BackgroundType.Blueprint), "Blueprint"),
		new BackgroundData(new BackgroundType(CraftData.BackgroundType.PlantWater), "PlantWater"),
		new BackgroundData(new BackgroundType(CraftData.BackgroundType.PlantWaterSeed), "PlantWater"),
		new BackgroundData(new BackgroundType(CraftData.BackgroundType.PlantAir), "PlantAir"),
		new BackgroundData(new BackgroundType(CraftData.BackgroundType.PlantAirSeed), "PlantAir"),
		new BackgroundData(new BackgroundType(CraftData.BackgroundType.ExosuitArm), "ExosuitArm"),
		new BackgroundData(new BackgroundType("Creatures"), "Normal"),
		new BackgroundData(new BackgroundType("Precursor"), "Normal"),
		new BackgroundData(new BackgroundType("Tools"), "Normal"),
		new BackgroundData(new BackgroundType("Equipment"), "Normal"),
		new BackgroundData(new BackgroundType("Upgrade Modules"), "Normal"),
		new BackgroundData(new BackgroundType("Vehicles"), "Normal"),
		new BackgroundData(new BackgroundType("Buildable"), "Normal"),
		new BackgroundData(new BackgroundType("Machines"), "Normal"),
		new BackgroundData(new BackgroundType("Food"), "Normal"),
		new BackgroundData(new BackgroundType("Drinks"), "Normal")
	};

	public static BackgroundData GetDefaultBackgroundData()
	{
		return BackgroundsDatas[0];
	}

	public static BackgroundData GetBackgroundData(BackgroundType backgroundType)
	{
		BackgroundData[] backgroundsDatas = BackgroundsDatas;
		foreach (BackgroundData backgroundData in backgroundsDatas)
		{
			if (backgroundData.BackgroundType.Equals(backgroundType))
			{
				return backgroundData;
			}
		}
		return null;
	}

	public static void RefreshAll()
	{
		BackgroundData[] backgroundsDatas = BackgroundsDatas;
		foreach (BackgroundData backgroundData in backgroundsDatas)
		{
			backgroundData.RefreshDefaultSprite();
		}
	}
}
