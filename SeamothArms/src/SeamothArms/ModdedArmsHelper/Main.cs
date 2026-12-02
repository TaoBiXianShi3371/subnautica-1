using System.IO;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper;

internal static class Main
{
	internal static readonly string modFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

	internal static GameObject helperRoot = null;

	internal static GameObject cacheRoot = null;

	internal static ArmsCacheManager armsGraphics = null;
}
