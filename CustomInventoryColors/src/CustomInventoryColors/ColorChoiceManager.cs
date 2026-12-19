using System.Collections.Generic;
using CustomInventoryColors.ColorChoices;
using UnityEngine;

namespace CustomInventoryColors;

internal static class ColorChoiceManager
{
	public static List<ColorChoice> ColorChoices;

	private static bool _initialized = false;

	private static ColorChoice[] _defaultColorChoices = new ColorChoice[11]
	{
		new DefaultColorChoice(),
		new ColorChoice("Red", new Color(1f, 8f / 51f, 8f / 51f)),
		new ColorChoice("Orange", new Color(1f, 22f / 51f, 1f / 85f)),
		new ColorChoice("Yellow", new Color(84f / 85f, 0.8901961f, 1f / 85f)),
		new ColorChoice("Green", new Color(0.34509805f, 0.9098039f, 28f / 85f)),
		new ColorChoice("Dark Green", new Color(0.11764706f, 0.5254902f, 8f / 51f)),
		new ColorChoice("Cyan", new Color(0f, 0.85f, 0.98f)),
		new ColorChoice("Purple", new Color(28f / 51f, 0.3372549f, 1f)),
		new ColorChoice("Pink", new Color(1f, 22f / 85f, 69f / 85f)),
		new ColorChoice("White", new Color(1f, 1f, 1f)),
		new ColorChoice("Gray", new Color(0.5f, 0.5f, 0.5f))
	};

	public static void Initialize()
	{
		ColorChoices = new List<ColorChoice>(_defaultColorChoices);
		foreach (CustomBackground loadedBackground in CustomColorChoiceManager.LoadedBackgrounds)
		{
			ColorChoices.Add(new CustomColorChoice(loadedBackground));
		}
		_initialized = true;
	}

	public static void RefreshAll()
	{
		if (!_initialized)
		{
			return;
		}
		foreach (ColorChoice colorChoice in ColorChoices)
		{
			colorChoice.RefreshSprite();
		}
	}

	public static ColorChoice GetColorChoiceAtIndex(int index)
	{
		return ColorChoices[index];
	}

	public static string[] GetColorChoiceNames(BackgroundType backgroundType)
	{
		string[] array = new string[ColorChoices.Count];
		for (int i = 0; i < ColorChoices.Count; i++)
		{
			array[i] = ColorChoices[i].GetColoredNameString(backgroundType);
		}
		return array;
	}

	public static int ChoiceNameToIndex(string backgroundDataID, string choiceOption)
	{
		BackgroundData[] backgroundsDatas = BackgroundDataManager.BackgroundsDatas;
		foreach (BackgroundData backgroundData in backgroundsDatas)
		{
			if (!(backgroundData.ID == backgroundDataID))
			{
				continue;
			}
			for (int j = 0; j < ColorChoices.Count; j++)
			{
				if (ColorChoices[j].GetColoredNameString(backgroundData.BackgroundType) == choiceOption)
				{
					return j;
				}
			}
		}
		return 0;
	}
}
