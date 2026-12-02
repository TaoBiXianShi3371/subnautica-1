using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.Patches;

[HarmonyPatch(typeof(Exosuit))]
[HarmonyPatch("SpawnArm")]
internal class Exosuit_SpawnArm_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Exosuit __instance, TechType techType, Transform parent, ref IExosuitArm __result)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (Main.armsGraphics.ModdedArmPrefabs.ContainsKey(techType))
		{
			__result.GetGameObject().SetActive(true);
		}
	}
}
