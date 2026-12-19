using HarmonyLib;

namespace Rm_HudTweaks;

[HarmonyPatch(typeof(Player))]
internal class PlayerPatches
{
	[HarmonyPatch("EnterPilotingMode")]
	[HarmonyPostfix]
	private static void EnterPilotingMode_Postfix()
	{
		if (Config.CyclopsCrosshairAlways_)
		{
			HandReticlePatches.ShowCyclopsCrosshair = true;
		}
	}

	[HarmonyPatch("ExitPilotingMode")]
	[HarmonyPostfix]
	private static void ExitPilotingMode_Postfix()
	{
		HandReticlePatches.ShowCyclopsCrosshair = false;
	}

	[HarmonyPatch("SetScubaMaskActive")]
	[HarmonyPrefix]
	private static void SetScubaMaskActive_Prefix(ref bool state)
	{
		if (Config.HideScubaMask_)
		{
			state = false;
		}
	}
}
