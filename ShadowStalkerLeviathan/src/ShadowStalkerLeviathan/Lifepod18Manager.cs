using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using BepInEx.Logging;
using Story;
using UWE;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;
using MainModule = UnityEngine.ParticleSystem.MainModule;
using MinMaxCurve = UnityEngine.ParticleSystem.MinMaxCurve;
using MinMaxGradient = UnityEngine.ParticleSystem.MinMaxGradient;
using EmissionModule = UnityEngine.ParticleSystem.EmissionModule;
using ShapeModule = UnityEngine.ParticleSystem.ShapeModule;
using ColorOverLifetimeModule = UnityEngine.ParticleSystem.ColorOverLifetimeModule;
using TextType = HandReticle.TextType;
using Button = GameInput.Button;
using IconType = HandReticle.IconType;

namespace ShadowStalkerLeviathanMod;

public class Lifepod18Manager : MonoBehaviour
{
	private class Lifepod18AbandonedPdaTarget : HandTarget, IHandTarget
	{
		public GameObject pdaRootObject;

		private bool collected;

		public void OnHandHover(GUIHand hand)
		{
			if (!collected && ((Behaviour)this).enabled)
			{
				HandReticle.main.SetText((TextType)0, "SurvivorPDA", true, (Button)4);
				HandReticle.main.SetText((TextType)1, "Tooltip_SurvivorPDA", true, (Button)44);
				HandReticle.main.SetIcon((IconType)2, 1f);
			}
		}

		public void OnHandClick(GUIHand hand)
		{
			if (!collected && ((Behaviour)this).enabled)
			{
				collected = true;
				PDAEncyclopedia.AddAndPlaySound("Lifepod18Voicelog");
				PDALog.Add("ShadowStalker_Lifepod18_Distress", true);
				if ((Object)(object)StoryGoalManager.main != (Object)null)
				{
					StoryGoalManager.main.OnGoalComplete("ShadowStalker_Lifepod18_Distress");
				}
				Object.Destroy((Object)(object)(((Object)(object)pdaRootObject != (Object)null) ? pdaRootObject : ((Component)this).gameObject));
			}
		}
	}

	private class Lifepod18BrokenRadioTarget : HandTarget, IHandTarget
	{
		public ParticleSystem sparkParticles;

		public Light sparkLight;

		private float nextAutoSparkTime;

		private float lightDecay;

		private float lastClickMsgTime = -10f;

		private void Start()
		{
			nextAutoSparkTime = Time.time + Random.Range(0.8f, 2.2f);
		}

		private void Update()
		{
			if (Time.time >= nextAutoSparkTime)
			{
				TriggerSparkBurst(Random.Range(7, 15));
				nextAutoSparkTime = Time.time + Random.Range(1.6f, 3.8f);
			}
			if ((Object)(object)sparkLight != (Object)null)
			{
				if (lightDecay > 0f)
				{
					lightDecay = Mathf.Max(0f, lightDecay - Time.deltaTime * 5.2f);
					sparkLight.intensity = 2.6f * lightDecay * (0.75f + 0.25f * Mathf.Sin(Time.time * 48f));
				}
				else
				{
					sparkLight.intensity = 0f;
				}
			}
		}

		private void TriggerSparkBurst(int count)
		{
			if ((Object)(object)sparkParticles != (Object)null)
			{
				sparkParticles.Emit(count);
			}
			lightDecay = 1f;
			if ((Object)(object)sparkLight != (Object)null)
			{
				sparkLight.color = ((Random.value < 0.65f) ? new Color(0.45f, 0.85f, 1f) : new Color(1f, 0.62f, 0.16f));
			}
		}

		public void OnHandHover(GUIHand hand)
		{
			if (((Behaviour)this).enabled)
			{
				HandReticle.main.SetText((TextType)0, "Lifepod18_BrokenRadio_Title", true, (Button)4);
				HandReticle.main.SetText((TextType)1, "Lifepod18_BrokenRadio_Sub", true, (Button)44);
				HandReticle.main.SetIcon((IconType)2, 1f);
			}
		}

		public void OnHandClick(GUIHand hand)
		{
			if (((Behaviour)this).enabled)
			{
				TriggerSparkBurst(22);
				if (Time.time - lastClickMsgTime > 3.5f)
				{
					lastClickMsgTime = Time.time;
					ErrorMessage.AddMessage(LocalizationRegistrar.Translate("Radio transceiver destroyed — unable to repair."));
				}
			}
		}
	}

	private class Lifepod18LightFlicker : MonoBehaviour
	{
		public Light targetLight;

		private void Update()
		{
			if (!((Object)(object)targetLight == (Object)null))
			{
				float time = Time.time;
				float num = 0.55f + 0.45f * Mathf.Sin(time * 2.4f);
				float num2 = ((Mathf.Sin(time * 23.7f) * Mathf.Sin(time * 41.3f) > 0.72f) ? 0.15f : 1f);
				targetLight.intensity = 2.1f * num * num2;
			}
		}
	}

	private class Lifepod18ScaleTracker : MonoBehaviour
	{
		private Transform podTransform;

		private Pickupable pickupable;

		private bool collected;

		public void Initialize(Transform pod)
		{
			podTransform = pod;
			pickupable = ((Component)this).GetComponent<Pickupable>();
			if ((Object)(object)pickupable != (Object)null)
			{
				pickupable.activateRigidbodyWhenDropped = true;
				pickupable.pickedUpEvent.AddHandler((Object)(object)this, (UWE.Event<Pickupable>.HandleFunction)OnScalePickedUp);
			}
		}

		private void OnScalePickedUp(Pickupable p)
		{
			if (!collected)
			{
				MarkCollected();
			}
		}

		private void Update()
		{
			if (!collected && !((Object)(object)pickupable == (Object)null) && (pickupable.attached || !pickupable.isPickupable))
			{
				MarkCollected();
			}
		}

