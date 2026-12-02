using HarmonyLib;
using MoreModifiedItems.BasicEquipment;

namespace MoreModifiedItems.Patchers;

internal static class UnderwaterMotorPatcher
{
	private static bool wasSeaglideMode;

	[HarmonyPatch(typeof(UnderwaterMotor), "AlterMaxSpeed")]
	[HarmonyPrefix]
	public static void UnderwaterMotor_AlterMaxSpeed_Prefix()
	{
		if (Player.main.motorMode == Player.MotorMode.Seaglide)
		{
			Player.main.motorMode = Player.MotorMode.Dive;
			wasSeaglideMode = true;
		}
		else
		{
			wasSeaglideMode = false;
		}
	}

	[HarmonyPatch(typeof(UnderwaterMotor), "AlterMaxSpeed")]
	[HarmonyPostfix]
	public static void UnderwaterMotor_AlterMaxSpeed_Postfix(UnderwaterMotor __instance, ref float __result)
	{
		if (Inventory.Get().equipment.GetCount(UltraGlideSwimChargeFins.TechType) > 0)
		{
			__result += 3.2f * AccessTools.FieldRefAccess<UnderwaterMotor, float>("currentPlayerSpeedMultipler")(__instance);
		}
		if (wasSeaglideMode)
		{
			Player.main.motorMode = Player.MotorMode.Seaglide;
		}
	}
}
