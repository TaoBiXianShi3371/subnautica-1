using System.Collections.Generic;
using Nautilus.Json;
using Nautilus.Json.Attributes;

namespace DaftAppleGames.MoreAquariums;

[FileName("MoreAquariumsBasePieces")]
internal class BaseAquariumSaveData : SaveDataCache
{
	public List<BaseAquariumLocation> Locations = new List<BaseAquariumLocation>();
}
