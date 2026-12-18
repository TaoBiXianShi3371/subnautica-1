using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Common
{
	// base class for console commands (registered into DevConsole)
	internal abstract class PersistentConsoleCommands
	{
		class CommandInfo
		{
			public MethodInfo method;
			public ParameterInfo[] parameters;
			public int requiredParams;
			public DevConsole.Callback callback;
		}

		readonly Dictionary<string, CommandInfo> commands = new();

		public static void register<T>() where T : PersistentConsoleCommands, new()
		{
			var host = new T();
			host.init();

			var registrar = UnityHelper.createPersistentGameObject<Registrar>($"{ModInfo.ID}.ConsoleCommands").GetComponent<Registrar>();
			registrar.host = host;
			registrar.register();
		}

		void init()
		{
			const BindingFlags bf = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly;

			foreach (var method in GetType().GetMethods(bf))
			{
				if (method.IsSpecialName)
					continue;

				var paramInfo = method.GetParameters();
				int requiredParamCount = 0;

				for (int i = 0; i < paramInfo.Length; i++)
				{
					if (Nullable.GetUnderlyingType(paramInfo[i].ParameterType) == null && !paramInfo[i].HasDefaultValue)
						requiredParamCount = i + 1;
				}

				string cmdName = method.Name;
				commands[cmdName] = new CommandInfo
				{
					method = method,
					parameters = paramInfo,
					requiredParams = requiredParamCount,
					callback = n => runCommand(cmdName, n?.data)
				};
			}
		}

		void registerCommands()
		{
			foreach (var cmd in commands)
				DevConsole.RegisterConsoleCommand(cmd.Key, cmd.Value.callback, false, false);
		}

		void unregisterCommands()
		{
			foreach (var cmd in commands)
				DevConsole.UnregisterConsoleCommand(cmd.Key, cmd.Value.callback);
		}

		void runCommand(string cmd, Hashtable data)
		{
			if (!commands.TryGetValue(cmd, out var cmdInfo))
				return;

			if ((data?.Count ?? 0) < cmdInfo.requiredParams)
			{
				$"Not enough parameters for console command '{cmd}'".logError();
				return;
			}

			ParameterInfo[] paramInfo = cmdInfo.parameters;
			object[] cmdParams = new object[paramInfo.Length];

			if (paramInfo.Length == 1 && paramInfo[0].ParameterType == typeof(Hashtable))
			{
				cmdParams[0] = data;
			}
			else
			{
				for (int i = 0; i < paramInfo.Length; i++)
				{
					object param = data?[i];

					if (param == null && paramInfo[i].HasDefaultValue)
						cmdParams[i] = paramInfo[i].DefaultValue;
					else
						cmdParams[i] = convertParam(param, paramInfo[i].ParameterType);
				}
			}

			try { cmdInfo.method.Invoke(this, cmdParams); }
			catch (Exception e) { Log.msg(e, $"Console command '{cmd}'"); }
		}

		static object convertParam(object value, Type targetType)
		{
			if (targetType == typeof(string))
				return value?.ToString();

			if (value == null)
				return targetType.IsValueType ? Activator.CreateInstance(targetType) : null;

			if (targetType.IsEnum)
				return Enum.Parse(targetType, value.ToString(), true);

			return Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
		}

		class Registrar : MonoBehaviour
		{
			public PersistentConsoleCommands host;

			public void register()
			{
				host.registerCommands();
				SceneManager.sceneUnloaded += onSceneUnloaded;
			}

			void onSceneUnloaded(Scene _)
			{
				// notifications are cleared between scenes, so re-register callbacks
				host.unregisterCommands();
				host.registerCommands();
			}

			void OnDestroy()
			{
				SceneManager.sceneUnloaded -= onSceneUnloaded;
				host?.unregisterCommands();
			}
		}
	}
}
