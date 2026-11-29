using System;
using System.Reflection;
using BepInEx.Logging;

namespace Common
{
    /// <summary>
    /// Drop-in replacement for the removed MCUServices.Logger / old CnrLogger.
    /// Routes all log output through BepInEx so it lands in LogOutput.log.
    /// </summary>
    internal static class CnrLogger
    {
        private static readonly AssemblyName ModName = Assembly.GetExecutingAssembly().GetName();
        private static ManualLogSource _log;

        internal static bool DebugLogsEnabled = false;

        internal static void SetLogger(ManualLogSource logger)
        {
            _log = logger;
        }

        private static void Write(LogLevel level, string msg, bool showOnScreen)
        {
            if (_log != null)
            {
                _log.Log(level, msg);
            }
            else
            {
                Console.WriteLine("[CyclopsNuclearReactor:" + level + "] " + msg);
            }

            if (!showOnScreen)
            {
                return;
            }

            try
            {
                ErrorMessage.AddMessage(msg);
            }
            catch
            {
                // The UI may not exist yet during patch time. Never let logging break startup.
            }
        }

        public static void Info(string msg, bool showOnScreen = false, AssemblyName callingAssembly = null)
        {
            Write(LogLevel.Info, msg, showOnScreen);
        }

        public static void Debug(string msg, bool showOnScreen = false, AssemblyName callingAssembly = null)
        {
            if (DebugLogsEnabled)
            {
                Write(LogLevel.Debug, msg, showOnScreen);
            }
        }

        public static void Error(string msg, bool showOnScreen = false, AssemblyName callingAssembly = null)
        {
            Write(LogLevel.Error, msg, showOnScreen);
        }

        public static void Error(string msg, Exception ex, AssemblyName callingAssembly = null)
        {
            Write(LogLevel.Error, msg + Environment.NewLine + ex, false);
        }

        public static void Error(Exception ex, AssemblyName callingAssembly = null)
        {
            Write(LogLevel.Error, ex.ToString(), false);
        }

        public static void Warning(string msg, bool showOnScreen = false, AssemblyName callingAssembly = null)
        {
            Write(LogLevel.Warning, msg, showOnScreen);
        }

        public static string GetAssemblyVersion()
        {
            Version v = ModName.Version;
            if (v.Revision > 0) return $"{v.Major}.{v.Minor}.{v.Build} rev:{v.Revision}";
            if (v.Build > 0) return $"{v.Major}.{v.Minor}.{v.Build}";
            if (v.Minor > 0) return $"{v.Major}.{v.Minor}.0";
            return $"{v.Major}.0.0";
        }
    }
}
