using Common;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.Patches;

[HarmonyPatch(typeof(SeaMoth))]
[HarmonyPatch("Awake")]
internal class Seamoth_Awake_Patch
{
	[HarmonyPostfix]
	public static void Postfix(SeaMoth __instance)
	{
		Radical.EnsureComponent<SeamothArmManager>(((Component)__instance).gameObject);
		SNLogger.Log($"Seamoth Arm Manager added in Awake -> Postfix Patch, ID: {((Object)__instance).GetInstanceID()}");
	}
}
