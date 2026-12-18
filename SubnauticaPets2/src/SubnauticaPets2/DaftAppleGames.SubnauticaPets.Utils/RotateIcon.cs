using UnityEngine;

namespace DaftAppleGames.SubnauticaPets.Utils;

internal class RotateIcon : MonoBehaviour
{
	public float RotationSpeed = 0.01f;

	public void Update()
	{
		((Component)this).gameObject.transform.Rotate(0f, 0f, 0.2f, (Space)1);
	}
}
