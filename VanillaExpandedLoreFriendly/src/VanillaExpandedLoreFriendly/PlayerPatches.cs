using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace VanillaExpandedLoreFriendly;

[HarmonyPatch(typeof(Player))]
internal class PlayerPatches
{
	[HarmonyPatch("Awake")]
	[HarmonyPostfix]
	public static void Awake_Postfix(Player __instance)
	{
		VEPlayer vEPlayer = __instance.gameObject.AddComponent<VEPlayer>();
	}
}
