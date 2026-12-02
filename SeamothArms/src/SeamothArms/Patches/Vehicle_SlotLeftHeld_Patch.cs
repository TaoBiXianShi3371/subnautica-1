using Common;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.Patches;

[HarmonyPatch(typeof(Vehicle))]
[HarmonyPatch("SlotLeftHeld")]
internal class Vehicle_SlotLeftHeld_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(Vehicle __instance)
	{
		if (((object)__instance).GetType() == typeof(SeaMoth))
		{
			SeamothArmManager seamothArmManager = default(SeamothArmManager);
			if (((Component)__instance).gameObject.TryGetComponent<SeamothArmManager>(out seamothArmManager))
			{
				if (seamothArmManager.IsArmSlotSelected)
				{
					seamothArmManager.SlotArmHeld();
					return false;
				}
			}
			else
			{
				SNLogger.Warn("Seamoth Arm Manager is not ready!");
			}
		}
		return true;
	}
}
