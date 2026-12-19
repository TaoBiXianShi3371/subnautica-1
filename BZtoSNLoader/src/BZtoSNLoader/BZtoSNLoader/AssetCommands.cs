using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using BepInEx;
using Nautilus.Commands;
using Nautilus.Utility;
using UWE;
using UnityEngine;
using Object = UnityEngine.Object;
using Debug = UnityEngine.Debug;

namespace BZtoSNLoader;

internal static class AssetCommands
{
	private class GalleryAsset : MonoBehaviour
	{
		internal string AddressablePath;
	}

	[CompilerGenerated]
	private sealed class _003CSpawnAllAsync_003Ed__6 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string filter;

		private float _003CnextX_003E5__1;

		private Vector3 _003CstartPosition_003E5__2;

		private int _003Ctotal_003E5__3;

		private int _003Ccurrent_003E5__4;

		private GameObject _003CcubeSpawner_003E5__5;

		private GalleryAsset _003CcubeGalAsset_003E5__6;

		private Dictionary<string, List<string>>.KeyCollection.Enumerator _003C_003Es__7;

		private string _003CprefabPath_003E5__8;

		private TaskResult<GameObject> _003CrequestResult_003E5__9;

		private GameObject _003Cprefab_003E5__10;

		private GameObject _003CbzPrefab_003E5__11;

		private GalleryAsset _003CgalAsset_003E5__12;

		private float _003CmaxSize_003E5__13;

		private Bounds _003Cbounds_003E5__14;

		private Renderer[] _003Crenderers_003E5__15;

		private Renderer[] _003C_003Es__16;

		private int _003C_003Es__17;

		private Renderer _003Crenderer_003E5__18;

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
		public _003CSpawnAllAsync_003Ed__6(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
			_003CcubeSpawner_003E5__5 = null;
			_003CcubeGalAsset_003E5__6 = null;
			_003C_003Es__7 = default(Dictionary<string, List<string>>.KeyCollection.Enumerator);
			_003CprefabPath_003E5__8 = null;
			_003CrequestResult_003E5__9 = null;
			_003Cprefab_003E5__10 = null;
			_003CbzPrefab_003E5__11 = null;
			_003CgalAsset_003E5__12 = null;
			_003Crenderers_003E5__15 = null;
			_003C_003Es__16 = null;
			_003Crenderer_003E5__18 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0348: Unknown result type (might be due to invalid IL or missing references)
			//IL_034d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0352: Unknown result type (might be due to invalid IL or missing references)
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0363: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_030c: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003CnextX_003E5__1 = 12f;
					_003CstartPosition_003E5__2 = ((Component)Player.main).transform.position;
					_003Ctotal_003E5__3 = BZGameData.bundleDependencyData.assetPathToBundleDeps.Keys.Count;
					_003Ccurrent_003E5__4 = 0;
					_003CcubeSpawner_003E5__5 = GameObject.CreatePrimitive((PrimitiveType)3);
					((Object)_003CcubeSpawner_003E5__5).name = "BZCubeSpawner";
					Object.DestroyImmediate((Object)(object)_003CcubeSpawner_003E5__5.GetComponent<BoxCollider>());
					((Renderer)_003CcubeSpawner_003E5__5.GetComponent<MeshRenderer>()).material = MaterialUtils.StasisFieldMaterial;
					_003CcubeGalAsset_003E5__6 = _003CcubeSpawner_003E5__5.AddComponent<GalleryAsset>();
					spawnedGalObjects.Add(_003CcubeGalAsset_003E5__6);
					_003CcubeSpawner_003E5__5.SetActive(true);
					_003CcubeSpawner_003E5__5.transform.localScale = Vector3.one * 5f;
					_003C_003Es__7 = BZGameData.bundleDependencyData.assetPathToBundleDeps.Keys.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					_003Cprefab_003E5__10 = _003CrequestResult_003E5__9.Get();
					if ((Object)(object)_003Cprefab_003E5__10 == (Object)null)
					{
						break;
					}
					_003CbzPrefab_003E5__11 = Object.Instantiate<GameObject>(_003Cprefab_003E5__10, _003CstartPosition_003E5__2 + new Vector3(_003CnextX_003E5__1, 0f, 0f), Quaternion.identity);
					_003CbzPrefab_003E5__11.SetActive(true);
					_003CgalAsset_003E5__12 = _003CbzPrefab_003E5__11.AddComponent<GalleryAsset>();
					_003CgalAsset_003E5__12.AddressablePath = _003CprefabPath_003E5__8;
					spawnedGalObjects.Add(_003CgalAsset_003E5__12);
					_003Crenderers_003E5__15 = TransformExtensions.GetAllComponentsInChildren<Renderer>(_003Cprefab_003E5__10);
					if (_003Crenderers_003E5__15.Length != 0)
					{
						_003Cbounds_003E5__14 = _003Crenderers_003E5__15[0].bounds;
						_003C_003Es__16 = _003Crenderers_003E5__15;
						for (_003C_003Es__17 = 0; _003C_003Es__17 < _003C_003Es__16.Length; _003C_003Es__17++)
						{
							_003Crenderer_003E5__18 = _003C_003Es__16[_003C_003Es__17];
							_003Cbounds_003E5__14.Encapsulate(_003Crenderer_003E5__18.bounds);
							_003Crenderer_003E5__18 = null;
						}
						_003C_003Es__16 = null;
					}
					else
					{
						_003Cbounds_003E5__14 = new Bounds(Vector3.zero, Vector3.zero);
					}
					_003CmaxSize_003E5__13 = _003Cbounds_003E5__14.size.x;
					_003CmaxSize_003E5__13 = SystemExtensions.Clamp<float>(_003CmaxSize_003E5__13, 0f, 50f);
					_003Crenderers_003E5__15 = null;
					_003CnextX_003E5__1 += _003CmaxSize_003E5__13;
					_003CcubeSpawner_003E5__5.transform.position = _003CstartPosition_003E5__2 + new Vector3(_003CnextX_003E5__1, 0f, 0f);
					_003CrequestResult_003E5__9 = null;
					_003Cprefab_003E5__10 = null;
					_003CbzPrefab_003E5__11 = null;
					_003CgalAsset_003E5__12 = null;
					_003CprefabPath_003E5__8 = null;
					break;
				}
				while (_003C_003Es__7.MoveNext())
				{
					_003CprefabPath_003E5__8 = _003C_003Es__7.Current;
					_003Ccurrent_003E5__4++;
					if (!_003CprefabPath_003E5__8.EndsWith(".prefab") || (!Utility.IsNullOrWhiteSpace(filter) && !_003CprefabPath_003E5__8.Contains(filter)))
					{
						continue;
					}
					_003CrequestResult_003E5__9 = new TaskResult<GameObject>();
					_003C_003E2__current = BZAssetLoader.LoadAssetAsync<GameObject>(new BZAssetLoader.AssetKey(_003CprefabPath_003E5__8), (IOut<GameObject>)(object)_003CrequestResult_003E5__9);
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003Em__Finally1();
				_003C_003Es__7 = default(Dictionary<string, List<string>>.KeyCollection.Enumerator);
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003Es__7).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CSpawnAsync_003Ed__1 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string assetPath;

