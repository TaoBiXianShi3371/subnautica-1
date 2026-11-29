using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using UnityEngine;

namespace HabitatPlatform
{
	internal static class GoExtensions
	{
		public static GameObject child(this GameObject go, string path)
		{
			if (!go)
				return null;

			Transform tr = go.transform.Find(path);
			return tr? tr.gameObject: null;
		}

		public static void destroyChild(this GameObject go, string name)
		{
			GameObject child = go.child(name);

			if (child)
				UnityEngine.Object.DestroyImmediate(child);
		}

		public static void destroyChildren(this GameObject go, params string[] names)
		{
			foreach (string name in names)
				go.destroyChild(name);
		}

		public static void destroyComponent<T>(this GameObject go) where T: Component
		{
			T component = go.GetComponent<T>();

			if (component)
				UnityEngine.Object.DestroyImmediate(component);
		}

		public static void destroyComponentsInChildren<T>(this GameObject go) where T: Component
		{
			foreach (T component in go.GetComponentsInChildren<T>(true))
				UnityEngine.Object.DestroyImmediate(component);
		}

		public static T ensureComponent<T>(this GameObject go) where T: Component
		{
			T component = go.GetComponent<T>();
			return component? component: go.AddComponent<T>();
		}

		public static string componentList(this GameObject go)
		{
			return string.Join(", ", go.GetComponents<Component>()
				.Select(c => c == null? "<missing>": c.GetType().Name)
				.ToArray());
		}

		public static string hierarchyString(this GameObject go, int maxDepth = 4)		{
			StringBuilder sb = new();

			void dump(Transform tr, int depth)
			{
				string components = string.Join(", ", tr.GetComponents<Component>()
					.Select(c => c == null? "<missing>": c.GetType().Name)
					.ToArray());

				sb.Append(' ', depth * 2).Append("- ").Append(tr.name).Append(" [").Append(components).AppendLine("]");

				if (depth >= maxDepth)
					return;

				foreach (Transform child in tr)
					dump(child, depth + 1);
			}

			dump(go.transform, 0);
			return sb.ToString();
		}
	}

	internal static class LogHelper
	{
		public static void logDbg(this string msg) => Plugin.Log.LogDebug(msg);
		public static void logInfo(this string msg) => Plugin.Log.LogInfo(msg);
		public static void logWarn(this string msg) => Plugin.Log.LogWarning(msg);
		public static void logError(this string msg) => Plugin.Log.LogError(msg);
	}

	internal static class Safe
	{
		public static bool run(Action action, string what)
		{
			try
			{
				action();
				return true;
			}
			catch (Exception e)
			{
				$"'{what}' failed: {e}".logError();
				return false;
			}
		}

		public static T get<T>(Func<T> func, string what, T defaultValue = default) where T: class
		{
			try
			{
				return func();
			}
			catch (Exception e)
			{
				$"'{what}' failed: {e}".logError();
				return defaultValue;
			}
		}
	}
}
