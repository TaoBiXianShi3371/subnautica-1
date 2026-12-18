using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Common.Animation;

public static class AnimationFuncs
{
	public static Func<Color, Color> SinusoidalColor(Color min, Color max, float frequency)
	{
		return delegate
		{
			float num = MathUtil.Sin01(Time.time * frequency);
			return Color.Lerp(min, max, num);
		};
	}
}
