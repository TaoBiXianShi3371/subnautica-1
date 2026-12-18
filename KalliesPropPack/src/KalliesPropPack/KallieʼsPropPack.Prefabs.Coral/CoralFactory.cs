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

using Object = UnityEngine.Object;

namespace KallieʼsPropPack.Prefabs.Coral;

public class CoralFactory : IEpicPrefabFactory
{
	private class CoralMaterialModifier : MaterialModifier
	{
		public override void EditMaterial(Material material, Renderer renderer, int materialIndex, MaterialType materialType)
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			string name = ((Object)((Component)renderer).gameObject).name;
			bool flag = name.StartsWith("Coral_3");
			bool flag2 = name.StartsWith("Coral_13") || name.StartsWith("Glowthorn_Group1");
			bool flag3 = name.StartsWith("Seaweed");
			if (flag || flag2 || flag3)
			{
				material.EnableKeyword("UWE_WAVING");
				material.SetVector(ObjectUp, (Vector4)Vector3.up);
			}
			if (flag2)
			{
				material.SetVector(Speed, (Vector4)new Vector2(0.18f, 0.1f));
				material.SetFloat(Falloff, 0.8f);
			}
			else if (flag)
			{
				material.SetVector(Speed, (Vector4)new Vector2(0.2f, 0.1f));
			}
			else if (flag3)
			{
				material.SetVector(ObjectUp, (Vector4)Vector3.up);
				material.SetFloat(Falloff, 0.7f);
			}
			if (name.StartsWith("Coral7_Group"))
			{
				material.SetFloat(GlowStrength, 0.3f);
				material.SetFloat(GlowStrengthNight, 0.3f);
			}
			if (name.StartsWith("Coral1_"))
			{
				material.SetFloat(GlowStrength, 0.05f);
				material.SetFloat(GlowStrengthNight, 0.05f);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003CBuildVariant_003Ed__5 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject prefab;

		public LoadedPrefabRegistrationData.Parameter[] parameters;

		public CoralFactory _003C_003E4__this;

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
		public _003CBuildVariant_003Ed__5(int _003C_003E1__state)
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

	private static readonly int ObjectUp = Shader.PropertyToID("_ObjectUp");

	private static readonly int Speed = Shader.PropertyToID("_Speed");

	private static readonly int Falloff = Shader.PropertyToID("_Fallof");

	private static readonly int GlowStrength = Shader.PropertyToID("_GlowStrength");

	private static readonly int GlowStrengthNight = Shader.PropertyToID("_GlowStrengthNight");

	public MaterialModifier[] MaterialModifiers { get; } = (MaterialModifier[])(object)new MaterialModifier[2]
	{
		new CoralMaterialModifier(),
		(MaterialModifier)new DoubleSidedModifier((MaterialType[])(object)new MaterialType[1] { (MaterialType)2 })
	};


	[IteratorStateMachine(typeof(_003CBuildVariant_003Ed__5))]
	public IEnumerator BuildVariant(GameObject prefab, LoadedPrefabRegistrationData.Parameter[] parameters)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CBuildVariant_003Ed__5(0)
		{
			_003C_003E4__this = this,
			prefab = prefab,
			parameters = parameters
		};
	}
}
