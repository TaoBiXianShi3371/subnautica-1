using System.IO;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.ModTools;

internal class ModAssetBundleUtils
{
	private bool _isAssetBundleReady;

	private AssetBundle _assetBundle;

	private Assembly _modAssembly;

	private string _assetBundleName;

	private ModLog _modLog;

	private Object[] AllAssets => AssetBundle.LoadAllAssets();

	private AssetBundle AssetBundle
	{
		get
		{
			if (_isAssetBundleReady)
			{
				return _assetBundle;
			}
			LoadAssetBundle();
			return _assetBundle;
		}
	}

	public ModAssetBundleUtils(string assetBundleName, Assembly modAssembly, bool loadImmediately, ModLog modLog)
	{
		_assetBundleName = assetBundleName;
		_modAssembly = modAssembly;
		_modLog = modLog;
		if (loadImmediately)
		{
			LoadAssetBundle();
		}
	}

	private void LoadAssetBundle()
	{
		if (!_isAssetBundleReady)
		{
			_modLog.LogDebug("Loading Asset Bundle: " + _assetBundleName);
			string directoryName = Path.GetDirectoryName(_modAssembly.Location);
			_modLog.LogDebug("ModPath is: '" + directoryName + "'");
			if (string.IsNullOrEmpty(directoryName) || !Directory.Exists(directoryName))
			{
				_modLog.LogError("Cannot find asset bundle: " + _assetBundleName + "!!!");
				return;
			}
			string text = Path.Combine(directoryName, "Assets/" + _assetBundleName);
			_modLog.LogDebug("AssetBundlePath is: '" + text + "'");
			_assetBundle = AssetBundle.LoadFromFile(text);
			if ((object)_assetBundle == null)
			{
				_modLog.LogError("Failed to load asset bundle: " + text);
				return;
			}
			_assetBundle.LoadAllAssets();
			_isAssetBundleReady = true;
			_modLog.LogDebug("Initialized mod asset bundle!");
		}
	}

	public Sprite GetSpriteFromTexture(Texture2D texture)
	{
		return Sprite.Create(texture, new Rect(0f, 0f, (float)((Texture)texture).width, (float)((Texture)texture).height), new Vector2(0.5f, 0.5f));
	}

	public AssetBundleRequest GetObjectFromAssetBundleAsync<T>(string objectName) where T : Object
	{
		_modLog.LogDebug($"ModUtils: Looking for object of type {typeof(T)} named {objectName} in Asset Bundle (Async).");
		LoadAssetBundle();
		return ((object)_assetBundle != null) ? _assetBundle.LoadAssetAsync<T>(objectName) : null;
	}

	public Object GetObjectFromAssetBundle<T>(string objectName, bool activeState = true) where T : Object
	{
		_modLog.LogDebug($"ModUtils: Looking for object of type {typeof(T)} named {objectName} in Asset Bundle.");
		LoadAssetBundle();
		if ((object)_assetBundle == null)
		{
			return null;
		}
		Object val = (Object)(object)_assetBundle.LoadAsset<T>(objectName);
		if (val == (Object)null)
		{
			_modLog.LogError($"ModUtils: Couldn't find object named {objectName} of type {typeof(T)} in Asset Bundle!");
			return null;
		}
		_modLog.LogDebug("ModUtils: Found GameObject named " + objectName + " in Asset Bundle.");
		GameObject val2;
		if ((val2 = (GameObject)(object)((val is GameObject) ? val : null)) != null)
		{
			val2.SetActive(activeState);
		}
		return val;
	}

	public GameObject GetPrefabInstanceFromAssetBundle(string objectName, bool activeState)
	{
		Object objectFromAssetBundle = this.GetObjectFromAssetBundle<GameObject>(objectName, activeState: true);
		GameObject val = (GameObject)(object)((objectFromAssetBundle is GameObject) ? objectFromAssetBundle : null);
		if ((Object)(object)val == (Object)null)
		{
			_modLog.LogDebug("ModUtils: Couldn't find Prefab named " + objectName + " in Asset Bundle.");
			return null;
		}
		_modLog.LogDebug("ModUtils: Found Prefab named " + objectName + " in Asset Bundle.");
		val.SetActive(activeState);
		return Object.Instantiate<GameObject>(val);
	}
}
