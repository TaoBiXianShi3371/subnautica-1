using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using KallieʼsPropPack.MonoBehaviours.VFX;
using Nautilus.Assets;
using Nautilus.Utility;
using UWE;
using UnityEngine;

using CellLevel = LargeWorldEntity.CellLevel;
using MainModule = UnityEngine.ParticleSystem.MainModule;

using Object = UnityEngine.Object;

namespace KallieʼsPropPack.Prefabs.VFX;

public static class BaseLeakVFX
{
	[CompilerGenerated]
	private sealed class _003CCreateRunOnWallPrefabAsync_003Ed__12 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IOut<GameObject> result;

		private IPrefabRequest _003Crequest_003E5__1;

		private GameObject _003CroomPrefab_003E5__2;

		private GameObject _003Cvfx_003E5__3;

		private GameObject _003Cprefab_003E5__4;

		private GameObject _003Cmodel_003E5__5;

		private Renderer _003Crenderer_003E5__6;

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
		public _003CCreateRunOnWallPrefabAsync_003Ed__12(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Crequest_003E5__1 = null;
			_003CroomPrefab_003E5__2 = null;
			_003Cvfx_003E5__3 = null;
			_003Cprefab_003E5__4 = null;
			_003Cmodel_003E5__5 = null;
			_003Crenderer_003E5__6 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Expected O, but got Unknown
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Crequest_003E5__1 = PrefabDatabase.GetPrefabForFilenameAsync("Assets/Prefabs/Base/GeneratorPieces/BaseRoom.prefab");
				_003C_003E2__current = _003Crequest_003E5__1;
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				if (!_003Crequest_003E5__1.TryGetPrefab(out _003CroomPrefab_003E5__2))
				{
					Plugin.Logger.LogError((object)"Failed to load BaseRoom.prefab");
					result?.Set((GameObject)null);
					return false;
				}
				_003Cvfx_003E5__3 = ((Component)_003CroomPrefab_003E5__2.transform.Find("Flood_BaseRoom/LeakPoints/WallLeakPoint/x_WaterRunOnWall_02")).gameObject;
				_003Cprefab_003E5__4 = new GameObject("WaterRunOnWallVFX");
				_003Cprefab_003E5__4.SetActive(false);
				GameObject obj = _003Cprefab_003E5__4;
				PrefabInfo runOnWallInfo = RunOnWallInfo;
				PrefabUtils.AddBasicComponents(obj, (runOnWallInfo).ClassID, (TechType)0, (CellLevel)0);
				_003Cmodel_003E5__5 = Object.Instantiate<GameObject>(_003Cvfx_003E5__3, _003Cprefab_003E5__4.transform, false);
				_003Cmodel_003E5__5.transform.localPosition = Vector3.zero;
				_003Cmodel_003E5__5.transform.localRotation = Quaternion.identity;
				Object.DestroyImmediate((Object)(object)_003Cmodel_003E5__5.GetComponent<VFXLerpColor>());
				_003Crenderer_003E5__6 = _003Cmodel_003E5__5.GetComponent<Renderer>();
				_003Crenderer_003E5__6.enabled = true;
				_003Crenderer_003E5__6.material.color = SystemExtensions.WithAlpha(_003Crenderer_003E5__6.material.color, 0.7f);
				result.Set(_003Cprefab_003E5__4);
				return false;
			}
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
	private sealed class _003CCreateSprayPrefabAsync_003Ed__11 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IOut<GameObject> result;

		private IPrefabRequest _003Crequest_003E5__1;

		private GameObject _003CroomPrefab_003E5__2;

		private GameObject _003CbaseLeak_003E5__3;

		private GameObject _003Cprefab_003E5__4;

		private GameObject _003Cmodel_003E5__5;

		private PlayLeakVFX _003Cvfx_003E5__6;

		private ParticleSystem[] _003C_003Es__7;

		private int _003C_003Es__8;

		private ParticleSystem _003Cps_003E5__9;

