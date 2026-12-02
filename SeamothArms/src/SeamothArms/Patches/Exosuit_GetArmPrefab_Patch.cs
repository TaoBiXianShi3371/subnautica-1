using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.Patches;

[HarmonyPatch(typeof(Exosuit))]
[HarmonyPatch("GetArmPrefab")]
internal class Exosuit_GetArmPrefab_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(Exosuit __instance, TechType techType, ref GameObject __result)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (Main.armsGraphics.ModdedArmPrefabs.TryGetValue(techType, out var value))
		{
			__result = value;
			return false;
		}
		return true;
	}
}
