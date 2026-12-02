using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.Patches;

[HarmonyPatch(typeof(Exosuit))]
[HarmonyPatch("UpdateColliders")]
internal class Exosuit_UpdateColliders_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Exosuit __instance)
	{
		((Component)__instance).BroadcastMessage("ResetColors", (SendMessageOptions)1);
	}
}
