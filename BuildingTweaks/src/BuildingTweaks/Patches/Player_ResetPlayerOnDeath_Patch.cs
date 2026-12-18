using System;
using System.Collections;
using HarmonyLib;
using UWE;

namespace BuildingTweaks.Patches;

[HarmonyPatch(typeof(Player), "ResetPlayerOnDeath")]
public static class Player_ResetPlayerOnDeath_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Player __instance)
	{
		try
		{
			if (__instance == null)
			{
				return;
			}

			SubRoot lastValidSub = GameAccess.PlayerLastValidSub(__instance);
			if (lastValidSub != null && GameAccess.CheckSubValid(__instance, lastValidSub))
			{
				CoroutineHost.StartCoroutine(WaitThenMovePlayer(__instance, lastValidSub));
			}
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Player_ResetPlayerOnDeath_Patch", ex);
		}
	}

	public static IEnumerator WaitThenMovePlayer(Player __instance, SubRoot lastValidSub)
	{
		while (__instance != null && __instance.playerController != null && !__instance.playerController.inputEnabled)
		{
			yield return CoroutineUtils.waitForNextFrame;
		}

		if (__instance == null || lastValidSub == null)
		{
			yield break;
		}

		RespawnPoint componentInChildren = lastValidSub.gameObject.GetComponentInChildren<RespawnPoint>();
		if (componentInChildren != null)
		{
			__instance.SetPosition(componentInChildren.GetSpawnPosition());
			__instance.SetCurrentSub(lastValidSub, false);
		}
	}
}
