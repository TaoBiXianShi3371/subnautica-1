using System.IO;
using System.Reflection;

namespace AncientSword;

internal static class Main
{
	internal static readonly string modFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
}
