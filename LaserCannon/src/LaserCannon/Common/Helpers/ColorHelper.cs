using System;
using UnityEngine;

namespace Common.Helpers;

public static class ColorHelper
{
	public static Color Red => Color.red;

	public static Color Green => Color.green;

	public static Color Blue => Color.blue;

	public static Color Yellow => Color.yellow;

	public static Color White => Color.white;

	public static Color Magenta => Color.magenta;

	public static Color Cyan => Color.cyan;

	public static Color Orange => (Color)new Color32(byte.MaxValue, (byte)146, (byte)71, byte.MaxValue);

	public static Color Lime => new Color(0.749f, 1f, 0f, 1f);

	public static Color Amethyst => new Color(0.6f, 0.4f, 0.8f, 1f);

	public static Color LightBlue => new Color(0.338f, 0.475f, 0.978f, 1f);

	public static Color[] Colors => (Color[])(object)new Color[11]
	{
		Red, Green, Blue, Yellow, White, Magenta, Cyan, Orange, Lime, Amethyst,
		LightBlue
	};

	public static string[] ColorNames => new string[11]
	{
		"Red", "Green", "Blue", "Yellow", "White", "Magenta", "Cyan", "Orange", "Lime", "Amethyst",
		"LightBlue"
	};

	public static Color GetColor(COLORS color)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return Colors[(int)color];
	}

	public static Color GetColor(string color)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		int num = Array.IndexOf(ColorNames, color);
		if (num < 0)
		{
			return Color.white;
		}
		return Colors[num];
	}

	public static string GetColorName(Color color)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < Colors.Length; i++)
		{
			if (Colors[i].Equals(color))
			{
				return ColorNames[i];
			}
		}
		return null;
	}

	public static int GetColorInt(string color)
	{
		int num = Array.IndexOf(ColorNames, color);
		if (num < 0)
		{
			return 1;
		}
		return num;
	}

	public static int GetColorInt(Color color)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		int num = Array.IndexOf(Colors, color);
		if (num < 0)
		{
			return 1;
		}
		return num;
	}
}
