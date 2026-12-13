using System.IO;
using System.Reflection;
using UnityEngine;

namespace PlasmaCannonArm;

internal static class Main
{
    public static AssetBundle assetBundle;

    public static Material plasma_Material;

    public static readonly string modFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
}
