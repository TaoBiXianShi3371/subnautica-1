using BepInEx.Configuration;
using UnityEngine;

namespace Cyclone;

public class RaindropsOnLens : MonoBehaviour
{
	public static RaindropsOnLens Instance;

	private const int TEX_SIZE = 512;

	private const float TILE_SIZE_PX = 700f;

	private const float RISE_RATE = 0.2f;

	private const float FALL_RATE = 1f / 15f;

	private const float RAIN_THRESHOLD = 0.05f;

	private const float LENS_ALPHA = 0.32f;

	private const float SLIDE_SPEED = 0.015f;

	private static Texture2D dropTex;

	private static bool styleReady;

	private float wetness;

	private float slideV;

	private void Awake()
	{
		if (Instance != (Object)null)
		{
			Object.Destroy(this);
			return;
		}
		Instance = this;
		Object.DontDestroyOnLoad(((Component)this).gameObject);
	}

	private void OnDestroy()
	{
		if (Instance == (Object)(object)this)
		{
			Instance = null;
		}
	}

	private static void EnsureStyle()
	{
		if (!styleReady)
		{
			dropTex = BuildDropTexture();
			styleReady = true;
		}
	}

	private void Update()
	{
		if (Player.main != (Object)null && Player.main.IsUnderwater())
		{
			wetness = 0f;
			return;
		}
		float num = 0f;
		bool flag = (Object)(object)ConfigManager.Instance != (Object)null && ConfigManager.Instance.IsOpen;
		if (ConfigManager.EnableLensDrops != null && ConfigManager.EnableLensDrops.Value && !flag && (Object)(object)Player.main != (Object)null && !ShelterHelper.IsPlayerSheltered())
		{
			WeatherManager instance = WeatherManager.Instance;
			if (instance != (Object)null)
			{
				float num2 = Mathf.Clamp01((instance.CurrentIntensity - 1f) / 2f);
				if (num2 > 0.05f)
				{
					num = Mathf.Clamp01((num2 - 0.05f) / 0.95f);
				}
			}
		}
		if (wetness < num)
		{
			wetness = Mathf.MoveTowards(wetness, num, 0.2f * Time.deltaTime);
		}
		else
		{
			wetness = Mathf.MoveTowards(wetness, num, 1f / 15f * Time.deltaTime);
		}
		if (wetness > 0.001f)
		{
			slideV += 0.015f * Time.deltaTime * (0.5f + wetness);
			if (slideV > 1f)
			{
				slideV -= 1f;
			}
		}
	}

	private void OnGUI()
	{
		if (wetness < 0.005f || (ConfigManager.Instance != (Object)null && ConfigManager.Instance.IsOpen) || (Object)(object)Player.main == (Object)null || Player.main.IsUnderwater() || (Object)(object)Camera.main == (Object)null)
		{
			return;
		}
		ConfigEntry<bool> enableLensDrops = ConfigManager.EnableLensDrops;
		if (enableLensDrops != null && enableLensDrops.Value)
		{
			EnsureStyle();
			if (!(dropTex == (Object)null))
			{
				float num = ConfigManager.LensDropsIntensity?.Value ?? 1f;
				float num2 = Mathf.Clamp01(wetness * 0.32f * num);
				GUI.depth = -600;
				float num3 = (float)Screen.width / 700f;
				float num4 = (float)Screen.height / 700f;
				Rect val = default(Rect);
				val = new Rect(0f, slideV, num3, num4);
				GUI.color = new Color(1f, 1f, 1f, num2);
				GUI.DrawTextureWithTexCoords(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), (Texture)(object)dropTex, val);
				GUI.color = Color.white;
			}
		}
	}

	private static Texture2D BuildDropTexture()
	{
		Texture2D val = new Texture2D(512, 512, (TextureFormat)4, false);
		((Texture)val).wrapMode = (TextureWrapMode)0;
		((Texture)val).filterMode = (FilterMode)1;
		((Object)val).hideFlags = (HideFlags)61;
		Color[] array = (Color[])(object)new Color[262144];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Color.clear;
		}
		for (int j = 0; j < 3; j++)
		{
			float num = ((float)j + 0.5f) / 3f * 512f + Random.Range(-40f, 40f);
			float num2 = Random.value * 512f;
			float r = Random.Range(6f, 9f);
			float stretch = Random.Range(1.3f, 1.7f);
			float intensity = Random.Range(0.35f, 0.6f);
			for (int k = -1; k <= 1; k++)
			{
				for (int l = -1; l <= 1; l++)
				{
					DrawDrop(array, num + (float)(k * 512), num2 + (float)(l * 512), r, stretch, intensity);
				}
			}
		}
		val.SetPixels(array);
		val.Apply();
		return val;
	}

	private static void DrawDrop(Color[] px, float cx, float cy, float r, float stretch, float intensity)
	{
		int num = Mathf.Max(0, Mathf.FloorToInt(cx - r * 1.5f));
		int num2 = Mathf.Min(511, Mathf.CeilToInt(cx + r * 1.5f));
		int num3 = Mathf.Max(0, Mathf.FloorToInt(cy - r * 1.5f * stretch));
		int num4 = Mathf.Min(511, Mathf.CeilToInt(cy + r * 1.5f * stretch));
		for (int i = num3; i <= num4; i++)
		{
			for (int j = num; j <= num2; j++)
			{
				float num5 = ((float)j - cx) / r;
				float num6 = ((float)i - cy) / (r * stretch);
				float num7 = Mathf.Sqrt(num5 * num5 + num6 * num6);
				if (!(num7 > 1f))
				{
					float num8 = 1f - num7;
					num8 = num8 * num8 * (3f - 2f * num8);
					num8 *= intensity;
					int num9 = i * 512 + j;
					float num10 = Mathf.Clamp01(px[num9].a + num8);
					float num11 = Mathf.Lerp(0.72f, 0.95f, 1f - num7);
					px[num9] = new Color(num11 * 0.97f, num11 * 0.99f, num11, num10);
				}
			}
		}
	}
}
