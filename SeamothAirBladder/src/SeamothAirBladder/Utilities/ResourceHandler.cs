using System;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace SeamothAirBladder.Utilities;

internal class ResourceHandler
{
	public static Sprite? LoadSpriteFromFile(string filePath)
	{
		try
		{
			if (!Path.IsPathRooted(filePath))
			{
				filePath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "", filePath);
			}

			if (!File.Exists(filePath))
			{
				Plugin.Log?.LogError("Sprite file not found: " + filePath);
				return null;
			}

			byte[] fileData = File.ReadAllBytes(filePath);
			Texture2D texture = new Texture2D(2, 2, TextureFormat.ARGB32, false);
			if (!ImageConversion.LoadImage(texture, fileData))
			{
				Plugin.Log?.LogError("Failed to load image data from: " + filePath);
				return null;
			}

			texture.filterMode = FilterMode.Bilinear;
			texture.wrapMode = TextureWrapMode.Clamp;
			return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
		}
		catch (Exception ex)
		{
			Plugin.Log?.LogError("Exception loading sprite from " + filePath + ": " + ex.Message + "\n" + ex.StackTrace);
			return null;
		}
	}

	public static AudioClip? LoadAudioClipFromFile(string filePath)
	{
		try
		{
			if (!Path.IsPathRooted(filePath))
			{
				filePath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? "", filePath);
			}

			if (!File.Exists(filePath))
			{
				Plugin.Log?.LogError("Audio file not found: " + filePath);
				return null;
			}

			return AudioHandler.WavToAudioClip(File.ReadAllBytes(filePath), 0, "airbladder");
		}
		catch (Exception ex)
		{
			Plugin.Log?.LogError("Exception loading audio from " + filePath + ": " + ex.Message + "\n" + ex.StackTrace);
			return null;
		}
	}
}
