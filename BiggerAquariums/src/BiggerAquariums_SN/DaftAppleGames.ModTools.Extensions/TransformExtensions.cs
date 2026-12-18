using UnityEngine;

namespace DaftAppleGames.ModTools.Extensions;

internal static class TransformExtensions
{
	public static void LocalZero(this Transform transform)
	{
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = Vector3.one;
	}
}
