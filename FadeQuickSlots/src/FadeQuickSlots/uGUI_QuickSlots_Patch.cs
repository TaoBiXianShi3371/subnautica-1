using System.Collections;
using HarmonyLib;
using UnityEngine;

namespace SubnauticaFadeSlots;

[HarmonyPatch(typeof(uGUI_QuickSlots))]
public static class uGUI_QuickSlots_Patch
{
	// How long the quick slots stay fully visible after the last slot activity.
	private const float DisplayDuration = 3f;

	// Time spent fading between visible and hidden.
	private const float FadeDuration = 0.5f;

	private static CanvasGroup canvasGroup;

	private static MonoBehaviour coroutineHost;

	private static Coroutine fadeCoroutine;

	private static float fadeTarget = 1f;

	private static float lastActivityTime;

	[HarmonyPostfix]
	[HarmonyPatch("Init")]
	public static void Postfix(uGUI_QuickSlots __instance)
	{
		coroutineHost = __instance;
		canvasGroup = __instance.GetComponent<CanvasGroup>();
		if (canvasGroup == null)
		{
			canvasGroup = __instance.gameObject.AddComponent<CanvasGroup>();
		}

		// Init also runs whenever the quick-slot target changes (entering/leaving a vehicle, camera
		// drone, cinematic, ...), so make sure only one activity monitor is ever attached.
		if (__instance.GetComponent<SlotActivityMonitor>() == null)
		{
			__instance.gameObject.AddComponent<SlotActivityMonitor>();
		}

		ShowSlots();
	}

	public static void ShowSlots()
	{
		lastActivityTime = Time.time;
		StartFade(1f);
	}

	public static void CheckFadeStatus()
	{
		if (canvasGroup == null)
		{
			return;
		}

		if (IsPDAOpen())
		{
			ShowSlots();
			return;
		}

		if (canvasGroup.alpha > 0f && Time.time - lastActivityTime > DisplayDuration)
		{
			StartFade(0f);
		}
	}

	private static void StartFade(float targetAlpha)
	{
		if (canvasGroup == null || coroutineHost == null)
		{
			return;
		}

		// Already fading toward the requested state: keep the running coroutine instead of
		// stopping and restarting it every frame.
		if (fadeCoroutine != null && Mathf.Approximately(fadeTarget, targetAlpha))
		{
			return;
		}

		if (fadeCoroutine != null)
		{
			coroutineHost.StopCoroutine(fadeCoroutine);
			fadeCoroutine = null;
		}

		fadeTarget = targetAlpha;
		if (Mathf.Approximately(canvasGroup.alpha, targetAlpha))
		{
			return;
		}

		fadeCoroutine = coroutineHost.StartCoroutine(FadeAlpha(targetAlpha));
	}

	private static bool IsPDAOpen()
	{
		Player player = Player.main;
		if (player == null)
		{
			return false;
		}

		PDA pda = player.GetPDA();
		return pda != null && pda.isOpen;
	}

	private static IEnumerator FadeAlpha(float targetAlpha)
	{
		CanvasGroup group = canvasGroup;
		if (group == null)
		{
			fadeCoroutine = null;
			yield break;
		}

		float startAlpha = group.alpha;
		float time = 0f;
		while (time < FadeDuration)
		{
			time += Time.deltaTime;
			if (group == null)
			{
				fadeCoroutine = null;
				yield break;
			}
			group.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / FadeDuration);
			yield return null;
		}

		if (group != null)
		{
			group.alpha = targetAlpha;
		}
		fadeCoroutine = null;
	}
}
