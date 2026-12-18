using System;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.SceneManagement;

namespace Common;

public static class Updater
{
	private sealed class MonoUpdater : MonoBehaviour
	{
		public void Update()
		{
			updated?.Invoke();
		}
	}

	public static Action updated;

	private static MonoUpdater updater;

	static Updater()
	{
		SceneManager.sceneLoaded += OnSceneLoaded;
		Initialize();
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mod)
	{
		Initialize();
	}

	private static void Initialize()
	{
		if ((Object)(object)updater == (Object)null)
		{
			GameObject val = new GameObject("Agony.Common.Updater");
			updater = val.AddComponent<MonoUpdater>();
		}
	}
}
