using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BelowZeroCreatures;

internal static class CreatureDependencyUtils
{
	[CompilerGenerated]
	private sealed class _003CGetBloodParticlePrefab_003Ed__3 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IOut<GameObject> result;

		private CoroutineTask<GameObject> _003Crequest_003E5__1;

		private GameObject _003Cpeeper_003E5__2;

		private LiveMixin _003CliveMixin_003E5__3;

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
		public _003CGetBloodParticlePrefab_003Ed__3(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Crequest_003E5__1 = null;
			_003Cpeeper_003E5__2 = null;
			_003CliveMixin_003E5__3 = null;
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
				if ((Object)(object)_bloodParticlePrefab != (Object)null)
				{
					result.Set(_bloodParticlePrefab);
					return false;
				}
				_003Crequest_003E5__1 = CraftData.GetPrefabForTechTypeAsync(TechType.Peeper, true);
				_003C_003E2__current = _003Crequest_003E5__1;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003Cpeeper_003E5__2 = _003Crequest_003E5__1.GetResult();
				if ((Object)(object)_003Cpeeper_003E5__2 == (Object)null)
				{
					Plugin.Logger.LogError((object)"Peeper prefab not found");
					return false;
				}
				_003CliveMixin_003E5__3 = _003Cpeeper_003E5__2.GetComponent<LiveMixin>();
				if ((Object)(object)_003CliveMixin_003E5__3 == (Object)null || (Object)(object)_003CliveMixin_003E5__3.data == (Object)null)
				{
					Plugin.Logger.LogError((object)$"No valid LiveMixin data found on {_003Cpeeper_003E5__2}");
					return false;
				}
				_bloodParticlePrefab = _003CliveMixin_003E5__3.data.damageEffect;
				result.Set(_bloodParticlePrefab);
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
	private sealed class _003CGetCreatureRespawnerPrefab_003Ed__2 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IOut<GameObject> result;

		private CoroutineTask<GameObject> _003Crequest_003E5__1;

		private GameObject _003Cpeeper_003E5__2;

		private CreatureDeath _003Cdeath_003E5__3;

		private GameObject _003Crespawner_003E5__4;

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
		public _003CGetCreatureRespawnerPrefab_003Ed__2(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Crequest_003E5__1 = null;
			_003Cpeeper_003E5__2 = null;
			_003Cdeath_003E5__3 = null;
			_003Crespawner_003E5__4 = null;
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
				if ((Object)(object)_creatureRespawnerPrefab != (Object)null)
				{
					result.Set(_creatureRespawnerPrefab);
					return false;
				}
				_003Crequest_003E5__1 = CraftData.GetPrefabForTechTypeAsync(TechType.Peeper, true);
				_003C_003E2__current = _003Crequest_003E5__1;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003Cpeeper_003E5__2 = _003Crequest_003E5__1.GetResult();
				if ((Object)(object)_003Cpeeper_003E5__2 == (Object)null)
				{
					Plugin.Logger.LogError((object)"Peeper prefab not found");
					return false;
				}
				if (!_003Cpeeper_003E5__2.TryGetComponent<CreatureDeath>(out _003Cdeath_003E5__3))
				{
					Plugin.Logger.LogError((object)"CreatureDeath component not found on Peeper - this is unusual");
					return false;
				}
				_003Crespawner_003E5__4 = GameAccess.GetRespawnerPrefab(_003Cdeath_003E5__3);
				if ((Object)(object)_003Crespawner_003E5__4 == (Object)null)
				{
					Plugin.Logger.LogError((object)$"No valid creature respawner prefab found on {_003Cdeath_003E5__3}");
					return false;
				}
				_creatureRespawnerPrefab = _003Crespawner_003E5__4;
				result.Set(_003Crespawner_003E5__4);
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

	private static GameObject _creatureRespawnerPrefab;

	private static GameObject _bloodParticlePrefab;

	[IteratorStateMachine(typeof(_003CGetCreatureRespawnerPrefab_003Ed__2))]
	public static IEnumerator GetCreatureRespawnerPrefab(IOut<GameObject> result)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CGetCreatureRespawnerPrefab_003Ed__2(0)
		{
			result = result
		};
	}

	[IteratorStateMachine(typeof(_003CGetBloodParticlePrefab_003Ed__3))]
	public static IEnumerator GetBloodParticlePrefab(IOut<GameObject> result)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CGetBloodParticlePrefab_003Ed__3(0)
		{
			result = result
		};
	}
}
