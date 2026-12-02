using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.API;

/// <summary>
/// The helper class to setting up the modded arm.<br />The <see cref="T:ModdedArmsHelper.API.Interfaces.IArmModdingRequest" /> interface called this when creating the new arm prefab.
/// </summary>
public class LowerArmHelper : MonoBehaviour
{
	/// <summary>
	/// This method hide the vanilla arm lower arm mesh in the SkinnedMeshRenderer.
	/// </summary>
	private void DisableLowerArmMesh()
	{
		SkinnedMeshRenderer componentInChildren = ((Component)this).gameObject.GetComponentInChildren<SkinnedMeshRenderer>(true);
		Mesh sharedMesh = Object.Instantiate<Mesh>(componentInChildren.sharedMesh);
		componentInChildren.sharedMesh = sharedMesh;
		componentInChildren.sharedMesh.subMeshCount = 1;
	}

	/// <summary>
	/// Call this method to insert a new lower arm gameobject.<br />The gameobject is inserted into ../elbow/ModdedLowerArmContainer
	/// </summary>
	public GameObject AttachNewLowerArm(GameObject newLowerArm, bool instantiate)
	{
		DisableLowerArmMesh();
		GameObject val = ArmServices.main.objectHelper.FindDeepChild(((Component)this).transform, "ModdedLowerArmContainer");
		if (instantiate)
		{
			GameObject obj = Object.Instantiate<GameObject>(newLowerArm);
			obj.transform.SetParent(val.transform, false);
			return obj;
		}
		newLowerArm.transform.SetParent(val.transform, false);
		return newLowerArm;
	}
}
