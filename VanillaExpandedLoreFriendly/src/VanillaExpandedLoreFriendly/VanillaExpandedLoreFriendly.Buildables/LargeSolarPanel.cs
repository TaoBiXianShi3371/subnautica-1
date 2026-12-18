using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ProtoBuf;
using UnityEngine;
using Object = UnityEngine.Object;
using TextType = HandReticle.TextType;
using IconType = HandReticle.IconType;
using Button = GameInput.Button;

namespace VanillaExpandedLoreFriendly.Buildables;

public class LargeSolarPanel : MonoBehaviour, IHandTarget, IConstructable, IObstacle
{
	[CompilerGenerated]
	private sealed class _003CIPowerGen_003Ed__6 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LargeSolarPanel _003C_003E4__this;

		private WaitForSeconds _003Cdelay_003E5__1;

		private float _003Camount_003E5__2;

		private float _003CamountStored_003E5__3;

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
		public _003CIPowerGen_003Ed__6(int _003C_003E1__state)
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
				_003Cdelay_003E5__1 = new WaitForSeconds(0.05f);
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if ((_003C_003E4__this) != null)
			{
				if (_003C_003E4__this._constructable.constructed)
				{
					_003Camount_003E5__2 = _003C_003E4__this.GetRechargeScalar() * DayNightCycle.main.deltaTime * 1f * 25f;
					PowerSystem.AddEnergy((IPowerInterface)(object)_003C_003E4__this.powerSource, _003Camount_003E5__2, out _003CamountStored_003E5__3);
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

	private Constructable _constructable;

	public PowerSource powerSource;

	[AssertNotNull]
	public PowerRelay relay;

	public float maxDepth = 300f;

	[AssertNotNull]
	public AnimationCurve depthCurve;

	[AssertLocalization(3)]
	private const string solarPanelStatusFormatKey = "SolarPanelStatus";

	private const int currentVersion = 1;

	[NonSerialized]
	[ProtoMember(1)]
	public int version = 1;

	[NonSerialized]
	[ProtoMember(2)]
	public float biomeSunlightScale = 1f;

	private float GetDepthScalar()
	{
		float num = Mathf.Clamp01((maxDepth - Ocean.GetDepthOf(this.gameObject)) / maxDepth);
		return depthCurve.Evaluate(num);
	}

	private float GetSunScalar()
	{
		return DayNightCycle.main.GetLocalLightScalar() * biomeSunlightScale;
	}

	private float GetRechargeScalar()
	{
		return GetDepthScalar() * GetSunScalar();
	}

	private void Start()
	{
		powerSource = this.GetComponent<PowerSource>();
		relay = this.GetComponent<PowerRelay>();
		_constructable = this.GetComponent<Constructable>();
		AtmosphereDirector.onVolumeAdded += OnAtmosphereVolumeAdded;
		this.StartCoroutine(IPowerGen());
	}

	private void OnDestroy()
	{
		AtmosphereDirector.onVolumeAdded -= OnAtmosphereVolumeAdded;
	}

	[IteratorStateMachine(typeof(_003CIPowerGen_003Ed__6))]
	private IEnumerator IPowerGen()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CIPowerGen_003Ed__6(0)
		{
			_003C_003E4__this = this
		};
	}

	private void OnAtmosphereVolumeAdded(AtmosphereVolume volume)
	{
		WaterscapeVolume.Settings val = default(WaterscapeVolume.Settings);
		if (volume.Contains(this.transform.position) && WaterBiomeManager.main.GetSettings(volume.overrideBiome, out val))
		{
			biomeSunlightScale = Mathf.Clamp01(val.sunlightScale);
		}
	}

	void IConstructable.OnConstructedChanged(bool constructed)
	{
		WaterscapeVolume.Settings val = default(WaterscapeVolume.Settings);
		if (constructed && WaterBiomeManager.main.GetSettings(this.transform.position, true, out val))
		{
			biomeSunlightScale = Mathf.Clamp01(val.sunlightScale);
		}
	}

	public bool IsDeconstructionObstacle()
	{
		return true;
	}

	bool IObstacle.CanDeconstruct(out string reason)
	{
		reason = null;
		return true;
	}

	public void OnHandHover(GUIHand hand)
	{
		if (this.gameObject.GetComponent<Constructable>().constructed)
		{
			HandReticle.main.SetText((TextType)0, string.Format(Vars.lang.largeSolarPanel_displayInfo, Mathf.RoundToInt(GetRechargeScalar() * 100f), Mathf.RoundToInt(powerSource.GetPower()), Mathf.RoundToInt(powerSource.GetMaxPower())), false, (Button)44);
			HandReticle.main.SetText((TextType)1, string.Empty, false, (Button)44);
			HandReticle.main.SetIcon((IconType)2, 1f);
		}
	}

	public void OnHandClick(GUIHand hand)
	{
	}
}
