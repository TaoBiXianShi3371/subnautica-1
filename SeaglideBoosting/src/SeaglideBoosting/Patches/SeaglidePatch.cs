using System.Collections.Generic;
using FMOD.Studio;
using HarmonyLib;
using UnityEngine;

namespace Ramune.SeaglideBoosting.Patches;

[HarmonyPatch(typeof(Seaglide))]
public static class SeaglidePatch
{
	public static List<float> seaglideDefaults = new List<float>();

	public static bool isBoosting;

	public static bool wasBoosting;

	public static TechType currentTechType;

	// Seaglide.activeState / Seaglide.timeSinceUse are private; PlayerTool.energyMixin is protected.
	private static readonly AccessTools.FieldRef<Seaglide, bool> ActiveStateAccess =
		AccessTools.FieldRefAccess<Seaglide, bool>("activeState");

	private static readonly AccessTools.FieldRef<Seaglide, float> TimeSinceUseAccess =
		AccessTools.FieldRefAccess<Seaglide, float>("timeSinceUse");

	private static readonly AccessTools.FieldRef<PlayerTool, EnergyMixin> EnergyMixinAccess =
		AccessTools.FieldRefAccess<PlayerTool, EnergyMixin>("energyMixin");

	[HarmonyPatch("OnDraw")]
	[HarmonyPrefix]
	public static void OnDraw(Seaglide __instance)
	{
		currentTechType = __instance.pickupable != null ? __instance.pickupable.GetTechType() : TechType.None;

		if (Player.main != null && Player.main.playerController != null)
		{
			seaglideDefaults.Clear();
			seaglideDefaults.Add(Player.main.playerController.seaglideForwardMaxSpeed);
			seaglideDefaults.Add(Player.main.playerController.seaglideWaterAcceleration);
			seaglideDefaults.Add(Player.main.playerController.seaglideBackwardMaxSpeed);
		}

		// A freshly drawn seaglide never starts boosted, but a holster while boosting leaves the state
		// flags set (Updates stop while the tool is inactive). Reset them and undo the lingering effects.
		if (isBoosting || wasBoosting)
		{
			isBoosting = false;
			wasBoosting = false;
			ApplyBoostChanges(__instance, false);
		}
	}

	[HarmonyPatch("Update")]
	[HarmonyPostfix]
	public static void Update(Seaglide __instance)
	{
		bool eligible = currentTechType == TechType.Seaglide
			&& Player.main != null
			&& !Player.main.precursorOutOfWater
			&& Player.main.IsUnderwater()
			&& __instance.HasEnergy();

		if (!eligible)
		{
			// The key can be released (or energy can run out, or the player can surface) while the
			// condition above is false. The upstream code skipped the release branch in that case,
			// leaving the boosted speed, animator and energy drain active until the key was toggled again.
			if (isBoosting || wasBoosting)
			{
				isBoosting = false;
				wasBoosting = false;
				ApplyBoostChanges(__instance, false);
			}
			return;
		}

		bool held = GameInput.GetButtonHeld(SeaglideBoosting.Boost);
		if (held == isBoosting)
		{
			return;
		}

		isBoosting = held;
		wasBoosting = held;
		ApplyBoostChanges(__instance, held);
	}

	[HarmonyPatch("UpdateEnergy")]
	[HarmonyPrefix]
	public static bool UpdateEnergy(Seaglide __instance)
	{
		if (currentTechType != TechType.Seaglide || !isBoosting)
		{
			return true;
		}

		if (ActiveStateAccess(__instance))
		{
			ref float timeSinceUse = ref TimeSinceUseAccess(__instance);
			timeSinceUse += Time.deltaTime;
			if (timeSinceUse >= 1f)
			{
				EnergyMixin mixin = EnergyMixinAccess(__instance);
				if (mixin != null)
				{
					mixin.ConsumeEnergy(0.3f * SeaglideBoosting.config.energyMultiplier);
				}
				timeSinceUse -= 1f;
			}
		}
		return false;
	}

	public static void ApplyBoostChanges(Seaglide seaglide, bool isBoosting)
	{
		if (seaglide == null || Player.main == null || Player.main.playerController == null)
		{
			return;
		}

		float boostMultiplier = SeaglideBoosting.config.boostMultiplier;
		float pitch = boostMultiplier < 1f ? 0.87f : 1.1f;

		if (seaglide.animator != null)
		{
			seaglide.animator.speed = isBoosting ? boostMultiplier : 1f;
		}

		if (seaglide.engineRPMManager != null && seaglide.engineRPMManager.engineRpmSFX != null)
		{
			EventInstance eventInstance = seaglide.engineRPMManager.engineRpmSFX.GetEventInstance();
			eventInstance.setPitch(isBoosting ? pitch : 1f);
			eventInstance.setVolume(isBoosting ? 1.1f : 1f);
		}

		if (seaglideDefaults.Count < 3)
		{
			return;
		}

		PlayerMotor motor = Player.main.playerController.underWaterController;
		if (motor == null)
		{
			return;
		}

		motor.forwardMaxSpeed = isBoosting ? seaglideDefaults[0] * boostMultiplier : seaglideDefaults[0];
		motor.waterAcceleration = isBoosting ? seaglideDefaults[1] * boostMultiplier : seaglideDefaults[1];
		motor.backwardMaxSpeed = isBoosting ? seaglideDefaults[2] * boostMultiplier : seaglideDefaults[2];
		motor.strafeMaxSpeed = isBoosting ? seaglideDefaults[2] * boostMultiplier : seaglideDefaults[2];
		motor.verticalMaxSpeed = isBoosting ? seaglideDefaults[2] * boostMultiplier : seaglideDefaults[2];
	}
}
