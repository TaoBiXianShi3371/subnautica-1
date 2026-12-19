using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Cyclone;

public class WeatherIconHUD : MonoBehaviour
{
	private enum IconType
	{
		Sun,
		Rain,
		Storm,
		Fog
	}

	public static WeatherIconHUD Instance;

	private static Texture2D texSun;

	private static Texture2D texRain;

	private static Texture2D texStorm;

	private static Texture2D texFog;

	private static GUIStyle styleWind;

	private static bool ready;

	private const int ICON_SIZE = 64;

	private const float HUD_SIZE = 44f;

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

	private static void EnsureStyles()
	{
		if (!ready)
		{
			texSun = MakeIcon(new Color(1f, 0.85f, 0.25f), IconType.Sun);
			texRain = MakeIcon(new Color(0.55f, 0.75f, 0.9f), IconType.Rain);
			texStorm = MakeIcon(new Color(0.55f, 0.75f, 0.9f), IconType.Storm);
			texFog = MakeIcon(new Color(0.78f, 0.82f, 0.86f), IconType.Fog);
			styleWind = new GUIStyle(GUI.skin.label)
			{
				fontSize = 12,
				fontStyle = (FontStyle)1,
				alignment = (TextAnchor)2
			};
			styleWind.normal.textColor = new Color(0.9f, 0.95f, 1f);
			ready = true;
		}
	}

	private static Texture2D MakeIcon(Color fillColor, IconType type)
	{
		bool[] array = new bool[4096];
		switch (type)
		{
		case IconType.Sun:
			DrawSun(array);
			break;
		case IconType.Rain:
			DrawCloud(array);
			DrawRainDrops(array);
			break;
		case IconType.Storm:
			DrawCloud(array);
			DrawLightning(array);
			break;
		case IconType.Fog:
			DrawCloud(array);
			DrawFogLines(array);
			break;
		}
		bool[] array2 = new bool[4096];
		for (int i = 0; i < 64; i++)
		{
			for (int j = 0; j < 64; j++)
			{
				if (!array[i * 64 + j])
				{
					continue;
				}
				for (int k = -1; k <= 1; k++)
				{
					for (int l = -1; l <= 1; l++)
					{
						int num = j + l;
						int num2 = i + k;
						if (num >= 0 && num2 >= 0 && num < 64 && num2 < 64)
						{
							array2[num2 * 64 + num] = true;
						}
					}
				}
			}
		}
		Texture2D val = new Texture2D(64, 64, (TextureFormat)4, false);
		Color[] array3 = (Color[])(object)new Color[4096];
		Color val2 = default(Color);
		val2 = new Color(0f, 0f, 0f, 0f);
		Color val3 = default(Color);
		val3 = new Color(0.05f, 0.05f, 0.05f, 1f);
		for (int m = 0; m < 64; m++)
		{
			for (int n = 0; n < 64; n++)
			{
				int num3 = m * 64 + n;
				if (array[num3])
				{
					array3[num3] = fillColor;
				}
				else if (array2[num3])
				{
					array3[num3] = val3;
				}
				else
				{
					array3[num3] = val2;
				}
			}
		}
		ApplyOverlay(array3, type);
		Color[] array4 = (Color[])(object)new Color[array3.Length];
		for (int num4 = 0; num4 < 64; num4++)
		{
			for (int num5 = 0; num5 < 64; num5++)
			{
				array4[num4 * 64 + num5] = array3[(63 - num4) * 64 + num5];
			}
		}
		val.SetPixels(array4);
		val.Apply();
		((Texture)val).filterMode = (FilterMode)1;
		((Object)val).hideFlags = (HideFlags)61;
		return val;
	}

	private static void ApplyOverlay(Color[] pixels, IconType type)
	{
		switch (type)
		{
		case IconType.Rain:
		{
			Color val2 = default(Color);
			val2 = new Color(0.35f, 0.6f, 0.9f, 1f);
			for (int k = 44; k < 60; k++)
			{
				for (int l = 16; l < 48; l++)
				{
					int num2 = k * 64 + l;
					if (pixels[num2].a > 0.5f && pixels[num2] != new Color(0.05f, 0.05f, 0.05f, 1f))
					{
						pixels[num2] = val2;
					}
				}
			}
			break;
		}
		case IconType.Storm:
		{
			Color val = default(Color);
			val = new Color(1f, 0.9f, 0.3f, 1f);
			for (int i = 44; i < 62; i++)
			{
				for (int j = 20; j < 44; j++)
				{
					int num = i * 64 + j;
					if (pixels[num].a > 0.5f && pixels[num] != new Color(0.05f, 0.05f, 0.05f, 1f))
					{
						pixels[num] = val;
					}
				}
			}
			break;
		}
		}
	}

