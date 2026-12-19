using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Cyclone;

public class WaterspoutController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CLoadSound_003Ed__40 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WaterspoutController _003C_003E4__this;

		private UnityWebRequest _003Cuwr_003E5__2;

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
		public _003CLoadSound_003Ed__40(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
			_003Cuwr_003E5__2 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				WaterspoutController waterspoutController = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
				{
					_003C_003E1__state = -1;
					string text = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "wind.wav");
					if (!File.Exists(text))
					{
						return false;
					}
					_003Cuwr_003E5__2 = UnityWebRequestMultimedia.GetAudioClip("file://" + text, (AudioType)20);
					_003C_003E1__state = -3;
					_003C_003E2__current = _003Cuwr_003E5__2.SendWebRequest();
					_003C_003E1__state = 1;
					return true;
				}
				case 1:
					_003C_003E1__state = -3;
					if (string.IsNullOrEmpty(_003Cuwr_003E5__2.error))
					{
						waterspoutController.spoutClip = DownloadHandlerAudioClip.GetContent(_003Cuwr_003E5__2);
					}
					_003C_003Em__Finally1();
					_003Cuwr_003E5__2 = null;
					return false;
				}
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
			if (_003Cuwr_003E5__2 != null)
			{
				((IDisposable)_003Cuwr_003E5__2).Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public static WaterspoutController Instance;

	private const float SPAWN_CHECK_INTERVAL = 45f;

	private const float SPAWN_CHANCE = 0.07f;

	private const float SPAWN_MIN_DIST = 400f;

	private const float SPAWN_MAX_DIST = 700f;

	private const float LIFETIME_MIN = 90f;

	private const float LIFETIME_MAX = 180f;

	private const float HEIGHT = 900f;

	private const float RADIUS_BASE = 22f;

	private const float RADIUS_NECK = 9f;

	private const float RADIUS_MID = 8f;

	private const float RADIUS_TOP = 20f;

	private const float RADIUS_CLOUD = 70f;

	private const int SEGMENTS = 40;

	private const int RINGS = 110;

	private const float CURVE_AMP = 12f;

	private const float UV_TILES = 26f;

	private const float UV_SCROLL_SPEED = 0.35f;

	private const float DRIFT_SPEED = 1.5f;

	private const float PULL_RADIUS = 300f;

	private const float PULL_FORCE = 18f;

	private static readonly Color FUNNEL_TINT = new Color(0.88f, 0.9f, 0.93f, 0.8f);

	private static readonly Color SPRAY_TINT = new Color(0.96f, 0.98f, 1f, 0.85f);

	private static readonly Color CLOUD_TINT = new Color(0.8f, 0.83f, 0.86f, 0.7f);

	private bool active;

	private float lifeTimer;

	private float spawnCheckTimer;

	private Vector3 driftDir = Vector3.zero;

	private float curvePhase;

	private GameObject spoutObj;

	private ParticleSystem sprayPS;

	private ParticleSystem cloudPS;

	private AudioSource spoutAudio;

	private AudioClip spoutClip;

	private Material funnelMat;

	private Material sprayMat;

	private Material cloudMat;

	private bool stormAllowsSpout;

	public bool IsActive => active;

	public Vector3 Position
	{
		get
		{
			if (!(spoutObj != (Object)null))
			{
				return Vector3.zero;
			}
			return spoutObj.transform.position;
		}
	}

	private void Awake()
	{
		if (Instance != (Object)null)
		{
			Object.Destroy(this);
			return;
		}
		Instance = this;
		Object.DontDestroyOnLoad(((Component)this).gameObject);
		((MonoBehaviour)this).StartCoroutine(LoadSound());
	}

	private void OnDestroy()
	{
		if (Instance == (Object)(object)this)
		{
			Instance = null;
		}
	}

	[IteratorStateMachine(typeof(_003CLoadSound_003Ed__40))]
	private IEnumerator LoadSound()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CLoadSound_003Ed__40(0)
		{
			_003C_003E4__this = this
		};
	}

	public void ForceSpawn()
	{
		if (active)
		{
			Despawn();
		}
		Spawn();
	}

	public void ForceDespawn()
	{
		if (active)
		{
			Despawn();
		}
	}

	private void Update()
	{
		WeatherManager instance = WeatherManager.Instance;
		if (instance == (Object)null)
		{
			return;
		}
		stormAllowsSpout = instance.TodayWeather == WeatherState.Storm && instance.CurrentIntensity > 2.7f;
		if (active)
		{
			if (!stormAllowsSpout)
			{
				Despawn();
				return;
			}
			lifeTimer -= Time.deltaTime;
			if (spoutObj != (Object)null)
			{
				Transform transform = spoutObj.transform;
				transform.position += driftDir * 1.5f * Time.deltaTime;
			}
			if (funnelMat != (Object)null)
			{
				Vector2 mainTextureOffset = funnelMat.mainTextureOffset;
				mainTextureOffset.y += 0.35f * Time.deltaTime;
				funnelMat.mainTextureOffset = mainTextureOffset;
			}
			ApplyPull();
			ApplyFog();
			if (lifeTimer <= 0f)
			{
				Despawn();
			}
		}
		else
		{
			if (!stormAllowsSpout)
			{
				return;
			}
			spawnCheckTimer -= Time.deltaTime;
			if (spawnCheckTimer <= 0f)
			{
				spawnCheckTimer = 45f;
				if (Random.value < 0.07f)
				{
					Spawn();
				}
			}
		}
	}

	private static float RadiusAt(float t)
	{
		if (t < 0.2f)
		{
			return Mathf.Lerp(22f, 9f, Mathf.SmoothStep(0f, 1f, t / 0.2f));
		}
		if (t < 0.55f)
		{
			return Mathf.Lerp(9f, 8f, Mathf.SmoothStep(0f, 1f, (t - 0.2f) / 0.35f));
		}
		if (t < 0.82f)
		{
			return Mathf.Lerp(8f, 20f, Mathf.SmoothStep(0f, 1f, (t - 0.55f) / 0.27f));
		}
		return Mathf.Lerp(20f, 70f, Mathf.SmoothStep(0f, 1f, (t - 0.82f) / 0.18f));
	}

	private static float BendAt(float t, float phase)
	{
		float num = Mathf.Sin(t * (float)Math.PI);
		return Mathf.Sin(t * (float)Math.PI * 0.9f + phase) * num * 12f;
	}

	private void ApplyFog()
	{
		if (!RenderSettings.fog || (Object)(object)spoutObj == (Object)null)
		{
			return;
		}
		Camera main = Camera.main;
		if (!(main == (Object)null))
		{
			Vector3 position = ((Component)main).transform.position;
			Vector3 val = spoutObj.transform.position + Vector3.up * 270f;
			float dist = Vector3.Distance(position, val);
			float num = ComputeFogFactor(dist);
			Color fogColor = RenderSettings.fogColor;
			if (funnelMat != (Object)null)
			{
				Color color = Color.Lerp(fogColor, FUNNEL_TINT, num);
				color.a = FUNNEL_TINT.a * num;
				funnelMat.color = color;
			}
			if (sprayMat != (Object)null)
			{
				Color color2 = Color.Lerp(fogColor, SPRAY_TINT, num);
				color2.a = SPRAY_TINT.a * num;
				sprayMat.color = color2;
			}
			if (cloudMat != (Object)null)
			{
				Color color3 = Color.Lerp(fogColor, CLOUD_TINT, num);
				color3.a = CLOUD_TINT.a * num;
				cloudMat.color = color3;
			}
		}
	}

	private float ComputeFogFactor(float dist)
	{
		float fogDensity = RenderSettings.fogDensity;
		if ((int)RenderSettings.fogMode == 3)
		{
			float num = fogDensity * dist;
			return Mathf.Exp((0f - num) * num);
		}
		if ((int)RenderSettings.fogMode == 2)
		{
			return Mathf.Exp((0f - fogDensity) * dist);
		}
		float fogStartDistance = RenderSettings.fogStartDistance;
		float fogEndDistance = RenderSettings.fogEndDistance;
		if (fogEndDistance - fogStartDistance <= 0.001f)
		{
			return 1f;
		}
		return Mathf.Clamp01((fogEndDistance - dist) / (fogEndDistance - fogStartDistance));
	}

	private void Spawn()
	{
		if (Player.main == (Object)null)
		{
			CyclonePlugin.Log.LogWarning((object)"[Waterspout] Player.main == null");
			return;
		}
		float num = Random.Range(0f, (float)Math.PI * 2f);
		Vector3 val = default(Vector3);
		val = new Vector3(Mathf.Cos(num), 0f, Mathf.Sin(num));
		float num2 = Random.Range(400f, 700f);
		Vector3 val2 = ((Component)Player.main).transform.position + val * num2;
		val2.y = 0f;
		float num3 = Random.Range(0f, (float)Math.PI * 2f);
		driftDir = new Vector3(Mathf.Cos(num3), 0f, Mathf.Sin(num3));
		curvePhase = Random.Range(0f, (float)Math.PI * 2f);
		spoutObj = new GameObject("Cyclone_Waterspout");
		spoutObj.transform.position = val2;
		spoutObj.AddComponent<MeshFilter>().mesh = BuildFunnelMesh();
		MeshRenderer obj = spoutObj.AddComponent<MeshRenderer>();
		funnelMat = BuildFunnelMaterial();
		((Renderer)obj).material = funnelMat;
		((Renderer)obj).shadowCastingMode = (ShadowCastingMode)0;
		((Renderer)obj).receiveShadows = false;
		GameObject val3 = new GameObject("Spray");
		val3.transform.SetParent(spoutObj.transform, false);
		val3.transform.localPosition = new Vector3(0f, 4f, 0f);
		sprayPS = val3.AddComponent<ParticleSystem>();
		sprayMat = ConfigureSpray(sprayPS);
		GameObject val4 = new GameObject("CloudCap");
		val4.transform.SetParent(spoutObj.transform, false);
		val4.transform.localPosition = new Vector3(0f, 828f, 0f);
		cloudPS = val4.AddComponent<ParticleSystem>();
		cloudMat = ConfigureCloudCap(cloudPS);
		spoutAudio = spoutObj.AddComponent<AudioSource>();
		spoutAudio.loop = true;
		spoutAudio.spatialBlend = 0f;
		spoutAudio.volume = 0.7f;
		if (spoutClip != (Object)null)
		{
			spoutAudio.clip = spoutClip;
			spoutAudio.pitch = 0.7f;
			spoutAudio.Play();
		}
		lifeTimer = Random.Range(90f, 180f);
		active = true;
		ErrorMessage.AddMessage(Localization.Translate("A waterspout has formed nearby - stay clear!"));
	}

	private void Despawn()
	{
		if (spoutObj != (Object)null)
		{
			Object.Destroy(spoutObj);
		}
		spoutObj = null;
		sprayPS = null;
		cloudPS = null;
		spoutAudio = null;
		funnelMat = null;
		sprayMat = null;
		cloudMat = null;
		active = false;
		lifeTimer = 0f;
		spawnCheckTimer = 22.5f;
	}

	private Mesh BuildFunnelMesh()
	{
		Mesh val = new Mesh();
		((Object)val).name = "WaterspoutCone";
		List<Vector3> list = new List<Vector3>();
		List<Vector2> list2 = new List<Vector2>();
		List<int> list3 = new List<int>();
		Vector3 val2 = new Vector3(1f, 0f, 0.3f);
		Vector3 normalized = (val2).normalized;
		for (int i = 0; i <= 110; i++)
		{
			float num = (float)i / 110f;
			float num2 = num * 900f;
			float num3 = RadiusAt(num);
			float num4 = BendAt(num, curvePhase);
			Vector3 val3 = normalized * num4;
			for (int j = 0; j <= 40; j++)
			{
				float num5 = (float)j / 40f * (float)Math.PI * 2f;
				float num6 = Mathf.Cos(num5) * num3;
				float num7 = Mathf.Sin(num5) * num3;
				list.Add(val3 + new Vector3(num6, num2, num7));
				list2.Add(new Vector2((float)j / 40f, num * 26f));
			}
		}
		for (int k = 0; k < 110; k++)
		{
			for (int l = 0; l < 40; l++)
			{
				int num8 = k * 41 + l;
				int item = num8 + 1;
				int num9 = num8 + 41;
				int item2 = num9 + 1;
				list3.Add(num8);
				list3.Add(num9);
				list3.Add(item);
				list3.Add(item);
				list3.Add(num9);
				list3.Add(item2);
			}
		}
		val.SetVertices(list);
		val.SetUVs(0, list2);
		val.SetTriangles(list3, 0);
		val.RecalculateNormals();
		val.RecalculateBounds();
		((Object)val).hideFlags = (HideFlags)61;
		return val;
	}

	private Material BuildFunnelMaterial()
	{
		Shader val = Shader.Find("Sprites/Default");
		if (val == (Object)null)
		{
			val = Shader.Find("Unlit/Color");
		}
		if (val == (Object)null)
		{
			val = Shader.Find("Standard");
		}
		Material val2 = new Material(val);
		val2.color = FUNNEL_TINT;
		if (val2.HasProperty("_Color"))
		{
			val2.SetColor("_Color", FUNNEL_TINT);
		}
		if (val2.HasProperty("_TintColor"))
		{
			val2.SetColor("_TintColor", FUNNEL_TINT);
		}
		if (val2.HasProperty("_Cull"))
		{
			val2.SetInt("_Cull", 2);
		}
		val2.renderQueue = 3100;
		val2.mainTexture = (Texture)(object)BuildConeTexture();
		val2.mainTextureScale = new Vector2(1f, 1f);
		return val2;
	}

	private Texture2D BuildConeTexture()
	{
		Texture2D val = new Texture2D(256, 256, (TextureFormat)4, false);
		((Texture)val).wrapMode = (TextureWrapMode)0;
		((Texture)val).filterMode = (FilterMode)1;
		((Object)val).hideFlags = (HideFlags)61;
		Color[] array = (Color[])(object)new Color[65536];
		for (int i = 0; i < 256; i++)
		{
			float num = (float)i / 255f;
			float num2 = ((!(num < 0.82f)) ? (1f - Mathf.SmoothStep(0f, 1f, (num - 0.82f) / 0.18f)) : 1f);
			for (int j = 0; j < 256; j++)
			{
				float num3 = (float)j / 256f;
				float num4 = Mathf.PerlinNoise(num3 * 12f, num * 1f);
				float num5 = Mathf.PerlinNoise(num3 * 26f + 3.3f, num * 0.6f + 11.7f);
				float num6 = num4 * 0.5f + num5 * 0.5f;
				float num7 = Mathf.PerlinNoise(num3 * 4f + 41f, num * 2f + 7f);
				float num8 = num6 * 0.9f + num7 * 0.3f;
				num8 *= num2;
				num8 *= Mathf.Lerp(1.3f, 1.1f, Mathf.SmoothStep(0f, 1f, num));
				num8 = Mathf.Clamp01(num8);
				num8 = Mathf.Pow(num8, 0.7f);
				array[i * 256 + j] = new Color(1f, 1f, 1f, num8);
			}
		}
		val.SetPixels(array);
		val.Apply();
		return val;
	}

	private Material ConfigureSpray(ParticleSystem ps)
	{
		ParticleSystem.MainModule main = ps.main;
		(main).loop = true;
		(main).startLifetime = (3f);
		(main).startSpeed = (12f);
		(main).startSize = new ParticleSystem.MinMaxCurve(1.5f, 3.5f);
		(main).startColor = (SPRAY_TINT);
		(main).maxParticles = 1200;
		(main).simulationSpace = (ParticleSystemSimulationSpace)1;
		(main).gravityModifier = (-0.5f);
		ParticleSystem.ShapeModule shape = ps.shape;
		(shape).shapeType = (ParticleSystemShapeType)10;
		(shape).radius = 26f;
		(shape).radiusThickness = 0.85f;
		ParticleSystem.EmissionModule emission = ps.emission;
		(emission).rateOverTime = (600f);
		ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = ps.velocityOverLifetime;
		(velocityOverLifetime).enabled = true;
		(velocityOverLifetime).space = (ParticleSystemSimulationSpace)0;
		(velocityOverLifetime).orbitalY = new ParticleSystem.MinMaxCurve(6f, 10f);
		(velocityOverLifetime).y = new ParticleSystem.MinMaxCurve(3f, 7f);
		ParticleSystem.LimitVelocityOverLifetimeModule limitVelocityOverLifetime = ps.limitVelocityOverLifetime;
		(limitVelocityOverLifetime).enabled = true;
		(limitVelocityOverLifetime).space = (ParticleSystemSimulationSpace)1;
		(limitVelocityOverLifetime).limitY = new ParticleSystem.MinMaxCurve(0f, 0.8f);
		(limitVelocityOverLifetime).dampen = 0.5f;
		ParticleSystem.ColorOverLifetimeModule colorOverLifetime = ps.colorOverLifetime;
		(colorOverLifetime).enabled = true;
		Gradient val = new Gradient();
		val.SetKeys((GradientColorKey[])(object)new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(new Color(0.92f, 0.96f, 1f), 1f)
		}, (GradientAlphaKey[])(object)new GradientAlphaKey[3]
		{
			new GradientAlphaKey(0f, 0f),
			new GradientAlphaKey(0.9f, 0.15f),
			new GradientAlphaKey(0f, 1f)
		});
		(colorOverLifetime).color = (val);
		ParticleSystemRenderer component = ((Component)ps).GetComponent<ParticleSystemRenderer>();
		component.renderMode = (ParticleSystemRenderMode)0;
		Shader val2 = Shader.Find("Sprites/Default");
		if (val2 == (Object)null)
		{
			val2 = Shader.Find("Legacy Shaders/Particles/Alpha Blended");
		}
		Material val3 = null;
		if (val2 != (Object)null)
		{
			val3 = new Material(val2);
			val3.mainTexture = (Texture)(object)BuildSprayTexture();
			val3.color = SPRAY_TINT;
			((Renderer)component).material = val3;
		}
		return val3;
	}

	private Material ConfigureCloudCap(ParticleSystem ps)
	{
		ParticleSystem.MainModule main = ps.main;
		(main).loop = true;
		(main).startLifetime = (6f);
		(main).startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 2.5f);
		(main).startSize = new ParticleSystem.MinMaxCurve(35f, 70f);
		(main).startColor = (CLOUD_TINT);
		(main).maxParticles = 160;
		(main).simulationSpace = (ParticleSystemSimulationSpace)1;
		(main).gravityModifier = (0f);
		ParticleSystem.ShapeModule shape = ps.shape;
		(shape).shapeType = (ParticleSystemShapeType)10;
		(shape).radius = 52.5f;
		(shape).radiusThickness = 0.6f;
		ParticleSystem.EmissionModule emission = ps.emission;
		(emission).rateOverTime = (18f);
		ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = ps.velocityOverLifetime;
		(velocityOverLifetime).enabled = true;
		(velocityOverLifetime).space = (ParticleSystemSimulationSpace)0;
		(velocityOverLifetime).orbitalY = new ParticleSystem.MinMaxCurve(2f, 4f);
		ParticleSystem.ColorOverLifetimeModule colorOverLifetime = ps.colorOverLifetime;
		(colorOverLifetime).enabled = true;
		Gradient val = new Gradient();
		val.SetKeys((GradientColorKey[])(object)new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(new Color(0.85f, 0.88f, 0.92f), 1f)
		}, (GradientAlphaKey[])(object)new GradientAlphaKey[3]
		{
			new GradientAlphaKey(0f, 0f),
			new GradientAlphaKey(0.65f, 0.25f),
			new GradientAlphaKey(0f, 1f)
		});
		(colorOverLifetime).color = (val);
		ParticleSystemRenderer component = ((Component)ps).GetComponent<ParticleSystemRenderer>();
		component.renderMode = (ParticleSystemRenderMode)0;
		Shader val2 = Shader.Find("Sprites/Default");
		if (val2 == (Object)null)
		{
			val2 = Shader.Find("Legacy Shaders/Particles/Alpha Blended");
		}
		Material val3 = null;
		if (val2 != (Object)null)
		{
			val3 = new Material(val2);
			val3.mainTexture = (Texture)(object)BuildSprayTexture();
			val3.color = CLOUD_TINT;
			((Renderer)component).material = val3;
		}
		return val3;
	}

	private Texture2D BuildSprayTexture()
	{
		Texture2D val = new Texture2D(64, 64, (TextureFormat)4, false);
		((Texture)val).wrapMode = (TextureWrapMode)1;
		((Texture)val).filterMode = (FilterMode)1;
		((Object)val).hideFlags = (HideFlags)61;
		for (int i = 0; i < 64; i++)
		{
			for (int j = 0; j < 64; j++)
			{
				float num = ((float)j - 32f) / 32f;
				float num2 = ((float)i - 32f) / 32f;
				float num3 = Mathf.Sqrt(num * num + num2 * num2);
				float num4 = Mathf.Clamp01(1f - num3);
				num4 = num4 * num4 * (3f - 2f * num4);
				val.SetPixel(j, i, new Color(1f, 1f, 1f, num4));
			}
		}
		val.Apply();
		return val;
	}

	private void ApplyPull()
	{
		if (Player.main == (Object)null || (Object)(object)spoutObj == (Object)null || Player.main.IsUnderwater())
		{
			return;
		}
		Player main = Player.main;
		Vector3 val = spoutObj.transform.position - ((Component)main).transform.position;
		val.y = 0f;
		float magnitude = (val).magnitude;
		if (magnitude > 300f || magnitude < 0.5f)
		{
			return;
		}
		float num = Mathf.Lerp(1f, 0f, Mathf.Pow(magnitude / 300f, 0.7f));
		Vector3 normalized = (val).normalized;
		normalized.y = 0f;
		try
		{
			Rigidbody component = ((Component)main).GetComponent<Rigidbody>();
			if (component != (Object)null && !component.isKinematic)
			{
				component.AddForce(normalized * 18f * num, (ForceMode)5);
			}
		}
		catch
		{
		}
		try
		{
			if (main.currentSub != (Object)null)
			{
				Rigidbody component2 = ((Component)main.currentSub).GetComponent<Rigidbody>();
				if (component2 != (Object)null && !component2.isKinematic)
				{
					component2.AddForce(normalized * 18f * 1.5f * num, (ForceMode)5);
				}
			}
		}
		catch
		{
		}
	}
}
