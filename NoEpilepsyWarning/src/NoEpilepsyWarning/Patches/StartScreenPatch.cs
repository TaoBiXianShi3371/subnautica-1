using System;
using HarmonyLib;

namespace Ramune.NoEpilepsyWarning.Patches;

[HarmonyPatch(typeof(StartScreen))]
public static class StartScreenPatch
{
	private static readonly Action MarkStarted;

	private static readonly Action<bool> SetShownSafe;

	private static readonly AccessTools.FieldRef<StartScreen, FlashingLightsDisclaimer> GetDisclaimer;

	static StartScreenPatch()
	{
		try
		{
			var gameStarted = AccessTools.Method(typeof(FlashingLightsDisclaimer), "GameStarted");
			if (gameStarted != null)
			{
				MarkStarted = (Action)Delegate.CreateDelegate(typeof(Action), gameStarted);
			}
		}
		catch (Exception)
		{
			MarkStarted = null;
		}

		try
		{
			var setter = AccessTools.PropertySetter(typeof(FlashingLightsDisclaimer), nameof(FlashingLightsDisclaimer.IsShownSafe));
			if (setter != null)
			{
				SetShownSafe = (Action<bool>)Delegate.CreateDelegate(typeof(Action<bool>), setter);
			}
		}
		catch (Exception)
		{
			SetShownSafe = null;
		}

		try
		{
			GetDisclaimer = AccessTools.FieldRefAccess<StartScreen, FlashingLightsDisclaimer>("disclaimer");
		}
		catch (Exception)
		{
			GetDisclaimer = null;
		}
	}

	[HarmonyPatch("TryToShowDisclaimer")]
	[HarmonyPrefix]
	public static bool TryToShowDisclaimer(StartScreen __instance)
	{
		// Never show the flashing-lights warning. Also put the disclaimer into the state it would
		// have after being dismissed, so game code gated on "disclaimer already shown" (IsShownSafe)
		// is not left waiting forever.
		try
		{
			if (GetDisclaimer != null && __instance != null)
			{
				FlashingLightsDisclaimer disclaimer = GetDisclaimer(__instance);
				if (disclaimer != null && disclaimer.gameObject.activeSelf)
				{
					disclaimer.gameObject.SetActive(false);
				}
			}

			MarkStarted?.Invoke();
			SetShownSafe?.Invoke(false);
		}
		catch (Exception)
		{
			// Even if the state cleanup fails, the warning stays hidden.
		}

		return false;
	}
}
