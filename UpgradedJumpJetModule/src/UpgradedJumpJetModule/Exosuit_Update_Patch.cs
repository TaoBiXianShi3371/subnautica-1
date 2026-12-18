using HarmonyLib;

namespace UpgradedJumpJetModule;

[HarmonyPatch(typeof(Exosuit))]
internal class Exosuit_Update_Patch
{
	private const float NormalThrustConsumption = 0.09f;

	private const float AirborneThrustConsumption = 0.35f;

	[HarmonyPatch("Update")]
	[HarmonyPrefix]
	private static void Patch(Exosuit __instance)
	{
		if (__instance == null)
		{
			return;
		}

		Equipment modules = __instance.modules;
		if (modules == null || modules.GetCount(UpgradedJetsModule.techType) == 0)
		{
			ExosuitAccess.ThrustConsumption(__instance) = NormalThrustConsumption;
			return;
		}

		WorldForces forces = __instance.worldForces;
		bool aboveWater = forces == null
			? ExosuitAccess.JetsActive(__instance)
			: !(__instance.transform.position.y < forces.waterDepth + 2f) || __instance.precursorOutOfWater;

		ExosuitAccess.ThrustConsumption(__instance) = aboveWater && ExosuitAccess.JetsActive(__instance)
			? AirborneThrustConsumption
			: NormalThrustConsumption;
	}
}
