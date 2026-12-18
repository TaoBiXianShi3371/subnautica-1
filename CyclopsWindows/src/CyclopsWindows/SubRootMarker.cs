using UnityEngine;

namespace CyclopsWindows;

public class SubRootMarker : MonoBehaviour
{
	private static readonly FMODAsset deployBeaconSound = GetFmodAsset("event:/sub/cyclops/load_decoy");

	public void FlipLockers()
	{
		CyclopsLocker firstLocker = GetComponentInChildren<CyclopsLocker>();
		if (firstLocker == null)
		{
			return;
		}

		Transform lockerRoot = firstLocker.transform.parent;
		if (lockerRoot == null || lockerRoot.parent == null || lockerRoot.parent.parent == null)
		{
			return;
		}

		CyclopsLocker[] lockers = lockerRoot.parent.parent.GetComponentsInChildren<CyclopsLocker>();
		int num = 0;
		foreach (CyclopsLocker locker in lockers)
		{
			num++;
			if (locker == null)
			{
				continue;
			}

			Transform parent = locker.transform.parent;
			if (parent == null || parent.parent == null)
			{
				continue;
			}

			GameObject target = parent.parent.gameObject;
			target.transform.eulerAngles += new Vector3(0f, 0f, 180f);
			target.transform.position -= (num != 2 ? 2.65f : 2f) * locker.transform.right;
			target.transform.position -= 1f * locker.transform.up;
		}

		PlayWindowSound();
	}

	public void PlayWindowSound()
	{
		if (deployBeaconSound == null)
		{
			return;
		}

		Utils.PlayFMODAsset(deployBeaconSound, transform.position - transform.forward, 20f);
	}

	public static FMODAsset GetFmodAsset(string audioPath)
	{
		FMODAsset asset = ScriptableObject.CreateInstance<FMODAsset>();
		asset.path = audioPath;
		return asset;
	}
}
