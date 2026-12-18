using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using KallieʼsPropPack.PrefabLoading;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;

using MaterialType = Nautilus.Utility.MaterialUtils.MaterialType;

namespace KallieʼsPropPack.Prefabs.Kelp;

public class CaveRockFactory : IEpicPrefabFactory
{
	private class CaveRockModifier : MaterialModifier
	{
		public override void EditMaterial(Material material, Renderer renderer, int materialIndex, MaterialType materialType)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			material.color = Color.gray;
			material.SetColor("_SpecColor", Color.gray);
		}
	}

	[CompilerGenerated]
	private sealed class _003CBuildVariant_003Ed__0 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject prefab;

		public LoadedPrefabRegistrationData.Parameter[] parameters;

		public CaveRockFactory _003C_003E4__this;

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
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			if (_003C_003E1__state != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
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

	public MaterialModifier[] MaterialModifiers { get; } = (MaterialModifier[])(object)new MaterialModifier[1]
	{
		new CaveRockModifier()
	};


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