		private void OnDestroy()
		{
			if ((Object)(object)pickupable != (Object)null)
			{
				pickupable.pickedUpEvent.RemoveHandler((Object)(object)this, (UWE.Event<Pickupable>.HandleFunction)OnScalePickedUp);
			}
		}

		private void MarkCollected()
		{
			collected = true;
			WorldForces component = ((Component)this).GetComponent<WorldForces>();
			if ((Object)(object)component != (Object)null)
			{
				((Behaviour)component).enabled = true;
			}
			if ((Object)(object)StoryGoalManager.main != (Object)null)
			{
				StoryGoalManager.main.OnGoalComplete("ShadowStalker_Lifepod18_ScaleCollected");
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003CSpawnBrokenRadioInsidePodCoroutine_003Ed__36 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject podGo;

		private CoroutineTask<GameObject> _003Ctask_003E5__2;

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
		public _003CSpawnBrokenRadioInsidePodCoroutine_003Ed__36(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Ctask_003E5__2 = null;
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
				if ((Object)(object)podGo == (Object)null)
				{
					return false;
				}
				_003Ctask_003E5__2 = CraftData.GetPrefabForTechTypeAsync((TechType)1533, false);
				_003C_003E2__current = _003Ctask_003E5__2;
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				GameObject result = _003Ctask_003E5__2.GetResult();
				if ((Object)(object)result == (Object)null)
				{
					if (Plugin.ModLogger != null)
					{
						Plugin.ModLogger.LogWarning((object)"[Lifepod18] Failed to load vanilla TechType.Radio prefab.");
					}
					return false;
				}
				bool activeSelf = result.activeSelf;
				GameObject val = null;
				try
				{
					if (activeSelf)
					{
						result.SetActive(false);
					}
					val = Object.Instantiate<GameObject>(result);
				}
				finally
				{
					if (activeSelf && (Object)(object)result != (Object)null)
					{
						result.SetActive(true);
					}
				}
				if ((Object)(object)val == (Object)null)
				{
					return false;
				}
				((Object)val).name = "Lifepod18_BrokenRadio";
				Type[] array = new Type[10]
				{
					typeof(Radio),
					typeof(Constructable),
					typeof(ConstructableBounds),
					typeof(LiveMixin),
					typeof(LargeWorldEntity),
					typeof(PrefabIdentifier),
					typeof(TechTag),
					typeof(StoryHandTarget),
					typeof(FMOD_CustomLoopingEmitter),
					typeof(FMOD_CustomEmitter)
				};
				for (int i = 0; i < array.Length; i++)
				{
					Component[] componentsInChildren = val.GetComponentsInChildren(array[i], true);
					for (int j = 0; j < componentsInChildren.Length; j++)
					{
						if ((Object)(object)componentsInChildren[j] != (Object)null)
						{
							Object.DestroyImmediate((Object)(object)componentsInChildren[j]);
						}
					}
				}
				Transform val2 = FindChildRecursive(val.transform, "Builder Trigger");
				if ((Object)(object)val2 != (Object)null)
				{
					Object.DestroyImmediate((Object)(object)((Component)val2).gameObject);
				}
				Transform val3 = FindChildRecursive(val.transform, "xFlare");
				if ((Object)(object)val3 != (Object)null)
				{
					Object.DestroyImmediate((Object)(object)((Component)val3).gameObject);
				}
				Transform val4 = FindChildRecursive(podGo.transform, "life_pod_wall_panel_01_base");
				Vector3 val5 = podGo.transform.TransformPoint(new Vector3(0f, 1.85f, -0.35f));
				Vector3 up = podGo.transform.up;
				Vector3 val7;
				Quaternion rotation;
				Vector3 val8;
				if ((Object)(object)val4 != (Object)null)
				{
					Vector3 val6 = Vector3.ProjectOnPlane(val5 - val4.position, up);
					if ((val6).sqrMagnitude < 0.01f)
					{
						val6 = podGo.transform.forward;
					}
					(val6).Normalize();
					val7 = val4.position + val6 * 0.18f + up * 0.28f;
					rotation = Quaternion.LookRotation(val6, up) * Quaternion.Euler(14f, -8f, -19f);
				}
				else
				{
					val7 = podGo.transform.TransformPoint(new Vector3(-1.18f, 1.9f, 1.48f));
					val8 = Vector3.ProjectOnPlane(val5 - val7, up);
					rotation = Quaternion.LookRotation((val8).normalized, up) * Quaternion.Euler(14f, -8f, -19f);
				}
				val.transform.SetParent(podGo.transform, true);
				val.transform.position = val7;
				val.transform.rotation = rotation;
				val.transform.localScale = Vector3.one * 0.92f;
				Renderer[] componentsInChildren2 = val.GetComponentsInChildren<Renderer>(true);
				foreach (Renderer val9 in componentsInChildren2)
				{
					if ((Object)(object)val9 == (Object)null)
					{
						continue;
					}
					Material[] materials = val9.materials;
					for (int l = 0; l < materials.Length; l++)
					{
						if (!((Object)(object)materials[l] == (Object)null))
						{
							Material val10 = new Material(materials[l]);
							val10.color = new Color(0.34f, 0.31f, 0.3f, 1f);
							if (val10.HasProperty("_Color"))
							{
								val10.SetColor("_Color", new Color(0.34f, 0.31f, 0.3f, 1f));
							}
							if (val10.HasProperty("_GlowColor"))
							{
								val10.SetColor("_GlowColor", new Color(0.95f, 0.16f, 0.05f, 1f));
							}
							if (val10.HasProperty("_GlowStrength"))
							{
								val10.SetFloat("_GlowStrength", 0.35f);
							}
							if (val10.HasProperty("_GlowStrengthNight"))
							{
								val10.SetFloat("_GlowStrengthNight", 0.45f);
							}
							materials[l] = val10;
						}
					}
					val9.materials = materials;
				}
				BoxCollider val11 = val.GetComponent<BoxCollider>();
				if ((Object)(object)val11 == (Object)null)
				{
					val11 = val.AddComponent<BoxCollider>();
				}
				((Collider)val11).isTrigger = false;
				val11.center = new Vector3(0f, 0.12f, 0.16f);
				val11.size = new Vector3(0.6f, 0.85f, 0.34f);
				GameObject val12 = new GameObject("BrokenRadio_Sparks");
				val12.transform.SetParent(val.transform, false);
				val12.transform.localPosition = new Vector3(0.06f, 0.14f, 0.24f);
				val12.transform.localRotation = Quaternion.identity;
				ParticleSystem val13 = val12.AddComponent<ParticleSystem>();
				MainModule main = val13.main;
				(main).duration = 2.5f;
				(main).loop = true;
				(main).startLifetime = new MinMaxCurve(0.28f, 0.65f);
				(main).startSpeed = new MinMaxCurve(0.9f, 2.4f);
				(main).startSize = new MinMaxCurve(0.035f, 0.075f);
				(main).startColor = new MinMaxGradient(new Color(0.55f, 0.9f, 1f, 1f), new Color(1f, 0.68f, 0.18f, 1f));
				(main).gravityModifier = (MinMaxCurve)0.45f;
				(main).simulationSpace = (ParticleSystemSimulationSpace)1;
				(main).maxParticles = 45;
				EmissionModule emission = val13.emission;
				(emission).rateOverTime = (MinMaxCurve)0f;
				ShapeModule shape = val13.shape;
				(shape).shapeType = (ParticleSystemShapeType)4;
				(shape).angle = 38f;
				(shape).radius = 0.08f;
				ParticleSystemRenderer component = val12.GetComponent<ParticleSystemRenderer>();
				if ((Object)(object)component != (Object)null)
				{
					((Renderer)component).sharedMaterial = GetOrCreateSparkMaterial();
				}
				GameObject val14 = new GameObject("BrokenRadio_SparkLight");
				val14.transform.SetParent(val.transform, false);
				val14.transform.localPosition = new Vector3(0.06f, 0.14f, 0.3f);
				Light val15 = val14.AddComponent<Light>();
				val15.type = (LightType)2;
				val15.color = new Color(0.5f, 0.85f, 1f);
				val15.intensity = 0f;
				val15.range = 4.2f;
				val15.shadows = (LightShadows)0;
				Lifepod18BrokenRadioTarget lifepod18BrokenRadioTarget = val.AddComponent<Lifepod18BrokenRadioTarget>();
				lifepod18BrokenRadioTarget.sparkParticles = val13;
				lifepod18BrokenRadioTarget.sparkLight = val15;
				val.SetActive(true);
				return false;
			}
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
	private sealed class _003CSpawnLifepod18Coroutine_003Ed__31 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Lifepod18Manager _003C_003E4__this;

		public bool forceRespawnItems;

		private IPrefabRequest _003CpodReq_003E5__2;

		private Vector3 _003CspawnPos_003E5__3;

		private GameObject _003CpodGo_003E5__4;

		private bool _003CpdaAlreadyCollected_003E5__5;

		private bool _003CscaleAlreadyCollected_003E5__6;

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
		public _003CSpawnLifepod18Coroutine_003Ed__31(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || (uint)(num - 1) <= 3u)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
			_003CpodReq_003E5__2 = null;
			_003CpodGo_003E5__4 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			bool result;
			try
			{
				int num = _003C_003E1__state;
				Lifepod18Manager lifepod18Manager = _003C_003E4__this;
				switch (num)
				{
				default:
					result = false;
					goto end_IL_0000;
				case 0:
					_003C_003E1__state = -1;
					if (lifepod18Manager.isSpawning)
					{
						result = false;
					}
					else
					{
						lifepod18Manager.isSpawning = true;
						_003C_003E1__state = -3;
						if (!TryFindGrandReefSeabed(DefaultGrandReefPos.x, DefaultGrandReefPos.z, out var bestPos))
						{
							lifepod18Manager.isSpawning = false;
							result = false;
							break;
						}
						lifepod18Manager.resolvedGroundPos = bestPos;
						lifepod18Manager.hasResolvedGroundPos = true;
						if ((Object)(object)lifepod18Manager.signalPingHost != (Object)null)
						{
							lifepod18Manager.signalPingHost.transform.position = lifepod18Manager.resolvedGroundPos + Vector3.up * 2.2f;
						}
						_003CpodReq_003E5__2 = PrefabDatabase.GetPrefabForFilenameAsync("WorldEntities/Environment/Wrecks/life_pod_exploded_17.prefab");
						_003C_003E2__current = _003CpodReq_003E5__2;
						_003C_003E1__state = 1;
						result = true;
					}
					goto end_IL_0000;
				case 1:
				{
					_003C_003E1__state = -3;
					GameObject val2 = default(GameObject);
					if (!_003CpodReq_003E5__2.TryGetPrefab(out val2) || (Object)(object)val2 == (Object)null)
					{
						if (Plugin.ModLogger != null)
						{
							Plugin.ModLogger.LogError((object)"[Lifepod18] Failed to load vanilla broken Lifepod prefab: WorldEntities/Environment/Wrecks/life_pod_exploded_17.prefab");
						}
						result = false;
						break;
					}
					_003CspawnPos_003E5__3 = lifepod18Manager.resolvedGroundPos + new Vector3(0f, -0.15f, 0f);
					Quaternion val3 = Quaternion.Euler(9.5f, 142f, -12.5f);
					bool activeSelf = val2.activeSelf;
					_003CpodGo_003E5__4 = null;
					try
					{
						if (activeSelf)
						{
							val2.SetActive(false);
						}
						_003CpodGo_003E5__4 = Object.Instantiate<GameObject>(val2, _003CspawnPos_003E5__3, val3);
					}
					finally
					{
						if (activeSelf && (Object)(object)val2 != (Object)null)
						{
							val2.SetActive(true);
						}
					}
					if ((Object)(object)_003CpodGo_003E5__4 == (Object)null)
					{
						result = false;
						break;
					}
					((Object)_003CpodGo_003E5__4).name = "Lifepod_18_GrandReef";
					LargeWorldEntity component = _003CpodGo_003E5__4.GetComponent<LargeWorldEntity>();
					if ((Object)(object)component != (Object)null)
					{
						Object.DestroyImmediate((Object)(object)component);
					}
					PrefabIdentifier component2 = _003CpodGo_003E5__4.GetComponent<PrefabIdentifier>();
					if ((Object)(object)component2 != (Object)null)
					{
						Object.DestroyImmediate((Object)(object)component2);
					}
					ApplyLifepod18Decals(_003CpodGo_003E5__4);
					_003CpodGo_003E5__4.SetActive(true);
					lifepod18Manager.lifepodInstance = _003CpodGo_003E5__4;
					GameObject val4 = new GameObject("Lifepod18_EmergencyLight");
					val4.transform.SetParent(_003CpodGo_003E5__4.transform, false);
					val4.transform.localPosition = new Vector3(0f, 1.85f, -0.35f);
					Light val5 = val4.AddComponent<Light>();
					val5.type = (LightType)2;
					val5.color = new Color(1f, 0.28f, 0.14f);
					val5.intensity = 2f;
					val5.range = 14f;
					val5.shadows = (LightShadows)0;
					val4.AddComponent<Lifepod18LightFlicker>().targetLight = val5;
					_003CpdaAlreadyCollected_003E5__5 = !forceRespawnItems && PDALog.Contains("ShadowStalker_Lifepod18_Distress");
					if (_003CpdaAlreadyCollected_003E5__5)
					{
						goto IL_0320;
					}
					_003C_003E2__current = ((MonoBehaviour)lifepod18Manager).StartCoroutine(lifepod18Manager.SpawnLyingPdaInsidePodCoroutine(_003CpodGo_003E5__4));
					_003C_003E1__state = 2;
					result = true;
					goto end_IL_0000;
				}
				case 2:
					_003C_003E1__state = -3;
					goto IL_0320;
				case 3:
					_003C_003E1__state = -3;
					goto IL_0383;
				case 4:
					{
						_003C_003E1__state = -3;
						_003CpodReq_003E5__2 = null;
						_003CpodGo_003E5__4 = null;
						_003C_003Em__Finally1();
						result = false;
						goto end_IL_0000;
					}
					IL_0320:
					_003CscaleAlreadyCollected_003E5__6 = !forceRespawnItems && (Object)(object)StoryGoalManager.main != (Object)null && StoryGoalManager.main.IsGoalComplete("ShadowStalker_Lifepod18_ScaleCollected");
					if (_003CscaleAlreadyCollected_003E5__6)
					{
						goto IL_0383;
					}
					_003C_003E2__current = ((MonoBehaviour)lifepod18Manager).StartCoroutine(lifepod18Manager.SpawnStalkerScaleInsidePodCoroutine(_003CpodGo_003E5__4));
					_003C_003E1__state = 3;
					result = true;
					goto end_IL_0000;
					IL_0383:
					_003C_003E2__current = ((MonoBehaviour)lifepod18Manager).StartCoroutine(lifepod18Manager.SpawnBrokenRadioInsidePodCoroutine(_003CpodGo_003E5__4));
					_003C_003E1__state = 4;
					result = true;
					goto end_IL_0000;
				}
				_003C_003Em__Finally1();
				end_IL_0000:;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
			return result;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			_003C_003E4__this.isSpawning = false;
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CSpawnLyingPdaInsidePodCoroutine_003Ed__32 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject podGo;

		private IPrefabRequest _003CpdaReq_003E5__2;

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
		public _003CSpawnLyingPdaInsidePodCoroutine_003Ed__32(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CpdaReq_003E5__2 = null;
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
				if ((Object)(object)podGo == (Object)null)
				{
					return false;
				}
				_003CpdaReq_003E5__2 = PrefabDatabase.GetPrefabForFilenameAsync("WorldEntities/Environment/Wrecks/PDAs/EscapePod_12_PDA.prefab");
				_003C_003E2__current = _003CpdaReq_003E5__2;
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				GameObject val = default(GameObject);
				if (!_003CpdaReq_003E5__2.TryGetPrefab(out val) || (Object)(object)val == (Object)null)
				{
					if (Plugin.ModLogger != null)
					{
						Plugin.ModLogger.LogError((object)"[Lifepod18] Failed to load vanilla lying PDA prefab: WorldEntities/Environment/Wrecks/PDAs/EscapePod_12_PDA.prefab");
					}
					return false;
				}
				bool activeSelf = val.activeSelf;
				GameObject val2 = null;
				try
				{
					if (activeSelf)
					{
						val.SetActive(false);
					}
					val2 = Object.Instantiate<GameObject>(val);
				}
				finally
				{
					if (activeSelf && (Object)(object)val != (Object)null)
					{
						val.SetActive(true);
					}
				}
				if ((Object)(object)val2 == (Object)null)
				{
					return false;
				}
				((Object)val2).name = "Lifepod_18_Distress_PDA";
				val2.transform.SetParent(podGo.transform, false);
				val2.transform.localPosition = new Vector3(0.32f, 0.72f, -0.96f);
				val2.transform.localRotation = new Quaternion(0f, 0.87f, 0f, -0.5f);
				LargeWorldEntity component = val2.GetComponent<LargeWorldEntity>();
				if ((Object)(object)component != (Object)null)
				{
					Object.DestroyImmediate((Object)(object)component);
				}
				PrefabIdentifier component2 = val2.GetComponent<PrefabIdentifier>();
				if ((Object)(object)component2 != (Object)null)
				{
					Object.DestroyImmediate((Object)(object)component2);
				}
				Transform val3 = val2.transform.Find("PDALight(Placeholder)");
				if ((Object)(object)val3 != (Object)null)
				{
					Object.DestroyImmediate((Object)(object)((Component)val3).gameObject);
				}
				GameObject val4 = new GameObject("PDA_ScreenGlow");
				val4.transform.SetParent(val2.transform, false);
				val4.transform.localPosition = new Vector3(0f, 0.16f, 0f);
				Light obj = val4.AddComponent<Light>();
				obj.type = (LightType)2;
				obj.color = new Color(0.24f, 0.82f, 1f);
				obj.intensity = 1.45f;
				obj.range = 2.8f;
				obj.shadows = (LightShadows)0;
				BoxCollider val5 = val2.GetComponent<BoxCollider>();
				if ((Object)(object)val5 == (Object)null)
				{
					val5 = val2.AddComponent<BoxCollider>();
				}
				((Collider)val5).isTrigger = false;
				val5.center = new Vector3(0f, 0.08f, 0.12f);
				val5.size = new Vector3(0.46f, 0.28f, 0.56f);
				StoryHandTarget[] componentsInChildren = val2.GetComponentsInChildren<StoryHandTarget>(true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					if ((Object)(object)componentsInChildren[i] != (Object)null)
					{
						Object.DestroyImmediate((Object)(object)componentsInChildren[i]);
					}
				}
				val2.AddComponent<Lifepod18AbandonedPdaTarget>().pdaRootObject = val2;
				val2.SetActive(true);
				return false;
			}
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
	private sealed class _003CSpawnStalkerScaleInsidePodCoroutine_003Ed__33 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject podGo;

		private CoroutineTask<GameObject> _003Ctask_003E5__2;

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
		public _003CSpawnStalkerScaleInsidePodCoroutine_003Ed__33(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Ctask_003E5__2 = null;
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
				if ((Object)(object)podGo == (Object)null || (int)StalkerScalePrefab.TechType == 0)
				{
					return false;
				}
				_003Ctask_003E5__2 = CraftData.GetPrefabForTechTypeAsync(StalkerScalePrefab.TechType, false);
				_003C_003E2__current = _003Ctask_003E5__2;
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				GameObject result = _003Ctask_003E5__2.GetResult();
				if ((Object)(object)result == (Object)null)
				{
					if (Plugin.ModLogger != null)
					{
						Plugin.ModLogger.LogError((object)"[Lifepod18] Failed to load StalkerScale prefab.");
					}
					return false;
				}
				Vector3 val = podGo.transform.TransformPoint(new Vector3(-0.48f, 0.78f, -0.62f));
				Quaternion val2 = podGo.transform.rotation * Quaternion.Euler(8f, 38f, -14f);
				GameObject val3 = Object.Instantiate<GameObject>(result, val, val2);
				if ((Object)(object)val3 == (Object)null)
				{
					return false;
				}
				((Object)val3).name = "Lifepod18_StalkerScale";
				LargeWorldEntity component = val3.GetComponent<LargeWorldEntity>();
				if ((Object)(object)component != (Object)null)
				{
					Object.DestroyImmediate((Object)(object)component);
				}
				Rigidbody component2 = val3.GetComponent<Rigidbody>();
				if ((Object)(object)component2 != (Object)null)
				{
					component2.isKinematic = true;
					component2.velocity = Vector3.zero;
				}
				WorldForces component3 = val3.GetComponent<WorldForces>();
				if ((Object)(object)component3 != (Object)null)
				{
					((Behaviour)component3).enabled = false;
				}
				val3.AddComponent<Lifepod18ScaleTracker>().Initialize(podGo.transform);
				val3.SetActive(true);
				return false;
			}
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
	private sealed class _003CTeleportAndEnsureSpawnedCoroutine_003Ed__27 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Lifepod18Manager _003C_003E4__this;

		private float _003CwaitEnd_003E5__2;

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
		public _003CTeleportAndEnsureSpawnedCoroutine_003Ed__27(int _003C_003E1__state)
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
			int num = _003C_003E1__state;
			Lifepod18Manager lifepod18Manager = _003C_003E4__this;
			Vector3 bestPos;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				if ((Object)(object)Player.main == (Object)null)
				{
					return false;
				}
				Vector3 val = (lifepod18Manager.hasResolvedGroundPos ? lifepod18Manager.resolvedGroundPos : DefaultGrandReefPos);
				Vector3 position = default(Vector3);
				position = new Vector3(val.x + 15f, val.y + 8f, val.z + 12f);
				Player.main.SetPosition(position);
				Player.main.OnPlayerPositionCheat();
				ErrorMessage.AddDebug("<color=#ff6633>[Lifepod 18]</color> Warping to Grand Reef (~300m) and locating Lifepod 18...");
				_003CwaitEnd_003E5__2 = Time.time + 2.2f;
				goto IL_00ec;
			}
			case 1:
				_003C_003E1__state = -1;
				goto IL_00ec;
			case 2:
				_003C_003E1__state = -1;
				break;
			case 3:
				{
					_003C_003E1__state = -1;
					goto IL_014b;
				}
				IL_00ec:
				if (Time.time < _003CwaitEnd_003E5__2 && !TryFindGrandReefSeabed(DefaultGrandReefPos.x, DefaultGrandReefPos.z, out bestPos))
				{
					_003C_003E2__current = (object)new WaitForSeconds(0.25f);
					_003C_003E1__state = 1;
					return true;
				}
				if ((Object)(object)lifepod18Manager.lifepodInstance == (Object)null && !lifepod18Manager.isSpawning)
				{
					_003C_003E2__current = ((MonoBehaviour)lifepod18Manager).StartCoroutine(lifepod18Manager.SpawnLifepod18Coroutine(forceRespawnItems: false));
					_003C_003E1__state = 2;
					return true;
				}
				goto IL_014b;
				IL_014b:
				if (lifepod18Manager.isSpawning)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 3;
					return true;
				}
				break;
			}
			if ((Object)(object)lifepod18Manager.lifepodInstance != (Object)null && (Object)(object)Player.main != (Object)null)
			{
				Vector3 position2 = lifepod18Manager.lifepodInstance.transform.position;
				Vector3 val2 = position2 + lifepod18Manager.lifepodInstance.transform.forward * 10.5f + Vector3.up * 3.2f;
				Player.main.SetPosition(val2);
				Player.main.OnPlayerPositionCheat();
				if ((Object)(object)MainCameraControl.main != (Object)null)
				{
					Vector3 val3 = position2 + Vector3.up * 1.4f - val2;
					Vector3 normalized = (val3).normalized;
					if ((normalized).sqrMagnitude > 0.01f)
					{
						((Component)Player.main).transform.rotation = Quaternion.LookRotation(new Vector3(normalized.x, 0f, normalized.z), Vector3.up);
					}
				}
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

	public const string ScaleCollectedGoalKey = "ShadowStalker_Lifepod18_ScaleCollected";

	private const string BrokenLifepodPrefabPath = "WorldEntities/Environment/Wrecks/life_pod_exploded_17.prefab";

	private const string LyingPdaPrefabPath = "WorldEntities/Environment/Wrecks/PDAs/EscapePod_12_PDA.prefab";

	public static readonly Vector3 DefaultGrandReefPos = new Vector3(-515f, -300f, -1120f);

	private const float LocalSignalTriggerRadius = 300f;

	private const float ActivationDistanceXZ = 245f;

	private GameObject lifepodInstance;

	private GameObject signalPingHost;

	private bool isSpawning;

	private bool hasResolvedGroundPos;

	private Vector3 resolvedGroundPos = DefaultGrandReefPos;

	private float nextCheckTime;

	private static Texture2D cachedLifepod18DecalTex;

	private static Texture2D cachedSparkDotTex;

	private static Material cachedSparkMat;

	public static Lifepod18Manager Instance { get; private set; }

	public static bool IsPlayerInsideLifepod18(Player player = null)
	{
		if ((Object)(object)player == (Object)null)
		{
			player = Player.main;
		}
		if ((Object)(object)player == (Object)null || (Object)(object)Instance == (Object)null || (Object)(object)Instance.lifepodInstance == (Object)null)
		{
			return false;
		}
		Transform transform = Instance.lifepodInstance.transform;
		if ((Object)(object)transform == (Object)null)
		{
			return false;
		}
		Vector3 val = ((Component)player).transform.position - transform.position;
		if ((val).sqrMagnitude > 36f)
		{
			return false;
		}
		Vector3 val2 = transform.InverseTransformPoint(((Component)player).transform.position);
		if (val2.x * val2.x + val2.z * val2.z <= 9.922501f && val2.y >= -0.45f && val2.y <= 3.95f)
		{
			return true;
		}
		Vector3 val3 = (((Object)(object)MainCamera.camera != (Object)null) ? ((Component)MainCamera.camera).transform.position : (((Component)player).transform.position + Vector3.up * 0.65f));
		Vector3 val4 = transform.InverseTransformPoint(val3);
		if (val4.x * val4.x + val4.z * val4.z <= 9f && val4.y >= -0.35f)
		{
			return val4.y <= 3.95f;
		}
		return false;
	}

	public static bool TryGetLifepod18WorldCenter(out Vector3 center)
	{
		if ((Object)(object)Instance != (Object)null && (Object)(object)Instance.lifepodInstance != (Object)null)
		{
			center = Instance.lifepodInstance.transform.TransformPoint(new Vector3(0f, 1.8f, 0f));
			return true;
		}
		center = Vector3.zero;
		return false;
	}

	public static Lifepod18Manager EnsureAttachedToPlugin()
	{
		if ((Object)(object)Instance != (Object)null)
		{
			return Instance;
		}
		if ((Object)(object)Plugin.Instance != (Object)null && (Object)(object)((Component)Plugin.Instance).gameObject != (Object)null)
		{
			GameObject gameObject = ((Component)Plugin.Instance).gameObject;
			if ((Object)(object)gameObject.GetComponent<SceneCleanerPreserve>() == (Object)null)
			{
				gameObject.AddComponent<SceneCleanerPreserve>();
			}
			Lifepod18Manager component = gameObject.GetComponent<Lifepod18Manager>();
			Instance = (((Object)(object)component != (Object)null) ? component : gameObject.AddComponent<Lifepod18Manager>());
			return Instance;
		}
		GameObject val = new GameObject("ShadowStalker_Lifepod18Manager")
		{
			hideFlags = (HideFlags)61
		};
		val.AddComponent<SceneCleanerPreserve>();
		Object.DontDestroyOnLoad((Object)val);
		Instance = val.AddComponent<Lifepod18Manager>();
		return Instance;
	}

	private void Update()
	{
		if (Time.time < nextCheckTime)
		{
			return;
		}
		nextCheckTime = Time.time + 1.5f;
		if (!((Object)(object)Player.main != (Object)null) || !((Object)(object)LargeWorldStreamer.main != (Object)null) || !LargeWorldStreamer.main.IsReady() || WaitScreen.IsWaiting)
		{
			if ((Object)(object)lifepodInstance != (Object)null || (Object)(object)signalPingHost != (Object)null)
			{
				CleanupSessionObjects();
			}
			return;
		}
		Vector3 position = ((Component)Player.main).transform.position;
		Vector3 val = (hasResolvedGroundPos ? resolvedGroundPos : DefaultGrandReefPos);
		if (!PDALog.Contains("ShadowStalker_Lifepod18_LocalSignal"))
		{
			if (Vector3.Distance(position, val) <= 300f)
			{
				Plugin.TriggerLifepod18LocalSignalWarning();
				EnsureSignalPingExists();
			}
		}
		else
		{
			EnsureSignalPingExists();
		}
		if (!((Object)(object)lifepodInstance != (Object)null) && !isSpawning)
		{
			float num = position.x - val.x;
			float num2 = position.z - val.z;
			if (num * num + num2 * num2 <= 60025f)
			{
				((MonoBehaviour)this).StartCoroutine(SpawnLifepod18Coroutine(forceRespawnItems: false));
			}
		}
	}

	private void CleanupSessionObjects()
	{
		if ((Object)(object)lifepodInstance != (Object)null)
		{
			Object.Destroy((Object)(object)lifepodInstance);
			lifepodInstance = null;
		}
		if ((Object)(object)signalPingHost != (Object)null)
		{
			Object.Destroy((Object)(object)signalPingHost);
			signalPingHost = null;
		}
		isSpawning = false;
		hasResolvedGroundPos = false;
		resolvedGroundPos = DefaultGrandReefPos;
	}

	private void EnsureSignalPingExists()
	{
		if (!((Object)(object)signalPingHost != (Object)null))
		{
			GameObject val = new GameObject("Lifepod18_SignalBeacon");
			val.transform.position = (hasResolvedGroundPos ? resolvedGroundPos : DefaultGrandReefPos) + Vector3.up * 2.2f;
			val.SetActive(false);
			PingInstance obj = val.AddComponent<PingInstance>();
			obj._id = "ShadowStalker_Lifepod18_Signal";
			obj.origin = val.transform;
			obj.pingType = (PingType)7;
			obj.displayPingInManager = true;
			obj.visible = true;
			obj.visitable = true;
			obj.visitDistance = 12f;
			obj.visitDuration = 1.5f;
			obj.minDist = 12f;
			obj.range = 1f;
			obj.colorIndex = 0;
			obj.SetLabel(LocalizationRegistrar.Translate("Lifepod 18 — Local Distress Signal"));
			val.SetActive(true);
			signalPingHost = val;
		}
	}

	public void TeleportPlayerToLifepod18()
	{
		((MonoBehaviour)this).StartCoroutine(TeleportAndEnsureSpawnedCoroutine());
	}

	public void RespawnLifepod18ItemsForTesting()
	{
		if (PDALog.Contains("ShadowStalker_Lifepod18_Distress"))
		{
			PDALog.Remove("ShadowStalker_Lifepod18_Distress");
		}
		if (PDALog.Contains("ShadowStalker_Lifepod18_LocalSignal"))
		{
			PDALog.Remove("ShadowStalker_Lifepod18_LocalSignal");
		}
		if ((Object)(object)signalPingHost != (Object)null)
		{
			Object.Destroy((Object)(object)signalPingHost);
			signalPingHost = null;
		}
		if ((Object)(object)lifepodInstance != (Object)null)
		{
			Object.Destroy((Object)(object)lifepodInstance);
			lifepodInstance = null;
		}
		hasResolvedGroundPos = false;
		((MonoBehaviour)this).StartCoroutine(SpawnLifepod18Coroutine(forceRespawnItems: true));
	}

	[IteratorStateMachine(typeof(_003CTeleportAndEnsureSpawnedCoroutine_003Ed__27))]
	private IEnumerator TeleportAndEnsureSpawnedCoroutine()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CTeleportAndEnsureSpawnedCoroutine_003Ed__27(0)
		{
			_003C_003E4__this = this
		};
	}

