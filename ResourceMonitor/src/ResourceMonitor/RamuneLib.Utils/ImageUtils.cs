using System.Collections.Generic;
using System.IO;
using Nautilus.Utility;
using UnityEngine;

namespace RamuneLib.Utils;

public static class ImageUtils
{
	private static Dictionary<string, Texture2D> CachedTextures = new Dictionary<string, Texture2D>();

	private static Dictionary<string, Sprite> CachedSprites = new Dictionary<string, Sprite>();

	public static void FitConstructableBoundsFromRenderers(GameObject go, float extraDepth = 0.25f, float extraMargin = 0.02f, float minDepth = 0.2f, float forwardOffset = 0.02f)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>(true);
		if (componentsInChildren != null && componentsInChildren.Length != 0)
		{
			Bounds bounds = componentsInChildren[0].bounds;
			for (int i = 1; i < componentsInChildren.Length; i++)
			{
				(bounds).Encapsulate(componentsInChildren[i].bounds);
			}
			Transform transform = go.transform;
			Vector3 val = transform.InverseTransformPoint((bounds).center);
			Vector3 size = (bounds).size;
			float num = Mathf.Max(size.z + extraDepth, minDepth);
			float num2 = size.x + extraMargin;
			float num3 = size.y + extraMargin;
			ConstructableBounds val2 = go.GetComponent<ConstructableBounds>();
			if ((Object)(object)val2 == (Object)null)
			{
				val2 = go.AddComponent<ConstructableBounds>();
			}
			OrientedBounds bounds2 = val2.bounds;
			bounds2.position = val + new Vector3(0f, 0f, forwardOffset);
			bounds2.rotation = Quaternion.identity;
			(bounds2).size = new Vector3(num2, num3, num);
			val2.bounds = bounds2;
		}
	}

	public static string GetAssetPath(string filename, string extension = ".png")
	{
		return Path.Combine(Variables.Paths.AssetsFolder, filename + extension);
	}

	public static Sprite GetSprite(string filename, string extension = ".png")
	{
		if (CachedSprites.ContainsKey(filename + extension))
		{
			return CachedSprites[filename + extension];
		}
		Sprite val = Nautilus.Utility.ImageUtils.LoadSpriteFromFile(GetAssetPath(filename, extension), (TextureFormat)25);
		CachedSprites.Add(filename + extension, val);
		return val;
	}

	public static Sprite GetSprite(TechType techType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return SpriteManager.Get(techType);
	}

	public static Sprite AsUnitySprite(this Sprite sprite)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		return Sprite.Create(sprite.texture, new Rect(0f, 0f, (float)((Texture)sprite.texture).width, (float)((Texture)sprite.texture).height), new Vector2(0.5f, 0.5f));
	}

	public static Texture2D GetTexture(string filename, string extension = ".png")
	{
		if (CachedTextures.ContainsKey(filename + extension))
		{
			return CachedTextures[filename + extension];
		}
		Texture2D val = Nautilus.Utility.ImageUtils.LoadTextureFromFile(GetAssetPath(filename, extension), (TextureFormat)25);
		CachedTextures.Add(filename + extension, val);
		return val;
	}
}
