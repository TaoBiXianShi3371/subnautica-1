using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Nautilus.Assets;
using Nautilus.Utility;
using UWE;
using UnityEngine;

using CellLevel = LargeWorldEntity.CellLevel;

using Object = UnityEngine.Object;

namespace KallieʼsPropPack.Prefabs.Precursor;

public class StrippedPrecursorProp
{
	public enum CollisionsMode
	{
		None,
		Mesh,
		ConvexMesh,
		BoundingBox
	}

	[CompilerGenerated]
	private sealed class _003CCreatePrefab_003Ed__16 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IOut<GameObject> result;

		public StrippedPrecursorProp _003C_003E4__this;

		private IPrefabRequest _003Crequest_003E5__1;

		private GameObject _003CclonePrefab_003E5__2;

		private GameObject _003Cprefab_003E5__3;

		private GameObject _003Cobj_003E5__4;

		private Renderer[] _003C_003Es__5;

		private int _003C_003Es__6;

		private Renderer _003Crenderer_003E5__7;

		private MeshCollider _003CmeshCollider_003E5__8;

		private BoxCollider _003CboxCollider_003E5__9;

		private Bounds _003Cbounds_003E5__10;

		private SkinnedMeshRenderer _003Cskinned_003E5__11;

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
		public _003CCreatePrefab_003Ed__16(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Crequest_003E5__1 = null;
			_003CclonePrefab_003E5__2 = null;
			_003Cprefab_003E5__3 = null;
			_003Cobj_003E5__4 = null;
			_003C_003Es__5 = null;
			_003Crenderer_003E5__7 = null;
			_003CmeshCollider_003E5__8 = null;
			_003CboxCollider_003E5__9 = null;
			_003Cskinned_003E5__11 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Expected O, but got Unknown
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Crequest_003E5__1 = PrefabDatabase.GetPrefabAsync(_003C_003E4__this._cloneClassId);
				_003C_003E2__current = _003Crequest_003E5__1;
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				_003Crequest_003E5__1.TryGetPrefab(out _003CclonePrefab_003E5__2);
				PrefabInfo info = _003C_003E4__this.Info;
				_003Cprefab_003E5__3 = new GameObject((info).ClassID);
				_003Cprefab_003E5__3.SetActive(false);
				_003Cobj_003E5__4 = Object.Instantiate<GameObject>(((Component)_003CclonePrefab_003E5__2.transform.Find(_003C_003E4__this._pathToModel)).gameObject, _003Cprefab_003E5__3.transform);
				_003Cobj_003E5__4.transform.localPosition = Vector3.zero;
				_003Cobj_003E5__4.transform.localRotation = Quaternion.identity;
				Object.DestroyImmediate((Object)(object)_003Cobj_003E5__4.GetComponent<TechTag>());
				GameObject obj = _003Cprefab_003E5__3;
				info = _003C_003E4__this.Info;
				string classID = (info).ClassID;
				info = _003C_003E4__this.Info;
				PrefabUtils.AddBasicComponents(obj, classID, (info).TechType, _003C_003E4__this._cellLevel);
				if (_003C_003E4__this._collisionsMode != 0)
				{
					_003C_003Es__5 = _003Cobj_003E5__4.GetComponentsInChildren<Renderer>();
					for (_003C_003Es__6 = 0; _003C_003Es__6 < _003C_003Es__5.Length; _003C_003Es__6++)
					{
						_003Crenderer_003E5__7 = _003C_003Es__5[_003C_003Es__6];
						if (_003C_003E4__this._collisionsMode == CollisionsMode.BoundingBox)
						{
							_003CboxCollider_003E5__9 = ((Component)_003Crenderer_003E5__7).gameObject.AddComponent<BoxCollider>();
							_003Cbounds_003E5__10 = _003Crenderer_003E5__7.bounds;
							_003CboxCollider_003E5__9.size = (_003Cbounds_003E5__10).size;
							_003CboxCollider_003E5__9.center = (_003Cbounds_003E5__10).center;
						}
						else
						{
							_003CmeshCollider_003E5__8 = ((Component)_003Crenderer_003E5__7).gameObject.AddComponent<MeshCollider>();
							if (_003Crenderer_003E5__7 is MeshRenderer)
							{
								MeshCollider obj2 = _003CmeshCollider_003E5__8;
								MeshFilter component = ((Component)_003Crenderer_003E5__7).gameObject.GetComponent<MeshFilter>();
								obj2.sharedMesh = ((component != null) ? component.mesh : null);
							}
							else
							{
								ref SkinnedMeshRenderer reference = ref _003Cskinned_003E5__11;
								Renderer obj3 = _003Crenderer_003E5__7;
								reference = (SkinnedMeshRenderer)(object)((obj3 is SkinnedMeshRenderer) ? obj3 : null);
								if (_003Cskinned_003E5__11 != null)
								{
									_003CmeshCollider_003E5__8.sharedMesh = _003Cskinned_003E5__11.sharedMesh;
								}
								_003Cskinned_003E5__11 = null;
							}
							_003CmeshCollider_003E5__8.convex = _003C_003E4__this._collisionsMode == CollisionsMode.ConvexMesh;
							_003CmeshCollider_003E5__8 = null;
							_003Crenderer_003E5__7 = null;
						}
					}
					_003C_003Es__5 = null;
				}
				_003Cobj_003E5__4.transform.localEulerAngles = new Vector3((float)(_003C_003E4__this._zUp ? (-90) : 0), 0f, 0f);
				_003C_003E4__this.ModifyPrefab?.Invoke(_003Cprefab_003E5__3);
				result.Set(_003Cprefab_003E5__3);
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

	private readonly string _cloneClassId;

	private readonly string _pathToModel;

	private readonly CollisionsMode _collisionsMode;

	private readonly CellLevel _cellLevel;

	private readonly bool _zUp;

	private PrefabInfo Info { get; set; }

	public Action<GameObject> ModifyPrefab { private get; init; }

	public StrippedPrecursorProp(string classId, string cloneClassId, string pathToModel, CollisionsMode collisionsMode, bool zUp = true, CellLevel cellLevel = (CellLevel)0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		string text = "Kallies_" + classId;
		PrefabInfo val = PrefabInfo.WithTechType(text, false, (Assembly)null);
		Info = (val).WithFileName("KallieʼsPropPack/Precursor/" + text);
		_cloneClassId = cloneClassId;
		_pathToModel = pathToModel;
		_collisionsMode = collisionsMode;
		_zUp = zUp;
		_cellLevel = cellLevel;
	}

	public void Register()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		CustomPrefab val = new CustomPrefab(Info);
		val.SetGameObject((Func<IOut<GameObject>, IEnumerator>)CreatePrefab);
		val.Register();
	}

	[IteratorStateMachine(typeof(_003CCreatePrefab_003Ed__16))]
	private IEnumerator CreatePrefab(IOut<GameObject> result)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CCreatePrefab_003Ed__16(0)
		{
			_003C_003E4__this = this,
			result = result
		};
	}
}
