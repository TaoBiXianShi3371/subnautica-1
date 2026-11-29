using System;
using System.IO;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SubnauticaMap;

public static class ImageUtils
{
	public static Sprite LoadSprite(string FilePath, float PixelsPerUnit = 100f, SpriteMeshType spriteType = (SpriteMeshType)1)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Texture2D val = LoadTexture(FilePath, (TextureFormat)12);
		if (!(((Object)(object)val) != null))
		{
			return null;
		}
		return Sprite.Create(val, new Rect(0f, 0f, (float)((Texture)val).width, (float)((Texture)val).height), new Vector2(0f, 0f), PixelsPerUnit, 0u, spriteType);
	}

	public static Texture2D LoadTexture(string path, TextureFormat format = (TextureFormat)12)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		try
		{
			Texture2D val = new Texture2D(2, 2, format, false);
			ImageConversion.LoadImage(val, File.ReadAllBytes(path));
			((Texture)val).wrapMode = (TextureWrapMode)1;
			return val;
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
			Logger.Write("Can't read file '" + Path.GetFileName(path) + "'");
		}
		return null;
	}

	public static Texture2D LoadTexture(byte[] data, TextureFormat format = (TextureFormat)12)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		try
		{
			Texture2D val = new Texture2D(2, 2, format, false);
			ImageConversion.LoadImage(val, data);
			((Texture)val).wrapMode = (TextureWrapMode)1;
			return val;
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
			Logger.Write("Invalid image data");
		}
		return null;
	}

	public static Texture2D Render2Texture(RenderTexture rt, TextureFormat format = (TextureFormat)12)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		RenderTexture.active = rt;
		Texture2D val = new Texture2D(((Texture)rt).width, ((Texture)rt).height, format, false);
		val.ReadPixels(new Rect(0f, 0f, (float)((Texture)rt).width, (float)((Texture)rt).height), 0, 0, false);
		val.Apply();
		RenderTexture.active = null;
		return val;
	}

	public static Sprite Texture2Sprite(Texture2D tex)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		return Sprite.Create(tex, new Rect(0f, 0f, (float)((Texture)tex).width, (float)((Texture)tex).height), new Vector2(0f, 0f), 100f, 0u, (SpriteMeshType)1);
	}
}
