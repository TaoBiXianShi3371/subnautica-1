using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using KallieʼsPropPack.Utility;
using Nautilus.Assets;
using Nautilus.Utility;
using UnityEngine;

using CellLevel = LargeWorldEntity.CellLevel;

using Object = UnityEngine.Object;

namespace KallieʼsPropPack.Prefabs.Lab;

public static class FireExtinguisherHolderDeco
{
	[CompilerGenerated]
	private sealed class _003CGetPrefab_003Ed__6 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IOut<GameObject> result;

		private GameObject _003Cprefab_003E5__1;

		private TaskResult<GameObject> _003CholderResult_003E5__2;

		private TaskResult<GameObject> _003CextinguisherResult_003E5__3;

		private GameObject _003Cholder_003E5__4;

		private GameObject _003Cextinguisher_003E5__5;

		private Material _003CholderMaterial_003E5__6;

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
		public _003CGetPrefab_003Ed__6(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Cprefab_003E5__1 = null;
			_003CholderResult_003E5__2 = null;
			_003CextinguisherResult_003E5__3 = null;
			_003Cholder_003E5__4 = null;
			_003Cextinguisher_003E5__5 = null;
			_003CholderMaterial_003E5__6 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected O, but got Unknown
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0276: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Cprefab_003E5__1 = new GameObject("FireExtinguisherHolder");
				_003Cprefab_003E5__1.SetActive(false);
				_003CholderResult_003E5__2 = new TaskResult<GameObject>();
				_003CextinguisherResult_003E5__3 = new TaskResult<GameObject>();
				_003C_003E2__current = ChildPrefabUtils.AddChildPrefab(_003Cprefab_003E5__1, "80122eca-8265-484a-b4ae-0780a3e5d9cb", (IOut<GameObject>)(object)_003CholderResult_003E5__2);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = ChildPrefabUtils.AddChildPrefab(_003Cprefab_003E5__1, "be2baa90-52b3-46d6-992d-5a2614f36af5", (IOut<GameObject>)(object)_003CextinguisherResult_003E5__3);
				_003C_003E1__state = 2;
				return true;
			case 2:
			{
				_003C_003E1__state = -1;
				_003Cholder_003E5__4 = _003CholderResult_003E5__2.Get();
				_003Cextinguisher_003E5__5 = _003CextinguisherResult_003E5__3.Get();
				_003Cholder_003E5__4.transform.localPosition = Vector3.zero;
				_003Cholder_003E5__4.transform.localEulerAngles = new Vector3(0f, 90f, 90f);
				_003Cextinguisher_003E5__5.transform.localPosition = new Vector3(0f, -0.45f, 0.096f);
				_003Cextinguisher_003E5__5.transform.localEulerAngles = new Vector3(355f, 180f, 0f);
				_003CholderMaterial_003E5__6 = _003Cholder_003E5__4.GetComponentInChildren<Renderer>().material;
				_003CholderMaterial_003E5__6.SetFloat("_EmissionLM", 0f);
				_003CholderMaterial_003E5__6.SetFloat("_EmissionLMNight", 0f);
				Object.DestroyImmediate((Object)(object)_003Cextinguisher_003E5__5.GetComponent<FireExtinguisher>());
				Object.DestroyImmediate((Object)(object)_003Cextinguisher_003E5__5.GetComponent<FMODASRPlayer>());
				Object.DestroyImmediate((Object)(object)_003Cextinguisher_003E5__5.GetComponent<FMOD_CustomEmitter>());
				Object.DestroyImmediate((Object)(object)_003Cextinguisher_003E5__5.GetComponent<FMOD_StudioEventEmitter>());
				Object.DestroyImmediate((Object)(object)_003Cextinguisher_003E5__5.GetComponent<FMOD_CustomLoopingEmitter>());
				((Component)_003Cextinguisher_003E5__5.transform.Find("MaterialEmitter")).gameObject.SetActive(false);
				((Component)_003Cextinguisher_003E5__5.transform.Find("fire_extinguisher_01_fp")).gameObject.SetActive(false);
				((Component)_003Cextinguisher_003E5__5.transform.Find("fire_extinguisher_01_tp")).gameObject.SetActive(true);
				GameObject obj = _003Cprefab_003E5__1;
				PrefabInfo info = Info;
				string classID = (info).ClassID;
				info = Info;
				PrefabUtils.AddBasicComponents(obj, classID, (info).TechType, (CellLevel)0);
				result.Set(_003Cprefab_003E5__1);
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

	private const string HolderClassId = "80122eca-8265-484a-b4ae-0780a3e5d9cb";

	private const string ExtinguisherClassId = "be2baa90-52b3-46d6-992d-5a2614f36af5";

	public static PrefabInfo Info { get; }

	public static void Register()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		CustomPrefab val = new CustomPrefab(Info);
		val.SetGameObject((Func<IOut<GameObject>, IEnumerator>)GetPrefab);
		val.Register();
	}

	[IteratorStateMachine(typeof(_003CGetPrefab_003Ed__6))]
	private static IEnumerator GetPrefab(IOut<GameObject> result)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CGetPrefab_003Ed__6(0)
		{
			result = result
		};
	}

	static FireExtinguisherHolderDeco()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		PrefabInfo val = PrefabInfo.WithTechType("FireExtinguisherHolderDeco", false, (Assembly)null);
		Info = (val).WithFileName("KallieʼsPropPack/Lab/FireExtinguisherHolderDeco");
	}
}
