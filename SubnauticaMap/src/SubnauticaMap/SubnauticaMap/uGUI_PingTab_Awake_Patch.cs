using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.UI;

namespace SubnauticaMap;

[HarmonyPatch(typeof(uGUI_PingTab), "Awake")]
internal static class uGUI_PingTab_Awake_Patch
{
	private static void Postfix(uGUI_PingTab __instance)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		SelectableWrapper value = new SelectableWrapper((Selectable)(object)__instance.visibilityToggle, delegate(GameInput.Button button)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			if (button == GameInput.Button.LeftHand)
			{
				if ((Object)(object)Controller.Instance != (Object)null && Controller.Instance.MapIsOpened())
				{
					return false;
				}
				__instance.visibilityToggle.isOn = !__instance.visibilityToggle.isOn;
				return true;
			}
			return false;
		});
		Traverse.Create((object)__instance).Field("selectableVisibilityToggle").SetValue((object)value);
	}
}
