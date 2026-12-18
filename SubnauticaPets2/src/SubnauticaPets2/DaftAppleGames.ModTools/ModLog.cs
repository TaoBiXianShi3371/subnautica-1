using BepInEx.Logging;

namespace DaftAppleGames.ModTools;

internal class ModLog
{
	private bool _detailedLogging;

	private readonly ManualLogSource _bepLog;

	public ModLog(ManualLogSource bepInExLog, bool detailedLogging)
	{
		_bepLog = bepInExLog;
		_detailedLogging = detailedLogging;
	}

	public void SetDetailedLoggingState(bool newState)
	{
		_detailedLogging = newState;
	}

	public void Log(LogLevel logLevel, string message)
	{
		switch (logLevel)
		{
		case LogLevel.Info:
			_bepLog.LogInfo((object)message);
			break;
		case LogLevel.Debug:
			if (_detailedLogging)
			{
				_bepLog.LogDebug((object)message);
			}
			break;
		case LogLevel.Warning:
			_bepLog.LogWarning((object)message);
			break;
		case LogLevel.Error:
			_bepLog.LogError((object)message);
			break;
		}
	}

	public void LogInfo(string logEntry)
	{
		Log(LogLevel.Info, logEntry);
	}

	public void LogDebug(string logEntry)
	{
		Log(LogLevel.Debug, logEntry);
	}

	public void LogWarning(string logEntry)
	{
		Log(LogLevel.Warning, logEntry);
	}

	public void LogError(string logEntry)
	{
		Log(LogLevel.Error, logEntry);
	}
}