	private static void DrawSun(bool[] mask)
	{
		int num = 32;
		int num2 = 32;
		for (int i = 0; i < 64; i++)
		{
			for (int j = 0; j < 64; j++)
			{
				int num3 = j - num;
				int num4 = i - num2;
				if (num3 * num3 + num4 * num4 <= 225)
				{
					mask[i * 64 + j] = true;
				}
			}
		}
		for (int k = 0; k < 8; k++)
		{
			float num5 = (float)k * (float)Math.PI / 4f;
			for (int l = 20; l <= 30; l++)
			{
				for (int m = -1; m <= 1; m++)
				{
					int num6 = num + Mathf.RoundToInt(Mathf.Cos(num5) * (float)l - Mathf.Sin(num5) * (float)m);
					int num7 = num2 + Mathf.RoundToInt(Mathf.Sin(num5) * (float)l + Mathf.Cos(num5) * (float)m);
					if (num6 >= 0 && num7 >= 0 && num6 < 64 && num7 < 64)
					{
						mask[num7 * 64 + num6] = true;
					}
				}
			}
		}
	}

	private static void DrawCloud(bool[] mask)
	{
		int[][] array = new int[3][]
		{
			new int[3] { 20, 34, 12 },
			new int[3] { 32, 28, 15 },
			new int[3] { 44, 34, 12 }
		};
		foreach (int[] obj in array)
		{
			int num = obj[0];
			int num2 = obj[1];
			int num3 = obj[2];
			for (int j = 0; j < 64; j++)
			{
				for (int k = 0; k < 64; k++)
				{
					int num4 = k - num;
					int num5 = j - num2;
					if (num4 * num4 + num5 * num5 <= num3 * num3)
					{
						mask[j * 64 + k] = true;
					}
				}
			}
		}
		for (int l = 34; l < 42; l++)
		{
			for (int m = 10; m < 54; m++)
			{
				mask[l * 64 + m] = true;
			}
		}
	}

	private static void DrawRainDrops(bool[] mask)
	{
		int[] array = new int[3] { 20, 32, 44 };
		foreach (int num in array)
		{
			for (int j = 44; j < 58; j++)
			{
				for (int k = -1; k <= 1; k++)
				{
					int num2 = num + k;
					if (num2 >= 0 && num2 < 64)
					{
						mask[j * 64 + num2] = true;
					}
				}
			}
		}
	}

	private static void DrawFogLines(bool[] mask)
	{
		int[] array = new int[3] { 46, 52, 58 };
		for (int i = 0; i < array.Length; i++)
		{
			int num = 12 + i % 2 * 4;
			for (int j = num; j <= 52; j++)
			{
				if ((j - num) % 14 == 13)
				{
					continue;
				}
				for (int k = 0; k <= 1; k++)
				{
					int num2 = array[i] + k;
					if (j >= 0 && j < 64 && num2 >= 0 && num2 < 64)
					{
						mask[num2 * 64 + j] = true;
					}
				}
			}
		}
	}

	private static void DrawLightning(bool[] mask)
	{
		DrawThickLine(mask, 34, 44, 28, 52, 2);
		DrawThickLine(mask, 28, 52, 38, 52, 2);
		DrawThickLine(mask, 38, 52, 32, 60, 2);
	}

	private static void DrawThickLine(bool[] mask, int x0, int y0, int x1, int y1, int th)
	{
		int num = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0)) * 2;
		if (num == 0)
		{
			return;
		}
		for (int i = 0; i <= num; i++)
		{
			float num2 = (float)i / (float)num;
			int num3 = Mathf.RoundToInt(Mathf.Lerp((float)x0, (float)x1, num2));
			int num4 = Mathf.RoundToInt(Mathf.Lerp((float)y0, (float)y1, num2));
			for (int j = -th; j <= th; j++)
			{
				for (int k = -th; k <= th; k++)
				{
					int num5 = num3 + j;
					int num6 = num4 + k;
					if (num5 >= 0 && num6 >= 0 && num5 < 64 && num6 < 64)
					{
						mask[num6 * 64 + num5] = true;
					}
				}
			}
		}
	}

	private void OnGUI()
	{
		if (!ConfigManager.EnableHudIcon.Value || (ConfigManager.Instance != (Object)null && ConfigManager.Instance.IsOpen) || (Object)(object)Player.main == (Object)null || Player.main.IsUnderwater() || WeatherScannerHUD.IsScannerEquipped())
		{
			return;
		}
		WeatherManager instance = WeatherManager.Instance;
		if (!(instance == (Object)null))
		{
			EnsureStyles();
			Texture2D val = texSun;
			switch (instance.TodayWeather)
			{
			case WeatherState.Rain:
				val = texRain;
				break;
			case WeatherState.Storm:
				val = texStorm;
				break;
			case WeatherState.Fog:
				val = texFog;
				break;
			}
			float num = (float)Screen.width - 44f - 20f;
			float num2 = 20f;
			GUI.depth = -500;
			GUI.color = Color.white;
			GUI.DrawTexture(new Rect(num, num2, 44f, 44f), (Texture)(object)val, (ScaleMode)2, true);
			string text = $"{instance.CurrentWindSpeedMs:F1} m/s";
			GUI.Label(new Rect(num - 40f, num2 + 44f + 2f, 104f, 20f), text, styleWind);
		}
	}
}
