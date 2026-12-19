using System.Collections.Generic;
using UnityEngine;

namespace CustomInventoryColors.ColorChoices;

internal class DefaultColorChoice : ColorChoice
{
	private Sprite _defaultSprite;

	private Dictionary<CraftData.BackgroundType, Sprite> _backgroundSprites = new Dictionary<CraftData.BackgroundType, Sprite>();

	public DefaultColorChoice()
		: base("Default", Color.white)
	{
	}

	protected override string GetName(BackgroundType backgroundType)
	{
		if (backgroundType.UseEnum)
		{
			switch ((int)backgroundType.EnumValue)
			{
				case 0:
					return "Default (blue)";
				case 1:
					return "Default (purple)";
				case 2:
					return "Default (violet)";
				case 3:
					return "Default (violet)";
				case 4:
					return "Default (green)";
				case 5:
					return "Default (green)";
				case 6:
					return "Default (purple)";
				default:
					return "Unknown";
			}
		}
		return GetColoredNameString(new BackgroundType(CraftData.BackgroundType.Normal));
	}

	private void CacheBackgroundSprite(CraftData.BackgroundType type, Sprite sprite)
	{
		if (!_backgroundSprites.ContainsKey(type))
		{
			_backgroundSprites.Add(type, sprite);
		}
		else
		{
			_backgroundSprites[type] = sprite;
		}
	}

	private bool BackgroundSpriteCached(CraftData.BackgroundType type)
	{
		return _backgroundSprites.ContainsKey(type);
	}

	private Sprite GetBackgroundSprite(CraftData.BackgroundType type)
	{
		if (_backgroundSprites.TryGetValue(type, out Sprite value))
		{
			return value;
		}
		return null;
	}

	public override Sprite GetSprite(BackgroundType backgroundType)
	{
		if (backgroundType.VanillaBackground)
		{
			CraftData.BackgroundType enumValue = backgroundType.EnumValue;
			if (!BackgroundSpriteCached(enumValue))
			{
				CacheBackgroundSprite(enumValue, BackgroundDataManager.GetBackgroundData(backgroundType).DefaultSprite);
			}
			return GetBackgroundSprite(enumValue);
		}
		if (_defaultSprite == null)
		{
			_defaultSprite = BackgroundDataManager.GetDefaultBackgroundData().DefaultSprite;
		}
		return _defaultSprite;
	}

	public override void RefreshSprite()
	{
		_backgroundSprites = new Dictionary<CraftData.BackgroundType, Sprite>();
		_defaultSprite = null;
	}

	public override Color TextColor(BackgroundType backgroundType)
	{
		return Color.white;
	}
}
