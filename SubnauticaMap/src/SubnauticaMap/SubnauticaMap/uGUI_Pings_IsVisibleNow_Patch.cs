using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SubnauticaMap;

[HarmonyPatch(typeof(uGUI_Pings), "IsVisibleNow")]
internal class uGUI_Pings_IsVisibleNow_Patch
{
	private static bool Prefix(uGUI_Pings __instance)
	{
		if (!(((Object)(object)Controller.Instance) != null) || !Controller.Instance.MapIsOpened())
		{
			return true;
		}
		return false;
	}
}
