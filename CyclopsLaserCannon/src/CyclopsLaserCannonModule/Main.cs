using System.IO;
using System.Reflection;
using UWE;
using UnityEngine;

namespace CyclopsLaserCannonModule;

internal static class Main
{
	internal static Material cannon_material;

	internal static Sprite buttonSprite;

	internal static bool isAssetsLoaded;

	internal static CannonPrefab cannonPrefab;

	internal static readonly string modFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

	internal static Event<string> onConfigurationChanged = new Event<string>();
}
