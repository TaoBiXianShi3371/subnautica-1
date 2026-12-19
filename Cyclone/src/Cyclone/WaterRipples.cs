using UnityEngine;

namespace Cyclone;

public class WaterRipples : MonoBehaviour
{
	public static WaterRipples Instance;

	private const float ZONE_RADIUS = 35f;

	private const float WATER_LEVEL = 0.05f;

	private GameObject ripplesObj;

	private ParticleSystem ps;

	private Texture2D ringTex;

	private Material ringMat;

	private void Awake()
	{
		if (Instance != (Object)null)
		{
			Object.Destroy(this);
			return;
		}
		Instance = this;
		Object.DontDestroyOnLoad(((Component)this).gameObject);
		ringTex = BuildRingTexture();
		ringMat = BuildRingMaterial();
		BuildSystem();
	}

	private void OnDestroy()
	{
		if (Instance == (Object)(object)this)
		{
			Instance = null;
		}
	}

	private void BuildSystem()
	{
		ripplesObj = new GameObject("Cyclone_WaterRipples");
		ripplesObj.transform.SetParent(((Component)this).transform, false);
		ps = ripplesObj.AddComponent<ParticleSystem>();
		ParticleSystem.MainModule main = ps.main;
		(main).loop = true;
		(main).startLifetime = (1.2f);
		(main).startSpeed = (0f);
		(main).startSize = new ParticleSystem.MinMaxCurve(0.2f, 0.5f);
		(main).startColor = (new Color(1f, 1f, 1f, 0.35f));
		(main).maxParticles = 400;
		(main).simulationSpace = (ParticleSystemSimulationSpace)1;
		(main).gravityModifier = (0f);
		(main).playOnAwake = false;
		ParticleSystem.EmissionModule emission = ps.emission;
		(emission).rateOverTime = (0f);
		ParticleSystem.ShapeModule shape = ps.shape;
		(shape).shapeType = (ParticleSystemShapeType)5;
		(shape).scale = new Vector3(70f, 0.05f, 70f);
		ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = ps.sizeOverLifetime;
		(sizeOverLifetime).enabled = true;
		AnimationCurve val = new AnimationCurve();
		val.AddKey(0f, 0.15f);
		val.AddKey(1f, 3.2f);
		(sizeOverLifetime).size = new ParticleSystem.MinMaxCurve(1f, val);
		ParticleSystem.ColorOverLifetimeModule colorOverLifetime = ps.colorOverLifetime;
		(colorOverLifetime).enabled = true;
		Gradient val2 = new Gradient();
		val2.SetKeys((GradientColorKey[])(object)new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		}, (GradientAlphaKey[])(object)new GradientAlphaKey[3]
		{
			new GradientAlphaKey(0f, 0f),
			new GradientAlphaKey(0.55f, 0.15f),
			new GradientAlphaKey(0f, 1f)
		});
		(colorOverLifetime).color = (val2);
		ParticleSystem.RotationOverLifetimeModule rotationOverLifetime = ps.rotationOverLifetime;
		(rotationOverLifetime).enabled = false;
		ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = ps.velocityOverLifetime;
		(velocityOverLifetime).enabled = false;
		ParticleSystemRenderer component = ripplesObj.GetComponent<ParticleSystemRenderer>();
		component.renderMode = (ParticleSystemRenderMode)2;
		((Renderer)component).material = ringMat;
		ps.Play();
	}

	private Material BuildRingMaterial()
	{
		Shader val = Shader.Find("Sprites/Default");
		if (val == (Object)null)
		{
			val = Shader.Find("Legacy Shaders/Particles/Alpha Blended");
		}
		if (val == (Object)null)
		{
			val = Shader.Find("Unlit/Transparent");
		}
		return new Material(val)
		{
			mainTexture = (Texture)(object)ringTex,
			color = Color.white,
			renderQueue = 3050
		};
	}

	private Texture2D BuildRingTexture()
	{
		Texture2D val = new Texture2D(128, 128, (TextureFormat)4, false);
		((Texture)val).wrapMode = (TextureWrapMode)1;
		((Texture)val).filterMode = (FilterMode)1;
		((Object)val).hideFlags = (HideFlags)61;
		Color[] array = (Color[])(object)new Color[16384];
		float num = 64f;
		float num2 = 64f;
		for (int i = 0; i < 128; i++)
		{
			for (int j = 0; j < 128; j++)
			{
				float num3 = (float)j - num;
				float num4 = (float)i - num2;
				float num5 = Mathf.Sqrt(num3 * num3 + num4 * num4) / 64f;
				float num6 = Mathf.Abs(num5 - 0.75f);
				float num7 = Mathf.Clamp01(1f - num6 / 0.18f);
				float num8 = num7 * num7;
				float num9 = Mathf.Clamp01(1f - num5 / 0.35f) * 0.15f;
				float num10 = Mathf.Clamp01(num8 + num9);
				array[i * 128 + j] = new Color(1f, 1f, 1f, num10);
			}
		}
		val.SetPixels(array);
		val.Apply();
		return val;
	}

	private void Update()
	{
		if (ps == (Object)null || (Object)(object)ripplesObj == (Object)null)
		{
			return;
		}
		if (!ConfigManager.EnableWaterRipples.Value || !(Player.main != (Object)null) || Player.main.IsUnderwater())
		{
			ParticleSystem.EmissionModule emission = ps.emission;
			(emission).rateOverTime = (0f);
			return;
		}
		WeatherManager instance = WeatherManager.Instance;
		if (!(instance == (Object)null))
		{
			float num = Mathf.Clamp01((instance.CurrentIntensity - 1f) / 2f);
			if (num < 0.03f)
			{
				ParticleSystem.EmissionModule emission2 = ps.emission;
				(emission2).rateOverTime = (0f);
				return;
			}
			Vector3 position = ((Component)Player.main).transform.position;
			ripplesObj.transform.position = new Vector3(position.x, 0.05f, position.z);
			ripplesObj.transform.rotation = Quaternion.identity;
			ParticleSystem.EmissionModule emission3 = ps.emission;
			(emission3).rateOverTime = (Mathf.Lerp(20f, 200f, num));
		}
	}
}
