using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.SceneManagement;

namespace Common.Helpers;

public class ObjectHelper
{
	public T GetObjectClone<T>(T uEobject) where T : Object
	{
		return Object.Instantiate<T>(uEobject);
	}

	public GameObject FindDeepChild(Transform parent, string childName)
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

	public GameObject FindDeepChild(GameObject parent, string childName)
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

	public GameObject GetRootGameObject(string sceneName, string startsWith)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Scene sceneByName;
		try
		{
			sceneByName = SceneManager.GetSceneByName(sceneName);
		}
		catch
		{
			return null;
		}
		GameObject[] rootGameObjects = (sceneByName).GetRootGameObjects();
		foreach (GameObject val in rootGameObjects)
		{
			if (((Object)val).name.StartsWith(startsWith))
			{
				return val;
			}
		}
		return null;
	}

	public GameObject GetGameObjectClone(GameObject go)
	{
		if (go.activeSelf)
		{
			go.SetActive(false);
		}
		GameObject obj = Object.Instantiate<GameObject>(go);
		Utils.ZeroTransform(obj.transform);
		return obj;
	}

	public GameObject GetGameObjectClone(GameObject go, Transform newParent)
	{
		bool activeSelf = go.activeSelf;
		if (activeSelf)
		{
			go.SetActive(false);
		}
		GameObject obj = Object.Instantiate<GameObject>(go);
		obj.transform.SetParent(newParent, false);
		Utils.ZeroTransform(obj.transform);
		go.SetActive(activeSelf);
		return obj;
	}

	public GameObject GetGameObjectClone(GameObject go, Transform newParent, bool setActive)
	{
		bool activeSelf = go.activeSelf;
		if (activeSelf)
		{
			go.SetActive(false);
		}
		GameObject obj = Object.Instantiate<GameObject>(go);
		obj.SetActive(setActive);
		obj.transform.SetParent(newParent, false);
		Utils.ZeroTransform(obj.transform);
		go.SetActive(activeSelf);
		return obj;
	}

	public GameObject GetGameObjectClone(GameObject go, Transform newParent, bool setActive, string newName)
	{
		bool activeSelf = go.activeSelf;
		if (activeSelf)
		{
			go.SetActive(false);
		}
		GameObject obj = Object.Instantiate<GameObject>(go);
		obj.SetActive(setActive);
		obj.transform.SetParent(newParent, false);
		((Object)obj).name = newName;
		Utils.ZeroTransform(obj.transform);
		go.SetActive(activeSelf);
		return obj;
	}

	public void GetGameObjectClone(ref GameObject go, Transform newParent, bool setActive, string newName, out GameObject clone)
	{
		bool activeSelf = go.activeSelf;
		if (activeSelf)
		{
			go.SetActive(false);
		}
		clone = Object.Instantiate<GameObject>(go);
		clone.SetActive(setActive);
		clone.transform.SetParent(newParent, false);
		((Object)clone).name = newName;
		Utils.ZeroTransform(clone.transform);
		go.SetActive(activeSelf);
	}

	public IEnumerator GetModelCloneFromPrefabAsync(TechType techType, string model, Transform newParent, bool setActive, string newName, IOut<GameObject> result)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		CoroutineTask<GameObject> task = CraftData.GetPrefabForTechTypeAsync(techType, true);
		yield return task;
		GameObject val;
		try
		{
			val = Object.Instantiate<GameObject>(FindDeepChild(task.GetResult(), model));
		}
		catch
		{
			result.Set((GameObject)null);
			yield break;
		}
		val.SetActive(setActive);
		val.transform.SetParent(newParent, false);
		((Object)val).name = newName;
		Utils.ZeroTransform(val.transform);
		result.Set(val);
	}

	public GameObject CreateGameObject(string name)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		GameObject val = new GameObject(name);
		Utils.ZeroTransform(val.transform);
		return val;
	}

	public GameObject CreateGameObject(string name, Transform parent)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		GameObject val = new GameObject(name);
		val.transform.SetParent(parent, false);
		Utils.ZeroTransform(val.transform);
		return val;
	}

	public GameObject CreateGameObject(string name, Transform parent, bool active)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		GameObject val = new GameObject(name);
		val.transform.SetParent(parent, false);
		Utils.ZeroTransform(val.transform);
		val.SetActive(active);
		return val;
	}

	public GameObject CreateGameObject(PrimitiveType primitiveType, string name, Transform parent)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		GameObject obj = GameObject.CreatePrimitive(primitiveType);
		((Object)obj).name = name;
		obj.transform.SetParent(parent, false);
		return obj;
	}

	public GameObject CreateGameObject(string name, Transform parent, Vector3 localPos)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		GameObject val = new GameObject(name);
		val.transform.SetParent(parent, false);
		Utils.ZeroTransform(val.transform);
		val.transform.localPosition = localPos;
		return val;
	}

	public GameObject CreateGameObject(string name, Transform parent, Vector3 localPos, PrimitiveType primitiveType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		GameObject obj = GameObject.CreatePrimitive(primitiveType);
		((Object)obj).name = name;
		obj.transform.SetParent(parent, false);
		obj.transform.localPosition = localPos;
		return obj;
	}

	public GameObject CreateGameObject(string name, Transform parent, Vector3 localPos, Vector3 localRot)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		GameObject val = new GameObject(name);
		val.transform.SetParent(parent, false);
		val.transform.localPosition = localPos;
		val.transform.localRotation = Quaternion.Euler(localRot);
		return val;
	}

	public GameObject CreateGameObject(string name, Transform parent, Vector3 localPos, Vector3 localRot, Vector3 localScale)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		GameObject val = new GameObject(name);
		val.transform.SetParent(parent, false);
		val.transform.localPosition = localPos;
		val.transform.localRotation = Quaternion.Euler(localRot);
		val.transform.localScale = localScale;
		return val;
	}

	public GameObject CreateGameObject(string name, Transform parent, Vector3 localPos, Vector3 localRot, PrimitiveType primitiveType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		GameObject obj = GameObject.CreatePrimitive(primitiveType);
		((Object)obj).name = name;
		obj.transform.SetParent(parent, false);
		obj.transform.localPosition = localPos;
		obj.transform.localRotation = Quaternion.Euler(localRot);
		return obj;
	}

	public GameObject CreateGameObject(string name, Transform parent, Vector3 localPos, Vector3 localRot, Vector3 localScale, int layer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		GameObject val = new GameObject(name);
		val.transform.SetParent(parent, false);
		val.transform.localPosition = localPos;
		val.transform.localRotation = Quaternion.Euler(localRot);
		val.transform.localScale = localScale;
		val.layer = layer;
		return val;
	}
}
