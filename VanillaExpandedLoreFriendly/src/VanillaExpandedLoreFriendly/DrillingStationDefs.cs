using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using FMOD.Studio;
using UnityEngine;
using Object = UnityEngine.Object;
using VanillaExpandedLoreFriendly.Buildables;
using Status = PowerSystem.Status;
using Random = UnityEngine.Random;
using ResourceType = Drillable.ResourceType;

namespace VanillaExpandedLoreFriendly;

public static class DrillingStationDefs
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public DrillingStation _drillingStation;

		public Player player;

		public float squaredRange;

		internal bool _003CISoundEmitter_003Eb__0()
		{
			int result;
			if (_drillingStation._lastIsPowered && (player) != null)
			{
				Vector3 val = _drillingStation.transform.position - player.transform.position;
				result = ((val.sqrMagnitude <= squaredRange) ? 1 : 0);
			}
			else
			{
				result = 0;
			}
			return (byte)result != 0;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public DrillingStation drillingStation;

		public Vector3 stationPos;

		public Func<Base, float> _003C_003E9__1;

		internal bool _003C_ILoadStation_003Eb__0()
		{
			return drillingStation.GetComponent<PrefabIdentifier>() != null && ((UniqueIdentifier)drillingStation.GetComponent<PrefabIdentifier>()).Id != "";
		}

		internal float _003C_ILoadStation_003Eb__1(Base x)
		{
			Vector3 val = stationPos - x.transform.position;
			return val.sqrMagnitude;
		}
	}

	[CompilerGenerated]
	private sealed class _003CIDrillStation_003Ed__12 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DrillingStation drillingStation;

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
		public _003CIDrillStation_003Ed__12(int _003C_003E1__state)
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
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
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
	private sealed class _003CISoundEmitter_003Ed__5 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DrillingStation _drillingStation;

		private _003C_003Ec__DisplayClass5_0 _003C_003E8__1;

		private Vector3 _003CstationPos_003E5__2;

		private WaitUntil _003CwaitUntil_lastPowered_003E5__3;

		private WaitForSeconds _003Cdelay_003E5__4;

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
		public _003CISoundEmitter_003Ed__5(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003E8__1 = null;
			_003CwaitUntil_lastPowered_003E5__3 = null;
			_003Cdelay_003E5__4 = null;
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
				_003C_003E8__1 = new _003C_003Ec__DisplayClass5_0();
				_003C_003E8__1._drillingStation = _drillingStation;
				_003C_003E8__1.player = Player.main;
				_003CstationPos_003E5__2 = _003C_003E8__1._drillingStation.transform.position;
				_003C_003E8__1.squaredRange = 1225f;
				_003CwaitUntil_lastPowered_003E5__3 = new WaitUntil((Func<bool>)delegate
				{
					int result;
					if (_003C_003E8__1._drillingStation._lastIsPowered && (_003C_003E8__1.player) != null)
					{
						Vector3 val = _003C_003E8__1._drillingStation.transform.position - _003C_003E8__1.player.transform.position;
						result = ((val.sqrMagnitude <= _003C_003E8__1.squaredRange) ? 1 : 0);
					}
					else
					{
						result = 0;
					}
					return (byte)result != 0;
				});
				_003Cdelay_003E5__4 = new WaitForSeconds(7.5f);
				break;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E8__1._drillingStation.soundEmitter.Stop((STOP_MODE)0);
				_003C_003E8__1._drillingStation.soundEmitter.Play();
				_003C_003E2__current = _003Cdelay_003E5__4;
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				break;
			}
			if ((_003C_003E8__1._drillingStation) != null)
			{
				_003C_003E2__current = _003CwaitUntil_lastPowered_003E5__3;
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
	private sealed class _003C_ILoadStation_003Ed__7 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private float _nextBaseSearchTime;

		public DrillingStation drillingStation;

		private _003C_003Ec__DisplayClass7_0 _003C_003E8__1;

		private WaitUntil _003CwaitUntil_003E5__2;

		private string _003Cuid_003E5__3;

		private string _003CresourceDepositUID_003E5__4;

		private Constructable _003Cconstructable_003E5__5;

		private StorageContainer _003CstorageContainer_003E5__6;

		private int _003CinventorySize_003E5__7;

		private Transform _003Ct_storageRoot_003E5__8;

		private VEResourceDeposit _003CresourceDeposit_003E5__9;

		private bool _003CisPowered_003E5__10;

		private PowerRelay _003CpowerRelay_003E5__11;

		private Status _003CcurrentPowerStatus_003E5__12;

		private Base[] _003Cbases_003E5__13;

		private IOrderedEnumerable<Base> _003CbasesByNearest_003E5__14;

		private IEnumerator<Base> _003C_003Es__15;

		private Base _003C_base_003E5__16;

		private PowerRelay _003C_basePowerRelay_003E5__17;

			private Status _003CpowerStatus_003E5__19;

		private VEResourceDeposit _003CcurrentDeposit_003E5__20;

		private Pickupable _003CnewItem_003E5__21;

		private float _003CpowerConsumeAmount_003E5__22;

		private float _003CamountConsumed_003E5__23;

		private Animator _003Canimator_003E5__24;

		private ParticleSystem _003Cfx1_003E5__25;

		private List<DisplayOreDrillingStation>.Enumerator _003C_003Es__26;

		private DisplayOreDrillingStation _003C_displayOre_003E5__27;

		private List<DisplayOreDrillingStation>.Enumerator _003C_003Es__28;

		private DisplayOreDrillingStation _003C_displayOre_003E5__29;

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
		public _003C_ILoadStation_003Ed__7(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003E8__1 = null;
			_003CwaitUntil_003E5__2 = null;
			_003Cuid_003E5__3 = null;
			_003CresourceDepositUID_003E5__4 = null;
			_003Cconstructable_003E5__5 = null;
			_003CstorageContainer_003E5__6 = null;
			_003Ct_storageRoot_003E5__8 = null;
			_003CresourceDeposit_003E5__9 = null;
			_003CpowerRelay_003E5__11 = null;
			_003Cbases_003E5__13 = null;
			_003CbasesByNearest_003E5__14 = null;
			_003C_003Es__15 = null;
			_003C_base_003E5__16 = null;
			_003C_basePowerRelay_003E5__17 = null;
			_003CcurrentDeposit_003E5__20 = null;
			_003CnewItem_003E5__21 = null;
			_003Canimator_003E5__24 = null;
			_003Cfx1_003E5__25 = null;
			_003C_003Es__26 = default(List<DisplayOreDrillingStation>.Enumerator);
			_003C_displayOre_003E5__27 = null;
			_003C_003Es__28 = default(List<DisplayOreDrillingStation>.Enumerator);
			_003C_displayOre_003E5__29 = null;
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
				_003C_003E8__1 = new _003C_003Ec__DisplayClass7_0();
				_003C_003E8__1.drillingStation = drillingStation;
				_003CwaitUntil_003E5__2 = new WaitUntil((Func<bool>)(() => _003C_003E8__1.drillingStation.GetComponent<PrefabIdentifier>() != null && ((UniqueIdentifier)_003C_003E8__1.drillingStation.GetComponent<PrefabIdentifier>()).Id != ""));
				_003C_003E2__current = _003CwaitUntil_003E5__2;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003Cuid_003E5__3 = ((UniqueIdentifier)_003C_003E8__1.drillingStation.GetComponent<PrefabIdentifier>()).Id;
				if (VESaveData.Get.savedVars.drillingStations.TryGetValue(_003Cuid_003E5__3, out _003CresourceDepositUID_003E5__4))
				{
					if (VESaveData.Get.savedVars.resourceDeposits.TryGetValue(_003CresourceDepositUID_003E5__4, out _003CresourceDeposit_003E5__9))
					{
						_003C_003E8__1.drillingStation.resourceDeposit = _003CresourceDeposit_003E5__9;
					}
					else
					{
						FindResourceDeposit(_003C_003E8__1.drillingStation);
					}
					_003CresourceDeposit_003E5__9 = null;
				}
				else
				{
					FindResourceDeposit(_003C_003E8__1.drillingStation);
				}
				_003C_003E8__1.drillingStation.PlaySoundEmitter();
				_003C_003E8__1.drillingStation._loaded = true;
				_003Cconstructable_003E5__5 = _003C_003E8__1.drillingStation.constructable;
				_003CstorageContainer_003E5__6 = _003C_003E8__1.drillingStation.storageContainer;
				_003CinventorySize_003E5__7 = _003CstorageContainer_003E5__6.width * _003CstorageContainer_003E5__6.height;
				_003Ct_storageRoot_003E5__8 = _003C_003E8__1.drillingStation.t_storageRoot;
				_003C_003E8__1.stationPos = _003C_003E8__1.drillingStation.transform.position;
				break;
			case 2:
				_003C_003E1__state = -1;
				_003CpowerRelay_003E5__11 = null;
				break;
			}
			if ((_003C_003E8__1.drillingStation) != null)
			{
				_003CisPowered_003E5__10 = false;
				_003CpowerRelay_003E5__11 = _003C_003E8__1.drillingStation.powerRelay;
				if ((_003CpowerRelay_003E5__11) != null)
				{
					_003CcurrentPowerStatus_003E5__12 = _003CpowerRelay_003E5__11.GetPowerStatus();
					if (_003CcurrentPowerStatus_003E5__12 != _003C_003E8__1.drillingStation.powerStatus)
					{
						_003C_003E8__1.drillingStation.powerStatus = _003CcurrentPowerStatus_003E5__12;
					}
				}
				else
				{
					if ((int)_003C_003E8__1.drillingStation.powerStatus > 0)
					{
						_003C_003E8__1.drillingStation.powerStatus = (Status)0;
					}
					if (Time.time >= _nextBaseSearchTime)
					{
						_nextBaseSearchTime = Time.time + 5f;
						_003Cbases_003E5__13 = Object.FindObjectsOfType<Base>();
						if (_003Cbases_003E5__13.Length != 0)
						{
							_003CbasesByNearest_003E5__14 = _003Cbases_003E5__13.OrderBy(delegate(Base x)
							{
								Vector3 val = _003C_003E8__1.stationPos - x.transform.position;
								return val.sqrMagnitude;
							});
							_003C_003Es__15 = _003CbasesByNearest_003E5__14.GetEnumerator();
							try
							{
								while (_003C_003Es__15.MoveNext())
								{
									_003C_base_003E5__16 = _003C_003Es__15.Current;
									if ((_003C_base_003E5__16) != null && Vector3.Distance(_003C_base_003E5__16.transform.position, _003C_003E8__1.stationPos) <= Vars.config.drillStationPowerSearchRadius)
									{
										_003C_basePowerRelay_003E5__17 = _003C_base_003E5__16.GetComponent<PowerRelay>();
										if ((_003C_basePowerRelay_003E5__17) != null)
										{
											_003C_003E8__1.drillingStation.powerRelay = _003C_basePowerRelay_003E5__17;
											_003C_003E8__1.drillingStation.powerStatus = _003C_basePowerRelay_003E5__17.GetPowerStatus();
											_003CpowerRelay_003E5__11 = _003C_basePowerRelay_003E5__17;
										}
										break;
									}
									_003C_base_003E5__16 = null;
								}
							}
							finally
							{
								if (_003C_003Es__15 != null)
								{
									_003C_003Es__15.Dispose();
								}
							}
							_003C_003Es__15 = null;
							_003CbasesByNearest_003E5__14 = null;
						}
						_003Cbases_003E5__13 = null;
					}
				}
				if (_003Cconstructable_003E5__5.constructed)
				{
					_003CpowerStatus_003E5__19 = _003C_003E8__1.drillingStation.powerStatus;
					if ((int)_003CpowerStatus_003E5__19 > 0)
					{
						_003CcurrentDeposit_003E5__20 = _003C_003E8__1.drillingStation.resourceDeposit;
						if (_003CcurrentDeposit_003E5__20 != null && _003CcurrentDeposit_003E5__20.units > 0)
						{
							if (Time.time >= _003C_003E8__1.drillingStation.itemDropTime)
							{
								if (_003Ct_storageRoot_003E5__8.childCount < _003CinventorySize_003E5__7)
								{
									_003CnewItem_003E5__21 = Object.Instantiate<GameObject>(Registries.resource_prefabs[_003CcurrentDeposit_003E5__20.resources[_003C_003E8__1.drillingStation.itemDropIndex]]).GetComponent<Pickupable>();
									_003CnewItem_003E5__21.gameObject.SetActive(false);
									_003CnewItem_003E5__21.transform.SetParent(_003C_003E8__1.drillingStation.t_storageRoot);
									_003CstorageContainer_003E5__6.container.AddItem(_003CnewItem_003E5__21);
									_003CcurrentDeposit_003E5__20.units--;
									_003CnewItem_003E5__21 = null;
								}
								SelectRandomDropItem(_003C_003E8__1.drillingStation);
							}
							_003CisPowered_003E5__10 = true;
							if (Vars.config.drillStationConsumesPower && (_003CpowerRelay_003E5__11) != null)
							{
								_003CpowerConsumeAmount_003E5__22 = Vars.config.drillStationConsumePowerAmount;
								PowerSystem.ConsumeEnergy((IPowerInterface)(object)_003CpowerRelay_003E5__11, _003CpowerConsumeAmount_003E5__22, out _003CamountConsumed_003E5__23);
							}
						}
						else
						{
							FindResourceDeposit(_003C_003E8__1.drillingStation);
						}
						_003CcurrentDeposit_003E5__20 = null;
					}
				}
				if (_003C_003E8__1.drillingStation._lastIsPowered != _003CisPowered_003E5__10)
				{
					_003C_003E8__1.drillingStation._lastIsPowered = _003CisPowered_003E5__10;
					_003Canimator_003E5__24 = _003C_003E8__1.drillingStation.animator;
					_003Cfx1_003E5__25 = _003C_003E8__1.drillingStation.fx1;
					if (_003CisPowered_003E5__10)
					{
						_003Canimator_003E5__24.SetBool("powered", true);
						_003C_003Es__26 = _003C_003E8__1.drillingStation.displayOres.GetEnumerator();
						try
						{
							while (_003C_003Es__26.MoveNext())
							{
								_003C_displayOre_003E5__27 = _003C_003Es__26.Current;
								_003C_displayOre_003E5__27.shake = true;
								_003C_displayOre_003E5__27 = null;
							}
						}
						finally
						{
							_003C_003Es__26.Dispose();
						}
						_003C_003Es__26 = default(List<DisplayOreDrillingStation>.Enumerator);
						_003Cfx1_003E5__25.Play();
					}
					else
					{
						_003Canimator_003E5__24.SetBool("powered", false);
						_003C_003Es__28 = _003C_003E8__1.drillingStation.displayOres.GetEnumerator();
						try
						{
							while (_003C_003Es__28.MoveNext())
							{
								_003C_displayOre_003E5__29 = _003C_003Es__28.Current;
								_003C_displayOre_003E5__29.shake = false;
								_003C_displayOre_003E5__29 = null;
							}
						}
						finally
						{
							_003C_003Es__28.Dispose();
						}
						_003C_003Es__28 = default(List<DisplayOreDrillingStation>.Enumerator);
						_003C_003E8__1.drillingStation.soundEmitter.Stop((STOP_MODE)0);
						_003Cfx1_003E5__25.Stop();
					}
					_003Canimator_003E5__24 = null;
					_003Cfx1_003E5__25 = null;
				}
				_003C_003E2__current = _updateDelay;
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

	public static List<DrillingStation> drillingStations = new List<DrillingStation>();

	public static float resource_searchRadius = 7.2167f;

	private static WaitForSeconds _updateDelay = new WaitForSeconds(1f);

	public static void UpdateDisplayOres(this DrillingStation drillingStation, bool destroyOnly = false)
	{
		foreach (DisplayOreDrillingStation displayOre in drillingStation.displayOres)
		{
			if ((displayOre) != null)
			{
				Object.Destroy(displayOre.gameObject);
			}
		}
		drillingStation.displayOres.Clear();
		if (destroyOnly || drillingStation.resourceDeposit == null)
		{
			return;
		}
		TechType val = drillingStation.resourceDeposit.resources[0];
		if (!Registries.resourceDrillable_prefabs.TryGetValue(val, out var value))
		{
			return;
		}
		GameObject val2 = Object.Instantiate<GameObject>(value);
		val2.gameObject.SetActive(false);
		Transform transform = (val2.transform.GetComponentInChildren<MeshRenderer>()).transform;
		Vector3 val3 = Vector3.zero;
		BoxCollider component = transform.GetComponent<BoxCollider>();
		if ((component) != null)
		{
			val3 = component.center;
		}
		else
		{
			SphereCollider component2 = transform.GetComponent<SphereCollider>();
			if ((component2) != null)
			{
				val3 = component2.center;
			}
		}
		GameObject val4 = new GameObject("oreHolder");
		val4.transform.position = transform.TransformPoint(val3);
		transform.transform.SetParent(val4.transform);
		Object.Destroy((val2));
		Transform transform2 = drillingStation.transform;
		Transform[] sps_displayOre = drillingStation.sps_displayOre;
		foreach (Transform val5 in sps_displayOre)
		{
			GameObject val6 = Object.Instantiate<GameObject>(val4);
			Vector3 position = val5.transform.position;
			float num = Random.Range(1, 3);
			if ((int)val == 8)
			{
				num = 1f;
			}
			val6.transform.localScale = new Vector3(num, num, num);
			val6.transform.rotation = Quaternion.Euler((float)Random.Range(-360, 360), (float)Random.Range(-360, 360), (float)Random.Range(-360, 360));
			val6.transform.position = position;
			val6.transform.SetParent(transform2);
			val6.gameObject.SetActive(true);
			DisplayOreDrillingStation displayOreDrillingStation = val6.AddComponent<DisplayOreDrillingStation>();
			displayOreDrillingStation.originalPos = val6.transform.localPosition;
			drillingStation.displayOres.Add(displayOreDrillingStation);
		}
		Object.Destroy(val4);
	}

	public static void PlaySoundEmitter(this DrillingStation drillingStation)
	{
		Coroutine coroutine_soundEmitter = drillingStation.coroutine_soundEmitter;
		if (coroutine_soundEmitter != null)
		{
			drillingStation.StopCoroutine(coroutine_soundEmitter);
			drillingStation.coroutine_soundEmitter = null;
		}
		drillingStation.coroutine_soundEmitter = drillingStation.StartCoroutine(ISoundEmitter(drillingStation));
	}

	[IteratorStateMachine(typeof(_003CISoundEmitter_003Ed__5))]
	private static IEnumerator ISoundEmitter(DrillingStation _drillingStation)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CISoundEmitter_003Ed__5(0)
		{
			_drillingStation = _drillingStation
		};
	}

	public static void LoadStation(this DrillingStation drillingStation)
	{
		drillingStation.StartCoroutine(_ILoadStation(drillingStation));
	}

	[IteratorStateMachine(typeof(_003C_ILoadStation_003Ed__7))]
	private static IEnumerator _ILoadStation(DrillingStation drillingStation)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003C_ILoadStation_003Ed__7(0)
		{
			drillingStation = drillingStation
		};
	}

	public static void FindResourceDeposit(DrillingStation drillingStation)
	{
		Vector3 stationPos = drillingStation.transform.position;
		Collider[] array = Physics.OverlapSphere(stationPos, resource_searchRadius);
		List<Drillable> list = new List<Drillable>();
		Collider[] array2 = array;
		foreach (Collider val in array2)
		{
			Drillable componentInParent = val.GetComponentInParent<Drillable>();
			if ((componentInParent) != null && !list.Contains(componentInParent))
			{
				list.Add(componentInParent);
			}
		}
		if (list.Count != 0)
		{
			IOrderedEnumerable<Drillable> source = list.OrderBy(delegate(Drillable x)
			{
				Vector3 val2 = x.transform.position - stationPos;
				return val2.sqrMagnitude;
			});
			Drillable drillable = source.First();
			VEResourceDeposit vEResourceDeposit = drillable.RegisterResourceDeposit();
			if (vEResourceDeposit.units > 0)
			{
				drillingStation.resourceDeposit = vEResourceDeposit;
			}
			else
			{
				drillingStation.resourceDeposit = null;
			}
			SelectRandomDropItem(drillingStation);
		}
	}

	public static void SelectRandomDropItem(DrillingStation drillingStation)
	{
		VEResourceDeposit resourceDeposit = drillingStation.resourceDeposit;
		if (resourceDeposit != null)
		{
			int num = Random.Range(0, resourceDeposit.resources.Length);
			TechType key = resourceDeposit.resources[num];
			drillingStation.itemDropIndex = num;
			float drillDropDuration = Vars.config.resourcesInfo.TryGetValue(key, out ResourceInfo resourceInfo) ? resourceInfo.drillDropDuration : 60f;
			drillingStation.itemDropTime = Time.time + drillDropDuration;
		}
	}

	private static VEResourceDeposit RegisterResourceDeposit(this Drillable drillable)
	{
		string id = ((UniqueIdentifier)drillable.GetComponent<PrefabIdentifier>()).Id;
		VESavedVars savedVars = VESaveData.Get.savedVars;
		if (!savedVars.resourceDeposits.TryGetValue(id, out var value))
		{
			Vector2Int resourcesDepositSizeMinMax = Vars.config.resourcesDepositSizeMinMax;
			value = new VEResourceDeposit
			{
				uid = id,
				resources = drillable.GetResources(),
				units = Random.Range(resourcesDepositSizeMinMax.x, resourcesDepositSizeMinMax.y + 1)
			};
			savedVars.resourceDeposits.Add(id, value);
			return value;
		}
		return value;
	}

	private static TechType[] GetResources(this Drillable drillable)
	{
		ResourceType[] resources = drillable.resources;
		int num = resources.Length;
		TechType[] array = (TechType[])(object)new TechType[num];
		for (int i = 0; i < num; i++)
		{
			TechType techType = resources[i].techType;
			array[i] = (TechType)(int)techType;
		}
		return array;
	}

	[IteratorStateMachine(typeof(_003CIDrillStation_003Ed__12))]
	private static IEnumerator IDrillStation(DrillingStation drillingStation)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CIDrillStation_003Ed__12(0)
		{
			drillingStation = drillingStation
		};
	}

	public static void OnWorldLoad()
	{
		drillingStations.Clear();
	}
}
