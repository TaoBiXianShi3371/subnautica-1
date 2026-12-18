using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using FMOD.Studio;
using UnityEngine;
using Object = UnityEngine.Object;

namespace VanillaExpandedLoreFriendly.Buildables;

public class AlarmSiren : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CResetSound_003Ed__15 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float duration;

		public AlarmSiren _003C_003E4__this;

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
		public _003CResetSound_003Ed__15(int _003C_003E1__state)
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
				_003C_003E2__current = (object)new WaitForSeconds(duration);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if ((_003C_003E4__this) != null && _003C_003E4__this.Alarming && _003C_003E4__this._soundEmitter.playing)
				{
					_003C_003E4__this._soundEmitter.Stop((STOP_MODE)0);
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
	private sealed class _003C_ISoundPlayer_003Ed__13 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AlarmSiren _003C_003E4__this;

		private float _003CsoundDuration_003E5__1;

		private WaitForSeconds _003Cdelay_003E5__2;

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
		public _003C_ISoundPlayer_003Ed__13(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Cdelay_003E5__2 = null;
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
				_003CsoundDuration_003E5__1 = Registries.alarmSirenAudioClip.length - 0.1f;
				_003Cdelay_003E5__2 = new WaitForSeconds(0.1f);
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if ((_003C_003E4__this) != null)
			{
				if (_003C_003E4__this.Alarming)
				{
					if (!_003C_003E4__this._soundEmitter.playing)
					{
						_003C_003E4__this._soundEmitter.Play();
						_003C_003E4__this._coroutine_resetSound = _003C_003E4__this.StartCoroutine(_003C_003E4__this.ResetSound(_003CsoundDuration_003E5__1));
					}
					_003C_003E4__this._soundEmitter.SetVolume(_003C_003E4__this._inGameConfig.alarmSirenVolume);
				}
				_003C_003E2__current = _003Cdelay_003E5__2;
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

	private bool _alarming;

	private MeshRenderer[] _renderers;

	private Light[] _lights;

	private Constructable _constructable;

	private FMOD_CustomEmitter _soundEmitter;

	private Transform t_rotator;

	private const float _lightIntensity = 3f;

	private InGameConfig _inGameConfig;

	private bool _initialized = false;

	private Coroutine _coroutine_resetSound;

	public bool Alarming
	{
		get
		{
			return _alarming;
		}
		set
		{
			PlayOrStopAlarm(value);
		}
	}

	private void Start()
	{
		_inGameConfig = Plugin.ingameConfig;
		_renderers = this.GetComponentsInChildren<MeshRenderer>();
		_lights = this.GetComponentsInChildren<Light>();
		_constructable = this.GetComponent<Constructable>();
		_soundEmitter = this.GetComponent<FMOD_CustomEmitter>();
		t_rotator = this.transform.Find("Rotator");
		Light[] lights = _lights;
		foreach (Light val in lights)
		{
			val.enabled = true;
		}
		PlayOrStopAlarm(playOrStop: false);
		this.StartCoroutine(_ISoundPlayer());
		_initialized = true;
	}

	[IteratorStateMachine(typeof(_003C_ISoundPlayer_003Ed__13))]
	private IEnumerator _ISoundPlayer()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003C_ISoundPlayer_003Ed__13(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(_003CResetSound_003Ed__15))]
	private IEnumerator ResetSound(float duration)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CResetSound_003Ed__15(0)
		{
			_003C_003E4__this = this,
			duration = duration
		};
	}

	private void OnDisable()
	{
		if (_initialized)
		{
			PlayOrStopAlarm(playOrStop: false, forceLightsOff: true);
		}
	}

	public void PlayOrStopAlarm(bool playOrStop = true, bool forceLightsOff = false)
	{
		float num = (playOrStop ? 35 : 0);
		MeshRenderer[] renderers = _renderers;
		foreach (MeshRenderer val in renderers)
		{
			Material[] materials = val.materials;
			materials[1].SetFloat("_GlowStrength", num);
			materials[1].SetFloat("_GlowStrengthNight", num);
			materials[1].SetFloat("_EmissionLM", num);
			materials[1].SetFloat("_EmissionLMNight", num);
			val.materials = materials;
		}
		if (!playOrStop)
		{
			_soundEmitter.Stop((STOP_MODE)0);
			if (_coroutine_resetSound != null)
			{
				this.StopCoroutine(_coroutine_resetSound);
				_coroutine_resetSound = null;
			}
		}
		if (forceLightsOff)
		{
			Light[] lights = _lights;
			foreach (Light val2 in lights)
			{
				val2.intensity = 0f;
			}
		}
		_alarming = playOrStop;
	}

	private void Update()
	{
		if (Alarming)
		{
			if (!_constructable.constructed)
			{
				Alarming = false;
				return;
			}
			Transform obj = t_rotator;
			obj.rotation *= Quaternion.Euler(0f, 0f, 350f * Time.deltaTime);
		}
		float num = (_alarming ? 3f : 0f);
		Light[] lights = _lights;
		foreach (Light val in lights)
		{
			val.intensity = Mathf.Lerp(val.intensity, num, 4f * Time.deltaTime);
		}
	}
}