		private MainModule _003Cmain_003E5__10;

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
		public _003CCreateSprayPrefabAsync_003Ed__11(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			_003Crequest_003E5__1 = null;
			_003CroomPrefab_003E5__2 = null;
			_003CbaseLeak_003E5__3 = null;
			_003Cprefab_003E5__4 = null;
			_003Cmodel_003E5__5 = null;
			_003Cvfx_003E5__6 = null;
			_003C_003Es__7 = null;
			_003Cps_003E5__9 = null;
			_003Cmain_003E5__10 = default(MainModule);
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Expected O, but got Unknown
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Crequest_003E5__1 = PrefabDatabase.GetPrefabForFilenameAsync("Assets/Prefabs/Base/GeneratorPieces/BaseRoom.prefab");
				_003C_003E2__current = _003Crequest_003E5__1;
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				if (!_003Crequest_003E5__1.TryGetPrefab(out _003CroomPrefab_003E5__2))
				{
					Plugin.Logger.LogError((object)"Failed to load BaseRoom.prefab");
					result?.Set((GameObject)null);
					return false;
				}
				_003CbaseLeak_003E5__3 = ((Component)_003CroomPrefab_003E5__2.transform.Find("Flood_BaseRoom/LeakPoints/WallLeakPoint")).GetComponent<VFXSubLeakPoint>().leakEffectPrefabs[0];
				_003Cprefab_003E5__4 = new GameObject("BaseLeakSprayVFX");
				_003Cprefab_003E5__4.SetActive(false);
				_003Cmodel_003E5__5 = Object.Instantiate<GameObject>(_003CbaseLeak_003E5__3, _003Cprefab_003E5__4.transform);
				_003Cmodel_003E5__5.transform.localPosition = Vector3.zero;
				_003Cmodel_003E5__5.transform.localEulerAngles = new Vector3(0f, 180f, 180f);
				((Component)_003Cmodel_003E5__5.transform.Find("weldPoint")).gameObject.SetActive(false);
				_003Cvfx_003E5__6 = Radical.EnsureComponent<PlayLeakVFX>(_003Cmodel_003E5__5);
				_003Cvfx_003E5__6.spray = _003Cmodel_003E5__5.GetComponent<VFXWaterSpray>();
				Object.DestroyImmediate((Object)(object)_003Cmodel_003E5__5.GetComponent<FMOD_CustomLoopingEmitter>());
				_003C_003Es__7 = _003Cmodel_003E5__5.GetComponentsInChildren<ParticleSystem>();
				for (_003C_003Es__8 = 0; _003C_003Es__8 < _003C_003Es__7.Length; _003C_003Es__8++)
				{
					_003Cps_003E5__9 = _003C_003Es__7[_003C_003Es__8];
					_003Cmain_003E5__10 = _003Cps_003E5__9.main;
					(_003Cmain_003E5__10).scalingMode = (ParticleSystemScalingMode)0;
					_003Cmain_003E5__10 = default(MainModule);
					_003Cps_003E5__9 = null;
				}
				_003C_003Es__7 = null;
				GameObject obj = _003Cprefab_003E5__4;
				PrefabInfo sprayInfo = SprayInfo;
				PrefabUtils.AddBasicComponents(obj, (sprayInfo).ClassID, (TechType)0, (CellLevel)0);
				result.Set(_003Cprefab_003E5__4);
				return false;
			}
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
	private sealed class _003CCreateUnderwaterSprayPrefabAsync_003Ed__10 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IOut<GameObject> result;

		private TaskResult<GameObject> _003CoriginalResult_003E5__1;

		private GameObject _003Cprefab_003E5__2;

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
		public _003CCreateUnderwaterSprayPrefabAsync_003Ed__10(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CoriginalResult_003E5__1 = null;
			_003Cprefab_003E5__2 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CoriginalResult_003E5__1 = new TaskResult<GameObject>();
				_003C_003E2__current = CreateSprayPrefabAsync((IOut<GameObject>)(object)_003CoriginalResult_003E5__1);
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				_003Cprefab_003E5__2 = _003CoriginalResult_003E5__1.Get();
				_003Cprefab_003E5__2.GetComponentInChildren<PlayLeakVFX>().underwater = true;
				PrefabIdentifier component = _003Cprefab_003E5__2.GetComponent<PrefabIdentifier>();
				PrefabInfo underwaterSprayInfo = UnderwaterSprayInfo;
				((UniqueIdentifier)component).ClassId = (underwaterSprayInfo).ClassID;
				result.Set(_003Cprefab_003E5__2);
				return false;
			}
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

	private static PrefabInfo SprayInfo { get; } = new PrefabInfo("BaseLeakSprayVFX", "KallieʼsPropPack/VFX/BaseLeakSprayVFX", (TechType)0);


	private static PrefabInfo UnderwaterSprayInfo { get; } = new PrefabInfo("BaseLeakUnderwaterSprayVFX", "KallieʼsPropPack/VFX/BaseLeakUnderwaterSprayVFX", (TechType)0);


	private static PrefabInfo RunOnWallInfo { get; } = new PrefabInfo("BaseLeakRunOnWallVFX", "KallieʼsPropPack/VFX/BaseLeakRunOnWallVFX", (TechType)0);


	public static void Register()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		CustomPrefab val = new CustomPrefab(SprayInfo);
		val.SetGameObject((Func<IOut<GameObject>, IEnumerator>)CreateSprayPrefabAsync);
		val.Register();
		CustomPrefab val2 = new CustomPrefab(UnderwaterSprayInfo);
		val2.SetGameObject((Func<IOut<GameObject>, IEnumerator>)CreateUnderwaterSprayPrefabAsync);
		val2.Register();
		CustomPrefab val3 = new CustomPrefab(RunOnWallInfo);
		val3.SetGameObject((Func<IOut<GameObject>, IEnumerator>)CreateRunOnWallPrefabAsync);
		val3.Register();
	}

	[IteratorStateMachine(typeof(_003CCreateUnderwaterSprayPrefabAsync_003Ed__10))]
	private static IEnumerator CreateUnderwaterSprayPrefabAsync(IOut<GameObject> result)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CCreateUnderwaterSprayPrefabAsync_003Ed__10(0)
		{
			result = result
		};
	}

	[IteratorStateMachine(typeof(_003CCreateSprayPrefabAsync_003Ed__11))]
	private static IEnumerator CreateSprayPrefabAsync(IOut<GameObject> result)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CCreateSprayPrefabAsync_003Ed__11(0)
		{
			result = result
		};
	}

	[IteratorStateMachine(typeof(_003CCreateRunOnWallPrefabAsync_003Ed__12))]
	private static IEnumerator CreateRunOnWallPrefabAsync(IOut<GameObject> result)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CCreateRunOnWallPrefabAsync_003Ed__12(0)
		{
			result = result
		};
	}
}
