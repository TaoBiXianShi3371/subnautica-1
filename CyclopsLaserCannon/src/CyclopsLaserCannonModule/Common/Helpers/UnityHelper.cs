using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Common.Helpers;

public static class UnityHelper
{
	public static bool IsRoot(this Transform transform)
	{
		return (Object)(object)transform.parent == (Object)null;
	}

	public static bool IsRoot(this GameObject gameObject)
	{
		return (Object)(object)gameObject.transform.parent == (Object)null;
	}

	public static void ComponentCleaner(this GameObject rootGo, List<Type> componentList, bool isWhiteList = false)
	{
		if (componentList == null)
		{
			throw new ArgumentException("*** Component list cannot be null!");
		}
		Component[] componentsInChildren = rootGo.GetComponentsInChildren<Component>(true);
		foreach (Component val in componentsInChildren)
		{
			Type type = ((object)val).GetType();
			if (type == typeof(Transform) || type == typeof(RectTransform))
			{
				continue;
			}
			bool flag = componentList.Contains(type);
			if (isWhiteList)
			{
				if (!flag)
				{
					Object.DestroyImmediate(val);
				}
			}
			else if (flag)
			{
				Object.DestroyImmediate(val);
			}
		}
	}

	public static void HierarchyCleaner(this GameObject rootGo, List<string> childList, bool isWhiteList = false)
	{
		if (childList == null)
		{
			throw new ArgumentException("*** Child names list cannot be null!");
		}
		List<Transform> list = new List<Transform>();
		Transform[] componentsInChildren = rootGo.GetComponentsInChildren<Transform>(true);
		foreach (Transform val in componentsInChildren)
		{
			if ((Object)(object)val == (Object)(object)rootGo.transform)
			{
				continue;
			}
			bool flag = childList.Contains((val != null) ? ((Object)val).name : null);
			if (isWhiteList)
			{
				if (!flag)
				{
					list.Add(val);
				}
			}
			else if (flag)
			{
				list.Add(val);
			}
		}
		list.Reverse();
		foreach (Transform item in list)
		{
			Object.DestroyImmediate((Object)(object)((item != null) ? ((Component)item).gameObject : null));
		}
	}

	public static void CleanObject(this GameObject gameObject)
	{
		Component[] components = gameObject.GetComponents<Component>();
		foreach (Component val in components)
		{
			Type type = ((object)val).GetType();
			if (!(type == typeof(Transform)) && !(type == typeof(Renderer)) && !(type == typeof(Mesh)) && !(type == typeof(Shader)))
			{
				Object.DestroyImmediate(val);
			}
		}
	}

	public static bool TryGetComponentInChildren<T>(this GameObject gameObject, out T component) where T : Component
	{
		Component[] componentsInChildren = gameObject.GetComponentsInChildren<Component>(true);
		foreach (Component val in componentsInChildren)
		{
			if (((object)val).GetType() == typeof(T))
			{
				component = (T)(object)((val is T) ? val : null);
				return true;
			}
		}
		component = default(T);
		return false;
	}

	public static string GetUeObjectShortType(this UnityEngine.Object ueObject)
	{
		return SystemExtensions.GetLast<string>((IList<string>)((object)ueObject).GetType().ToString().Split('.'));
	}

	public static string GetPath(this Transform current)
	{
		if ((Object)(object)current.parent == (Object)null)
		{
			return ((Object)current).name;
		}
		return current.parent.GetPath() + "/" + ((Object)current).name;
	}

	public static GameObject GetEntityRoot(this GameObject go)
	{
		while ((Object)(object)go.transform.parent != (Object)null)
		{
			go = ((Component)go.transform.parent).gameObject;
		}
		return go;
	}

	public static Transform GetEntityRoot(this Transform tr)
	{
		while ((Object)(object)tr.parent != (Object)null)
		{
			tr = ((Component)tr).transform.parent;
		}
		return tr;
	}

	public static bool TryGetValue<T>(this List<T> list, T getvalue, out T result) where T : List<T>
	{
		foreach (T item in list)
		{
			if (item.Equals(getvalue))
			{
				result = item;
				return true;
			}
		}
		result = null;
		return false;
	}

	public static GameObject FindChild(this GameObject parent, string name)
	{
		for (int i = 0; i < parent.transform.childCount; i++)
		{
			Transform child = parent.transform.GetChild(i);
			if (((Object)child).name == name)
			{
				return ((Component)child).gameObject;
			}
		}
		return null;
	}

	public static GameObject FindDeepChild(this Transform parent, string childName)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		Queue<Transform> queue = new Queue<Transform>();
		queue.Enqueue(parent);
		while (queue.Count > 0)
		{
			Transform val = queue.Dequeue();
			if (((Object)val).name == childName)
			{
				return ((Component)val).gameObject;
			}
			foreach (Transform item2 in val)
			{
				Transform item = item2;
				queue.Enqueue(item);
			}
		}
		return null;
	}

	public static GameObject FindDeepChild(this GameObject parent, string childName)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		Queue<Transform> queue = new Queue<Transform>();
		queue.Enqueue(parent.transform);
		while (queue.Count > 0)
		{
			Transform val = queue.Dequeue();
			if (((Object)val).name == childName)
			{
				return ((Component)val).gameObject;
			}
			foreach (Transform item2 in val)
			{
				Transform item = item2;
				queue.Enqueue(item);
			}
		}
		return null;
	}
}
