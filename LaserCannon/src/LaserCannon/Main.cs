using System.IO;
using System.Reflection;
using Common.Helpers;
using UWE;

namespace LaserCannon;

internal static class Main
{
	internal static readonly string modFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

	internal static ObjectHelper objectHelper;

	internal static Event<bool> OnConfigChanged = new Event<bool>();
}
