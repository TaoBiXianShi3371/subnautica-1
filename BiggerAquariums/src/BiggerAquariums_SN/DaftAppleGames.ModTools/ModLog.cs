using BepInEx.Logging;

namespace DaftAppleGames.ModTools;

internal class ModLog
{
	private readonly ManualLogSource _bepLog;

	public ModLog(ManualLogSource bepInExLog)
	{
		_bepLog = bepInExLog;
	}

	public void LogWarning(string logEntry)
	{
		_bepLog.LogWarning(logEntry);
	}

	public void LogError(string logEntry)
	{
		_bepLog.LogError(logEntry);
	}
}
