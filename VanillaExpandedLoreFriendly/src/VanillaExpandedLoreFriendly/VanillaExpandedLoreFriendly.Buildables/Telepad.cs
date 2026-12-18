using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using Object = UnityEngine.Object;
using Status = PowerSystem.Status;
using TextType = HandReticle.TextType;
using IconType = HandReticle.IconType;
using Button = GameInput.Button;

namespace VanillaExpandedLoreFriendly.Buildables;

public class Telepad : HandTarget, IHandTarget
{
	[CompilerGenerated]
	private sealed class _003CIPowerUpdate_003Ed__11 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Telepad _003C_003E4__this;

		private WaitForSeconds _003Cdelay_003E5__1;

		private Status _003CcurrentStatus_003E5__2;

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
		public _003CIPowerUpdate_003Ed__11(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Cdelay_003E5__1 = null;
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
				_003Cdelay_003E5__1 = VEMethods.delay_teleporterPowerUpdate;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if ((_003C_003E4__this) != null)
			{
				if ((_003C_003E4__this.powerRelay) != null)
				{
					_003CcurrentStatus_003E5__2 = _003C_003E4__this.powerRelay.GetPowerStatus();
					if (_003C_003E4__this.lastPowerStatus != _003CcurrentStatus_003E5__2)
					{
						if ((int)_003CcurrentStatus_003E5__2 > 0)
						{
							_003C_003E4__this.fx1.Play();
							_003C_003E4__this.fx3.Play();
						}
						else
						{
							_003C_003E4__this.fx1.Stop();
							_003C_003E4__this.fx3.Stop();
						}
						_003C_003E4__this.lastPowerStatus = _003CcurrentStatus_003E5__2;
					}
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

	public static List<Telepad> telepads = new List<Telepad>();

	public Constructable constructable;

	public PowerRelay powerRelay;

	public string teleporterName = "Teleporter";

	private ParticleSystem fx1;

	public ParticleSystem fx2;

	public ParticleSystem fx3;

	private Coroutine coroutine_powerUpdate;

	public Status lastPowerStatus = (Status)0;

	private void Awake()
	{
		constructable = this.GetComponent<Constructable>();
		telepads.RemoveAll((Telepad x) => (x) == null);
		telepads.Add(this);
		fx1 = (this.transform.Find("Model/fx1")).GetComponent<ParticleSystem>();
		fx2 = (this.transform.Find("Model/fx2")).GetComponent<ParticleSystem>();
		fx3 = (this.transform.Find("Model/fx3")).GetComponent<ParticleSystem>();
	}

	private void OnEnable()
	{
		if ((powerRelay) == null)
		{
			powerRelay = this.GetComponentInParent<PowerRelay>();
		}
		if (coroutine_powerUpdate != null)
		{
			this.StopCoroutine(coroutine_powerUpdate);
			coroutine_powerUpdate = null;
		}
		coroutine_powerUpdate = this.StartCoroutine(IPowerUpdate());
	}

	[IteratorStateMachine(typeof(_003CIPowerUpdate_003Ed__11))]
	private IEnumerator IPowerUpdate()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CIPowerUpdate_003Ed__11(0)
		{
			_003C_003E4__this = this
		};
	}

	private void Start()
	{
	}

	public static List<Telepad> GetActiveTelepads()
	{
		List<Telepad> list = new List<Telepad>();
		foreach (Telepad telepad in telepads)
		{
			if (IsTelepadActive(telepad))
			{
				list.Add(telepad);
			}
		}
		return list;
	}

	public static bool IsTelepadActive(Telepad _telepad)
	{
		if ((_telepad) != null && _telepad.constructable.constructed && (int)_telepad.powerRelay.GetPowerStatus() > 0)
		{
			return true;
		}
		return false;
	}

	public void OnHandHover(GUIHand hand)
	{
		if (constructable.constructed)
		{
			HandReticle.main.SetText((TextType)0, Vars.lang.ui_teleporter_use, false, (Button)4);
			HandReticle.main.SetIcon((IconType)10, 1f);
		}
	}

	public void OnHandClick(GUIHand hand)
	{
		VEPlayer get = VEPlayer.Get;
		if ((get) != null)
		{
			get.ui_teleporter.Open(this);
		}
	}
}
