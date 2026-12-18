using UnityEngine;

namespace DaftAppleGames.SubnauticaPets.Utils;

internal class RotateModel : MonoBehaviour
{
	public float RotationSpeed = 0.1f;

	public void Update()
	{
		((Component)this).gameObject.transform.Rotate(0f, RotationSpeed, 0f, (Space)1);
	}
}
