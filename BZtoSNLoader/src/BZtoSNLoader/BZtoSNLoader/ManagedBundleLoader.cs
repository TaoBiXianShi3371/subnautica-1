using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BZtoSNLoader;

internal static class ManagedBundleLoader
{
	internal readonly record struct BundleFullPath(string location);

	private class BundleInstance
	{
		internal AssetBundle LoadedBundle { get; set; }

		internal int Users { get; set; }

		internal BundleState State { get; set; }
	}

	private enum BundleState : byte
	{
		Unloaded,
		Loading,
		Loaded
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public BundleInstance bundle;

		internal bool _003CRequestBundleAndAddUser_003Eb__0()
		{
			return bundle.State == BundleState.Loaded;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public BundleInstance bundle;

		internal bool _003CRemoveBundleUser_003Eb__0()
		{
			return bundle.State == BundleState.Loaded;
		}
	}

	[CompilerGenerated]
	private sealed class _003CRemoveBundleUser_003Ed__3 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BundleFullPath path;

		private _003C_003Ec__DisplayClass3_0 _003C_003E8__1;

		private string _003Cid_003E5__2;

		private bool _003CshouldUnload_003E5__3;

		private BundleState _003C_003Es__4;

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
		public _003CRemoveBundleUser_003Ed__3(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003E8__1 = null;
			_003Cid_003E5__2 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Expected O, but got Unknown
			int num = _003C_003E1__state;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				goto IL_014c;
			}
			_003C_003E1__state = -1;
			_003C_003E8__1 = new _003C_003Ec__DisplayClass3_0();
			_003Cid_003E5__2 = GetIdentifierFromBundlePath(path);
			if (!_bundles.TryGetValue(_003Cid_003E5__2, out _003C_003E8__1.bundle) || _003C_003E8__1.bundle.Users == 0)
			{
				Plugin.Logger.LogError((object)"Critical error: releasing bundle with 0 users");
				return false;
			}
			_003C_003E8__1.bundle.Users--;
			if (_003C_003E8__1.bundle.Users > 0)
			{
				return false;
			}
			BundleState state = _003C_003E8__1.bundle.State;
			_003C_003Es__4 = state;
			switch (_003C_003Es__4)
			{
			case BundleState.Unloaded:
				break;
			case BundleState.Loading:
				Plugin.Logger.LogError((object)"Attempting to unload bundle that is currently loading");
				_003C_003E2__current = (object)new WaitUntil((Func<bool>)(() => _003C_003E8__1.bundle.State == BundleState.Loaded));
				_003C_003E1__state = 1;
				return true;
			case BundleState.Loaded:
				goto IL_014c;
			default:
				throw new ArgumentOutOfRangeException("State", _003C_003E8__1.bundle.State, null);
			}
			Plugin.Logger.LogWarning((object)"Attempting to unload an already unloaded bundle");
			_003CshouldUnload_003E5__3 = false;
			goto IL_0176;
			IL_014c:
			_003CshouldUnload_003E5__3 = true;
			goto IL_0176;
			IL_0176:
			if (!_003CshouldUnload_003E5__3)
			{
				Plugin.Logger.LogWarning((object)"Didn't unload bundle when reaching 0 users");
				return false;
			}
			if ((Object)(object)_003C_003E8__1.bundle.LoadedBundle == (Object)null)
			{
				Plugin.Logger.LogWarning((object)"Cannot unload a bundle that is null");
				return false;
			}
			_003C_003E8__1.bundle.LoadedBundle.Unload(true);
			_003C_003E8__1.bundle.State = BundleState.Unloaded;
			_003C_003E8__1.bundle.LoadedBundle = null;
			return false;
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
	private sealed class _003CRequestBundleAndAddUser_003Ed__2 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BundleFullPath bundlePath;

		public IOut<AssetBundle> result;

		private _003C_003Ec__DisplayClass2_0 _003C_003E8__1;

		private string _003Cid_003E5__2;

		private bool _003CwasAlreadyLoaded_003E5__3;

		private TaskResult<byte[]> _003CpatchRequest_003E5__4;

