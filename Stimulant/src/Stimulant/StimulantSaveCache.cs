using Nautilus.Json;

namespace StimulantMod;

public class StimulantSaveCache : SaveDataCache
{
	public bool CraftedFirstAidKit { get; set; }

	public bool ScannedGelSack { get; set; }

	public bool Unlocked { get; set; }
}
