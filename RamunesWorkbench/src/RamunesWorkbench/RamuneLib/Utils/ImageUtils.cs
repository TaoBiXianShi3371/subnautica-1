using System.Collections.Generic;
using System.IO;
using RamuneLib.Utils;
using UnityEngine;

namespace RamuneLib.Utils;

internal static class ImageUtils
{
	private static readonly string AssetsFolder =
		Path.Combine(Path.GetDirectoryName(typeof(ImageUtils).Assembly.Location) ?? string.Empty, "Assets");

	private static readonly Dictionary<string, Sprite> CachedSprites = new Dictionary<string, Sprite>();

	private static readonly Dictionary<string, Texture2D> CachedTextures = new Dictionary<string, Texture2D>();

	internal static string GetAssetPath(string filename, string extension = ".png")
	{
		return Path.Combine(AssetsFolder, filename + extension);
	}

	internal static Sprite GetSprite(string filename, string extension = ".png")
	{
		string key = filename + extension;
		if (CachedSprites.TryGetValue(key, out Sprite cached))
		{
			return cached;
		}

		string assetPath = GetAssetPath(filename, extension);
		if (!File.Exists(assetPath))
		{
			Ramune.RamunesWorkbench.RamunesWorkbench.logger?.LogError("Failed to find file at path: " + assetPath);
			return SpriteManager.Get(TechType.None);
		}

		Sprite sprite = Nautilus.Utility.ImageUtils.LoadSpriteFromFile(assetPath, TextureFormat.BC7);
		if (sprite == null)
		{
			Ramune.RamunesWorkbench.RamunesWorkbench.logger?.LogError("Failed to load sprite from path: " + assetPath);
			return SpriteManager.Get(TechType.None);
		}

		CachedSprites.Add(key, sprite);
		return sprite;
	}

	internal static Sprite GetSprite(string filename, TechType fallbackTechType, string extension = ".png")
	{
		string key = filename + extension;
		if (CachedSprites.TryGetValue(key, out Sprite cached))
		{
			return cached;
		}

		string assetPath = GetAssetPath(filename, extension);
		if (!File.Exists(assetPath))
		{
			Ramune.RamunesWorkbench.RamunesWorkbench.logger?.LogWarning("Failed to find file at path: " + assetPath);
			return SpriteManager.Get(fallbackTechType);
		}

		Sprite sprite = Nautilus.Utility.ImageUtils.LoadSpriteFromFile(assetPath, TextureFormat.BC7);
		if (sprite == null)
		{
			Ramune.RamunesWorkbench.RamunesWorkbench.logger?.LogWarning("Failed to load sprite from path: " + assetPath);
			return SpriteManager.Get(fallbackTechType);
		}

		CachedSprites.Add(key, sprite);
		return sprite;
	}

	internal static Sprite GetSprite(TechType techType)
	{
		return SpriteManager.Get(techType);
	}

	internal static Texture2D GetTexture(string filename, string extension = ".png")
	{
		string key = filename + extension;
		if (CachedTextures.TryGetValue(key, out Texture2D cached))
		{
			return cached;
		}

		string assetPath = GetAssetPath(filename, extension);
		if (!File.Exists(assetPath))
		{
			Ramune.RamunesWorkbench.RamunesWorkbench.logger?.LogError("Failed to find file at path: " + assetPath);
			return null;
		}

		Texture2D texture = Nautilus.Utility.ImageUtils.LoadTextureFromFile(assetPath, TextureFormat.BC7);
		if (texture == null)
		{
			Ramune.RamunesWorkbench.RamunesWorkbench.logger?.LogError("Failed to load texture from path: " + assetPath);
			return null;
		}

		CachedTextures.Add(key, texture);
		return texture;
	}
}
