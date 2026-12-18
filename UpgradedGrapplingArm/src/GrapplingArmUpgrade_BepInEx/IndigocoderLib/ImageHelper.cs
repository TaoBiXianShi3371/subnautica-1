using System.IO;
using System.Reflection;
using Nautilus.Utility;
using UnityEngine;

namespace IndigocoderLib;

public static class ImageHelper
{
	public static Sprite GetSpriteFromAssetsFolder(string imageName, string asetFolderPath = null)
	{
		string text = "";
		text = (string.IsNullOrEmpty(asetFolderPath) ? (Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets") + "/" + imageName) : Path.Combine(asetFolderPath + "/" + imageName));
		return ImageUtils.LoadSpriteFromFile(text, (TextureFormat)25);
	}
}
