using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SubnauticaMap;

public static class Storage
{
	private static UserStorage localStorage;

	private static string slot
	{
		get
		{
			if (localStorage == null)
			{
				return SaveLoadManager.main.GetCurrentSlot();
			}
			return "nitrox";
		}
	}

	private static UserStorage userStorage
	{
		get
		{
			if (localStorage == null)
			{
				return PlatformUtils.main.GetUserStorage();
			}
			return localStorage;
		}
	}

	static Storage()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		if (Mod.Nitrox)
		{
			localStorage = (UserStorage)new UserStoragePC(Mod.LocalStorageDir);
			localStorage.CreateContainerAsync(slot);
		}
	}

	public static bool Load(string fileName, out byte[] data)
	{
		UserStorageUtils.LoadOperation val = userStorage.LoadFilesAsync(slot, new List<string> { fileName });
		while (!((UserStorageUtils.AsyncOperation)val).done)
		{
		}
		val.files.TryGetValue(fileName, out data);
		return string.IsNullOrEmpty(((UserStorageUtils.AsyncOperation)val).errorMessage);
	}

	public static void LoadAsync<LoadDataT>(string fileName, Action<LoadDataT> onLoadComplete = null, Action<string> onLoadError = null)
	{
		Action<string> onLoadComplete2 = null;
		if (onLoadComplete != null)
		{
			onLoadComplete2 = delegate(string s)
			{
				onLoadComplete(JsonUtility.FromJson<LoadDataT>(s));
			};
		}
		LoadAsync(fileName, onLoadComplete2, onLoadError);
	}

	public static void LoadAsync(string fileName, Action<string> onLoadComplete = null, Action<string> onLoadError = null)
	{
		Action<byte[]> onLoadComplete2 = null;
		if (onLoadComplete != null)
		{
			onLoadComplete2 = delegate(byte[] b)
			{
				onLoadComplete(Encoding.UTF8.GetString(b, 0, b.Length));
			};
		}
		LoadAsync(fileName, onLoadComplete2, onLoadError);
	}

	public static void LoadAsync(string fileName, Action<byte[]> onLoadComplete = null, Action<string> onLoadError = null)
	{
		((MonoBehaviour)MainGameController.Instance).StartCoroutine(LoadInternal(fileName, onLoadComplete, onLoadError));
	}

	public static IEnumerator LoadInternal(string fileName, Action<byte[]> onLoadComplete = null, Action<string> onLoadError = null)
	{
		UserStorageUtils.LoadOperation loadOp = userStorage.LoadFilesAsync(slot, new List<string> { fileName });
		yield return loadOp;
		if (((UserStorageUtils.AsyncOperation)loadOp).GetSuccessful())
		{
			loadOp.files.TryGetValue(fileName, out var value);
			onLoadComplete?.Invoke(value);
		}
		else
		{
			onLoadError?.Invoke(((UserStorageUtils.AsyncOperation)loadOp).errorMessage);
		}
	}

	public static void SaveAsync<SaveDataT>(SaveDataT data, string fileName, Action onSaveComplete = null, Action<string> onSaveError = null)
	{
		SaveAsync(JsonUtility.ToJson((object)data), fileName, onSaveComplete, onSaveError);
	}

	public static void SaveAsync(string data, string fileName, Action onSaveComplete = null, Action<string> onSaveError = null)
	{
		SaveAsync(Encoding.ASCII.GetBytes(data), fileName, onSaveComplete, onSaveError);
	}

	public static void SaveAsync(byte[] data, string fileName, Action onSaveComplete = null, Action<string> onSaveError = null)
	{
		((MonoBehaviour)MainGameController.Instance).StartCoroutine(SaveInternal(data, fileName, onSaveComplete, onSaveError));
	}

	private static IEnumerator SaveInternal(byte[] data, string fileName, Action onSaveComplete = null, Action<string> onSaveError = null)
	{
		UserStorageUtils.SaveOperation saveOp = userStorage.SaveFilesAsync(slot, new Dictionary<string, byte[]> { { fileName, data } });
		yield return saveOp;
		if (((UserStorageUtils.AsyncOperation)saveOp).GetSuccessful())
		{
			onSaveComplete?.Invoke();
		}
		else
		{
			onSaveError?.Invoke(((UserStorageUtils.AsyncOperation)saveOp).errorMessage);
		}
	}
}
