using System;
using System.Reflection;
using BepInEx.Logging;

namespace Common;

public static class QuickLogger
{
	private static readonly AssemblyName ModName;

	private static readonly ManualLogSource _manualLogSource;

	public static bool DebugLogsEnabled;

	static QuickLogger()
	{
		ModName = Assembly.GetExecutingAssembly().GetName();
		DebugLogsEnabled = false;
		_manualLogSource = Logger.CreateLogSource(ModName.Name);
	}

	public static void Info(string msg, bool showOnScreen = false)
	{
		_manualLogSource.LogInfo((object)msg);
		if (showOnScreen)
		{
			ErrorMessage.AddMessage(msg);
		}
	}

	public static void Debug(string msg, bool showOnScreen = false)
	{
		_manualLogSource.LogDebug((object)msg);
		if (DebugLogsEnabled && showOnScreen)
		{
			ErrorMessage.AddDebug(msg);
		}
	}

	public static void Error(string msg, bool showOnScreen = false)
	{
		_manualLogSource.LogError((object)msg);
		if (showOnScreen)
		{
			ErrorMessage.AddError(msg);
		}
	}

	public static void Error(string msg, Exception ex)
	{
		_manualLogSource.LogError((object)$"{msg}{Environment.NewLine}{ex}");
	}

	public static void Error(Exception ex)
	{
		_manualLogSource.LogError((object)ex);
	}

	public static void Warning(string msg, bool showOnScreen = false)
	{
		_manualLogSource.LogWarning((object)msg);
		if (showOnScreen)
		{
			ErrorMessage.AddWarning(msg);
		}
	}

	public static string GetAssemblyVersion()
	{
		Version version = ModName.Version;
		if (version.Revision > 0)
		{
			return $"{version.Major}.{version.Minor}.{version.Build} rev:{version.Revision}";
		}
		if (version.Build > 0)
		{
			return $"{version.Major}.{version.Minor}.{version.Build}";
		}
		if (version.Minor > 0)
		{
			return $"{version.Major}.{version.Minor}.0";
		}
		return $"{version.Major}.0.0";
	}

	public static string GetAssemblyName()
	{
		return ModName.Name;
	}
}
