using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace TorpedoImprovements;

internal static class ImageUtils
{
    private static readonly Dictionary<string, Texture2D> TextureCache = new Dictionary<string, Texture2D>();
    private static readonly Dictionary<string, Sprite> SpriteCache = new Dictionary<string, Sprite>();

    public static Sprite LoadSprite(string path, Vector2 pivot = default, float pixelsPerUnit = 100f, SpriteMeshType spriteType = SpriteMeshType.Tight)
    {
        if (SpriteCache.TryGetValue(path, out Sprite cached))
        {
            return cached;
        }

        Texture2D texture = LoadTexture(path);
        if (texture == null)
        {
            return null;
        }

        Sprite sprite = TextureToSprite(texture, pivot, pixelsPerUnit, spriteType);
        SpriteCache[path] = sprite;
        return sprite;
    }

    public static Sprite Load9SliceSprite(string path, RectOffset slices, Vector2 pivot = default, float pixelsPerUnit = 100f, SpriteMeshType spriteType = SpriteMeshType.Tight)
    {
        string key = path + "|" + slices.left + "," + slices.right + "," + slices.top + "," + slices.bottom;
        if (SpriteCache.TryGetValue(key, out Sprite cached))
        {
            return cached;
        }

        Texture2D texture = LoadTexture(path);
        if (texture == null)
        {
            return null;
        }

        // Sprite.Create expects the border as (left, bottom, right, top); RectOffset is (left, right, top, bottom).
        Vector4 border = new Vector4(slices.left, slices.bottom, slices.right, slices.top);
        Sprite sprite = TextureToSprite(texture, pivot, pixelsPerUnit, spriteType, border);
        SpriteCache[key] = sprite;
        return sprite;
    }

    public static Texture2D LoadTexture(string path)
    {
        if (TextureCache.TryGetValue(path, out Texture2D cached))
        {
            return cached;
        }

        if (!File.Exists(path))
        {
            return null;
        }

        byte[] data = File.ReadAllBytes(path);
        Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        if (ImageConversion.LoadImage(texture, data))
        {
            TextureCache[path] = texture;
            return texture;
        }

        UnityEngine.Object.Destroy(texture);
        return null;
    }

    public static Sprite TextureToSprite(Texture2D texture, Vector2 pivot = default, float pixelsPerUnit = 100f, SpriteMeshType spriteType = SpriteMeshType.Tight, Vector4 border = default)
    {
        return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), pivot, pixelsPerUnit, 0u, spriteType, border);
    }
}
