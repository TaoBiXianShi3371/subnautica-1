using UnityEngine;

namespace ECCLibrary;

/// <summary>
/// Utilities related to the <see cref="T:TrailManager" /> class.
/// </summary>
public static class TrailManagerUtilities
{
	/// <summary>
	/// Animation curve that is flat with a value of 1 all across.
	/// </summary>
	public static AnimationCurve FlatMultiplierAnimationCurve { get; } = new AnimationCurve((Keyframe[])(object)new Keyframe[2]
	{
		new Keyframe(0f, 1f),
		new Keyframe(1f, 1f)
	});


	/// <summary>
	/// Returns an animation curve that represents a straight line from <paramref name="left" /> to <paramref name="right" />.
	/// </summary>
	/// <param name="left"></param>
	/// <param name="right"></param>
	/// <returns></returns>
	public static AnimationCurve GetLinearAnimationCurve(float left, float right)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		return new AnimationCurve((Keyframe[])(object)new Keyframe[2]
		{
			new Keyframe(0f, left),
			new Keyframe(1f, right)
		});
	}

	/// <summary>
	/// Sets the pitch, roll, and yaw multipliers of a given TrailManager to a single value.
	/// </summary>
	/// <param name="trailManager">The TrailManager to modify.</param>
	/// <param name="curve">The curve to assign to each field.</param>
	/// <returns>The same TrailManager (for fluent code).</returns>
	public static TrailManager SetAllMultiplierCurves(TrailManager trailManager, AnimationCurve curve)
	{
		trailManager.rollMultiplier = curve;
		trailManager.pitchMultiplier = curve;
		trailManager.yawMultiplier = curve;
		return trailManager;
	}
}
