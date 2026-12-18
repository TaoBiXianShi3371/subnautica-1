using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Nautilus.Utility;
using UnityEngine;
using Object = UnityEngine.Object;
using Status = PowerSystem.Status;

namespace VanillaExpandedLoreFriendly.Buildables;

public class TurretBase : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CIFire_003Ed__45 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TurretBase _003C_003E4__this;

		private WaitUntil _003CwaitUntil_firing_003E5__1;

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
		public _003CIFire_003Ed__45(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CwaitUntil_firing_003E5__1 = null;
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
				_003C_003E2__current = (object)new WaitUntil((Func<bool>)(() => _003C_003E4__this._loaded));
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003CwaitUntil_firing_003E5__1 = new WaitUntil((Func<bool>)(() => _003C_003E4__this.firing));
				break;
			case 2:
				_003C_003E1__state = -1;
				if ((int)_003C_003E4__this.powerStatus == 2 && _003C_003E4__this.constructable.constructed)
				{
					_003C_003E4__this.Fire();
				}
				_003C_003E2__current = _003C_003E4__this.waitForSec_fireDelay;
				_003C_003E1__state = 3;
				return true;
			case 3:
				_003C_003E1__state = -1;
				break;
			}
			if ((_003C_003E4__this) != null)
			{
				_003C_003E2__current = _003CwaitUntil_firing_003E5__1;
				_003C_003E1__state = 2;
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
	private sealed class _003CIPowerUpdate_003Ed__46 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private float _nextBaseSearchTime;

		public TurretBase _003C_003E4__this;

		private WaitForSeconds _003Cdelay_003E5__1;

		private Status _003CbasePowerStatus_003E5__2;

		private Base[] _003Cbases_003E5__3;

		private Base[] _003C_003Es__4;

		private int _003C_003Es__5;

		private Base _003C_base_003E5__6;

		private Status _003CbasePowerStatus_003E5__7;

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
		public _003CIPowerUpdate_003Ed__46(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Cdelay_003E5__1 = null;
			_003Cbases_003E5__3 = null;
			_003C_003Es__4 = null;
			_003C_base_003E5__6 = null;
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
				_003C_003E2__current = (object)new WaitUntil((Func<bool>)(() => _003C_003E4__this._loaded));
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003Cdelay_003E5__1 = new WaitForSeconds(0.5f);
				break;
			case 2:
				_003C_003E1__state = -1;
				break;
			}
			if ((_003C_003E4__this) != null)
			{
				if (_003C_003E4__this.ammunitions.Count == 0 && _003C_003E4__this.storageRoot != null && _003C_003E4__this.storageRoot.childCount > 0)
				{
					_003C_003E4__this.UpdateContainer();
				}
				if ((_003C_003E4__this.powerRelay) != null)
				{
					_003CbasePowerStatus_003E5__2 = _003C_003E4__this.powerRelay.GetPowerStatus();
					if (_003C_003E4__this.powerStatus != _003CbasePowerStatus_003E5__2)
					{
						_003C_003E4__this.powerStatus = _003CbasePowerStatus_003E5__2;
					}
				}
				else if (Time.time >= _nextBaseSearchTime)
				{
					_nextBaseSearchTime = Time.time + 5f;
					_003Cbases_003E5__3 = Object.FindObjectsOfType<Base>();
					_003C_003Es__4 = _003Cbases_003E5__3;
					for (_003C_003Es__5 = 0; _003C_003Es__5 < _003C_003Es__4.Length; _003C_003Es__5++)
					{
						_003C_base_003E5__6 = _003C_003Es__4[_003C_003Es__5];
						if (_003C_base_003E5__6 != null && Vector3.Distance(_003C_base_003E5__6.transform.position, _003C_003E4__this.transform.position) <= Vars.config.turretPowerSearchRadius)
						{
							PowerRelay relay = _003C_base_003E5__6.GetComponent<PowerRelay>();
							if (relay != null)
							{
								_003C_003E4__this.powerRelay = relay;
								_003CbasePowerStatus_003E5__7 = relay.GetPowerStatus();
								if (_003C_003E4__this.powerStatus != _003CbasePowerStatus_003E5__7)
								{
									_003C_003E4__this.powerStatus = _003CbasePowerStatus_003E5__7;
								}
							}
							break;
						}
						_003C_base_003E5__6 = null;
					}
					_003C_003Es__4 = null;
					_003Cbases_003E5__3 = null;
				}
				_003C_003E2__current = _003Cdelay_003E5__1;
				_003C_003E1__state = 2;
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

	public GameObject[] rotators;

	public Vector3 aimPoint;

	public bool calculateAimPointAngle = true;

	public float rotateSpeed = 10f;

	public float rotateSpeedX = 5f;

	private Quaternion _cannon_clampUp = Quaternion.Euler(-90f, 0f, 0f);

	private Quaternion _cannon_clampDown = Quaternion.Euler(32.31f, 0f, 0f);

	private float _offset_angle;

	public Animator animator;

	public PoolObjectSpawnpoint[] fire_bullets;

	public ParticleSystem[] fire_fx_muzzles;

	public PoolObjectSpawnpoint[] fire_fxs;

	public int anim_prop_turretFiring;

	public WaitForSeconds delay_animFireReset = new WaitForSeconds(0.1f);

	public string fire_soundName;

	public FMODAsset fire_sound;

	public Constructable constructable;

	public TargetingCore targetingCore;

	public PowerRelay powerRelay;

	public Status powerStatus;

	public bool firing;

	public float fireDelay = 0.5f;

	public WaitForSeconds waitForSec_fireDelay;

	public WaitForSeconds waitForSec_resetFireAnimDelay;

	public float requiredAngleToFire = 10f;

	public GameObject aimObject;

	private Coroutine coroutineFire;

	public Coroutine coroutine_resetFireAnim;

	private Coroutine coroutine_powerUpdate;

	private Coroutine coroutine_powerConsumption;

	private Coroutine coroutine_randomLook;

	protected bool _deconstructed = false;

	private bool _loaded = false;

	public StorageContainer container;

	public Transform storageRoot;

	public List<Battery> ammunitions = new List<Battery>();

	public string ammunitionName;

	public Quaternion rot_randomLookCore;

	public virtual void Fire()
	{
		bool flag = false;
		if (!Vars.config.infiniteTurretAmmo)
		{
			foreach (Battery ammunition in ammunitions)
			{
				if ((ammunition) != null && ammunition.charge > 0f)
				{
					flag = true;
					ammunition.charge -= 1f;
					if (ammunition.charge <= 0f)
					{
						Object.Destroy(ammunition.gameObject);
					}
					break;
				}
			}
		}
		else
		{
			flag = true;
		}
		if (!flag)
		{
			return;
		}
		ParticleSystem[] array = fire_fx_muzzles;
		foreach (ParticleSystem val in array)
		{
			if ((val) != null)
			{
				val.Play();
			}
		}
		PoolObjectSpawnpoint[] array2 = fire_fxs;
		foreach (PoolObjectSpawnpoint poolObjectSpawnpoint in array2)
		{
			Transform transform = poolObjectSpawnpoint.spawnpoint.transform;
			poolObjectSpawnpoint.pool.TakeObjectFromPool(transform.position, transform.rotation, new object[1] { this.gameObject });
		}
		if ((animator) != null)
		{
			animator.SetBool(anim_prop_turretFiring, true);
			Coroutine val2 = coroutine_resetFireAnim;
			if (val2 != null)
			{
				this.StopCoroutine(val2);
				coroutine_resetFireAnim = null;
			}
			coroutine_resetFireAnim = this.StartCoroutine(VETurretMethods.IResetFireAnim(this));
		}
		FMODUWE.PlayOneShot(fire_sound, this.transform.position, Plugin.ingameConfig.turretFireVolume);
	}

	public virtual void OnEnable()
	{
		if ((constructable) == null)
		{
			constructable = this.GetComponent<Constructable>();
		}
		if (coroutineFire != null)
		{
			this.StopCoroutine(coroutineFire);
			coroutineFire = null;
		}
		coroutineFire = this.StartCoroutine(IFire());
		if (coroutine_powerUpdate != null)
		{
			this.StopCoroutine(coroutine_powerUpdate);
			coroutine_powerUpdate = null;
		}
		coroutine_powerUpdate = this.StartCoroutine(IPowerUpdate());
		targetingCore.StartTargetSearching();
		if (coroutine_powerConsumption != null)
		{
			this.StopCoroutine(coroutine_powerConsumption);
			coroutine_powerConsumption = null;
		}
		coroutine_powerConsumption = this.StartCoroutine(this.IPowerConsumption());
		if (coroutine_randomLook != null)
		{
			this.StopCoroutine(coroutine_randomLook);
			coroutine_randomLook = null;
		}
		coroutine_randomLook = this.StartCoroutine(VETurretMethods.IRandomLook(this));
		if ((container) == null)
		{
			container = this.GetComponent<StorageContainer>();
			storageRoot = container.storageRoot.transform;
		}
		UpdateContainer();
	}

	public virtual void OnDisable()
	{
		_deconstructed = ((!((constructable) != null) || !constructable.constructed) ? true : false);
	}

	public virtual void Awake()
	{
		animator = this.GetComponent<Animator>();
		targetingCore = this.GetComponent<TargetingCore>();
		VETurretMethods.turrets.RemoveAll((TurretBase x) => (x) == null);
		VETurretMethods.turrets.Add(this);
	}

	public virtual void Start()
	{
		powerRelay = this.GetComponentInParent<PowerRelay>();
		anim_prop_turretFiring = Animator.StringToHash("firing");
		container.container.onAddItem += new OnAddItem(Container_onAddItem);
		container.container.onRemoveItem += new OnRemoveItem(Container_onRemoveItem);
		fire_sound = AudioUtils.GetFmodAsset(fire_soundName, (string)null);
		waitForSec_fireDelay = new WaitForSeconds(fireDelay);
		Collider[] componentsInChildren = this.GetComponentsInChildren<Collider>();
		Collider[] array = componentsInChildren;
		foreach (Collider val in array)
		{
			val.gameObject.AddComponent<TurretColliderPart>();
		}
		_loaded = true;
	}

	protected void UpdateContainer(Pickupable removingItem = null)
	{
		if (ammunitions == null)
		{
			return;
		}
		ammunitions.Clear();
		foreach (Transform item in storageRoot)
		{
			Transform val = item;
			if (!((val) != null))
			{
				continue;
			}
			Pickupable component = val.GetComponent<Pickupable>();
			if (component == null || component == removingItem)
			{
				continue;
			}
			string text = component.GetTechType().ToString();
			if (text == ammunitionName)
			{
				Battery component2 = component.GetComponent<Battery>();
				if ((component2) != null)
				{
					ammunitions.Add(component2);
				}
			}
		}
	}

	private void Container_onAddItem(InventoryItem item)
	{
		UpdateContainer();
	}

	private void Container_onRemoveItem(InventoryItem item)
	{
		UpdateContainer(item.item);
	}

	[IteratorStateMachine(typeof(_003CIFire_003Ed__45))]
	private IEnumerator IFire()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CIFire_003Ed__45(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(_003CIPowerUpdate_003Ed__46))]
	private IEnumerator IPowerUpdate()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CIPowerUpdate_003Ed__46(0)
		{
			_003C_003E4__this = this
		};
	}

	private void CalculateAngle()
	{
		Transform transform = rotators[0].transform;
		Transform transform2 = rotators[1].transform;
		Vector3 position = transform.position;
		Vector3 position2 = transform2.position;
		position.y = position2.y;
		Vector3 val = aimPoint;
		val.y = position2.y;
		float num = Vector3.Distance(val, position);
		Vector3 val2 = position + transform.forward * Vector3.Distance(position, val);
		Quaternion rotation = transform2.rotation;
		Vector3 val3 = position2 + Quaternion.Euler(0f, rotation.eulerAngles.y, 0f) * Vector3.forward * Vector3.Distance(position2, val);
		float num2 = Vector3.Distance(position, val3);
		float num3 = Vector3.Distance(val2, val3);
		float num4 = Mathf.Asin(num3 / num2);
		_offset_angle = 57.29578f * num4;
	}

	public virtual void Rotate()
	{
		Transform transform = rotators[0].transform;
		Transform transform2 = rotators[1].transform;
		bool flag = constructable.constructed && (int)powerStatus > 0;
		LiveMixin target = targetingCore.Target;
		if (flag)
		{
			if ((target) != null)
			{
				if (calculateAimPointAngle)
				{
					CalculateAngle();
				}
				Quaternion val = Quaternion.LookRotation(aimPoint - transform.position, Vector3.up);
				float num = (float.IsNaN(_offset_angle) ? 0f : _offset_angle);
				transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(0f, val.eulerAngles.y - num, 0f), rotateSpeed * Time.deltaTime);
			}
			else
			{
				transform.rotation = Quaternion.RotateTowards(transform.rotation, rot_randomLookCore, rotateSpeed * Time.deltaTime);
			}
		}
		if (flag)
		{
			if ((target) != null)
			{
				Quaternion val2 = Quaternion.LookRotation(aimPoint - transform2.position, Vector3.up);
				Quaternion val3 = Quaternion.Euler(val2.eulerAngles.x, 0f, 0f);
				if (val3.SignedAngle(_cannon_clampUp) < 0f)
				{
					val3 = _cannon_clampUp;
				}
				else if (val3.SignedAngle(_cannon_clampDown) > 0f)
				{
					val3 = _cannon_clampDown;
				}
				transform2.localRotation = Quaternion.Lerp(transform2.localRotation, val3, rotateSpeedX * Time.deltaTime);
			}
			else
			{
				transform2.localRotation = Quaternion.Lerp(transform2.localRotation, Quaternion.Euler(-36.22f, 0f, 0f), rotateSpeedX * Time.deltaTime);
			}
		}
		else
		{
			transform2.localRotation = Quaternion.Lerp(transform2.localRotation, Quaternion.Euler(38.902f, 0f, 0f), 3f * Time.deltaTime);
		}
	}

	private void Update()
	{
		Rotate();
		UpdateAimPoint();
		TriggerFire();
	}

	private void TriggerFire()
	{
		LiveMixin target = targetingCore.Target;
		if ((target) != null)
		{
			Vector3 forward = aimObject.transform.forward;
			Vector3 val = target.transform.position - aimObject.transform.position;
			float num = Vector3.Angle(val, forward);
			if (num <= requiredAngleToFire)
			{
				if (!firing)
				{
					firing = true;
				}
			}
			else if (firing)
			{
				firing = false;
			}
		}
		else if (firing)
		{
			firing = false;
		}
	}

	private void UpdateAimPoint()
	{
		LiveMixin target = targetingCore.Target;
		if ((target) != null)
		{
			aimPoint = target.transform.position;
		}
	}
}
