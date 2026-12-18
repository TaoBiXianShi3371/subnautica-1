using System.Collections.Generic;
using UnityEngine;

namespace DaftAppleGames.MoreAquariums;

public class BaseAquariumLocation
{
	public float X;

	public float Y;

	public float Z;

	public List<BaseAquariumStoredItem> StoredItems = new List<BaseAquariumStoredItem>();

	public BaseAquariumLocation()
	{
	}

	internal BaseAquariumLocation(Vector3 position)
	{
		X = position.x;
		Y = position.y;
		Z = position.z;
	}

	internal Vector3 ToVector3()
	{
		return new Vector3(X, Y, Z);
	}
}
