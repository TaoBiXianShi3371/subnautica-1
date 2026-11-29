using HarmonyLib;

namespace SlotExtender.Patches;

[HarmonyPatch(typeof(DevConsole), "SetState")]
internal static class DevConsoleStatePatch
{
	[HarmonyPrefix]
	private static void Prefix(bool value)
	{
		DevConsoleState.Active = value;
	}
}
