using Common;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.Patches;

[HarmonyPatch(typeof(SeaMoth))]
[HarmonyPatch("OnDockedChanged")]
internal class SeaMoth_OnDockedChanged_Patch
{
	[HarmonyPostfix]
	internal static void Postfix(SeaMoth __instance, bool docked, Vehicle.DockType dockType)
	{
		SeamothArmManager seamothArmManager = default(SeamothArmManager);
		if (((Component)__instance).gameObject.TryGetComponent<SeamothArmManager>(out seamothArmManager))
		{
			seamothArmManager.onDockedChanged?.Trigger(docked);
		}
		else
		{
			SNLogger.Warn("Seamoth Arm Manager is not ready!");
		}
	}
}