	private static bool TryFindGrandReefSeabed(float centerX, float centerZ, out Vector3 bestPos)
	{
		Vector2[] array = (Vector2[])(object)new Vector2[9]
		{
			new Vector2(0f, 0f),
			new Vector2(18f, 0f),
			new Vector2(-18f, 0f),
			new Vector2(0f, 18f),
			new Vector2(0f, -18f),
			new Vector2(28f, 22f),
			new Vector2(-28f, 22f),
			new Vector2(28f, -22f),
			new Vector2(-28f, -22f)
		};
		bool result = false;
		float num = float.MaxValue;
		bestPos = DefaultGrandReefPos;
		for (int i = 0; i < array.Length; i++)
		{
			float num2 = centerX + array[i].x;
			float num3 = centerZ + array[i].y;
			RaycastHit[] array2 = Physics.RaycastAll(new Vector3(num2, -120f, num3), Vector3.down, 460f, -1, (QueryTriggerInteraction)1);
			for (int j = 0; j < array2.Length; j++)
			{
				Collider collider = (array2[j]).collider;
				if ((Object)(object)collider == (Object)null || (Object)(object)((Component)collider).GetComponentInParent<Player>() != (Object)null || (Object)(object)((Component)collider).GetComponentInParent<Creature>() != (Object)null || (Object)(object)((Component)collider).GetComponentInParent<Vehicle>() != (Object)null || (Object)(object)((Component)collider).GetComponentInParent<LiveMixin>() != (Object)null || (array2[j]).normal.y < 0.55f)
				{
					continue;
				}
				float y = (array2[j]).point.y;
				if (!(y > -180f) && !(y < -440f))
				{
					float num4 = Mathf.Abs(y - -300f);
					float num5 = (1f - (array2[j]).normal.y) * 40f;
					float num6 = num4 + num5;
					if (num6 < num)
					{
						num = num6;
						bestPos = (array2[j]).point;
						result = true;
					}
				}
			}
		}
		return result;
	}

