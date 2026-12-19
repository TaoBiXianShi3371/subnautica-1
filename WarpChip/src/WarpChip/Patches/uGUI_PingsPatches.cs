using HarmonyLib;
using UnityEngine;
using WarpChip.Monobehaviours;

namespace WarpChip.Patches;

[HarmonyPatch(typeof(uGUI_Pings))]
internal class uGUI_PingsPatches
{
	[HarmonyPatch("OnAdd")]
	[HarmonyPrefix]
	public static bool Prefix(uGUI_Pings __instance, PingInstance instance)
	{
		if (!instance.TryGetComponent<TelePingInstance>(out TelePingInstance telePingInstance))
		{
			return true;
		}

		uGUI_Ping ping = GameAccess.PingsPool(__instance).Get();
		ping.Initialize();
		ping.SetVisible(instance.visible);
		ping.SetColor(PingManager.colorOptions[instance.colorIndex]);
		ping.SetIcon(SpriteManager.Get(SpriteManager.Group.Pings, PingManager.sCachedPingTypeStrings.Get(instance.pingType)));
		ping.SetLabel(instance.GetLabel());
		ping.SetIconAlpha(0f);
		ping.SetTextAlpha(0f);
		GameAccess.Pings(__instance).Add(instance.Id, ping);
		telePingInstance.ping = ping;
		return false;
	}
}