		public int count;

		public float distance;

		private TaskResult<GameObject> _003CrequestResult_003E5__1;

		private GameObject _003Cresult_003E5__2;

		private int _003Ci_003E5__3;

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
		public _003CSpawnAsync_003Ed__1(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CrequestResult_003E5__1 = null;
			_003Cresult_003E5__2 = null;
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
				_003CrequestResult_003E5__1 = new TaskResult<GameObject>();
				_003C_003E2__current = BZAssetLoader.LoadAssetAsync<GameObject>(new BZAssetLoader.AssetKey(assetPath), (IOut<GameObject>)(object)_003CrequestResult_003E5__1);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003Cresult_003E5__2 = _003CrequestResult_003E5__1.Get();
				if ((Object)(object)_003Cresult_003E5__2 != (Object)null)
				{
					_003Ci_003E5__3 = 0;
					while (_003Ci_003E5__3 < count)
					{
						Utils.CreatePrefab(_003Cresult_003E5__2, distance, _003Ci_003E5__3 > 0);
						_003Ci_003E5__3++;
					}
				}
				else
				{
					ErrorMessage.AddDebug("Could not find prefab by name: " + assetPath);
				}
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

	private static readonly List<GalleryAsset> spawnedGalObjects = new List<GalleryAsset>();

	private static Coroutine activeSpawnLoop;

	[ConsoleCommand("spawnbz")]
	private static void SpawnBzAsset(string prefabName, int count = 1, float distance = 12f)
	{
		CoroutineHost.StartCoroutine(SpawnAsync(prefabName, count, distance));
	}

	[IteratorStateMachine(typeof(_003CSpawnAsync_003Ed__1))]
	private static IEnumerator SpawnAsync(string assetPath, int count, float distance)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CSpawnAsync_003Ed__1(0)
		{
			assetPath = assetPath,
			count = count,
			distance = distance
		};
	}

	[ConsoleCommand("bzgal")]
	private static void SpawnBzAsset(string subCommand = "", string filter = "")
	{
		switch (subCommand)
		{
		case "all":
			ResetActiveGallery();
			activeSpawnLoop = CoroutineHost.StartCoroutine(SpawnAllAsync(filter));
			ErrorMessage.AddDebug("Spawning every BZ asset (this will take a LONG time, the chain will be long)");
			break;
		case "reset":
			ErrorMessage.AddDebug("Reset gallery");
			ResetActiveGallery();
			break;
		default:
			ErrorMessage.AddDebug("BtW's Assets Gallery Command Usage:\n<color=yellow>bzgal help</color> Shows this message.\n<color=yellow>bzgal reset</color> Clears all spawned assets\n<color=yellow>bzgal all (filter)</color> Spawns all BZ assets (this will take a LONG time)");
			break;
		}
	}

	private static void ResetActiveGallery()
	{
		spawnedGalObjects.ForEach(delegate(GalleryAsset p)
		{
			Object.Destroy((Object)(object)((Component)p).gameObject);
		});
		spawnedGalObjects.Clear();
		if (activeSpawnLoop != null)
		{
			CoroutineHost.StopCoroutine(activeSpawnLoop);
			activeSpawnLoop = null;
		}
	}

	[IteratorStateMachine(typeof(_003CSpawnAllAsync_003Ed__6))]
	private static IEnumerator SpawnAllAsync(string filter)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CSpawnAllAsync_003Ed__6(0)
		{
			filter = filter
		};
	}
}
