using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Reflection;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Common
{
	internal static class MiscExtensions
	{
		public static void addRange<T>(this ICollection<T> target, IEnumerable<T> source) => source?.forEach(e => target.Add(e));

		public static IEnumerable<T> forEach<T>(this IEnumerable<T> sequence, Action<T> action)
		{
			if (sequence == null)
				return null;

			foreach (var item in sequence)
				action(item);

			return sequence;
		}
	}

	internal static class ArrayExtensions
	{
		public static bool isNullOrEmpty(this Array array) => array == null || array.Length == 0;
	}

	internal static partial class StringExtensions
	{
		public static bool isNullOrEmpty(this string s) => string.IsNullOrEmpty(s);

		public static string format(this string s, object arg0) => string.Format(s, arg0);
		public static string format(this string s, object arg0, object arg1) => string.Format(s, arg0, arg1);
		public static string format(this string s, object arg0, object arg1, object arg2) => string.Format(s, arg0, arg1, arg2);
		public static string format(this string s, params object[] args) => string.Format(s, args);

		public static bool startsWith(this string s, string str) => s.StartsWith(str, StringComparison.Ordinal);

		public static string removeFromEnd(this string s, int count) => s.Length > count ? s.Remove(s.Length - count) : s;
		public static StringBuilder removeFromEnd(this StringBuilder sb, int count) => sb.Length > count ? sb.Remove(sb.Length - count, count) : sb;

		public static string clampLength(this string s, int length)
		{
			if (length < 5 || s.Length <= length)
				return s;

			return s.Remove(length / 2, s.Length - length + 3).Insert(length / 2, "...");
		}
	}

	internal static class MathUtils
	{
		public static int mod(int x, int n) => (x % n + n) % n;
		public static bool isInRange(int x, int max) => x >= 0 && x <= max;
	}

	internal static class Strings
	{
		public static class Mouse
		{
			static string _str(int utf32) => $"<color=#ADF8FFFF>{char.ConvertFromUtf32(utf32)}</color>";

			public static readonly string rightButton = _str(57404);
			public static readonly string middleButton = _str(57405);
			public static readonly string scrollUp = _str(57406);
			public static readonly string scrollDown = _str(57407);
		}
	}

	internal static partial class Paths
	{
		public static readonly string modRootPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Path.DirectorySeparatorChar;

		public static string savesPath
		{
			get
			{
				string path = Path.Combine(SaveLoadManager.GetTemporarySavePath(), ModId);
				if (!Directory.Exists(path))
					Directory.CreateDirectory(path);

				return path;
			}
		}

		internal static string ModId = "UITweaks";
	}

	internal static class ModInfo
	{
		public const string ID = "UITweaks";
		// BepInEx plugin GUID of this port (upstream mod.json has no GUID)
		public const string GUID = "com.zorgesho.uitweaks";
		public const string Name = "UI Tweaks";
		public const string Version = "1.1.1";
	}

	internal static class ObjectAndComponentExtensions
	{
		public static void callAfterDelay(this GameObject go, float delay, UnityAction action) =>
			go.AddComponent<CallAfterDelay>().init(delay, action);

		public static C ensureComponent<C>(this GameObject go) where C : Component => go.ensureComponent(typeof(C)) as C;
		public static Component ensureComponent(this GameObject go, Type type) => go.GetComponent(type) ?? go.AddComponent(type);

		public static GameObject getParent(this GameObject go) => go.transform.parent?.gameObject;
		public static GameObject getChild(this GameObject go, string name) => go.transform.Find(name)?.gameObject;

		public static void setTransform(this GameObject go, Vector3? pos = null, Vector3? localPos = null, Vector3? localAngles = null, Vector3? localScale = null)
		{
			var tr = go.transform;

			if (pos != null) tr.position = (Vector3)pos;
			if (localPos != null) tr.localPosition = (Vector3)localPos;
			if (localAngles != null) tr.localEulerAngles = (Vector3)localAngles;
			if (localScale != null) tr.localScale = (Vector3)localScale;
		}

		public static void setParent(this GameObject go, GameObject parent, Vector3? localPos = null, Vector3? localAngles = null)
		{
			go.transform.SetParent(parent.transform, false);
			go.setTransform(localPos: localPos, localAngles: localAngles);
		}

		public static GameObject createChild(this GameObject go, string name, Vector3? localPos = null)
		{
			GameObject child = new(name);
			child.setParent(go);
			child.setTransform(localPos: localPos);
			return child;
		}

		public static GameObject createChild(this GameObject go, GameObject prefab, string name = null,
			Vector3? localPos = null, Vector3? localAngles = null, Vector3? localScale = null)
		{
			var child = UnityEngine.Object.Instantiate(prefab, go.transform);

			if (name != null)
				child.name = name;

			child.setTransform(localPos: localPos, localAngles: localAngles, localScale: localScale);
			return child;
		}

		// for use with inactive game objects
		public static C getComponentInParent<C>(this GameObject go) where C : Component
		{
			return _get<C>(go);

			static _C _get<_C>(GameObject _go) where _C : Component => !_go ? null : (_go.GetComponent<_C>() ?? _get<_C>(_go.getParent()));
		}

		static void _destroy(this UnityEngine.Object obj, bool immediate)
		{
			if (immediate)
				UnityEngine.Object.DestroyImmediate(obj);
			else
				UnityEngine.Object.Destroy(obj);
		}

		public static void destroyChild(this GameObject go, string name, bool immediate = true) =>
			go.getChild(name)?._destroy(immediate);

		public static void destroyComponent<C>(this GameObject go, bool immediate = true) where C : Component =>
			(go.GetComponent<C>() as UnityEngine.Object)?._destroy(immediate);

		public static void destroyComponent(this GameObject go, Type componentType, bool immediate = true) =>
			(go.GetComponent(componentType) as UnityEngine.Object)?._destroy(immediate);
	}

	internal static class StructsExtension
	{
		public static Vector2 setX(this Vector2 vec, float val) { vec.x = val; return vec; }
		public static Vector2 setY(this Vector2 vec, float val) { vec.y = val; return vec; }

		public static Vector3 setX(this Vector3 vec, float val) { vec.x = val; return vec; }
		public static Vector3 setY(this Vector3 vec, float val) { vec.y = val; return vec; }
		public static Vector3 setZ(this Vector3 vec, float val) { vec.z = val; return vec; }

		public static Color setA(this Color color, float val) { color.a = val; return color; }
	}

	internal static class UnityHelper
	{
		public static GameObject createPersistentGameObject(string name)
		{
			GameObject obj = new(name, typeof(SceneCleanerPreserve));
			UnityEngine.Object.DontDestroyOnLoad(obj);
			return obj;
		}

		public static GameObject createPersistentGameObject<C>(string name) where C : Component
		{
			var obj = createPersistentGameObject(name);
			obj.AddComponent<C>();
			return obj;
		}

		class CoroutineHost : MonoBehaviour { public static CoroutineHost main; }

		public static Coroutine startCoroutine(IEnumerator coroutine)
		{
			CoroutineHost.main ??= createPersistentGameObject("CoroutineHost").AddComponent<CoroutineHost>();
			return CoroutineHost.main.StartCoroutine(coroutine);
		}

		// includes inactive objects
		// for use in non-performance critical code
		public static List<T> FindObjectsOfTypeAll<T>() where T : Behaviour
		{
			return Enumerable.Range(0, SceneManager.sceneCount).
				Select(i => SceneManager.GetSceneAt(i)).
				Where(s => s.isLoaded).
				SelectMany(s => s.GetRootGameObjects()).
				SelectMany(go => go.GetComponentsInChildren<T>(true)).
				ToList();
		}

		public static void clearSelectedUIObject()
		{
			var es = UnityEngine.EventSystems.EventSystem.current;
			if (es != null)
				es.SetSelectedGameObject(null);
		}
	}

	internal static class InputHelper
	{
		static bool inputSystemErrorLogged;

		// Unity Input System is the game's input backend; legacy Input is still enabled (used by FPSInputModule)
		// and serves as a fallback if InputSystem is not available for any reason.
		public static int getMouseWheelDir()
		{
			float scroll = 0f;

			try
			{
				var mouse = UnityEngine.InputSystem.Mouse.current;
				if (mouse != null)
					scroll = mouse.scroll.ReadValue().y;
			}
			catch (Exception e)
			{
				if (!inputSystemErrorLogged)
				{
					inputSystemErrorLogged = true;
					Log.msg(e, "Reading mouse wheel via Input System failed");
				}
			}

			if (Math.Abs(scroll) < 0.001f)
			{
				try { scroll = Input.mouseScrollDelta.y; }
				catch (Exception) { }
			}

			return Math.Abs(scroll) < 0.001f ? 0 : Math.Sign(scroll);
		}
	}

	internal static class GameUtils
	{
		public static bool isLoadingState
		{
			get
			{
				var gui = uGUI.isInitialized ? uGUI.main : null;
				var loading = gui?.loading;
				return loading != null && loading.loadingBackground != null &&
					loading.loadingBackground.canvasGroup != null && loading.loadingBackground.canvasGroup.alpha > 0f;
			}
		}
	}

	internal class CallAfterDelay : MonoBehaviour
	{
		float delay;
		UnityAction action;

		public void init(float delay, UnityAction action)
		{
			this.delay = delay;
			this.action = action;
		}

		IEnumerator Start()
		{
			yield return new WaitForSeconds(delay);
			action?.Invoke();
			Destroy(this);
		}
	}
}
