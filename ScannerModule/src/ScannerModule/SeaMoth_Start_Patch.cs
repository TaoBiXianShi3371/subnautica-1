using HarmonyLib;
using UnityEngine;

namespace ScannerModule;

[HarmonyPatch(typeof(SeaMoth))]
[HarmonyPatch("Start")]
public class SeaMoth_Start_Patch
{
	[HarmonyPostfix]
	public static void Postfix(SeaMoth __instance)
	{
		Radical.EnsureComponent<ScannerModuleSeamoth>(((Component)__instance).gameObject);
	}
}
