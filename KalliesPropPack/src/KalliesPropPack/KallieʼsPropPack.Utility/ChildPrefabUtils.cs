using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UWE;
using UnityEngine;

using Object = UnityEngine.Object;

namespace KallieʼsPropPack.Utility;

public static class ChildPrefabUtils
{
	[CompilerGenerated]
	private sealed class _003CAddChildPrefab_003Ed__0 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject parentObject;

		public string classId;

		public IOut<GameObject> result;

		public bool stripComponents;

		public bool stripSkyAppliers;

		private IPrefabRequest _003Ctask_003E5__1;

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
		public _003CAddChildPrefab_003Ed__0(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Ctask_003E5__1 = null;
			_003Cprefab_003E5__2 = null;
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
				_003Ctask_003E5__1 = PrefabDatabase.GetPrefabAsync(classId);
				_003C_003E2__current = _003Ctask_003E5__1;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (!_003Ctask_003E5__1.TryGetPrefab(out _003Cprefab_003E5__2) || (Object)(object)_003Cprefab_003E5__2 == (Object)null)
				{
					Plugin.Logger.LogError((object)$"Could not load prefab by ClassId '{classId}' to add to parent '{parentObject}'");
					result?.Set((GameObject)null);
					return false;
				}
				AddPrefabAsChildInternal(parentObject, _003Cprefab_003E5__2, result, stripComponents, stripSkyAppliers);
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
	private sealed class _003CAddChildPrefab_003Ed__2 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject parentObject;

		public TechType techType;

		public IOut<GameObject> result;

		public bool stripComponents;

		public bool stripSkyAppliers;

		private CoroutineTask<GameObject> _003Ctask_003E5__1;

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
		public _003CAddChildPrefab_003Ed__2(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Ctask_003E5__1 = null;
			_003Cprefab_003E5__2 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ctask_003E5__1 = CraftData.GetPrefabForTechTypeAsync(techType, true);
				_003C_003E2__current = _003Ctask_003E5__1;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003Cprefab_003E5__2 = _003Ctask_003E5__1.GetResult();
				if ((Object)(object)_003Cprefab_003E5__2 == (Object)null)
				{
					Plugin.Logger.LogError((object)$"Could not load prefab by TechType '{techType}' to add to parent '{parentObject}'");
					result?.Set((GameObject)null);
					return false;
				}
				AddPrefabAsChildInternal(parentObject, _003Cprefab_003E5__2, result, stripComponents, stripSkyAppliers);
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
	private sealed class _003CAddChildPrefabByFileName_003Ed__1 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject parentObject;

		public string fileName;

		public IOut<GameObject> result;

		public bool stripComponents;

		public bool stripSkyAppliers;

		private IPrefabRequest _003Ctask_003E5__1;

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
		public _003CAddChildPrefabByFileName_003Ed__1(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Ctask_003E5__1 = null;
			_003Cprefab_003E5__2 = null;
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
				_003Ctask_003E5__1 = PrefabDatabase.GetPrefabForFilenameAsync(fileName);
				_003C_003E2__current = _003Ctask_003E5__1;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (!_003Ctask_003E5__1.TryGetPrefab(out _003Cprefab_003E5__2) || (Object)(object)_003Cprefab_003E5__2 == (Object)null)
				{
					Plugin.Logger.LogError((object)$"Could not load prefab by file name '{fileName}' to add to parent '{parentObject}'");
					result?.Set((GameObject)null);
					return false;
				}
				AddPrefabAsChildInternal(parentObject, _003Cprefab_003E5__2, result, stripComponents, stripSkyAppliers);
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

	[IteratorStateMachine(typeof(_003CAddChildPrefab_003Ed__0))]
	public static IEnumerator AddChildPrefab(GameObject parentObject, string classId, IOut<GameObject> result = null, bool stripComponents = true, bool stripSkyAppliers = true)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CAddChildPrefab_003Ed__0(0)
		{
			parentObject = parentObject,
			classId = classId,
			result = result,
			stripComponents = stripComponents,
			stripSkyAppliers = stripSkyAppliers
		};
	}

	[IteratorStateMachine(typeof(_003CAddChildPrefabByFileName_003Ed__1))]
	public static IEnumerator AddChildPrefabByFileName(GameObject parentObject, string fileName, IOut<GameObject> result = null, bool stripComponents = true, bool stripSkyAppliers = true)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CAddChildPrefabByFileName_003Ed__1(0)
		{
			parentObject = parentObject,
			fileName = fileName,
			result = result,
			stripComponents = stripComponents,
			stripSkyAppliers = stripSkyAppliers
		};
	}

	[IteratorStateMachine(typeof(_003CAddChildPrefab_003Ed__2))]
	public static IEnumerator AddChildPrefab(GameObject parentObject, TechType techType, IOut<GameObject> result = null, bool stripComponents = true, bool stripSkyAppliers = true)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CAddChildPrefab_003Ed__2(0)
		{
			parentObject = parentObject,
			techType = techType,
			result = result,
			stripComponents = stripComponents,
			stripSkyAppliers = stripSkyAppliers
		};
	}

	private static void AddPrefabAsChildInternal(GameObject parentObject, GameObject prefab, IOut<GameObject> result, bool stripComponents, bool stripSkyAppliers)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)parentObject == (Object)null)
		{
			Plugin.Logger.LogError((object)$"Failed to instantiate '{prefab}'; parent is null");
			return;
		}
		GameObject val = UWE.Utils.InstantiateDeactivated(prefab);
		Transform transform = val.transform;
		transform.SetParent(parentObject.transform);
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		if (stripComponents)
		{
			Object.DestroyImmediate((Object)(object)val.GetComponent<LargeWorldEntity>());
			Object.DestroyImmediate((Object)(object)val.GetComponent<TechTag>());
			Object.DestroyImmediate((Object)(object)val.GetComponent<PrefabIdentifier>());
			Object.DestroyImmediate((Object)(object)val.GetComponent<WorldForces>());
			Object.DestroyImmediate((Object)(object)val.GetComponent<Rigidbody>());
			Object.DestroyImmediate((Object)(object)val.GetComponent<Pickupable>());
		}
		if (stripSkyAppliers)
		{
			SkyApplier[] componentsInChildren = val.GetComponentsInChildren<SkyApplier>(true);
			foreach (SkyApplier val2 in componentsInChildren)
			{
				Object.DestroyImmediate((Object)(object)val2);
			}
		}
		val.SetActive(true);
		result?.Set(val);
	}
}
