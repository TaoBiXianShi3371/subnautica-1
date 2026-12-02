using HarmonyLib;

namespace ModdedArmsHelper.Patches;

[HarmonyPatch(typeof(Exosuit))]
[HarmonyPatch("OnUpgradeModuleChange")]
internal class Exosuit_OnUpgradeModuleChange_Patch
{
	[HarmonyPrefix]
	public static bool Prefix(Exosuit __instance, int slotID, TechType techType, bool added)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		if (Main.armsGraphics.ModdedArmPrefabs.ContainsKey(techType))
		{
			__instance.MarkArmsDirty();
			return false;
		}
		return true;
	}
}
