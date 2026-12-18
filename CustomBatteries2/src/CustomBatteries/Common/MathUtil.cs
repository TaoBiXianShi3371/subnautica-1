using UnityEngine;

namespace Common;

public static class MathUtil
{
	public static float Sin01(float x)
	{
		return (Mathf.Sin(x) + 1f) / 2f;
	}
}
