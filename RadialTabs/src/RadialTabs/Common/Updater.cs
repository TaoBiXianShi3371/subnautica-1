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
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		if (updater == null)
		{
			GameObject val = new GameObject("Agony.Common.Updater");
			updater = val.AddComponent<MonoUpdater>();
		}
	}
}
