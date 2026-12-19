using HarmonyLib;
using UnityEngine;

namespace BuilderModule.Patches;

[HarmonyPatch(typeof(AvatarInputHandler), "IsEnabled")]
public static class AvatarInputHandler_IsEnabled_Patch
{
	[HarmonyPostfix]
	public static void Postfix(ref bool __result)
	{
		if (Player.main == null)
		{
			return;
		}
		Vehicle vehicle = Player.main.GetVehicle();
		if (vehicle != null && BuilderComponent.IsModuleActive(vehicle) && Builder.isPlacing)
		{
			__result = true;
		}
	}
}