	private static Texture2D GetOrLoadLifepod18DecalTexture()
	{
		if ((Object)(object)cachedLifepod18DecalTex != (Object)null)
		{
			return cachedLifepod18DecalTex;
		}
		string text = Path.Combine(Plugin.AssetsDirectory ?? "", "lifepod_18_decals.png");
		if (File.Exists(text))
		{
			cachedLifepod18DecalTex = OBJLoader.LoadTexture(text);
			if ((Object)(object)cachedLifepod18DecalTex != (Object)null)
			{
				((Texture)cachedLifepod18DecalTex).wrapMode = (TextureWrapMode)1;
			}
		}
		return cachedLifepod18DecalTex;
	}

	private static void ApplyLifepod18Decals(GameObject podGo)
	{
		Texture2D orLoadLifepod18DecalTexture = GetOrLoadLifepod18DecalTexture();
		if ((Object)(object)podGo == (Object)null || (Object)(object)orLoadLifepod18DecalTexture == (Object)null)
		{
			return;
		}
		int num = 0;
		Renderer[] componentsInChildren = podGo.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer val in componentsInChildren)
		{
			if ((Object)(object)val == (Object)null)
			{
				continue;
			}
			Material[] materials = val.materials;
			bool flag = false;
			for (int j = 0; j < materials.Length; j++)
			{
				Material val2 = materials[j];
				if ((Object)(object)val2 == (Object)null)
				{
					continue;
				}
				string text = (((Object)val2).name ?? "").ToLowerInvariant();
				string text2 = (((Object)(object)val2.mainTexture != (Object)null) ? (((Object)val2.mainTexture).name ?? "") : "").ToLowerInvariant();
				if (text.Contains("decal") || text2.Contains("decal"))
				{
					Material val3 = new Material(val2);
					((Object)val3).name = ((Object)val2).name + "_Lifepod18";
					val3.mainTexture = (Texture)(object)orLoadLifepod18DecalTexture;
					if (val3.HasProperty("_MainTex"))
					{
						val3.SetTexture("_MainTex", (Texture)(object)orLoadLifepod18DecalTexture);
					}
					if (val3.HasProperty("_Illum"))
					{
						val3.SetTexture("_Illum", (Texture)(object)orLoadLifepod18DecalTexture);
					}
					if (val3.HasProperty("_SpecTex"))
					{
						val3.SetTexture("_SpecTex", (Texture)(object)orLoadLifepod18DecalTexture);
					}
					materials[j] = val3;
					flag = true;
					num++;
				}
			}
			if (flag)
			{
				val.materials = materials;
			}
		}
	}

