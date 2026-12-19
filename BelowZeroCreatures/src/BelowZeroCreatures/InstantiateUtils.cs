using UnityEngine;

namespace BelowZeroCreatures;

internal static class InstantiateUtils
{
	/// <summary>Replacement for the removed <c>UWE.Utils.InstantiateDeactivated</c>.</summary>
	public static GameObject InstantiateDeactivated(GameObject original)
	{
		GameObject gameObject = Object.Instantiate(original);
		gameObject.SetActive(false);
		return gameObject;
	}
}
