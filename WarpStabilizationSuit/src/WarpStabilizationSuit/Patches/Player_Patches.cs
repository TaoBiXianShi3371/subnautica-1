using HarmonyLib;

namespace WarpStabilizationSuit;

// Kept as an empty marker class for type parity with the upstream assembly.
[HarmonyPatch(typeof(Player))]
internal static class Player_Patches
{
}
