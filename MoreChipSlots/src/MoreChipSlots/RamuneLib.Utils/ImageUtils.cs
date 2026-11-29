using System.Collections.Generic;
using System.IO;
using Nautilus.Utility;
using UnityEngine;

namespace RamuneLib.Utils;

public static class ImageUtils
{
	private static readonly Dictionary<string, Sprite> CachedSprites = new Dictionary<string, Sprite>();

	private static readonly Dictionary<string, Texture2D> CachedTextures = new Dictionary<string, Texture2D>();

	private static string GetPath(string filename)
	{
		return Path.Combine(Variables.Paths.AssetsFolder, filename + ".png");
	}

	public static Sprite GetSprite(string filename)
	{
		if (CachedSprites.TryGetValue(filename, out var value))
		{
			return value;
		}
		string path = GetPath(filename);
		if (!File.Exists(path))
		{
			Debug.LogError((object)("[ImageUtils] Sprite not found: " + path));
			return null;
		}
		Sprite val = Nautilus.Utility.ImageUtils.LoadSpriteFromFile(path, (TextureFormat)25);
		CachedSprites[filename] = val;
		return val;
	}

	public static Texture2D GetTexture(string filename)
	{
		if (CachedTextures.TryGetValue(filename, out var value))
		{
			return value;
		}
		string path = GetPath(filename);
		if (!File.Exists(path))
		{
			Debug.LogError((object)("[ImageUtils] Texture not found: " + path));
			return null;
		}
		Texture2D val = Nautilus.Utility.ImageUtils.LoadTextureFromFile(path, (TextureFormat)25);
		CachedTextures[filename] = val;
		return val;
	}
}
