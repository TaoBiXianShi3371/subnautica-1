using DaftAppleGames.SubnauticaPets.BaseParts;
using Nautilus.Assets;
using Story;

namespace DaftAppleGames.SubnauticaPets.Utils;

internal static class UnlockUtils
{
	internal static void UnlockAllIfCreativeMode()
	{
		if (SubnauticaPetsPlugin.ConfigFile.ModMode == ModMode.Creative)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("Creative mode selected. Unlocking Blueprints and PDA entries...");
			UnlockTechType(PetFabricatorPrefab.Info.TechType);
			UnlockTechType(PetConsolePrefab.Info.TechType);
			PDAEncyclopedia.AddAndPlaySound("PetFabricator");
			PDAEncyclopedia.AddAndPlaySound("PetConsole");
			UnlockTechType(PetFabricatorFragmentPrefab.Info.TechType);
			UnlockTechType(PetConsoleFragmentPrefab.Info.TechType);
			StoryGoal.Execute("PetDna", Story.GoalType.Encyclopedia);
		}
	}

	private static void UnlockTechType(TechType techType)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug($"KnownText UnlockState for '{techType}' is: {KnownTech.GetTechUnlockState(techType)}");
		if ((int)KnownTech.GetTechUnlockState(techType) != 2)
		{
			KnownTech.Add(techType, true);
		}
	}
}
