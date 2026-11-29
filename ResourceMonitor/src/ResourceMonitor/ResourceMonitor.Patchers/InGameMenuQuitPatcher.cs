using System;
using HarmonyLib;

namespace ResourceMonitor.Patchers;

[HarmonyPatch(typeof(IngameMenu))]
[HarmonyPatch("QuitGame")]
public class InGameMenuQuitPatcher
{
	private static Action onQuitButtonPressed;

	[HarmonyPostfix]
	public static void Postfix()
	{
		if (onQuitButtonPressed != null)
		{
			onQuitButtonPressed();
		}
		onQuitButtonPressed = null;
	}

	public static bool AddEventHandlerIfMissing(Action newHandler)
	{
		bool result;
		if (onQuitButtonPressed == null)
		{
			onQuitButtonPressed = (Action)Delegate.Combine(onQuitButtonPressed, newHandler);
			result = true;
		}
		else
		{
			Delegate[] invocationList = onQuitButtonPressed.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				Action action = (Action)invocationList[i];
				if ((Delegate)action == (Delegate)newHandler)
				{
					return false;
				}
			}
			onQuitButtonPressed = (Action)Delegate.Combine(onQuitButtonPressed, newHandler);
			result = true;
		}
		return result;
	}
}
