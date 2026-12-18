using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.ModTools.Extensions;

internal static class GameObjectExtensions
{
	private static Component EnsureComponent(this GameObject gameObject, Type componentType)
	{
		Component component = gameObject.GetComponent(componentType);
		if ((component) != null)
		{
			return component;
		}
		return gameObject.AddComponent(componentType);
	}

	public static T EnsureComponent<T>(this GameObject gameObject) where T : Component
	{
		Component obj = gameObject.EnsureComponent(typeof(T));
		return (T)(object)((obj is T) ? obj : null);
	}

	public static T EnsureComponent<T>(this Component existingComponent) where T : Component
	{
		Component obj = existingComponent.gameObject.EnsureComponent(typeof(T));
		return (T)(object)((obj is T) ? obj : null);
	}

	public static void DestroyComponentsInChildren<T>(this GameObject gameObject)
	{
		T[] componentsInChildren = gameObject.GetComponentsInChildren<T>(true);
		foreach (object obj in componentsInChildren)
		{
			Object.Destroy((Object)((obj is Object) ? obj : null));
		}
	}

	public static void DisableComponentsInChildren<T>(this GameObject gameObject)
	{
		Behaviour[] componentsInChildren = gameObject.GetComponentsInChildren<Behaviour>(true);
		foreach (Behaviour val in componentsInChildren)
		{
			if (((object)val).GetType() == typeof(T))
			{
				val.enabled = false;
			}
		}
	}

	public static void SetMaterialTexture(this GameObject targetGameObject, string oldTextureName, string bundleTextureName, ModAssetBundleUtils modAssetUtils)
	{
		Renderer[] componentsInChildren = targetGameObject.GetComponentsInChildren<Renderer>(true);
		Object objectFromAssetBundle = modAssetUtils.GetObjectFromAssetBundle<Texture>(bundleTextureName, activeState: true);
		Texture mainTexture = (Texture)(object)((objectFromAssetBundle is Texture) ? objectFromAssetBundle : null);
		Renderer[] array = componentsInChildren;
		foreach (Renderer val in array)
		{
			if (((Object)val.material.mainTexture).name == oldTextureName)
			{
				val.material.mainTexture = mainTexture;
			}
		}
	}

	public static void ApplyNewMeshTexture(this GameObject targetGameObject, string textureName, string gameObjectNameHint, ModAssetBundleUtils modAssetUtils)
	{
		Renderer[] componentsInChildren = targetGameObject.GetComponentsInChildren<Renderer>();
		if (gameObjectNameHint == "")
		{
			Material val = componentsInChildren[0].material;
			Object objectFromAssetBundle = modAssetUtils.GetObjectFromAssetBundle<Texture2D>(textureName, activeState: true);
			((Material)val).mainTexture = (Texture)(object)((objectFromAssetBundle is Texture2D) ? objectFromAssetBundle : null);
			return;
		}
		Renderer[] array = componentsInChildren;
		foreach (Renderer val2 in array)
		{
			if (((Object)((Component)val2).gameObject).name == gameObjectNameHint)
			{
				Material val3 = val2.material;
				Object objectFromAssetBundle2 = modAssetUtils.GetObjectFromAssetBundle<Texture2D>(textureName, activeState: true);
				((Material)val3).mainTexture = (Texture)(object)((objectFromAssetBundle2 is Texture2D) ? objectFromAssetBundle2 : null);
			}
		}
	}

	public static void SetLayerByIndex(this GameObject targetGameObject, int layerIndex, bool includeChildren)
	{
		targetGameObject.layer = layerIndex;
		if (includeChildren)
		{
			Transform[] componentsInChildren = targetGameObject.GetComponentsInChildren<Transform>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				((Component)componentsInChildren[i]).gameObject.layer = layerIndex;
			}
		}
	}

	public static void SetLayer(this GameObject targetGameObject, string layerName, bool includeChildren)
	{
		targetGameObject.layer = LayerMask.NameToLayer(layerName);
		if (includeChildren)
		{
			Transform[] componentsInChildren = targetGameObject.GetComponentsInChildren<Transform>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				((Component)componentsInChildren[i]).gameObject.layer = LayerMask.NameToLayer(layerName);
			}
		}
	}
}
