namespace DaftAppleGames.MoreAquariums;

public class BaseAquariumStoredItem
{
	public string ClassId;

	public BaseAquariumStoredItem()
	{
	}

	internal BaseAquariumStoredItem(string classId)
	{
		ClassId = classId;
	}
}
