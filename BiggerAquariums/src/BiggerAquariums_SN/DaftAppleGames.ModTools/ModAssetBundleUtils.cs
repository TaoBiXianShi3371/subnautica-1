using System.IO;
using System.Reflection;
using UnityEngine;

namespace DaftAppleGames.ModTools;

internal class ModAssetBundleUtils
{
	private bool _isAssetBundleReady;

	private AssetBundle _assetBundle;

	private Assembly _modAssembly;

	private string _assetBundleName;

	private ModLog _modLog;

	private Object[] AllAssets => Bundle.LoadAllAssets();

	private AssetBundle Bundle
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
			string directoryName = Path.GetDirectoryName(_modAssembly.Location);
			if (string.IsNullOrEmpty(directoryName) || !Directory.Exists(directoryName))
			{
				_modLog.LogError("Cannot find asset bundle: " + _assetBundleName + "!!!");
				return;
			}
			string text = Path.Combine(directoryName, "Assets/" + _assetBundleName);
			_assetBundle = AssetBundle.LoadFromFile(text);
			if (_assetBundle == null)
			{
				_modLog.LogError("Could not load asset bundle: " + text);
				return;
			}
			_assetBundle.LoadAllAssets();
			_isAssetBundleReady = true;
		}
	}

	public Sprite GetSpriteFromTexture(Texture2D texture)
	{
		return Sprite.Create(texture, new Rect(0f, 0f, (float)texture.width, (float)texture.height), new Vector2(0.5f, 0.5f));
	}

	public AssetBundleRequest GetObjectFromAssetBundleAsync<T>(string objectName) where T : Object
	{
		AssetBundle bundle = Bundle;
		if (bundle == null)
		{
			return null;
		}
		return bundle.LoadAssetAsync<T>(objectName);
	}

	public Object GetObjectFromAssetBundle<T>(string objectName, bool activeState = true) where T : Object
	{
		AssetBundle bundle = Bundle;
		if (bundle == null)
		{
			return null;
		}
		Object val = bundle.LoadAsset<T>(objectName);
		if (val == null)
		{
			_modLog.LogError($"ModUtils: Couldn't find object named {objectName} of type {typeof(T)} in Asset Bundle!");
			return null;
		}
		GameObject val2;
		if ((val2 = (GameObject)((val is GameObject) ? val : null)) != null)
		{
			val2.SetActive(activeState);
		}
		return val;
	}

	public GameObject GetPrefabInstanceFromAssetBundle(string objectName, bool activeState)
	{
		Object objectFromAssetBundle = this.GetObjectFromAssetBundle<GameObject>(objectName, activeState: true);
		GameObject val = (GameObject)((objectFromAssetBundle is GameObject) ? objectFromAssetBundle : null);
		if ((Object)val == null)
		{
			return null;
		}
		val.SetActive(activeState);
		return Object.Instantiate<GameObject>(val);
	}
}
