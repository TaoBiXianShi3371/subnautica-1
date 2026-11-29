using UnityEngine;

namespace ECCLibrary;

/// <summary>
/// Various ECC-related extensions for Transforms.
/// </summary>
public static class TransformExtensions
{
	/// <summary>
	/// Find a GameObject in this object's hierarchy, by name.
	/// </summary>
	/// <param name="transform"></param>
	/// <param name="byName"></param>
	/// <param name="stringComparison"></param>
	/// <returns></returns>
	public static Transform SearchChild(this Transform transform, string byName, ECCStringComparison stringComparison = ECCStringComparison.Equals)
	{
		return ECCUtility.SearchChildRecursive(transform, byName, stringComparison);
	}

	/// <summary>
	/// Locally resets all or some components of this Transform.
	/// </summary>
	/// <param name="transform">This.</param>
	/// <param name="pos">Zero position?</param>
	/// <param name="rot">Zero rotation?</param>
	/// <param name="scl">Zero scale?</param>
	public static void ZeroTransform(this Transform transform, bool pos = true, bool rot = true, bool scl = true)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (pos)
		{
			transform.localPosition = Vector3.zero;
		}
		if (rot)
		{
			transform.localRotation = Quaternion.identity;
		}
		if (scl)
		{
			transform.localScale = Vector3.one;
		}
	}
}
