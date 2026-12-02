using System.Collections;
using ModdedArmsHelper.API;
using ModdedArmsHelper.API.Interfaces;
using SeamothArms.ArmPrefabs;
using SeamothArms.InternalArmHandlers;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SeamothArms.ArmHandlerRequesters;

public class SeamothDrillArmMK2ModdingRequest : IArmModdingRequest
{
	public IExosuitArm GetExosuitArmHandler(GameObject clonedArm)
	{
		return null;
	}

	public ISeamothArm GetSeamothArmHandler(GameObject clonedArm)
	{
		InternalDrillArmHandler handler = clonedArm.AddComponent<InternalDrillArmHandler>();
		// MK2: hardcoded 2x damage (mining 10 -> 20, creature 4 -> 8) and 50% energy cost (0.5 -> 0.25).
		handler.miningDamage = 20f;
		handler.creatureDamage = 8f;
		handler.energyCost = 0.25f;
		return (ISeamothArm)(object)handler;
	}

	public IEnumerator SetUpArmAsync(GameObject clonedArm, LowerArmHelper graphicsHelper, IOut<bool> success)
	{
		// Tint the mounted arm model purple (this is the object the player actually sees on the Seamoth).
		SeamothDrillArmMK2Prefab.TintModel(clonedArm);
		success.Set(true);
		yield break;
	}
}
