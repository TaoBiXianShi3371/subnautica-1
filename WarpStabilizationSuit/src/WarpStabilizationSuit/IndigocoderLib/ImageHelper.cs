using System.IO;
using System.Reflection;
using Nautilus.Utility;
using UnityEngine;

namespace IndigocoderLib;

public static class ImageHelper
{
	public static Sprite GetSpriteFromAssetsFolder(string imageName, string asetFolderPath = null)
	{
		string assetsFolder = string.IsNullOrEmpty(asetFolderPath)
			? Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets")
			: asetFolderPath;
		return ImageUtils.LoadSpriteFromFile(Path.Combine(assetsFolder, imageName), TextureFormat.BC7);
	}
}
