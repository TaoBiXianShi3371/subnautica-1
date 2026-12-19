using BepInEx.Logging;

namespace ComponentPortFramework;

public interface ILogger
{
	void Log(LogLevel severity, string message);
}
