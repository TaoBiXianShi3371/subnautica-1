using System;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Cyclone;

public class RainbowController : MonoBehaviour
{
	public static RainbowController Instance;

	private Texture2D rainbowTex;

	private Mesh rainbowMesh;

	private Material rainbowMat;

	private GameObject rainbowObj;

	private MeshRenderer rainbowRenderer;

	private float timer;

	private const float DURATION = 180f;

	private const float FADE_IN = 5f;

	private const float FADE_OUT = 25f;

	private const int TEX_W = 512;

	private const int TEX_H = 256;

	private const int BLUR_RADIUS = 6;

	private const float WORLD_WIDTH = 500f;

	private const float WORLD_HEIGHT = 150f;

	private const float SPAWN_DISTANCE = 1200f;

	private const float BASE_ALPHA = 0.45f;

	private const float MIN_DAY_SCALAR = 0.25f;

	private Vector3 rainbowWorldPos;

	private bool hasPosition;

	private float currentAlpha;

	private void Awake()
	{
		if (Instance != (Object)null)
		{
			Object.Destroy(this);
			return;
		}
		Instance = this;
		Object.DontDestroyOnLoad(((Component)this).gameObject);
		rainbowTex = BuildRainbowTexture();
		rainbowMesh = BuildQuadMesh();
	}

	private void OnDestroy()
	{
		if (Instance == (Object)(object)this)
		{
			Instance = null;
		}
		if (rainbowTex != (Object)null)
		{
			Object.Destroy(rainbowTex);
		}
		if (rainbowMesh != (Object)null)
		{
			Object.Destroy(rainbowMesh);
		}
		if (rainbowMat != (Object)null)
		{
			Object.Destroy(rainbowMat);
		}
		if (rainbowObj != (Object)null)
		{
			Object.Destroy(rainbowObj);
		}
	}

	public void Trigger()
	{
		Player main = Player.main;
		if (!(main == (Object)null))
		{
			Vector3 forward = ((Component)main).transform.forward;
			forward.y = 0f;
			if ((forward).sqrMagnitude < 0.0001f)
			{
				forward = Vector3.forward;
			}
			(forward).Normalize();
			rainbowWorldPos = ((Component)main).transform.position + forward * 1200f;
			rainbowWorldPos.y = 0f;
			EnsureObject();
			rainbowObj.transform.position = rainbowWorldPos + Vector3.up * 75f;
			rainbowObj.SetActive(true);
			hasPosition = true;
			timer = 180f;
			currentAlpha = 0f;
		}
	}

	public void Hide()
	{
		if (timer <= 0f && !hasPosition)
		{
			return;
		}
		timer = 0f;
		hasPosition = false;
		if (rainbowObj != (Object)null)
		{
			rainbowObj.SetActive(false);
		}
	}

	private void EnsureObject()
	{
		if (!(rainbowObj != (Object)null))
		{
			rainbowObj = new GameObject("Cyclone_Rainbow");
			Object.DontDestroyOnLoad(rainbowObj);
			rainbowObj.AddComponent<MeshFilter>().mesh = rainbowMesh;
			rainbowRenderer = rainbowObj.AddComponent<MeshRenderer>();
			((Renderer)rainbowRenderer).shadowCastingMode = (ShadowCastingMode)0;
			((Renderer)rainbowRenderer).receiveShadows = false;
			Shader val = Shader.Find("Sprites/Default");
			if (val == (Object)null)
			{
				val = Shader.Find("Unlit/Transparent");
			}
			if (val == (Object)null)
			{
				val = Shader.Find("Unlit/Color");
			}
			rainbowMat = new Material(val);
			rainbowMat.mainTexture = (Texture)(object)rainbowTex;
			rainbowMat.color = new Color(1f, 1f, 1f, 0f);
			rainbowMat.renderQueue = 3000;
			if (rainbowMat.HasProperty("_ZWrite"))
			{
				rainbowMat.SetInt("_ZWrite", 0);
			}
			((Renderer)rainbowRenderer).sharedMaterial = rainbowMat;
		}
	}

	private void Update()
	{
		if (timer > 0f)
		{
			timer -= Time.deltaTime;
		}
		if (rainbowObj == (Object)null || !hasPosition)
		{
			return;
		}
		Camera main = Camera.main;
		if (main == (Object)null)
		{
			return;
		}
		bool flag = timer > 0f;
		if (flag && (Object)(object)Player.main == (Object)null)
		{
			flag = false;
		}
		if (flag && Player.main.IsUnderwater())
		{
			flag = false;
		}
		if (flag && (Object)(object)ConfigManager.Instance != (Object)null && ConfigManager.Instance.IsOpen)
		{
			flag = false;
		}
		if (flag && IsPlayerSheltered())
		{
			flag = false;
		}
		WeatherManager instance = WeatherManager.Instance;
		if (flag && (Object)(object)instance != (Object)null)
		{
			if (instance.TodayWeather != 0)
			{
				flag = false;
			}
			if (instance.CurrentIntensity > 0.5f)
			{
				flag = false;
			}
		}
		float num = 1f;
		if (DayNightCycle.main != (Object)null)
		{
			num = DayNightCycle.main.GetDayScalar();
		}
		if (flag && num < 0.25f)
		{
			flag = false;
		}
		Vector3 val = ((Component)main).transform.position - rainbowObj.transform.position;
		val.y = 0f;
		if ((val).sqrMagnitude > 0.0001f)
		{
			rainbowObj.transform.rotation = Quaternion.LookRotation((val).normalized, Vector3.up);
		}
		float num2 = 0f;
		if (flag)
		{
			float num3 = 1f;
			if (timer > 175f)
			{
				num3 = (180f - timer) / 5f;
			}
			else if (timer < 25f)
			{
				num3 = timer / 25f;
			}
			float num4 = Mathf.Clamp01((num - 0.25f) / 0.35f);
			num3 *= num4;
			if (instance != (Object)null)
			{
				float num5 = Mathf.Clamp01(1f - (instance.CurrentIntensity - 0.1f) / 0.4f);
				num3 *= num5;
			}
			num2 = num3;
		}
		currentAlpha = Mathf.MoveTowards(currentAlpha, num2, Time.deltaTime * 0.5f);
		if (rainbowMat != (Object)null)
		{
			rainbowMat.color = new Color(1f, 1f, 1f, currentAlpha * 0.45f);
		}
		if (currentAlpha <= 0.001f && timer <= 0f)
		{
			rainbowObj.SetActive(false);
		}
	}

