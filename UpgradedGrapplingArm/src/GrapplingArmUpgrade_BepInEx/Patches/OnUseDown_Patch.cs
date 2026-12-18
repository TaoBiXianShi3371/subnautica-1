using GrapplingArmUpgrade_BepInEx.Monobehaviours;
using HarmonyLib;

namespace GrapplingArmUpgrade_BepInEx.Patches;

[HarmonyPatch(typeof(ExosuitGrapplingArm))]
internal static class OnUseDown_Patch
{
	[HarmonyPatch("IExosuitArm.OnUseDown")]
	[HarmonyPostfix]
	private static void OnUseDown(ExosuitGrapplingArm __instance, ref float cooldownDuration)
	{
		if (!Main_Plugin.IsEnabled || __instance == null)
		{
			return;
		}

		if (__instance.GetComponent<UpgradedArm_Identifier>() != null)
		{
			cooldownDuration = Main_Plugin.ArmCooldown.Value;
		}
	}
}
