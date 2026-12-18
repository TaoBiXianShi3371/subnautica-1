using System.Collections.Generic;
using UnityEngine;

namespace Common;

internal class NumberFormatter
{
	private static readonly IDictionary<int, string> _formattedValueCache = new Dictionary<int, string>();

	internal static string FormatValue(float value)
	{
		int value2 = Mathf.CeilToInt(value);
		return FormatValue(value2);
	}

	internal static string FormatValue(int value)
	{
		if (!_formattedValueCache.TryGetValue(value, out var value2))
		{
			value2 = HandleLargeNumbers(value) ?? "";
			_formattedValueCache.Add(value, value2);
		}
		return value2;
	}

	private static string HandleLargeNumbers(float possiblyLargeValue)
	{
		if (possiblyLargeValue > 9999999f)
		{
			return $"{possiblyLargeValue / 1000000f:F1}M";
		}
		if (possiblyLargeValue > 9999f)
		{
			return $"{possiblyLargeValue / 1000f:F1}K";
		}
		return $"{possiblyLargeValue:F0}";
	}

	internal static Color GetNumberColor(float value, float max, float min)
	{
		float num = (min + max) / 2f;
		if (value < min)
		{
			return Color.white;
		}
		if (value <= num)
		{
			return Color.Lerp(Color.red, Color.yellow, (value - min) / (num - min));
		}
		if (value <= max)
		{
			return Color.Lerp(Color.yellow, Color.green, (value - num) / (max - num));
		}
		return Color.white;
	}
}
