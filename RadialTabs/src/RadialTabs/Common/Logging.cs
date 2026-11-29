using BepInEx.Logging;

namespace Common;

public class Logging
{
	internal static ManualLogSource Logger;

	public static void Initialize(ManualLogSource logSource)
	{
		Logger = logSource;
	}
}
