using System.IO;
using System.Reflection;
using Common.Helpers;

namespace ScannerModule;

internal static class Main
{
	internal static ObjectHelper objectHelper;

	internal static readonly string modFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
}