	private bool IsPlayerSheltered()
	{
		Player main = Player.main;
		if (main == (Object)null)
		{
			return false;
		}
		try
		{
			if (main.currentSub != (Object)null)
			{
				return true;
			}
			if (main.isPiloting)
			{
				return true;
			}
			if (main.currentEscapePod != (Object)null)
			{
				return true;
			}
			if (((Component)main).GetComponentInParent<Vehicle>() != (Object)null)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private Mesh BuildQuadMesh()
	{
		Mesh val = new Mesh
		{
			name = "RainbowQuad"
		};
		float num = 250f;
		float num2 = 75f;
		Vector3[] vertices = (Vector3[])(object)new Vector3[4]
		{
			new Vector3(0f - num, 0f - num2, 0f),
			new Vector3(num, 0f - num2, 0f),
			new Vector3(num, num2, 0f),
			new Vector3(0f - num, num2, 0f)
		};
		Vector2[] uv = (Vector2[])(object)new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(1f, 1f),
			new Vector2(0f, 1f)
		};
		int[] triangles = new int[6] { 0, 1, 2, 0, 2, 3 };
		val.vertices = vertices;
		val.uv = uv;
		val.triangles = triangles;
		val.RecalculateNormals();
		val.RecalculateBounds();
		((Object)val).hideFlags = (HideFlags)61;
		return val;
	}

	private Texture2D BuildRainbowTexture()
	{
		Texture2D val = new Texture2D(512, 256, (TextureFormat)4, false);
		((Texture)val).wrapMode = (TextureWrapMode)1;
		((Texture)val).filterMode = (FilterMode)1;
		((Object)val).hideFlags = (HideFlags)61;
		Color[] array = (Color[])(object)new Color[131072];
		Vector2 val2 = default(Vector2);
		val2 = new Vector2(256f, 0f);
		float num = 252f;
		for (int i = 0; i < 256; i++)
		{
			for (int j = 0; j < 512; j++)
			{
				int num2 = i * 512 + j;
				float num3 = ((float)j - val2.x) / num;
				float num4 = ((float)i - val2.y) / num;
				float num5 = Mathf.Sqrt(num3 * num3 + num4 * num4);
				if (num5 > 0.98f || num5 < 0.78f)
				{
					array[num2] = Color.clear;
					continue;
				}
				float num6 = (num5 - 0.78f) / 0.20000005f;
				float num7 = (1f - num6) * 0.78f;
				float num8 = 0.55f;
				float num9 = 0.72f;
				Color val3 = Color.HSVToRGB(num7, num8, num9);
				float num10 = Mathf.Clamp01((num5 - 0.78f) / 0.04f);
				float num11 = Mathf.Clamp01((0.98f - num5) / 0.03f);
				float num12 = num10 * num11;
				float num13 = Mathf.Clamp01((float)i / 89.6f);
				float num14 = Mathf.Clamp01((float)(256 - i) / 38.4f);
				val3.a = 0.35f * num12 * num13 * num14;
				array[num2] = val3;
			}
		}
		BoxBlur(array, 512, 256, 6);
		val.SetPixels(array);
		val.Apply();
		return val;
	}

	private static void BoxBlur(Color[] pixels, int w, int h, int radius)
	{
		Color[] array = (Color[])(object)new Color[pixels.Length];
		for (int i = 0; i < h; i++)
		{
			for (int j = 0; j < w; j++)
			{
				float num = 0f;
				float num2 = 0f;
				float num3 = 0f;
				float num4 = 0f;
				int num5 = Mathf.Max(0, i - radius);
				int num6 = Mathf.Min(h - 1, i + radius);
				int num7 = Mathf.Max(0, j - radius);
				int num8 = Mathf.Min(w - 1, j + radius);
				int num9 = 0;
				for (int k = num5; k <= num6; k++)
				{
					int num10 = k * w;
					for (int l = num7; l <= num8; l++)
					{
						Color val = pixels[num10 + l];
						num += val.r;
						num2 += val.g;
						num3 += val.b;
						num4 += val.a;
						num9++;
					}
				}
				if (num9 > 0)
				{
					float num11 = 1f / (float)num9;
					array[i * w + j] = new Color(num * num11, num2 * num11, num3 * num11, num4 * num11);
				}
				else
				{
					array[i * w + j] = Color.clear;
				}
			}
		}
		Array.Copy(array, pixels, pixels.Length);
	}
}
