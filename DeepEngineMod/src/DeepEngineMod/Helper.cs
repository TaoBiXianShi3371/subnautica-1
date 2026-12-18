using System.IO;
using System.Reflection;
using DeepEngineMod.BO;
using Nautilus.Utility;
using UnityEngine;

namespace DeepEngineMod;

public class Helper
{
    private static AssetBundle _bundle;

    public static DeepEngineConfig Config { get; internal set; }

    internal static GameObject PowerFXVfxPrefab { get; set; }

    public static AssetBundle Bundle
    {
        get
        {
            if (_bundle == null)
            {
                string path = Path.Combine(MainDirectory, "Assets");
                _bundle = AssetBundle.LoadFromFile(Path.Combine(path, Constant.AssetName));
            }
            return _bundle;
        }
        set
        {
            _bundle = value;
        }
    }

    internal static string MainDirectory => Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

    public static Sprite GetImageFromBundle(string name)
    {
        AssetBundle bundle = Bundle;
        if (bundle == null)
        {
            return null;
        }
        Texture2D texture = bundle.LoadAsset<Texture2D>(name);
        return texture != null ? ImageUtils.LoadSpriteFromTexture(texture) : null;
    }
}
