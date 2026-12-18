using UnityEngine;

namespace Ungeziefi.Creature_Healthbars;

public class FaceCamera : MonoBehaviour
{
	private Transform cameraTransform;

	private void LateUpdate()
	{
		if (cameraTransform == null)
		{
			// MainCamera can be missing while a scene loads and its transform is recreated when the
			// active camera changes, so resolve lazily instead of caching once in Start.
			Camera camera = MainCamera.camera;
			if (camera == null)
			{
				return;
			}

			cameraTransform = camera.transform;
		}

		Vector3 direction = transform.position - cameraTransform.position;
		if (direction.sqrMagnitude < 0.0001f)
		{
			return;
		}

		transform.rotation = Quaternion.LookRotation(direction);
	}
}
