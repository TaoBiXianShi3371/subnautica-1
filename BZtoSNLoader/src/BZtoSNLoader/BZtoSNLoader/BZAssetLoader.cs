using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Object = UnityEngine.Object;

namespace BZtoSNLoader;

public static class BZAssetLoader
{
	public readonly record struct AssetKey(string Path);

	[CompilerGenerated]
	private sealed class _003CLoadAssetAsync_003Ed__1<T> : IEnumerator<object>, IDisposable, IEnumerator where T : Object
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AssetKey asset;

		public IOut<T> result;

		private TaskResult<AssetBundle> _003CbundleRequest_003E5__1;

		private AssetBundle _003Cbundle_003E5__2;

		private int _003Cindex_003E5__3;

		private string _003CassetName_003E5__4;

		private string[] _003CallAssetsInBundle_003E5__5;

		private int _003Ci_003E5__6;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CLoadAssetAsync_003Ed__1(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CbundleRequest_003E5__1 = null;
			_003Cbundle_003E5__2 = null;
			_003CassetName_003E5__4 = null;
			_003CallAssetsInBundle_003E5__5 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				BZGameData.ThrowIfNotFound();
				_003CbundleRequest_003E5__1 = new TaskResult<AssetBundle>();
				_003C_003E2__current = LoadAssetWithDependencies(asset, (IOut<AssetBundle>)(object)_003CbundleRequest_003E5__1);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003Cbundle_003E5__2 = _003CbundleRequest_003E5__1.Get();
				if ((Object)(object)_003Cbundle_003E5__2 == (Object)null)
				{
					result.Set(default(T));
					Plugin.Logger.LogError((object)($"{asset} already loaded externally! " + "The base game has this asset already loaded, there is no reason to pull it from BZ!"));
					return false;
				}
				_003Cindex_003E5__3 = -1;
				_003CassetName_003E5__4 = Path.GetFileName(asset.Path);
				_003CallAssetsInBundle_003E5__5 = _003Cbundle_003E5__2.GetAllAssetNames();
				_003Ci_003E5__6 = 0;
				while (_003Ci_003E5__6 < _003CallAssetsInBundle_003E5__5.Length)
				{
					if (!(Path.GetFileName(_003CallAssetsInBundle_003E5__5[_003Ci_003E5__6]) != _003CassetName_003E5__4))
					{
						_003Cindex_003E5__3 = _003Ci_003E5__6;
						break;
					}
					_003Ci_003E5__6++;
				}
				if (_003Cindex_003E5__3 == -1)
				{
					throw new Exception($"Asset: {_003CassetName_003E5__4} not present within requested asset bundle for {asset}");
				}
				result.Set((T)(object)_003Cbundle_003E5__2.LoadAsset(_003CallAssetsInBundle_003E5__5[_003Cindex_003E5__3]));
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CLoadAssetWithDependencies_003Ed__2 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AssetKey asset;

		public IOut<AssetBundle> assetBundle;

		private List<string> _003Cbundles_003E5__1;

		private string _003CmainBundleWithAsset_003E5__2;

		private int _003Ci_003E5__3;

		private string _003CbundlePath_003E5__4;

		private TaskResult<AssetBundle> _003CdependencyRequest_003E5__5;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CLoadAssetWithDependencies_003Ed__2(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Cbundles_003E5__1 = null;
			_003CmainBundleWithAsset_003E5__2 = null;
			_003CbundlePath_003E5__4 = null;
			_003CdependencyRequest_003E5__5 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (!BZGameData.bundleDependencyData.assetPathToBundleDeps.TryGetValue(asset.Path, out _003Cbundles_003E5__1))
				{
					throw new InvalidKeyException($"Invalid BZ Addressables Path: \"{asset}\"!");
				}
				_003Ci_003E5__3 = _003Cbundles_003E5__1.Count - 1;
				goto IL_0166;
			case 1:
				_003C_003E1__state = -1;
				if ((Object)(object)_003CdependencyRequest_003E5__5.Get() == (Object)null)
				{
					Plugin.Logger.LogError((object)("Dependency " + _003CbundlePath_003E5__4 + " returned null!"));
				}
				_003CbundlePath_003E5__4 = null;
				_003CdependencyRequest_003E5__5 = null;
				_003Ci_003E5__3--;
				goto IL_0166;
			case 2:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_0166:
				if (_003Ci_003E5__3 > 0)
				{
					_003CbundlePath_003E5__4 = BZGameData.GetPathToBelowZeroBundle(_003Cbundles_003E5__1[_003Ci_003E5__3]);
					if (!File.Exists(_003CbundlePath_003E5__4))
					{
						throw new Exception("Required Dependency at: \"" + _003CbundlePath_003E5__4 + "\" not found!");
					}
					_003CdependencyRequest_003E5__5 = new TaskResult<AssetBundle>();
					_003C_003E2__current = ManagedBundleLoader.RequestBundleAndAddUser(new ManagedBundleLoader.BundleFullPath(_003CbundlePath_003E5__4), (IOut<AssetBundle>)(object)_003CdependencyRequest_003E5__5);
					_003C_003E1__state = 1;
					return true;
				}
				_003CmainBundleWithAsset_003E5__2 = BZGameData.GetPathToBelowZeroBundle(_003Cbundles_003E5__1[0]);
				_003C_003E2__current = ManagedBundleLoader.RequestBundleAndAddUser(new ManagedBundleLoader.BundleFullPath(_003CmainBundleWithAsset_003E5__2), assetBundle);
				_003C_003E1__state = 2;
				return true;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[IteratorStateMachine(typeof(_003CLoadAssetAsync_003Ed__1<>))]
	public static IEnumerator LoadAssetAsync<T>(AssetKey asset, IOut<T> result) where T : Object
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CLoadAssetAsync_003Ed__1<T>(0)
		{
			asset = asset,
			result = result
		};
	}

	[IteratorStateMachine(typeof(_003CLoadAssetWithDependencies_003Ed__2))]
	private static IEnumerator LoadAssetWithDependencies(AssetKey asset, IOut<AssetBundle> assetBundle)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CLoadAssetWithDependencies_003Ed__2(0)
		{
			asset = asset,
			assetBundle = assetBundle
		};
	}
}
