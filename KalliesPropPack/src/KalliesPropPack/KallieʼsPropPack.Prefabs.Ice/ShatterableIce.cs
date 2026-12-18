using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using KallieʼsPropPack.MaterialModifiers;
using KallieʼsPropPack.MonoBehaviours.Ice;
using Nautilus.Assets;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;

using CellLevel = LargeWorldEntity.CellLevel;
using MaterialType = Nautilus.Utility.MaterialUtils.MaterialType;

using Object = UnityEngine.Object;

namespace KallieʼsPropPack.Prefabs.Ice;

public class ShatterableIce
{
	[CompilerGenerated]
	private sealed class _003CGetGameObject_003Ed__8 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IOut<GameObject> result;

		public ShatterableIce _003C_003E4__this;

		private GameObject _003Cprefab_003E5__1;

		private Transform _003CsolidParent_003E5__2;

		private Transform _003CshatteredParent_003E5__3;

		private ShatterableIceBehaviour _003Cbehaviour_003E5__4;

		private MeshRenderer[] _003C_003Es__5;

		private int _003C_003Es__6;

		private MeshRenderer _003CmeshRenderer_003E5__7;

		private Material _003Cmaterial_003E5__8;

		private MaterialType _003CmaterialType_003E5__9;

		private IceMaterialModifier _003Cmodifier_003E5__10;

		private Rigidbody[] _003C_003Es__11;

		private int _003C_003Es__12;

		private Rigidbody _003Crb_003E5__13;

		private WorldForces _003Cwf_003E5__14;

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
		public _003CGetGameObject_003Ed__8(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Cprefab_003E5__1 = null;
			_003CsolidParent_003E5__2 = null;
			_003CshatteredParent_003E5__3 = null;
			_003Cbehaviour_003E5__4 = null;
			_003C_003Es__5 = null;
			_003CmeshRenderer_003E5__7 = null;
			_003Cmaterial_003E5__8 = null;
			_003Cmodifier_003E5__10 = null;
			_003C_003Es__11 = null;
			_003Crb_003E5__13 = null;
			_003Cwf_003E5__14 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			if (_003C_003E1__state != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
			_003Cprefab_003E5__1 = Object.Instantiate<GameObject>(Plugin.Bundle.LoadAsset<GameObject>(_003C_003E4__this.PrefabName));
			_003Cprefab_003E5__1.SetActive(false);
			GameObject obj = _003Cprefab_003E5__1;
			PrefabInfo info = _003C_003E4__this.Info;
			string classID = (info).ClassID;
			info = _003C_003E4__this.Info;
			PrefabUtils.AddBasicComponents(obj, classID, (info).TechType, (CellLevel)1);
			_003CsolidParent_003E5__2 = _003Cprefab_003E5__1.transform.Find("Solid");
			_003CshatteredParent_003E5__3 = _003Cprefab_003E5__1.transform.Find("Shattered");
			_003C_003Es__5 = _003Cprefab_003E5__1.GetComponentsInChildren<MeshRenderer>(true);
			for (_003C_003Es__6 = 0; _003C_003Es__6 < _003C_003Es__5.Length; _003C_003Es__6++)
			{
				_003CmeshRenderer_003E5__7 = _003C_003Es__5[_003C_003Es__6];
				_003Cmaterial_003E5__8 = ((Renderer)_003CmeshRenderer_003E5__7).material;
				_003CmaterialType_003E5__9 = (MaterialType)(((Object)(object)((Component)_003CmeshRenderer_003E5__7).transform.parent == (Object)(object)_003CshatteredParent_003E5__3) ? 1 : 0);
				MaterialUtils.ApplyUBERShader(_003Cmaterial_003E5__8, 4f, 50f, 0.2f, _003CmaterialType_003E5__9);
				_003Cmodifier_003E5__10 = new IceMaterialModifier(dark: false);
				((MaterialModifier)_003Cmodifier_003E5__10).EditMaterial(_003Cmaterial_003E5__8, (Renderer)(object)_003CmeshRenderer_003E5__7, 0, _003CmaterialType_003E5__9);
				_003Cmaterial_003E5__8 = null;
				_003Cmodifier_003E5__10 = null;
				_003CmeshRenderer_003E5__7 = null;
			}
			_003C_003Es__5 = null;
			_003C_003Es__11 = ((Component)_003CshatteredParent_003E5__3).GetComponentsInChildren<Rigidbody>();
			for (_003C_003Es__12 = 0; _003C_003Es__12 < _003C_003Es__11.Length; _003C_003Es__12++)
			{
				_003Crb_003E5__13 = _003C_003Es__11[_003C_003Es__12];
				_003Cwf_003E5__14 = ((Component)_003Crb_003E5__13).gameObject.AddComponent<WorldForces>();
				_003Cwf_003E5__14.useRigidbody = _003Crb_003E5__13;
				_003Cwf_003E5__14.underwaterGravity = 0.5f;
				_003Cwf_003E5__14 = null;
				_003Crb_003E5__13 = null;
			}
			_003C_003Es__11 = null;
			_003Cbehaviour_003E5__4 = _003Cprefab_003E5__1.AddComponent<ShatterableIceBehaviour>();
			_003Cbehaviour_003E5__4.normalVersion = ((Component)_003CsolidParent_003E5__2).gameObject;
			_003Cbehaviour_003E5__4.shatteredVersion = ((Component)_003CshatteredParent_003E5__3).gameObject;
			result.Set(_003Cprefab_003E5__1);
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

	private PrefabInfo Info { get; }

	private string PrefabName { get; }

	public ShatterableIce(string id, string prefabName)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		PrefabInfo val = PrefabInfo.WithTechType("Kallies_" + id, false, (Assembly)null);
		Info = (val).WithFileName("KallieʼsPropPack/Ice/" + id);
		PrefabName = prefabName;
	}

	public void Register()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		CustomPrefab val = new CustomPrefab(Info);
		val.SetGameObject((Func<IOut<GameObject>, IEnumerator>)GetGameObject);
		val.Register();
	}

	[IteratorStateMachine(typeof(_003CGetGameObject_003Ed__8))]
	private IEnumerator GetGameObject(IOut<GameObject> result)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CGetGameObject_003Ed__8(0)
		{
			_003C_003E4__this = this,
			result = result
		};
	}
}
