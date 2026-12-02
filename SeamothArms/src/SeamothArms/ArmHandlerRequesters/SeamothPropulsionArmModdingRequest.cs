using System.Collections;
using ModdedArmsHelper.API;
using ModdedArmsHelper.API.Interfaces;
using SeamothArms.InternalArmHandlers;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SeamothArms.ArmHandlerRequesters;

public class SeamothPropulsionArmModdingRequest : IArmModdingRequest
{
	public IExosuitArm GetExosuitArmHandler(GameObject clonedArm)
	{
		return null;
	}

	public ISeamothArm GetSeamothArmHandler(GameObject clonedArm)
	{
		return (ISeamothArm)(object)clonedArm.AddComponent<InternalPropulsionArmHandler>();
	}

	public IEnumerator SetUpArmAsync(GameObject clonedArm, LowerArmHelper graphicsHelper, IOut<bool> success)
	{
		success.Set(true);
		yield break;
	}
}
