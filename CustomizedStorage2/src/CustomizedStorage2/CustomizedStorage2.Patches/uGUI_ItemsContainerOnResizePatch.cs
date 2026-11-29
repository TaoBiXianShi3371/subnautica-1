using HarmonyLib;
using UnityEngine;

namespace CustomizedStorage2.Patches;

[HarmonyPatch(typeof(uGUI_ItemsContainer), "OnResize")]
internal static class uGUI_ItemsContainerOnResizePatch
{
	[HarmonyPostfix]
	private static void Postfix(uGUI_ItemsContainer __instance, int width, int height)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		float x = __instance.rectTransform.anchoredPosition.x;
		switch (height)
		{
		case 9:
			__instance.rectTransform.anchoredPosition = new Vector2(x, -39f);
			break;
		case 10:
			__instance.rectTransform.anchoredPosition = new Vector2(x, -75f);
			break;
		default:
			__instance.rectTransform.anchoredPosition = new Vector2(x, -4f);
			break;
		}
		float y = __instance.rectTransform.anchoredPosition.y;
		float num = Mathf.Sign(x);
		if (width == 8)
		{
			__instance.rectTransform.anchoredPosition = new Vector2(num * 292f, y);
		}
		else
		{
			__instance.rectTransform.anchoredPosition = new Vector2(num * 284f, y);
		}
	}
}