		private AssetBundleCreateRequest _003Crequest_003E5__5;

		private BundleState _003C_003Es__6;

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
		public _003CRequestBundleAndAddUser_003Ed__2(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003E8__1 = null;
			_003Cid_003E5__2 = null;
			_003CpatchRequest_003E5__4 = null;
			_003Crequest_003E5__5 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Expected O, but got Unknown
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003C_003E8__1 = new _003C_003Ec__DisplayClass2_0();
				_003Cid_003E5__2 = GetIdentifierFromBundlePath(bundlePath);
				if (!_bundles.TryGetValue(_003Cid_003E5__2, out _003C_003E8__1.bundle))
				{
					_003C_003E8__1.bundle = new BundleInstance();
					_bundles.Add(_003Cid_003E5__2, _003C_003E8__1.bundle);
				}
				_003C_003E8__1.bundle.Users++;
				BundleState state = _003C_003E8__1.bundle.State;
				_003C_003Es__6 = state;
				switch (_003C_003Es__6)
				{
				case BundleState.Unloaded:
					break;
				case BundleState.Loading:
					_003C_003E2__current = (object)new WaitUntil((Func<bool>)(() => _003C_003E8__1.bundle.State == BundleState.Loaded));
					_003C_003E1__state = 1;
					return true;
				case BundleState.Loaded:
					goto IL_012d;
				default:
					throw new ArgumentOutOfRangeException("State", _003C_003E8__1.bundle.State, null);
				}
				_003CwasAlreadyLoaded_003E5__3 = false;
				goto IL_0157;
			}
			case 1:
				_003C_003E1__state = -1;
				goto IL_012d;
			case 2:
				_003C_003E1__state = -1;
				_003Crequest_003E5__5 = AssetBundle.LoadFromMemoryAsync(_003CpatchRequest_003E5__4.Get());
				_003C_003E2__current = _003Crequest_003E5__5;
				_003C_003E1__state = 3;
				return true;
			case 3:
				{
					_003C_003E1__state = -1;
					result?.Set(_003Crequest_003E5__5.assetBundle);
					_003C_003E8__1.bundle.LoadedBundle = _003Crequest_003E5__5.assetBundle;
					_003C_003E8__1.bundle.State = BundleState.Loaded;
					return false;
				}
				IL_012d:
				_003CwasAlreadyLoaded_003E5__3 = true;
				goto IL_0157;
				IL_0157:
				if (_003CwasAlreadyLoaded_003E5__3)
				{
					result?.Set(_003C_003E8__1.bundle.LoadedBundle);
					if ((Object)(object)_003C_003E8__1.bundle.LoadedBundle == (Object)null)
					{
						Plugin.Logger.LogError((object)("Bundle " + bundlePath.location + " was designated as loaded while it doesn't exist"));
					}
					return false;
				}
				_003C_003E8__1.bundle.State = BundleState.Loading;
				_003CpatchRequest_003E5__4 = new TaskResult<byte[]>();
				_003C_003E2__current = BZBundlePatcher.GetPatchedBundleAsync(bundlePath.location, (IOut<byte[]>)(object)_003CpatchRequest_003E5__4);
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

	private static readonly Dictionary<string, BundleInstance> _bundles = new Dictionary<string, BundleInstance>(StringComparer.OrdinalIgnoreCase);

	[IteratorStateMachine(typeof(_003CRequestBundleAndAddUser_003Ed__2))]
	internal static IEnumerator RequestBundleAndAddUser(BundleFullPath bundlePath, [CanBeNull] IOut<AssetBundle> result)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CRequestBundleAndAddUser_003Ed__2(0)
		{
			bundlePath = bundlePath,
			result = result
		};
	}

	[IteratorStateMachine(typeof(_003CRemoveBundleUser_003Ed__3))]
	internal static IEnumerator RemoveBundleUser(BundleFullPath path)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CRemoveBundleUser_003Ed__3(0)
		{
			path = path
		};
	}

	private static string GetIdentifierFromBundlePath(BundleFullPath path)
	{
		return Path.GetFileName(path.location);
	}
}
