using HarmonyLib;

namespace SubnauticaMap;

[HarmonyPatch(typeof(uGUI_PDA), "OpenTab")]
internal static class uGUI_PDA_OpenTab_Patch
{
	private static void Postfix(uGUI_PDA __instance, PDATab tabId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)tabId == 3)
		{
			Controller.Instance?.OnOpenPDA();
		}
	}
}