	[IteratorStateMachine(typeof(_003CSpawnLifepod18Coroutine_003Ed__31))]
	private IEnumerator SpawnLifepod18Coroutine(bool forceRespawnItems)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CSpawnLifepod18Coroutine_003Ed__31(0)
		{
			_003C_003E4__this = this,
			forceRespawnItems = forceRespawnItems
		};
	}

	[IteratorStateMachine(typeof(_003CSpawnLyingPdaInsidePodCoroutine_003Ed__32))]
	private IEnumerator SpawnLyingPdaInsidePodCoroutine(GameObject podGo)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CSpawnLyingPdaInsidePodCoroutine_003Ed__32(0)
		{
			podGo = podGo
		};
	}

	[IteratorStateMachine(typeof(_003CSpawnStalkerScaleInsidePodCoroutine_003Ed__33))]
	private IEnumerator SpawnStalkerScaleInsidePodCoroutine(GameObject podGo)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CSpawnStalkerScaleInsidePodCoroutine_003Ed__33(0)
		{
			podGo = podGo
		};
	}

	private static Transform FindChildRecursive(Transform root, string targetName)
	{
		if ((Object)(object)root == (Object)null)
		{
			return null;
		}
		for (int i = 0; i < root.childCount; i++)
		{
			Transform child = root.GetChild(i);
			if (string.Equals(((Object)child).name, targetName, StringComparison.OrdinalIgnoreCase))
			{
				return child;
			}
			Transform val = FindChildRecursive(child, targetName);
			if ((Object)(object)val != (Object)null)
			{
				return val;
			}
		}
		return null;
	}

	private static Material GetOrCreateSparkMaterial()
	{
		if ((Object)(object)cachedSparkMat != (Object)null)
		{
			return cachedSparkMat;
		}
		if ((Object)(object)cachedSparkDotTex == (Object)null)
		{
			Texture2D val = new Texture2D(32, 32, (TextureFormat)4, false);
			Color[] array = (Color[])(object)new Color[1024];
			for (int i = 0; i < 32; i++)
			{
				for (int j = 0; j < 32; j++)
				{
					float num = (float)j / 31f * 2f - 1f;
					float num2 = (float)i / 31f * 2f - 1f;
					float num3 = Mathf.Sqrt(num * num + num2 * num2);
					float num4 = Mathf.Clamp01(1f - num3);
					num4 *= num4;
					array[i * 32 + j] = new Color(1f, 1f, 1f, num4);
				}
			}
			val.SetPixels(array);
			val.Apply(false, true);
			cachedSparkDotTex = val;
		}
		cachedSparkMat = new Material(Shader.Find("Sprites/Default") ?? Shader.Find("Legacy Shaders/Particles/Alpha Blended") ?? Shader.Find("UI/Default"));
		((Object)cachedSparkMat).name = "Lifepod18_RadioSpark_SharedMat";
		cachedSparkMat.mainTexture = (Texture)(object)cachedSparkDotTex;
		return cachedSparkMat;
	}

	[IteratorStateMachine(typeof(_003CSpawnBrokenRadioInsidePodCoroutine_003Ed__36))]
	private IEnumerator SpawnBrokenRadioInsidePodCoroutine(GameObject podGo)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CSpawnBrokenRadioInsidePodCoroutine_003Ed__36(0)
		{
			podGo = podGo
		};
	}
}
