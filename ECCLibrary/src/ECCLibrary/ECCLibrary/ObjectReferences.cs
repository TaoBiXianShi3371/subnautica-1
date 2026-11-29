using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ECCLibrary;

internal static class ObjectReferences
{
	[CompilerGenerated]
	private sealed class _003CSetReferences_003Ed__8 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private TechType _003CcreatureReference_003E5__1;

		private CoroutineTask<GameObject> _003Ctask_003E5__2;

		private GameObject _003Cpeeper_003E5__3;

		private LiveMixinData _003Clm_003E5__4;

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
		public _003CSetReferences_003Ed__8(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Ctask_003E5__2 = null;
			_003Cpeeper_003E5__3 = null;
			_003Clm_003E5__4 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				StartedLoadingReferences = true;
				_003CcreatureReference_003E5__1 = (TechType)2504;
				_003Ctask_003E5__2 = CraftData.GetPrefabForTechTypeAsync(_003CcreatureReference_003E5__1, true);
				_003C_003E2__current = _003Ctask_003E5__2;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003Cpeeper_003E5__3 = _003Ctask_003E5__2.GetResult();
				_003Clm_003E5__4 = _003Cpeeper_003E5__3.GetComponent<LiveMixin>().data;
				genericCreatureHit = _003Clm_003E5__4.damageEffect;
				electrocutedEffect = _003Clm_003E5__4.electricalDamageEffect;
				respawnerPrefab = PrivateAccess.CreatureDeathRespawnerPrefab(_003Cpeeper_003E5__3.GetComponent<CreatureDeath>());
				Done = true;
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

	public static GameObject genericCreatureHit;

	public static GameObject electrocutedEffect;

	public static GameObject respawnerPrefab;

	public static bool Done { get; private set; }

	public static bool StartedLoadingReferences { get; private set; }

	[IteratorStateMachine(typeof(_003CSetReferences_003Ed__8))]
	public static IEnumerator SetReferences()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CSetReferences_003Ed__8(0);
	}
}
