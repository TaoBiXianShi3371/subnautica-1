using HarmonyLib;
using ModdedArmsHelper.API;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.Patches;

[HarmonyPatch(typeof(Exosuit))]
[HarmonyPatch("UpdateUIText")]
internal class Exosuit_UpdateUIText_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(Exosuit __instance, ref bool hasPropCannon)
	{
		ArmTag armTag = default(ArmTag);
		if (((Component)__instance.leftArmAttach).GetComponentInChildren<IExosuitArm>().GetGameObject().TryGetComponent<ArmTag>(out armTag) && armTag.armTemplate == ArmTemplate.PropulsionArm)
		{
			hasPropCannon = true;
			return true;
		}
		ArmTag armTag2 = default(ArmTag);
		if (((Component)__instance.rightArmAttach).GetComponentInChildren<IExosuitArm>().GetGameObject().TryGetComponent<ArmTag>(out armTag2) && armTag2.armTemplate == ArmTemplate.PropulsionArm)
		{
			hasPropCannon = true;
			return true;
		}
		return false;
	}
}
