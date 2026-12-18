using System;
using System.Diagnostics;
using BepInEx.Logging;

namespace Common
{
	internal static class Log
	{
		public enum MsgType { DBG, INFO, WARNING, ERROR, EXCEPTION }

		internal static ManualLogSource logger;

		public static void msg(string str, MsgType msgType)
		{
			if (logger == null)
				return;

			switch (msgType)
			{
				case MsgType.WARNING: logger.LogWarning(str); break;
				case MsgType.ERROR:
				case MsgType.EXCEPTION: logger.LogError(str); break;
				default: logger.LogInfo(str); break;
			}
		}

		public static void msg(Exception e, string str = "", bool verbose = true) =>
			msg($"{(str == "" ? "" : str + ": ")}{(verbose ? formatException(e) : e.Message)}", MsgType.EXCEPTION);

		static string formatException(Exception e) =>
			(e == null) ? "" : $"\r\n{e.GetType()}: {e.Message}\r\nSTACKTRACE:\r\n{e.StackTrace}\r\n" + formatException(e.InnerException);
	}

	internal static partial class StringExtensions
	{
		public static void log(this string s) => Log.msg(s, Log.MsgType.INFO);
		public static void logWarning(this string s) => Log.msg(s, Log.MsgType.WARNING);
		public static void logError(this string s) => Log.msg(s, Log.MsgType.ERROR);

		// debug logging is compiled out completely in release builds to keep the log clean
		[Conditional("NEVER_DEBUG_LOG")]
		public static void logDbg(this string s) {}

		[Conditional("NEVER_DEBUG_LOG")]
		public static void logDbg(this string s, bool condition) {}

		[Conditional("NEVER_DEBUG_LOG")]
		public static void logDbgError(this string s, bool condition) {}
	}

	internal static class Debug
	{
		public static IDisposable profiler(string message = null, string filename = null, bool allowNested = true) => null;

		[Conditional("DEBUG")]
		public static void assert(bool condition, string message = null, [System.Runtime.CompilerServices.CallerFilePath] string __filename = "", [System.Runtime.CompilerServices.CallerLineNumber] int __line = 0)
		{
			if (!condition)
				throw new Exception($"Assertion failed{(message != null ? ": " + message : "")} ({__filename}:{__line})");
		}
	}
}
