using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using Object = UnityEngine.Object;
using VanillaExpandedLoreFriendly.Buildables;
using Random = UnityEngine.Random;

namespace VanillaExpandedLoreFriendly;

public static class VETurretMethods
{
	[CompilerGenerated]
	private sealed class _003CActivateAfterDelay_003Ed__2 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject gameObject;

		public WaitForSeconds delay;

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
		public _003CActivateAfterDelay_003Ed__2(int _003C_003E1__state)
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
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = delay;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if ((gameObject) != null)
				{
					gameObject.SetActive(true);
				}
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
	private sealed class _003CIPowerConsumption_003Ed__4 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TurretBase turret;

		private bool _003CconsumeEnergyEnabled_003E5__1;

		private PowerRelay _003CpowerRelay_003E5__2;

		private float _003CamountConsumed_003E5__3;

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
		public _003CIPowerConsumption_003Ed__4(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CpowerRelay_003E5__2 = null;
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
				_003CconsumeEnergyEnabled_003E5__1 = Vars.config.turretConsumesPower;
				if (_003CconsumeEnergyEnabled_003E5__1)
				{
					goto IL_00dc;
				}
				goto IL_00f0;
			case 1:
				_003C_003E1__state = -1;
				_003CpowerRelay_003E5__2 = null;
				goto IL_00dc;
			case 2:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_00dc:
				if ((turret) != null)
				{
					_003CpowerRelay_003E5__2 = turret.powerRelay;
					if (turret.constructable.constructed && (_003CpowerRelay_003E5__2) != null && (int)turret.powerStatus > 0)
					{
						PowerSystem.ConsumeEnergy((IPowerInterface)(object)_003CpowerRelay_003E5__2, Vars.config.turretConsumePowerAmount, out _003CamountConsumed_003E5__3);
					}
					_003C_003E2__current = turretPowerConsumptionDelay;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_00f0;
				IL_00f0:
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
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
	private sealed class _003CIRandomLook_003Ed__13 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TurretBase turret;

		private int _003C_randomLookDelaysLength_003E5__1;

		private Quaternion _003ClookRot_003E5__2;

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
		public _003CIRandomLook_003Ed__13(int _003C_003E1__state)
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
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_randomLookDelaysLength_003E5__1 = _randomLookDelays.Length;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if ((turret) != null)
			{
				_003ClookRot_003E5__2 = Quaternion.Euler(0f, (float)Random.Range(-360, 360), 0f);
				turret.rot_randomLookCore = _003ClookRot_003E5__2;
				_003C_003E2__current = _randomLookDelays[Random.Range(0, _003C_randomLookDelaysLength_003E5__1)];
				_003C_003E1__state = 1;
				return true;
			}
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

	[CompilerGenerated]
	private sealed class _003CIResetFireAnim_003Ed__11 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TurretBase turret;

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
		public _003CIResetFireAnim_003Ed__11(int _003C_003E1__state)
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
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = turret.waitForSec_resetFireAnimDelay;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if ((turret) != null)
				{
					turret.animator.SetBool(turret.anim_prop_turretFiring, false);
				}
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

	public static List<TurretBase> turrets = new List<TurretBase>();

	public static WaitForSeconds delay_torpedoRestore = new WaitForSeconds(1f);

	private static WaitForSeconds turretPowerConsumptionDelay = new WaitForSeconds(1f);

	private static WaitForSeconds[] _randomLookDelays = (WaitForSeconds[])(object)new WaitForSeconds[4]
	{
		new WaitForSeconds(3f),
		new WaitForSeconds(3.5f),
		new WaitForSeconds(4f),
		new WaitForSeconds(4.5f)
	};

	[IteratorStateMachine(typeof(_003CActivateAfterDelay_003Ed__2))]
	public static IEnumerator ActivateAfterDelay(GameObject gameObject, WaitForSeconds delay)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CActivateAfterDelay_003Ed__2(0)
		{
			gameObject = gameObject,
			delay = delay
		};
	}

	[IteratorStateMachine(typeof(_003CIPowerConsumption_003Ed__4))]
	public static IEnumerator IPowerConsumption(this TurretBase turret)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CIPowerConsumption_003Ed__4(0)
		{
			turret = turret
		};
	}

	public static void CreateBulletPool(string poolName, GameObject prefab, int size, float lifetime, float damage, float speed)
	{
		PoolDefs.CreatePool(poolName, prefab, size, lifetime, PoolObjectTakeAction.CREATE_NEW_IF_MAX_REACHED, typeof(PoolObjectBullet), OnBulletPoolObjectCreate, OnBulletPoolObjectTake, new object[2] { damage, speed });
	}

	public static void CreateBullet(GameObject gameObject, PoolObjectBullet poolObjectBullet, float damage, float speed)
	{
		TurretBullet turretBullet = gameObject.AddComponent<TurretBullet>();
		turretBullet.poolObject = poolObjectBullet;
		turretBullet.damage = damage;
		turretBullet.speed = speed;
	}

	public static void OnBulletPoolObjectCreate(PoolObject poolObjectBase, object[] _params)
	{
		PoolObjectBullet poolObjectBullet = poolObjectBase as PoolObjectBullet;
		CreateBullet(poolObjectBullet.gameObject, poolObjectBullet, (float)_params[0], (float)_params[1]);
	}

	public static void OnBulletPoolObjectTake(PoolObject poolObjectBase, object[] _params)
	{
		PoolObjectBullet poolObjectBullet = poolObjectBase as PoolObjectBullet;
		if (_params != null)
		{
			poolObjectBullet.Bullet.firedBy = (GameObject)_params[0];
		}
	}

	public static void RegisterTurret(GameObject prefab, string turretName, TurretBase turretComponent, float visionRadius)
	{
		Collider[] componentsInChildren = prefab.GetComponentsInChildren<Collider>();
		Collider[] array = componentsInChildren;
		foreach (Collider val in array)
		{
			GameObject gameObject = val.gameObject;
			if ((gameObject) != (prefab))
			{
				gameObject.layer = (LayerMask)(Vars.layerMask_ignoreRaycast);
			}
		}
		TargetingCore targetingCore = prefab.AddComponent<TargetingCore>();
		targetingCore.visionRadius = visionRadius;
		prefab.RegisterStorage(turretName, turretName, 3, 3, "", "");
	}

	public static void Fire(this TurretBase turret)
	{
		turret.Fire();
	}

	[IteratorStateMachine(typeof(_003CIResetFireAnim_003Ed__11))]
	public static IEnumerator IResetFireAnim(TurretBase turret)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CIResetFireAnim_003Ed__11(0)
		{
			turret = turret
		};
	}

	[IteratorStateMachine(typeof(_003CIRandomLook_003Ed__13))]
	public static IEnumerator IRandomLook(TurretBase turret)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CIRandomLook_003Ed__13(0)
		{
			turret = turret
		};
	}
}
