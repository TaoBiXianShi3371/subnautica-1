using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Networking;
using Object = UnityEngine.Object;
using Debug = UnityEngine.Debug;
using Random = UnityEngine.Random;

namespace ShadowStalkerLeviathanMod;

public class ShadowStalkerAudioController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CLoadAudioClips_003Ed__38 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string assetsDir;

		private string _003CclosePath_003E5__2;

		private string _003CattackPath_003E5__3;

		private string _003CgrabPath_003E5__4;

		private string _003CduelPath_003E5__5;

		private string _003CvoidDistantPath_003E5__6;

		private string _003CvoidClosePath_003E5__7;

		private string _003CvoidAttackPath_003E5__8;

		private string _003CvoidDuelPath_003E5__9;

		private UnityWebRequest _003Creq_003E5__10;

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
		public _003CLoadAudioClips_003Ed__38(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			switch (_003C_003E1__state)
			{
			case -3:
			case 1:
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
				break;
			case -4:
			case 2:
				try
				{
				}
				finally
				{
					_003C_003Em__Finally2();
				}
				break;
			case -5:
			case 3:
				try
				{
				}
				finally
				{
					_003C_003Em__Finally3();
				}
				break;
			case -6:
			case 4:
				try
				{
				}
				finally
				{
					_003C_003Em__Finally4();
				}
				break;
			case -7:
			case 5:
				try
				{
				}
				finally
				{
					_003C_003Em__Finally5();
				}
				break;
			case -8:
			case 6:
				try
				{
				}
				finally
				{
					_003C_003Em__Finally6();
				}
				break;
			case -9:
			case 7:
				try
				{
				}
				finally
				{
					_003C_003Em__Finally7();
				}
				break;
			case -10:
			case 8:
				try
				{
				}
				finally
				{
					_003C_003Em__Finally8();
				}
				break;
			case -11:
			case 9:
				try
				{
				}
				finally
				{
					_003C_003Em__Finally9();
				}
				break;
			}
			_003CclosePath_003E5__2 = null;
			_003CattackPath_003E5__3 = null;
			_003CgrabPath_003E5__4 = null;
			_003CduelPath_003E5__5 = null;
			_003CvoidDistantPath_003E5__6 = null;
			_003CvoidClosePath_003E5__7 = null;
			_003CvoidAttackPath_003E5__8 = null;
			_003CvoidDuelPath_003E5__9 = null;
			_003Creq_003E5__10 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
				{
					_003C_003E1__state = -1;
					string text = Path.Combine(assetsDir, "sound_distant_roar_300m.wav");
					_003CclosePath_003E5__2 = Path.Combine(assetsDir, "sound_close_roar.wav");
					_003CattackPath_003E5__3 = Path.Combine(assetsDir, "sound_attack_scream.wav");
					_003CgrabPath_003E5__4 = Path.Combine(assetsDir, "sound_vehicle_grab.wav");
					_003CduelPath_003E5__5 = Path.Combine(assetsDir, "sound_leviathan_duel.wav");
					_003CvoidDistantPath_003E5__6 = Path.Combine(assetsDir, "void_distant_roar.wav");
					_003CvoidClosePath_003E5__7 = Path.Combine(assetsDir, "void_close_roar.wav");
					_003CvoidAttackPath_003E5__8 = Path.Combine(assetsDir, "void_attack_roar.wav");
					_003CvoidDuelPath_003E5__9 = Path.Combine(assetsDir, "void_death_duel_roar.wav");
					_003Creq_003E5__10 = UnityWebRequestMultimedia.GetAudioClip("file://" + text, (AudioType)20);
					_003C_003E1__state = -3;
					_003C_003E2__current = _003Creq_003E5__10.SendWebRequest();
					_003C_003E1__state = 1;
					return true;
				}
				case 1:
					_003C_003E1__state = -3;
					if (!_003Creq_003E5__10.isNetworkError && !_003Creq_003E5__10.isHttpError)
					{
						DistantRoarClip = DownloadHandlerAudioClip.GetContent(_003Creq_003E5__10);
						((Object)DistantRoarClip).name = "ShadowStalker_DistantRoar";
					}
					_003C_003Em__Finally1();
					_003Creq_003E5__10 = null;
					_003Creq_003E5__10 = UnityWebRequestMultimedia.GetAudioClip("file://" + _003CclosePath_003E5__2, (AudioType)20);
					_003C_003E1__state = -4;
					_003C_003E2__current = _003Creq_003E5__10.SendWebRequest();
					_003C_003E1__state = 2;
					return true;
				case 2:
					_003C_003E1__state = -4;
					if (!_003Creq_003E5__10.isNetworkError && !_003Creq_003E5__10.isHttpError)
					{
						CloseRoarClip = DownloadHandlerAudioClip.GetContent(_003Creq_003E5__10);
						((Object)CloseRoarClip).name = "ShadowStalker_CloseRoar";
					}
					_003C_003Em__Finally2();
					_003Creq_003E5__10 = null;
					_003Creq_003E5__10 = UnityWebRequestMultimedia.GetAudioClip("file://" + _003CattackPath_003E5__3, (AudioType)20);
					_003C_003E1__state = -5;
					_003C_003E2__current = _003Creq_003E5__10.SendWebRequest();
					_003C_003E1__state = 3;
					return true;
				case 3:
					_003C_003E1__state = -5;
					if (!_003Creq_003E5__10.isNetworkError && !_003Creq_003E5__10.isHttpError)
					{
						AttackScreamClip = DownloadHandlerAudioClip.GetContent(_003Creq_003E5__10);
						((Object)AttackScreamClip).name = "ShadowStalker_AttackScream";
					}
					_003C_003Em__Finally3();
					_003Creq_003E5__10 = null;
					if (File.Exists(_003CgrabPath_003E5__4))
					{
						_003Creq_003E5__10 = UnityWebRequestMultimedia.GetAudioClip("file://" + _003CgrabPath_003E5__4, (AudioType)20);
						_003C_003E1__state = -6;
						_003C_003E2__current = _003Creq_003E5__10.SendWebRequest();
						_003C_003E1__state = 4;
						return true;
					}
					goto IL_0357;
				case 4:
					_003C_003E1__state = -6;
					if (!_003Creq_003E5__10.isNetworkError && !_003Creq_003E5__10.isHttpError)
					{
						VehicleGrabClip = DownloadHandlerAudioClip.GetContent(_003Creq_003E5__10);
						((Object)VehicleGrabClip).name = "ShadowStalker_VehicleGrab";
					}
					_003C_003Em__Finally4();
					_003Creq_003E5__10 = null;
					goto IL_0357;
				case 5:
					_003C_003E1__state = -7;
					if (!_003Creq_003E5__10.isNetworkError && !_003Creq_003E5__10.isHttpError)
					{
						LeviathanDuelClip = DownloadHandlerAudioClip.GetContent(_003Creq_003E5__10);
						((Object)LeviathanDuelClip).name = "ShadowStalker_LeviathanDuel";
					}
					_003C_003Em__Finally5();
					_003Creq_003E5__10 = null;
					goto IL_03f9;
				case 6:
					_003C_003E1__state = -8;
					if (!_003Creq_003E5__10.isNetworkError && !_003Creq_003E5__10.isHttpError)
					{
						VoidDistantRoarClip = DownloadHandlerAudioClip.GetContent(_003Creq_003E5__10);
						((Object)VoidDistantRoarClip).name = "ShadowStalker_VoidDistantRoar";
					}
					_003C_003Em__Finally6();
					_003Creq_003E5__10 = null;
					goto IL_049b;
				case 7:
					_003C_003E1__state = -9;
					if (!_003Creq_003E5__10.isNetworkError && !_003Creq_003E5__10.isHttpError)
					{
						VoidCloseRoarClip = DownloadHandlerAudioClip.GetContent(_003Creq_003E5__10);
						((Object)VoidCloseRoarClip).name = "ShadowStalker_VoidCloseRoar";
					}
					_003C_003Em__Finally7();
					_003Creq_003E5__10 = null;
					goto IL_053d;
				case 8:
					_003C_003E1__state = -10;
					if (!_003Creq_003E5__10.isNetworkError && !_003Creq_003E5__10.isHttpError)
					{
						VoidAttackRoarClip = DownloadHandlerAudioClip.GetContent(_003Creq_003E5__10);
						((Object)VoidAttackRoarClip).name = "ShadowStalker_VoidAttackRoar";
					}
					_003C_003Em__Finally8();
					_003Creq_003E5__10 = null;
					goto IL_05df;
				case 9:
					{
						_003C_003E1__state = -11;
						if (!_003Creq_003E5__10.isNetworkError && !_003Creq_003E5__10.isHttpError)
						{
							VoidDeathDuelRoarClip = DownloadHandlerAudioClip.GetContent(_003Creq_003E5__10);
							((Object)VoidDeathDuelRoarClip).name = "ShadowStalker_VoidDeathDuelRoar";
						}
						_003C_003Em__Finally9();
						_003Creq_003E5__10 = null;
						break;
					}
					IL_0357:
					if (File.Exists(_003CduelPath_003E5__5))
					{
						_003Creq_003E5__10 = UnityWebRequestMultimedia.GetAudioClip("file://" + _003CduelPath_003E5__5, (AudioType)20);
						_003C_003E1__state = -7;
						_003C_003E2__current = _003Creq_003E5__10.SendWebRequest();
						_003C_003E1__state = 5;
						return true;
					}
					goto IL_03f9;
					IL_05df:
					if (File.Exists(_003CvoidDuelPath_003E5__9))
					{
						_003Creq_003E5__10 = UnityWebRequestMultimedia.GetAudioClip("file://" + _003CvoidDuelPath_003E5__9, (AudioType)20);
						_003C_003E1__state = -11;
						_003C_003E2__current = _003Creq_003E5__10.SendWebRequest();
						_003C_003E1__state = 9;
						return true;
					}
					break;
					IL_03f9:
					if (File.Exists(_003CvoidDistantPath_003E5__6))
					{
						_003Creq_003E5__10 = UnityWebRequestMultimedia.GetAudioClip("file://" + _003CvoidDistantPath_003E5__6, (AudioType)20);
						_003C_003E1__state = -8;
						_003C_003E2__current = _003Creq_003E5__10.SendWebRequest();
						_003C_003E1__state = 6;
						return true;
					}
					goto IL_049b;
					IL_049b:
					if (File.Exists(_003CvoidClosePath_003E5__7))
					{
						_003Creq_003E5__10 = UnityWebRequestMultimedia.GetAudioClip("file://" + _003CvoidClosePath_003E5__7, (AudioType)20);
						_003C_003E1__state = -9;
						_003C_003E2__current = _003Creq_003E5__10.SendWebRequest();
						_003C_003E1__state = 7;
						return true;
					}
					goto IL_053d;
					IL_053d:
					if (File.Exists(_003CvoidAttackPath_003E5__8))
					{
						_003Creq_003E5__10 = UnityWebRequestMultimedia.GetAudioClip("file://" + _003CvoidAttackPath_003E5__8, (AudioType)20);
						_003C_003E1__state = -10;
						_003C_003E2__current = _003Creq_003E5__10.SendWebRequest();
						_003C_003E1__state = 8;
						return true;
					}
					goto IL_05df;
				}
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003Creq_003E5__10 != null)
			{
				((IDisposable)_003Creq_003E5__10).Dispose();
			}
		}

		private void _003C_003Em__Finally2()
		{
			_003C_003E1__state = -1;
			if (_003Creq_003E5__10 != null)
			{
				((IDisposable)_003Creq_003E5__10).Dispose();
			}
		}

		private void _003C_003Em__Finally3()
		{
			_003C_003E1__state = -1;
			if (_003Creq_003E5__10 != null)
			{
				((IDisposable)_003Creq_003E5__10).Dispose();
			}
		}

		private void _003C_003Em__Finally4()
		{
			_003C_003E1__state = -1;
			if (_003Creq_003E5__10 != null)
			{
				((IDisposable)_003Creq_003E5__10).Dispose();
			}
		}

		private void _003C_003Em__Finally5()
		{
			_003C_003E1__state = -1;
			if (_003Creq_003E5__10 != null)
			{
				((IDisposable)_003Creq_003E5__10).Dispose();
			}
		}

		private void _003C_003Em__Finally6()
		{
			_003C_003E1__state = -1;
			if (_003Creq_003E5__10 != null)
			{
				((IDisposable)_003Creq_003E5__10).Dispose();
			}
		}

		private void _003C_003Em__Finally7()
		{
			_003C_003E1__state = -1;
			if (_003Creq_003E5__10 != null)
			{
				((IDisposable)_003Creq_003E5__10).Dispose();
			}
		}

		private void _003C_003Em__Finally8()
		{
			_003C_003E1__state = -1;
			if (_003Creq_003E5__10 != null)
			{
				((IDisposable)_003Creq_003E5__10).Dispose();
			}
		}

		private void _003C_003Em__Finally9()
		{
			_003C_003E1__state = -1;
			if (_003Creq_003E5__10 != null)
			{
				((IDisposable)_003Creq_003E5__10).Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public static AudioClip DistantRoarClip;

	public static AudioClip CloseRoarClip;

	public static AudioClip AttackScreamClip;

	public static AudioClip VehicleGrabClip;

	public static AudioClip LeviathanDuelClip;

	public static AudioClip VoidDistantRoarClip;

	public static AudioClip VoidCloseRoarClip;

	public static AudioClip VoidAttackRoarClip;

	public static AudioClip VoidDeathDuelRoarClip;

	private AudioSource audioSource3D;

	private AudioSource audioSourceGlobal;

	private AudioSource audioSourceChew;

	private AudioLowPassFilter underwaterLowPass;

	private ShadowStalkerAI ai;

	private SpineUndulationController undulationCtrl;

	private ShadowStalkerVehicleGrabber grabber;

	private float nextDistantRoarTime;

	private float nextCloseRoarTime;

	private float nextAttenuationUpdateTime;

	private float currentDistanceVolume = 1f;

	private float cachedDistToListener = 9999f;

	private bool voidProfileApplied;

	private float nextDistanceCheckTime;

	private void Awake()
	{
		ai = ((Component)this).GetComponent<ShadowStalkerAI>();
		undulationCtrl = ((Component)this).GetComponent<SpineUndulationController>();
		grabber = ((Component)this).GetComponent<ShadowStalkerVehicleGrabber>();
		AnimationCurve val = new AnimationCurve((Keyframe[])(object)new Keyframe[3]
		{
			new Keyframe(0f, 1f),
			new Keyframe(CreatureConfig.RoarMaxAudibleDistance, 1f),
			new Keyframe(CreatureConfig.RoarMaxAudibleDistance + 0.5f, 0f)
		});
		audioSource3D = ((Component)this).gameObject.AddComponent<AudioSource>();
		audioSource3D.spatialBlend = 0.95f;
		audioSource3D.minDistance = 15f;
		audioSource3D.maxDistance = CreatureConfig.RoarMaxAudibleDistance;
		audioSource3D.rolloffMode = (AudioRolloffMode)2;
		audioSource3D.SetCustomCurve((AudioSourceCurveType)0, val);
		audioSource3D.dopplerLevel = 0.35f;
		audioSource3D.bypassEffects = false;
		audioSource3D.bypassListenerEffects = false;
		audioSource3D.playOnAwake = false;
		audioSourceGlobal = ((Component)this).gameObject.AddComponent<AudioSource>();
		audioSourceGlobal.spatialBlend = 0.88f;
		audioSourceGlobal.minDistance = 20f;
		audioSourceGlobal.maxDistance = CreatureConfig.RoarMaxAudibleDistance;
		audioSourceGlobal.rolloffMode = (AudioRolloffMode)2;
		audioSourceGlobal.SetCustomCurve((AudioSourceCurveType)0, val);
		audioSourceGlobal.dopplerLevel = 0.25f;
		audioSourceGlobal.bypassEffects = false;
		audioSourceGlobal.bypassListenerEffects = false;
		audioSourceGlobal.playOnAwake = false;
		audioSourceChew = ((Component)this).gameObject.AddComponent<AudioSource>();
		audioSourceChew.spatialBlend = 0.95f;
		audioSourceChew.minDistance = 15f;
		audioSourceChew.maxDistance = 250f;
		audioSourceChew.rolloffMode = (AudioRolloffMode)2;
		audioSourceChew.SetCustomCurve((AudioSourceCurveType)0, val);
		audioSourceChew.bypassEffects = false;
		audioSourceChew.bypassListenerEffects = false;
		audioSourceChew.loop = true;
		audioSourceChew.playOnAwake = false;
		underwaterLowPass = ((Component)this).gameObject.GetComponent<AudioLowPassFilter>();
		if ((Object)(object)underwaterLowPass == (Object)null)
		{
			underwaterLowPass = ((Component)this).gameObject.AddComponent<AudioLowPassFilter>();
		}
		underwaterLowPass.cutoffFrequency = 22000f;
		underwaterLowPass.lowpassResonanceQ = 1f;
		((Behaviour)underwaterLowPass).enabled = false;
		if ((Object)(object)ai != (Object)null && ai.isVoidTitan)
		{
			ApplyVoidTitanAudioProfile();
		}
	}

	private float GetDistanceToListener()
	{
		if ((Object)(object)MainCamera.camera != (Object)null)
		{
			return Vector3.Distance(((Component)this).transform.position, ((Component)MainCamera.camera).transform.position);
		}
		if ((Object)(object)Player.main != (Object)null)
		{
			return Vector3.Distance(((Component)this).transform.position, ((Component)Player.main).transform.position);
		}
		return 9999f;
	}

	private float GetMaxAudibleDistance()
	{
		if (!((Object)(object)ai != (Object)null) || !ai.isVoidTitan)
		{
			return CreatureConfig.RoarMaxAudibleDistance;
		}
		return 480f;
	}

	private bool UpdateUnderwaterAttenuationAndMuffling(out float distToListener)
	{
		distToListener = GetDistanceToListener();
		float maxAudibleDistance = GetMaxAudibleDistance();
		float num = (((Object)(object)ai != (Object)null && ai.isVoidTitan) ? 380f : CreatureConfig.RoarMuffleStartDistance);
		if (distToListener > maxAudibleDistance)
		{
			currentDistanceVolume = 0f;
			if ((Object)(object)audioSource3D != (Object)null)
			{
				audioSource3D.volume = 0f;
			}
			if ((Object)(object)audioSourceGlobal != (Object)null)
			{
				audioSourceGlobal.volume = 0f;
			}
			if ((Object)(object)audioSourceChew != (Object)null)
			{
				audioSourceChew.volume = 0f;
			}
			if ((Object)(object)underwaterLowPass != (Object)null)
			{
				underwaterLowPass.cutoffFrequency = 220f;
				underwaterLowPass.lowpassResonanceQ = 1.35f;
				if (((Behaviour)underwaterLowPass).enabled)
				{
					((Behaviour)underwaterLowPass).enabled = false;
				}
			}
			return false;
		}
		float lowpassResonanceQ = 1f;
		float num2;
		float num3;
		if (distToListener <= 45f)
		{
			num2 = 1f;
			num3 = 22000f;
		}
		else if (distToListener < num)
		{
			float num4 = Mathf.Clamp01((distToListener - 45f) / Mathf.Max(1f, num - 45f));
			num2 = Mathf.Lerp(1f, 0.46f, Mathf.Pow(num4, 0.85f));
			float num5 = num - 6f;
			if (distToListener > num5)
			{
				float num6 = Mathf.Clamp01((distToListener - num5) / 6f);
				num3 = 22000f * Mathf.Pow(0.043181818f, num6);
				lowpassResonanceQ = Mathf.Lerp(1f, 1.15f, num6);
			}
			else
			{
				num3 = 22000f;
			}
		}
		else
		{
			float num7 = Mathf.Clamp01((distToListener - num) / Mathf.Max(1f, maxAudibleDistance - num));
			num2 = 0.46f * Mathf.Pow(1f - num7, 1.35f);
			num3 = 950f * Mathf.Pow(24f / 95f, num7);
			lowpassResonanceQ = Mathf.Lerp(1.15f, 1.35f, num7);
		}
		currentDistanceVolume = num2;
		if ((Object)(object)audioSource3D != (Object)null)
		{
			audioSource3D.volume = num2;
		}
		if ((Object)(object)audioSourceGlobal != (Object)null)
		{
			audioSourceGlobal.volume = num2;
		}
		if ((Object)(object)audioSourceChew != (Object)null)
		{
			audioSourceChew.volume = ((distToListener <= 250f) ? num2 : 0f);
		}
		if ((Object)(object)underwaterLowPass != (Object)null)
		{
			bool flag = num3 < 21500f && (((Object)(object)audioSource3D != (Object)null && audioSource3D.isPlaying) || ((Object)(object)audioSourceGlobal != (Object)null && audioSourceGlobal.isPlaying) || ((Object)(object)audioSourceChew != (Object)null && audioSourceChew.isPlaying));
			if (((Behaviour)underwaterLowPass).enabled != flag)
			{
				((Behaviour)underwaterLowPass).enabled = flag;
			}
			if (flag)
			{
				underwaterLowPass.cutoffFrequency = num3;
				underwaterLowPass.lowpassResonanceQ = lowpassResonanceQ;
			}
		}
		return true;
	}

	public void ApplyVoidTitanAudioProfile()
	{
		if ((Object)(object)ai == (Object)null)
		{
			ai = ((Component)this).GetComponent<ShadowStalkerAI>();
		}
		AnimationCurve val = new AnimationCurve((Keyframe[])(object)new Keyframe[3]
		{
			new Keyframe(0f, 1f),
			new Keyframe(480f, 1f),
			new Keyframe(480.5f, 0f)
		});
		if ((Object)(object)audioSource3D != (Object)null)
		{
			audioSource3D.minDistance = 50f;
			audioSource3D.maxDistance = 480f;
			audioSource3D.SetCustomCurve((AudioSourceCurveType)0, val);
		}
		if ((Object)(object)audioSourceGlobal != (Object)null)
		{
			audioSourceGlobal.minDistance = 80f;
			audioSourceGlobal.maxDistance = 480f;
			audioSourceGlobal.SetCustomCurve((AudioSourceCurveType)0, val);
		}
		voidProfileApplied = (Object)(object)audioSource3D != (Object)null && (Object)(object)audioSourceGlobal != (Object)null;
	}

	private void EnsureVoidAudioProfile()
	{
		if ((Object)(object)ai == (Object)null)
		{
			ai = ((Component)this).GetComponent<ShadowStalkerAI>();
		}
		if (!voidProfileApplied && (Object)(object)ai != (Object)null && ai.isVoidTitan)
		{
			ApplyVoidTitanAudioProfile();
		}
	}

	private void Start()
	{
		EnsureVoidAudioProfile();
		nextDistantRoarTime = Time.time + Random.Range(5f, 15f);
		nextCloseRoarTime = Time.time + Random.Range(3f, 8f);
	}

	private void Update()
	{
		if ((Object)(object)audioSourceChew != (Object)null && audioSourceChew.isPlaying)
		{
			if ((Object)(object)grabber == (Object)null)
			{
				grabber = ((Component)this).GetComponent<ShadowStalkerVehicleGrabber>();
			}
			if (!((Object)(object)grabber != (Object)null) || !grabber.IsHoldingAnyPrey || (!((Object)(object)ai == (Object)null) && (ai.currentState == ShadowStalkerAI.AIState.DeadSinking || ai.isFrozenInStasis)))
			{
				StopVehicleGrabSound();
			}
		}
		if ((Object)(object)Player.main == (Object)null)
		{
			return;
		}
		float time = Time.time;
		if (time >= nextAttenuationUpdateTime)
		{
			bool flag = ((Object)(object)audioSource3D != (Object)null && audioSource3D.isPlaying) || ((Object)(object)audioSourceGlobal != (Object)null && audioSourceGlobal.isPlaying) || ((Object)(object)audioSourceChew != (Object)null && audioSourceChew.isPlaying);
			nextAttenuationUpdateTime = time + (flag ? 0.05f : 0.2f);
			UpdateUnderwaterAttenuationAndMuffling(out cachedDistToListener);
		}
		if (((Object)(object)ai != (Object)null && (ai.isFrozenInStasis || ai.IsVoidBlueEyesOnlyCloakActive)) || time < nextDistanceCheckTime)
		{
			return;
		}
		nextDistanceCheckTime = time + 0.35f;
		float num = cachedDistToListener;
		bool num2 = (Object)(object)ai != (Object)null && ai.isVoidTitan;
		float maxAudibleDistance = GetMaxAudibleDistance();
		float num3 = (num2 ? 130f : CreatureConfig.CloseRoarDistance);
		if (num <= maxAudibleDistance && num > num3)
		{
			if (time >= nextDistantRoarTime)
			{
				PlayDistantRoar();
				nextDistantRoarTime = time + Random.Range(18f, 32f);
			}
		}
		else if (num <= num3 && time >= nextCloseRoarTime)
		{
			PlayCloseRoar();
			nextCloseRoarTime = time + Random.Range(10f, 18f);
		}
	}

	public void PlayDistantRoar()
	{
		EnsureVoidAudioProfile();
		if ((Object)(object)undulationCtrl == (Object)null)
		{
			undulationCtrl = ((Component)this).GetComponent<SpineUndulationController>();
		}
		if ((Object)(object)undulationCtrl != (Object)null)
		{
			undulationCtrl.TriggerRoarJawAnimation(2.8f);
		}
		if (UpdateUnderwaterAttenuationAndMuffling(out var distToListener))
		{
			bool flag = (Object)(object)ai != (Object)null && ai.isVoidTitan;
			AudioClip val = ((flag && (Object)(object)VoidDistantRoarClip != (Object)null) ? VoidDistantRoarClip : DistantRoarClip);
			if ((Object)(object)val != (Object)null && (Object)(object)audioSource3D != (Object)null)
			{
				audioSource3D.pitch = (flag ? Random.Range(0.72f, 0.82f) : Random.Range(0.8f, 0.9f));
				audioSource3D.volume = currentDistanceVolume;
				audioSource3D.PlayOneShot(val);
				UpdateUnderwaterAttenuationAndMuffling(out distToListener);
			}
		}
	}

	public void PlayCloseRoar()
	{
		EnsureVoidAudioProfile();
		if ((Object)(object)undulationCtrl == (Object)null)
		{
			undulationCtrl = ((Component)this).GetComponent<SpineUndulationController>();
		}
		if ((Object)(object)undulationCtrl != (Object)null)
		{
			undulationCtrl.TriggerRoarJawAnimation();
		}
		if (UpdateUnderwaterAttenuationAndMuffling(out var distToListener))
		{
			bool flag = (Object)(object)ai != (Object)null && ai.isVoidTitan;
			AudioClip val = ((flag && (Object)(object)VoidCloseRoarClip != (Object)null) ? VoidCloseRoarClip : CloseRoarClip);
			if ((Object)(object)val != (Object)null && (Object)(object)audioSource3D != (Object)null)
			{
				audioSource3D.pitch = (flag ? Random.Range(0.74f, 0.84f) : Random.Range(0.82f, 0.92f));
				audioSource3D.volume = currentDistanceVolume;
				audioSource3D.PlayOneShot(val);
				UpdateUnderwaterAttenuationAndMuffling(out distToListener);
			}
		}
	}

	public void PlayAttackScream()
	{
		EnsureVoidAudioProfile();
		if ((Object)(object)undulationCtrl == (Object)null)
		{
			undulationCtrl = ((Component)this).GetComponent<SpineUndulationController>();
		}
		if ((Object)(object)undulationCtrl != (Object)null)
		{
			undulationCtrl.TriggerRoarJawAnimation(3.8f);
		}
		if (UpdateUnderwaterAttenuationAndMuffling(out var distToListener))
		{
			bool flag = (Object)(object)ai != (Object)null && ai.isVoidTitan;
			AudioClip val = ((flag && (Object)(object)VoidAttackRoarClip != (Object)null) ? VoidAttackRoarClip : AttackScreamClip);
			if ((Object)(object)val != (Object)null && (Object)(object)audioSourceGlobal != (Object)null)
			{
				audioSourceGlobal.pitch = (flag ? Random.Range(0.76f, 0.86f) : Random.Range(0.84f, 0.94f));
				audioSourceGlobal.volume = currentDistanceVolume;
				audioSourceGlobal.PlayOneShot(val);
				UpdateUnderwaterAttenuationAndMuffling(out distToListener);
			}
			else if ((Object)(object)audioSource3D != (Object)null && (Object)(object)val != (Object)null)
			{
				audioSource3D.pitch = (flag ? 0.78f : 0.88f);
				audioSource3D.volume = currentDistanceVolume;
				audioSource3D.PlayOneShot(val);
				UpdateUnderwaterAttenuationAndMuffling(out distToListener);
			}
		}
	}

	public void PlayVehicleGrabSound()
	{
		if (UpdateUnderwaterAttenuationAndMuffling(out var distToListener) && !(distToListener > 250f) && (Object)(object)VehicleGrabClip != (Object)null && (Object)(object)audioSourceChew != (Object)null)
		{
			audioSourceChew.clip = VehicleGrabClip;
			audioSourceChew.volume = currentDistanceVolume;
			audioSourceChew.pitch = (((Object)(object)ai != (Object)null && ai.isVoidTitan) ? Random.Range(0.8f, 0.88f) : Random.Range(0.88f, 0.98f));
			audioSourceChew.Play();
		}
	}

	public void StopVehicleGrabSound()
	{
		if ((Object)(object)audioSourceChew != (Object)null)
		{
			if (audioSourceChew.isPlaying)
			{
				audioSourceChew.Stop();
			}
			audioSourceChew.clip = null;
			audioSourceChew.volume = 0f;
		}
	}

	private void OnDisable()
	{
		StopVehicleGrabSound();
	}

	public void PlayDuelRoar()
	{
		EnsureVoidAudioProfile();
		if ((Object)(object)undulationCtrl == (Object)null)
		{
			undulationCtrl = ((Component)this).GetComponent<SpineUndulationController>();
		}
		if ((Object)(object)undulationCtrl != (Object)null)
		{
			undulationCtrl.TriggerRoarJawAnimation(3.2f);
		}
		if (UpdateUnderwaterAttenuationAndMuffling(out var distToListener))
		{
			bool flag = (Object)(object)ai != (Object)null && ai.isVoidTitan;
			AudioClip val = ((flag && (Object)(object)VoidDeathDuelRoarClip != (Object)null) ? VoidDeathDuelRoarClip : LeviathanDuelClip);
			if ((Object)(object)val != (Object)null && (Object)(object)audioSourceGlobal != (Object)null)
			{
				audioSourceGlobal.pitch = (flag ? Random.Range(0.7f, 0.8f) : Random.Range(0.78f, 0.88f));
				audioSourceGlobal.volume = currentDistanceVolume;
				audioSourceGlobal.PlayOneShot(val);
				UpdateUnderwaterAttenuationAndMuffling(out distToListener);
			}
			else
			{
				PlayAttackScream();
			}
		}
	}

	[IteratorStateMachine(typeof(_003CLoadAudioClips_003Ed__38))]
	public static IEnumerator LoadAudioClips(string assetsDir)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CLoadAudioClips_003Ed__38(0)
		{
			assetsDir = assetsDir
		};
	}
}
