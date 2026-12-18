using System;
using HarmonyLib;

namespace BuildingTweaks.Patches;

[HarmonyPatch(typeof(BuildModeInputHandler), "IInputHandler.HandleLateInput")]
public static class BuilderInputHandler_Patch
{
	[HarmonyPostfix]
	public static void Postfix(ref bool __result)
	{
		try
		{
			if (!__result || !Main.Config.AttachToTarget || GameAccess.BuilderPlacementTarget() == null || !Builder.canPlace)
			{
				return;
			}

			if (GameInput.GetButtonHeld(GameInput.Button.LeftHand)
				&& GameInput.GetButtonHeldTime(GameInput.Button.LeftHand) > 1f)
			{
				Builder_Update_Patches.Freeze = true;
			}
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("BuilderInputHandler_Patch", ex);
		}
	}
}
