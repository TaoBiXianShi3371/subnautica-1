using HarmonyLib;
using SeamothAirBladder.Mono;

namespace SeamothAirBladder.Patches;

[HarmonyPatch(typeof(IngameMenu), "SaveGameAsync")]
public class IngameMenu_SaveGameAsync
{
	[HarmonyPrefix]
	public static void Prefix()
	{
		SeamothAirBladderStateManager.SaveAllAirStates();
	}
}
