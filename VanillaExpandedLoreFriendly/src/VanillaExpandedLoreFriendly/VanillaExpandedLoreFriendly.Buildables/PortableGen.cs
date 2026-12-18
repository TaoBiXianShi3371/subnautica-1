using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

namespace VanillaExpandedLoreFriendly.Buildables;

public class PortableGen : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CIPowerStation_003Ed__8 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public PortableGen _003C_003E4__this;

		private WaitForSeconds _003Cdelay_003E5__1;

		private float _003Cpower_003E5__2;

		private float _003CmaxPower_003E5__3;

		private float _003CspaceLeft_003E5__4;

		private float _003CgeneratingPowerUnits_003E5__5;

		private Battery[] _003C_003Es__6;

		private int _003C_003Es__7;

		private Battery _003C_battery_003E5__8;

		private float _003Ccharge_003E5__9;

		private float _003CgenValue_003E5__10;

		private float _003CamountStored_003E5__11;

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
		public _003CIPowerStation_003Ed__8(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Cdelay_003E5__1 = null;
			_003C_003Es__6 = null;
			_003C_battery_003E5__8 = null;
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
				_003Cdelay_003E5__1 = new WaitForSeconds(Vars.config.portablePowerStation_powerGenDelay);
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if ((_003C_003E4__this) != null)
			{
				_003C_003E4__this.UpdateDisplay();
				_003Cpower_003E5__2 = _003C_003E4__this._powerSource.power;
				_003CmaxPower_003E5__3 = _003C_003E4__this._powerSource.maxPower;
				if (_003Cpower_003E5__2 < _003CmaxPower_003E5__3)
				{
					_003CspaceLeft_003E5__4 = _003CmaxPower_003E5__3 - _003Cpower_003E5__2;
					_003CgeneratingPowerUnits_003E5__5 = Vars.config.portablePowerStation_powerGenUnits;
					_003C_003Es__6 = _003C_003E4__this.powerCells;
					for (_003C_003Es__7 = 0; _003C_003Es__7 < _003C_003Es__6.Length; _003C_003Es__7++)
					{
						_003C_battery_003E5__8 = _003C_003Es__6[_003C_003Es__7];
						if ((_003C_battery_003E5__8) != null)
						{
							_003Ccharge_003E5__9 = _003C_battery_003E5__8.charge;
							if (_003Ccharge_003E5__9 >= 0f)
							{
								_003CgenValue_003E5__10 = 0f;
								if (_003Ccharge_003E5__9 >= _003CgeneratingPowerUnits_003E5__5)
								{
									_003CgenValue_003E5__10 = _003CgeneratingPowerUnits_003E5__5;
								}
								else
								{
									_003CgenValue_003E5__10 = _003Ccharge_003E5__9;
								}
								if (_003CgenValue_003E5__10 > _003CspaceLeft_003E5__4)
								{
									_003CgenValue_003E5__10 = _003CspaceLeft_003E5__4;
								}
								PowerSystem.AddEnergy((IPowerInterface)(object)_003C_003E4__this._powerSource, _003CgenValue_003E5__10, out _003CamountStored_003E5__11);
								Battery obj = _003C_battery_003E5__8;
								obj.charge -= _003CgenValue_003E5__10;
								if (_003CgenValue_003E5__10 > 0f)
								{
									break;
								}
							}
						}
						_003C_battery_003E5__8 = null;
					}
					_003C_003Es__6 = null;
				}
				_003C_003E2__current = _003Cdelay_003E5__1;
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

	private StorageContainer _storageContainer;

	private Transform _storageRoot;

	private PowerSource _powerSource;

	private GameObject[] _display_powerCellModels = (GameObject[])(object)new GameObject[2];

	public Battery[] powerCells = (Battery[])(object)new Battery[2];

	private TextMeshProUGUI txt;

	private void Start()
	{
		_storageContainer = this.GetComponent<StorageContainer>();
		_powerSource = this.GetComponent<PowerSource>();
		_storageRoot = _storageContainer.storageRoot.transform;
		_storageContainer.container.onAddItem += new OnAddItem(Container_onAddItem);
		_storageContainer.container.onRemoveItem += new OnRemoveItem(Container_onRemoveItem);
		UpdatePowerCells();
		txt = (this.transform.Find("Canvas/txt")).GetComponent<TextMeshProUGUI>();
		this.StartCoroutine(IPowerStation());
	}

	private void UpdateDisplay()
	{
		txt.text = $"{Mathf.Round(_powerSource.power / _powerSource.maxPower * 100f)}%";
	}

	[IteratorStateMachine(typeof(_003CIPowerStation_003Ed__8))]
	private IEnumerator IPowerStation()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CIPowerStation_003Ed__8(0)
		{
			_003C_003E4__this = this
		};
	}

	private void Container_onAddItem(InventoryItem item)
	{
		UpdatePowerCells();
	}

	private void Container_onRemoveItem(InventoryItem item)
	{
		UpdatePowerCells(item, removing: true);
	}

	private void UpdatePowerCells(InventoryItem removeadd_item = null, bool removing = false)
	{
		for (int i = 0; i < _display_powerCellModels.Length; i++)
		{
			GameObject val = _display_powerCellModels[i];
			if ((val) != null)
			{
				Object.Destroy((val));
				_display_powerCellModels[i] = null;
			}
		}
		for (int j = 0; j < powerCells.Length; j++)
		{
			powerCells[j] = null;
		}
		if (_storageRoot.childCount == 0)
		{
			return;
		}
		int num = 0;
		foreach (Transform item in _storageRoot.transform)
		{
			Transform val2 = item;
			if ((val2) != null && val2.name.ToLower().Contains("powercell"))
			{
				Battery component = val2.GetComponent<Battery>();
				Pickupable component2 = val2.GetComponent<Pickupable>();
				bool flag = true;
				if (removing && removeadd_item != null && (removeadd_item.item) == (component2))
				{
					flag = false;
				}
				if ((component) != null && flag)
				{
					powerCells[num] = component;
					GameObject val3 = Object.Instantiate<GameObject>(val2.gameObject);
					Pickupable component3 = val3.GetComponent<Pickupable>();
					component3.isPickupable = false;
					Object.Destroy(val3.GetComponent<PrefabIdentifier>());
					val3.transform.SetParent(this.transform);
					Vector3 zero = Vector3.zero;
					switch (num)
					{
					case 0:
						zero = new Vector3(0f, 0.472f, 0.13f);
						break;
					case 1:
						zero = new Vector3(0f, 0.28f, 0.13f);
						break;
					}
					val3.transform.localPosition = zero;
					val3.transform.localRotation = Quaternion.identity;
					val3.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
					val3.gameObject.SetActive(true);
					_display_powerCellModels[num] = val3;
				}
			}
			num++;
		}
	}
}
