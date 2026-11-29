using UnityEngine;
using Object = UnityEngine.Object;

namespace ECCLibrary;

/// <summary>
/// Various ECC-related extensions for GameObjects.
/// </summary>
public static class GameObjectExtensions
{
	/// <summary>
	/// Find a GameObject in this object's hierarchy, by name.
	/// </summary>
	/// <param name="gameObject"></param>
	/// <param name="byName"></param>
	/// <param name="stringComparison"></param>
	/// <returns></returns>
	public static GameObject SearchChild(this GameObject gameObject, string byName, ECCStringComparison stringComparison = ECCStringComparison.Equals)
	{
		return ((Component)ECCUtility.SearchChildRecursive(gameObject.transform, byName, stringComparison)).gameObject;
	}
}
