using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using KallieʼsPropPack.MaterialModifiers;
using KallieʼsPropPack.MonoBehaviours;
using KallieʼsPropPack.PrefabLoading;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;

using MaterialType = Nautilus.Utility.MaterialUtils.MaterialType;

namespace KallieʼsPropPack.Prefabs.Ice;

public class IceFactory : IEpicPrefabFactory
{
	[CompilerGenerated]
	private sealed class _003CBuildVariant_003Ed__0 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject prefab;

		public LoadedPrefabRegistrationData.Parameter[] parameters;

		public IceFactory _003C_003E4__this;

		private Renderer _003Crenderer_003E5__1;

		private Material _003Cmaterial_003E5__2;

		private bool _003CisTransparent_003E5__3;

		private bool _003CisDark_003E5__4;

		private MaterialType _003CmaterialType_003E5__5;

		private IceMaterialModifier _003Cmodifier_003E5__6;

		private LoadedPrefabRegistrationData.Parameter[] _003C_003Es__7;

		private int _003C_003Es__8;

		private LoadedPrefabRegistrationData.Parameter _003Cparam_003E5__9;

		private Collider[] _003C_003Es__10;

		private int _003C_003Es__11;

		private Collider _003Ccollider_003E5__12;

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
		public _003CBuildVariant_003Ed__0(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Crenderer_003E5__1 = null;
			_003Cmaterial_003E5__2 = null;
			_003Cmodifier_003E5__6 = null;
			_003C_003Es__7 = null;
			_003Cparam_003E5__9 = null;
			_003C_003Es__10 = null;
			_003Ccollider_003E5__12 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			if (_003C_003E1__state != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
			_003Crenderer_003E5__1 = prefab.GetComponentInChildren<Renderer>();
			_003Cmaterial_003E5__2 = _003Crenderer_003E5__1.material;
			_003CisTransparent_003E5__3 = false;
			_003CisDark_003E5__4 = false;
			_003C_003Es__7 = parameters;
			for (_003C_003Es__8 = 0; _003C_003Es__8 < _003C_003Es__7.Length; _003C_003Es__8++)
			{
				_003Cparam_003E5__9 = _003C_003Es__7[_003C_003Es__8];
				if (_003Cparam_003E5__9.parameterName.Equals("Transparent"))
				{
					_003CisTransparent_003E5__3 = _003Cparam_003E5__9.parameterValue.Equals("true", StringComparison.OrdinalIgnoreCase);
				}
				if (_003Cparam_003E5__9.parameterName.Equals("Dark"))
				{
					_003CisDark_003E5__4 = _003Cparam_003E5__9.parameterValue.Equals("true", StringComparison.OrdinalIgnoreCase);
				}
				_003Cparam_003E5__9 = null;
			}
			_003C_003Es__7 = null;
			_003CmaterialType_003E5__5 = (MaterialType)(_003CisTransparent_003E5__3 ? 1 : 0);
			MaterialUtils.ApplyUBERShader(_003Cmaterial_003E5__2, 4f, 50f, 0.2f, _003CmaterialType_003E5__5);
			_003Cmodifier_003E5__6 = new IceMaterialModifier(_003CisDark_003E5__4);
			((MaterialModifier)_003Cmodifier_003E5__6).EditMaterial(_003Cmaterial_003E5__2, _003Crenderer_003E5__1, 0, _003CmaterialType_003E5__5);
			_003C_003Es__10 = prefab.GetComponentsInChildren<Collider>();
			for (_003C_003Es__11 = 0; _003C_003Es__11 < _003C_003Es__10.Length; _003C_003Es__11++)
			{
				_003Ccollider_003E5__12 = _003C_003Es__10[_003C_003Es__11];
				((Component)_003Ccollider_003E5__12).gameObject.layer = LayerID.TerrainCollider;
				_003Ccollider_003E5__12 = null;
			}
			_003C_003Es__10 = null;
			prefab.AddComponent<DestroyIfIdMatches>().ids = new string[3] { "f5cb0a00-ed94-4201-a06f-bbeb8f04527b", "051d61a5-c84b-4533-b067-f2c71718b60d", "dc83cb6f-adbb-49b0-b949-20f6e80e3011" };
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

	public MaterialModifier[] MaterialModifiers => null;

	[IteratorStateMachine(typeof(_003CBuildVariant_003Ed__0))]
	public IEnumerator BuildVariant(GameObject prefab, LoadedPrefabRegistrationData.Parameter[] parameters)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CBuildVariant_003Ed__0(0)
		{
			_003C_003E4__this = this,
			prefab = prefab,
			parameters = parameters
		};
	}
}
