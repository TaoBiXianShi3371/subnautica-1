using System.IO;
using UnityEngine;

namespace CustomInventoryColors;

internal static class BackgroundIconGenerator
{
	private static Texture2D _lightnessReferenceTexture;

	private static Texture2D _saturationReferenceTexture;

	private static Texture2D LightnessReferenceTexture
	{
		get
		{
			if (_lightnessReferenceTexture == null)
			{
				_lightnessReferenceTexture = LoadTextureFromFile(Plugin.GetPathInAssetsFolder("Grayscale.png"));
			}
			return _lightnessReferenceTexture;
		}
	}

	private static Texture2D SaturationReferenceTexture
	{
		get
		{
			if (_saturationReferenceTexture == null)
			{
				_saturationReferenceTexture = LoadTextureFromFile(Plugin.GetPathInAssetsFolder("SaturationSource.png"));
			}
			return _saturationReferenceTexture;
		}
	}

	private const bool LinearColorSpace = true;

	private const TextureFormat PaintedTextureFormat = TextureFormat.ARGB32;

	public static Sprite TextureToBackgroundSprite(Texture2D texture)
	{
		if (texture == null)
		{
			throw new FileNotFoundException("Attempting to create background sprite from null texture");
		}
		texture.wrapMode = TextureWrapMode.Clamp;
		texture.filterMode = FilterMode.Bilinear;
		Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), Vector2.one * 0.5f);
		SpriteManager.SetProceduralSlice9Grid(sprite);
		return sprite;
	}

	public static Texture2D LoadTextureFromFile(string filePathToImage)
	{
		if (File.Exists(filePathToImage))
		{
			byte[] data = File.ReadAllBytes(filePathToImage);
			Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false, LinearColorSpace);
			ImageConversion.LoadImage(texture, data);
			return texture;
		}
		return null;
	}

	public static Sprite CreatePaintedIcon(Color color)
	{
		return TextureToBackgroundSprite(PaintGrayscaleTexture(color));
	}

	private static Color PaintGrayPixel(Color newColor, float value, float sourceSaturation, float alpha)
	{
		Color.RGBToHSV(newColor, out float hue, out float saturation, out float colorValue);
		return Color.HSVToRGB(hue, sourceSaturation * saturation, value * colorValue).WithAlpha(alpha);
	}

	private static Texture2D PaintGrayscaleTexture(Color newColor)
	{
		if (LightnessReferenceTexture.GetSize() != SaturationReferenceTexture.GetSize())
		{
			throw new InvalidDataException("Lightness/grayscale image is a different size from the saturation image");
		}
		int width = LightnessReferenceTexture.width;
		int height = LightnessReferenceTexture.height;
		Texture2D texture = new Texture2D(width, height, PaintedTextureFormat, false, LinearColorSpace);
		for (int x = 0; x < width; x++)
		{
			for (int y = 0; y < height; y++)
			{
				float lightness = LightnessReferenceTexture.GetPixel(x, y).r;
				float alpha = LightnessReferenceTexture.GetPixel(x, y).a;
				Color.RGBToHSV(SaturationReferenceTexture.GetPixel(x, y), out _, out float sourceSaturation, out _);
				texture.SetPixel(x, y, PaintGrayPixel(newColor, lightness, sourceSaturation, alpha));
			}
		}
		texture.Apply();
		return texture;
	}

	public static Color GetRepresentationalColor(Texture2D texture)
	{
		Color pixel = texture.GetPixel(0, 0);
		if (texture.height > 3)
		{
			pixel = texture.GetPixel(0, texture.height - 3);
		}
		return new Color(pixel.r, pixel.g, pixel.b, 1f);
	}
}
