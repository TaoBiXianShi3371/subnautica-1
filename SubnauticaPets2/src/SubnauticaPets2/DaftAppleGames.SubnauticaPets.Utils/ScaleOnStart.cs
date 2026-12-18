using UnityEngine;

namespace DaftAppleGames.SubnauticaPets.Utils;

internal class ScaleOnStart : MonoBehaviour
{
	public Vector3 Scale = new Vector3(1f, 1f, 1f);

	public void Start()
	{
		((Component)this).transform.localScale = Scale;
	}
}
