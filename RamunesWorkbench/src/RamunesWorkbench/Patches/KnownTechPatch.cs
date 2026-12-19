using System.Collections.Generic;
using HarmonyLib;

namespace Ramune.RamunesWorkbench.Patches;

[HarmonyPatch(typeof(KnownTech))]
public static class KnownTechPatch
{
	public static List<string> ModdedTechTypeStrings = new List<string>();

	// KnownTech has two overloads; patch the three parameter one that the one parameter overload delegates to.
	[HarmonyPatch("GetTechUnlockState", new System.Type[]
	{
		typeof(TechType),
		typeof(int),
		typeof(int)
	}, new ArgumentType[]
	{
		ArgumentType.Normal,
		ArgumentType.Out,
		ArgumentType.Out
	})]
	[HarmonyPostfix]
	public static void GetTechUnlockState(TechType techType, ref TechUnlockState __result)
	{
		if (ModdedTechTypeStrings.Contains(TechTypeExtensions.AsString(techType, false)))
		{
			if (__result != TechUnlockState.Available || !CrafterLogic.IsCraftRecipeUnlocked(techType))
			{
				__result = TechUnlockState.Locked;
			}
		}
	}
}
