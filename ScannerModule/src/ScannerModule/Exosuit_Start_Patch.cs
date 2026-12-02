using HarmonyLib;
using UnityEngine;

namespace ScannerModule;

[HarmonyPatch(typeof(Exosuit))]
[HarmonyPatch("Start")]
public class Exosuit_Start_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Exosuit __instance)
	{
		Radical.EnsureComponent<ScannerModuleExosuit>(((Component)__instance).gameObject);
	}
}
