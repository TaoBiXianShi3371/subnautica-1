using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;
using MainModule = UnityEngine.ParticleSystem.MainModule;
using MinMaxCurve = UnityEngine.ParticleSystem.MinMaxCurve;
using MinMaxGradient = UnityEngine.ParticleSystem.MinMaxGradient;
using EmissionModule = UnityEngine.ParticleSystem.EmissionModule;
using ShapeModule = UnityEngine.ParticleSystem.ShapeModule;
using ColorOverLifetimeModule = UnityEngine.ParticleSystem.ColorOverLifetimeModule;

namespace ShadowStalkerLeviathanMod;

public class CrystalBurnWoundTracker : MonoBehaviour
{
	private class WoundVisualHandle : MonoBehaviour
	{
		public Material woundMaterial;

		public Light burnLight;

		public ParticleSystem emberParticles;

		private void OnDestroy()
		{
			if ((Object)(object)woundMaterial != (Object)null)
			{
				Object.Destroy((Object)(object)woundMaterial);
				woundMaterial = null;
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003CRunBurnWoundAndDamageCoroutine_003Ed__13 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject woundObj;

		public CrystalBurnWoundTracker _003C_003E4__this;

		private WoundVisualHandle _003Chandle_003E5__2;

		private float _003CstartTime_003E5__3;

		private float _003CendTime_003E5__4;

		private float _003CnextTickTime_003E5__5;

		private int _003CticksDone_003E5__6;

		private GameObject _003Cdealer_003E5__7;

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
		public _003CRunBurnWoundAndDamageCoroutine_003Ed__13(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Chandle_003E5__2 = null;
			_003Cdealer_003E5__7 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			CrystalBurnWoundTracker crystalBurnWoundTracker = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Chandle_003E5__2 = (((Object)(object)woundObj != (Object)null) ? woundObj.GetComponent<WoundVisualHandle>() : null);
				_003CstartTime_003E5__3 = Time.time;
				_003CendTime_003E5__4 = _003CstartTime_003E5__3 + 5f;
				_003CnextTickTime_003E5__5 = _003CstartTime_003E5__3 + 1f;
				_003CticksDone_003E5__6 = 0;
				_003Cdealer_003E5__7 = (((Object)(object)Player.main != (Object)null) ? ((Component)Player.main).gameObject : null);
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (Time.time < _003CendTime_003E5__4)
			{
				float num2 = Time.time - _003CstartTime_003E5__3;
				float num3 = Mathf.Max(0f, _003CendTime_003E5__4 - Time.time);
				if ((Object)(object)_003Chandle_003E5__2 != (Object)null)
				{
					float num4 = Mathf.Clamp01(num3 / 0.85f);
					float num5 = 0.82f + 0.22f * Mathf.Sin(num2 * 11f);
					if ((Object)(object)_003Chandle_003E5__2.woundMaterial != (Object)null)
					{
						_003Chandle_003E5__2.woundMaterial.color = new Color(1f, 0.94f * num5, 0.45f * num5, num4);
					}
					if ((Object)(object)_003Chandle_003E5__2.burnLight != (Object)null)
					{
						_003Chandle_003E5__2.burnLight.intensity = 1.85f * num5 * num4;
					}
					if (num3 < 0.7f && (Object)(object)_003Chandle_003E5__2.emberParticles != (Object)null && _003Chandle_003E5__2.emberParticles.isEmitting)
					{
						_003Chandle_003E5__2.emberParticles.Stop(true, (ParticleSystemStopBehavior)1);
					}
				}
				if (_003CticksDone_003E5__6 < 5 && Time.time >= _003CnextTickTime_003E5__5)
				{
					_003CticksDone_003E5__6++;
					_003CnextTickTime_003E5__5 += 1f;
					if ((Object)(object)crystalBurnWoundTracker.targetLiveMixin != (Object)null && crystalBurnWoundTracker.targetLiveMixin.IsAlive())
					{
						Vector3 val = (((Object)(object)woundObj != (Object)null) ? woundObj.transform.position : ((Component)crystalBurnWoundTracker).transform.position);
						crystalBurnWoundTracker.targetLiveMixin.TakeDamage(20f, val, (DamageType)0, _003Cdealer_003E5__7);
					}
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			while (_003CticksDone_003E5__6 < 5)
			{
				_003CticksDone_003E5__6++;
				if ((Object)(object)crystalBurnWoundTracker.targetLiveMixin != (Object)null && crystalBurnWoundTracker.targetLiveMixin.IsAlive())
				{
					Vector3 val2 = (((Object)(object)woundObj != (Object)null) ? woundObj.transform.position : ((Component)crystalBurnWoundTracker).transform.position);
					crystalBurnWoundTracker.targetLiveMixin.TakeDamage(20f, val2, (DamageType)0, _003Cdealer_003E5__7);
				}
			}
			if ((Object)(object)woundObj != (Object)null)
			{
				Object.Destroy((Object)(object)woundObj);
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

	private float nextPassiveBurnReadyTime = -999f;

	private LiveMixin targetLiveMixin;

	private static Material cachedWoundBaseMat;

	private static Texture2D cachedEmberDotTex;

	private static Material cachedEmberMat;

	public static bool IsCreatureTarget(LiveMixin live)
	{
		if ((Object)(object)live == (Object)null || (Object)(object)((Component)live).gameObject == (Object)null)
		{
			return false;
		}
		GameObject gameObject = ((Component)live).gameObject;
		if ((Object)(object)Player.main != (Object)null && ((Object)(object)gameObject == (Object)(object)((Component)Player.main).gameObject || (Object)(object)gameObject.transform.root == (Object)(object)((Component)Player.main).transform.root))
		{
			return false;
		}
		if ((Object)(object)gameObject.GetComponentInParent<Player>() != (Object)null)
		{
			return false;
		}
		if ((Object)(object)gameObject.GetComponentInParent<Vehicle>() != (Object)null || (Object)(object)gameObject.GetComponentInParent<SubRoot>() != (Object)null)
		{
			return false;
		}
		if ((Object)(object)gameObject.GetComponentInParent<Base>() != (Object)null || (Object)(object)gameObject.GetComponentInParent<Constructable>() != (Object)null)
		{
			return false;
		}
		if ((Object)(object)gameObject.GetComponentInParent<Creature>() != (Object)null)
		{
			return true;
		}
		if ((Object)(object)gameObject.GetComponentInChildren<Creature>() != (Object)null)
		{
			return true;
		}
		if ((Object)(object)gameObject.GetComponentInParent<ShadowStalkerAI>() != (Object)null)
		{
			return true;
		}
		if ((Object)(object)gameObject.GetComponentInParent<WaterParkCreature>() != (Object)null)
		{
			return true;
		}
		EcoTarget val = gameObject.GetComponentInParent<EcoTarget>() ?? gameObject.GetComponentInChildren<EcoTarget>();
		if ((Object)(object)val != (Object)null)
		{
			EcoTargetType type = val.type;
			if ((int)type == 2045 || (int)type == 2030 || (int)type == 2020 || (int)type == 2010 || (int)type == 1020 || (int)type == 2040 || (int)type == 1050 || (int)type == 2)
			{
				return true;
			}
		}
		if ((Object)(object)gameObject.GetComponentInParent<SwimBehaviour>() != (Object)null || (Object)(object)gameObject.GetComponentInParent<Locomotion>() != (Object)null || (Object)(object)gameObject.GetComponentInParent<Bleeder>() != (Object)null || (Object)(object)gameObject.GetComponentInParent<LavaLarva>() != (Object)null)
		{
			return true;
		}
		return false;
	}

	public static void ApplyCrystalBurnHit(LiveMixin live, Transform anchorTransform, Vector3 hitWorldPos, Vector3 hitWorldNormal)
	{
		if (IsCreatureTarget(live))
		{
			CrystalBurnWoundTracker crystalBurnWoundTracker = ((Component)live).GetComponent<CrystalBurnWoundTracker>();
			if ((Object)(object)crystalBurnWoundTracker == (Object)null)
			{
				crystalBurnWoundTracker = ((Component)live).gameObject.AddComponent<CrystalBurnWoundTracker>();
				crystalBurnWoundTracker.targetLiveMixin = live;
			}
			if ((Object)(object)crystalBurnWoundTracker.targetLiveMixin == (Object)null)
			{
				crystalBurnWoundTracker.targetLiveMixin = live;
			}
			crystalBurnWoundTracker.TryTriggerMoltenBurn(anchorTransform, hitWorldPos, hitWorldNormal);
		}
	}

	private void TryTriggerMoltenBurn(Transform anchorTransform, Vector3 hitWorldPos, Vector3 hitWorldNormal)
	{
		if (!(Time.time < nextPassiveBurnReadyTime))
		{
			nextPassiveBurnReadyTime = Time.time + 30f;
			Transform parentTf = (((Object)(object)anchorTransform != (Object)null) ? anchorTransform : ((Component)this).transform);
			if ((hitWorldNormal).sqrMagnitude < 0.01f)
			{
				Vector3 val = (((Object)(object)MainCamera.camera != (Object)null) ? ((Component)MainCamera.camera).transform.position : (hitWorldPos + Vector3.up)) - hitWorldPos;
				hitWorldNormal = (((val).sqrMagnitude > 0.001f) ? (val).normalized : Vector3.up);
			}
			else
			{
				(hitWorldNormal).Normalize();
			}
			float worldSize = EstimateWoundSize(((Component)this).gameObject);
			GameObject woundObj = CreateBurnWoundVisual(parentTf, hitWorldPos, hitWorldNormal, worldSize);
			((MonoBehaviour)this).StartCoroutine(RunBurnWoundAndDamageCoroutine(woundObj));
		}
	}

	private static float EstimateWoundSize(GameObject creatureObj)
	{
		if ((Object)(object)creatureObj == (Object)null)
		{
			return 0.35f;
		}
		ShadowStalkerAI componentInParent = creatureObj.GetComponentInParent<ShadowStalkerAI>();
		if ((Object)(object)componentInParent != (Object)null)
		{
			if (!componentInParent.isVoidTitan)
			{
				return 1.45f;
			}
			return 2.2f;
		}
		EcoTarget val = creatureObj.GetComponentInParent<EcoTarget>() ?? creatureObj.GetComponentInChildren<EcoTarget>();
		if ((Object)(object)val != (Object)null && (int)val.type == 2045)
		{
			return 1.25f;
		}
		if ((Object)(object)val != (Object)null && ((int)val.type == 1020 || (int)val.type == 2010))
		{
			return 0.22f;
		}
		Collider componentInChildren = creatureObj.GetComponentInChildren<Collider>();
		if ((Object)(object)componentInChildren != (Object)null)
		{
			Bounds bounds = componentInChildren.bounds;
			Vector3 extents = (bounds).extents;
			float magnitude = (extents).magnitude;
			if (magnitude < 0.45f)
			{
				return 0.22f;
			}
			if (magnitude < 1.2f)
			{
				return 0.42f;
			}
			if (magnitude < 3.5f)
			{
				return 0.72f;
			}
			return 1.2f;
		}
		return 0.4f;
	}

	private static Texture2D GetOrCreateEmberDotTexture()
	{
		if ((Object)(object)cachedEmberDotTex != (Object)null)
		{
			return cachedEmberDotTex;
		}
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
				array[i * 32 + j] = new Color(1f, 0.92f, 0.45f, num4);
			}
		}
		val.SetPixels(array);
		val.Apply(false, true);
		cachedEmberDotTex = val;
		return cachedEmberDotTex;
	}

	private static Material GetOrCreateEmberMaterial()
	{
		if ((Object)(object)cachedEmberMat != (Object)null)
		{
			return cachedEmberMat;
		}
		cachedEmberMat = new Material(Shader.Find("Sprites/Default") ?? Shader.Find("Legacy Shaders/Particles/Alpha Blended") ?? Shader.Find("UI/Default"));
		((Object)cachedEmberMat).name = "CrystalBurnEmber_SharedMat";
		cachedEmberMat.mainTexture = (Texture)(object)GetOrCreateEmberDotTexture();
		return cachedEmberMat;
	}

	private static Material CreateWoundMaterialInstance()
	{
		if ((Object)(object)cachedWoundBaseMat == (Object)null)
		{
			cachedWoundBaseMat = new Material(Shader.Find("Sprites/Default") ?? Shader.Find("Legacy Shaders/Particles/Alpha Blended") ?? Shader.Find("Unlit/Transparent") ?? Shader.Find("UI/Default"));
			((Object)cachedWoundBaseMat).name = "CrystalBurnWound_BaseMat";
			if ((Object)(object)CrystalKnifePrefab.BurnWoundTex != (Object)null)
			{
				cachedWoundBaseMat.mainTexture = (Texture)(object)CrystalKnifePrefab.BurnWoundTex;
			}
		}
		return new Material(cachedWoundBaseMat)
		{
			color = new Color(1f, 0.95f, 0.55f, 1f)
		};
	}

	private GameObject CreateBurnWoundVisual(Transform parentTf, Vector3 hitWorldPos, Vector3 hitWorldNormal, float worldSize)
	{
		GameObject val = new GameObject("CrystalKnife_BurnWound");
		val.transform.position = hitWorldPos + hitWorldNormal * Mathf.Clamp(worldSize * 0.08f, 0.025f, 0.14f);
		val.transform.rotation = Quaternion.LookRotation(-hitWorldNormal, Vector3.up) * Quaternion.Euler(0f, 0f, Random.Range(-25f, 25f));
		val.transform.SetParent(parentTf, true);
		Vector3 lossyScale = val.transform.lossyScale;
		float num = ((Mathf.Abs(lossyScale.x) > 0.001f) ? (worldSize / Mathf.Abs(lossyScale.x)) : worldSize);
		float num2 = ((Mathf.Abs(lossyScale.y) > 0.001f) ? (worldSize / Mathf.Abs(lossyScale.y)) : worldSize);
		float num3 = ((Mathf.Abs(lossyScale.z) > 0.001f) ? (worldSize / Mathf.Abs(lossyScale.z)) : worldSize);
		val.transform.localScale = new Vector3(num, num2, num3);
		Material val2 = CreateWoundMaterialInstance();
		GameObject obj = GameObject.CreatePrimitive((PrimitiveType)5);
		((Object)obj).name = "BurnDecalSurface";
		Collider component = obj.GetComponent<Collider>();
		if ((Object)(object)component != (Object)null)
		{
			Object.DestroyImmediate((Object)(object)component);
		}
		obj.transform.SetParent(val.transform, false);
		obj.transform.localPosition = Vector3.zero;
		obj.transform.localRotation = Quaternion.identity;
		obj.transform.localScale = Vector3.one;
		Renderer component2 = obj.GetComponent<Renderer>();
		if ((Object)(object)component2 != (Object)null)
		{
			component2.sharedMaterial = val2;
			component2.shadowCastingMode = (ShadowCastingMode)0;
			component2.receiveShadows = false;
		}
		GameObject obj2 = GameObject.CreatePrimitive((PrimitiveType)5);
		((Object)obj2).name = "BurnDecalCross";
		Collider component3 = obj2.GetComponent<Collider>();
		if ((Object)(object)component3 != (Object)null)
		{
			Object.DestroyImmediate((Object)(object)component3);
		}
		obj2.transform.SetParent(val.transform, false);
		obj2.transform.localPosition = new Vector3(0f, 0f, -0.04f);
		obj2.transform.localRotation = Quaternion.Euler(28f, 35f, 18f);
		obj2.transform.localScale = new Vector3(0.82f, 0.82f, 0.82f);
		Renderer component4 = obj2.GetComponent<Renderer>();
		if ((Object)(object)component4 != (Object)null)
		{
			component4.sharedMaterial = val2;
			component4.shadowCastingMode = (ShadowCastingMode)0;
			component4.receiveShadows = false;
		}
		GameObject val3 = new GameObject("BurnLight");
		val3.transform.SetParent(val.transform, false);
		val3.transform.localPosition = new Vector3(0f, 0f, -0.15f);
		Light val4 = val3.AddComponent<Light>();
		val4.type = (LightType)2;
		val4.color = new Color(1f, 0.82f, 0.14f, 1f);
		val4.intensity = 1.85f;
		val4.range = Mathf.Clamp(worldSize * 3.5f, 1.4f, 6.5f);
		val4.shadows = (LightShadows)0;
		GameObject val5 = new GameObject("BurnEmbers");
		val5.transform.SetParent(val.transform, false);
		val5.transform.localPosition = Vector3.zero;
		ParticleSystem val6 = val5.AddComponent<ParticleSystem>();
		MainModule main = val6.main;
		(main).duration = 5f;
		(main).loop = true;
		(main).startLifetime = new MinMaxCurve(0.45f, 0.95f);
		(main).startSpeed = new MinMaxCurve(worldSize * 0.4f, worldSize * 1.15f);
		(main).startSize = new MinMaxCurve(worldSize * 0.08f, worldSize * 0.22f);
		(main).startColor = new MinMaxGradient(new Color(1f, 0.94f, 0.28f, 0.95f), new Color(1f, 0.48f, 0.06f, 0.85f));
		(main).simulationSpace = (ParticleSystemSimulationSpace)1;
		(main).scalingMode = (ParticleSystemScalingMode)1;
		(main).gravityModifier = -0.12f;
		(main).maxParticles = 40;
		EmissionModule emission = val6.emission;
		(emission).rateOverTime = (MinMaxCurve)16f;
		ShapeModule shape = val6.shape;
		(shape).shapeType = (ParticleSystemShapeType)0;
		(shape).radius = worldSize * 0.28f;
		ColorOverLifetimeModule colorOverLifetime = val6.colorOverLifetime;
		(colorOverLifetime).enabled = true;
		Gradient val7 = new Gradient();
		val7.SetKeys((GradientColorKey[])(object)new GradientColorKey[3]
		{
			new GradientColorKey(new Color(1f, 0.96f, 0.42f), 0f),
			new GradientColorKey(new Color(1f, 0.62f, 0.08f), 0.55f),
			new GradientColorKey(new Color(0.22f, 0.14f, 0.06f), 1f)
		}, (GradientAlphaKey[])(object)new GradientAlphaKey[3]
		{
			new GradientAlphaKey(0.95f, 0f),
			new GradientAlphaKey(0.8f, 0.6f),
			new GradientAlphaKey(0f, 1f)
		});
		(colorOverLifetime).color = (MinMaxGradient)val7;
		ParticleSystemRenderer component5 = val5.GetComponent<ParticleSystemRenderer>();
		if ((Object)(object)component5 != (Object)null)
		{
			((Renderer)component5).sharedMaterial = GetOrCreateEmberMaterial();
		}
		WoundVisualHandle woundVisualHandle = val.AddComponent<WoundVisualHandle>();
		woundVisualHandle.woundMaterial = val2;
		woundVisualHandle.burnLight = val4;
		woundVisualHandle.emberParticles = val6;
		return val;
	}

	[IteratorStateMachine(typeof(_003CRunBurnWoundAndDamageCoroutine_003Ed__13))]
	private IEnumerator RunBurnWoundAndDamageCoroutine(GameObject woundObj)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CRunBurnWoundAndDamageCoroutine_003Ed__13(0)
		{
			_003C_003E4__this = this,
			woundObj = woundObj
		};
	}
}
