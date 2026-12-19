using System.IO;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MoonHarvestLeviathan.Assets;

internal static class EmbeddedTextureLoader
{
    public static Texture2D LoadPng(Assembly assembly, string resourceName, string textureName)
    {
        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        if (stream == null)
        {
            throw new InvalidDataException("Embedded image resource '" + resourceName + "' was not found in '" + assembly.GetName().Name + "'.");
        }
        byte[] data;
        using (MemoryStream memoryStream = new MemoryStream())
        {
            stream.CopyTo(memoryStream);
            data = memoryStream.ToArray();
        }
        if (data.Length == 0)
        {
            throw new InvalidDataException("Embedded image resource '" + resourceName + "' is empty.");
        }
        Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false, false);
        try
        {
            if (!ImageConversion.LoadImage(texture, data, true))
            {
                throw new InvalidDataException("Unity could not decode embedded PNG '" + resourceName + "'.");
            }
            texture.name = textureName;
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            return texture;
        }
        catch
        {
            Object.DestroyImmediate(texture);
            throw;
        }
    }
}
