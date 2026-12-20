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
		int count = modules == null ? 0 : modules.GetCount(UpgradedJetsModule.techType);
		if (count == 0)
		{
			ExosuitAccess.ThrustConsumption(__instance) = NormalThrustConsumption;
			return;
		}

		WorldForces forces = __instance.worldForces;
		bool aboveWater = forces == null
			? ExosuitAccess.JetsActive(__instance)
			: !(__instance.transform.position.y < forces.waterDepth + 2f) || __instance.precursorOutOfWater;

		float consumption = aboveWater && ExosuitAccess.JetsActive(__instance)
			? AirborneThrustConsumption
			: NormalThrustConsumption;

		// thrustPower is a 0..1 fraction of the jet tank. Dividing thrustConsumption by the total
		// capacity scales both drain and recharge in normalized units: the tank stores
		// capacity times more jet energy and lasts that much longer, while the HUD stays 0..1.
		// 1 module = configured capacity, each extra module adds +20% of it (6 modules = 2x).
		// multiplier = 1 + 0.2 * (count - 1)
		float capacity = Main_Plugin.UpgradedJetCapacity.Value * (1f + 0.2f * (count - 1));
		if (capacity > 1f)
		{
			consumption /= capacity;
		}

		ExosuitAccess.ThrustConsumption(__instance) = consumption;
	}
}
