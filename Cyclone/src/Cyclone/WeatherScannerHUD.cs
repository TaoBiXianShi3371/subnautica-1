using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Cyclone;

public class WeatherScannerHUD : MonoBehaviour
{
	private enum IconKind
	{
		Sun,
		Rain,
		Storm,
		Fog
	}

	public static WeatherScannerHUD Instance;

	private static string T(string key)
	{
		return Localization.Translate(key);
	}

	private const float PANEL_W = 252f;

	private const float MARGIN = 20f;

	private const float ROW_H = 18f;

	private const float GRAPH_H = 40f;

	private const int GRAPH_SAMPLES = 90;

	private const float SAMPLE_INTERVAL = 2f;

	private static bool ready;

	private static GUIStyle sTitle;

	private static GUIStyle sRow;

	private static GUIStyle sValue;

	private static GUIStyle sSmall;

	private static GUIStyle sAlert;

	private static Texture2D panelTex;

	private static Texture2D dividerTex;

	private static Texture2D barBgTex;

	private static Texture2D iconSun;

	private static Texture2D iconRain;

	private static Texture2D iconStorm;

	private static Texture2D iconFog;

	private readonly List<float> pressureHist = new List<float>(90);

	private float sampleTimer;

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

	private void Update()
	{
		WeatherManager instance = WeatherManager.Instance;
		if (instance == (Object)null)
		{
			return;
		}
		sampleTimer -= Time.deltaTime;
		if (sampleTimer <= 0f)
		{
			sampleTimer = 2f;
			pressureHist.Add(instance.Pressure);
			if (pressureHist.Count > 90)
			{
				pressureHist.RemoveAt(0);
			}
		}
	}

	private static void EnsureStyles()
	{
		if (!ready)
		{
			panelTex = MakeTex(new Color(0.02f, 0.06f, 0.09f, 0.55f));
			dividerTex = MakeTex(new Color(1f, 1f, 1f, 0.15f));
			barBgTex = MakeTex(new Color(1f, 1f, 1f, 0.08f));
			iconSun = BuildIcon(IconKind.Sun);
			iconRain = BuildIcon(IconKind.Rain);
			iconStorm = BuildIcon(IconKind.Storm);
			iconFog = BuildIcon(IconKind.Fog);
			sTitle = new GUIStyle(GUI.skin.label)
			{
				fontSize = 10,
				fontStyle = (FontStyle)1,
				alignment = (TextAnchor)3
			};
			sTitle.normal.textColor = new Color(1f, 1f, 1f, 0.85f);
			sRow = new GUIStyle(GUI.skin.label)
			{
				fontSize = 11,
				alignment = (TextAnchor)3
			};
			sRow.normal.textColor = new Color(1f, 1f, 1f, 0.55f);
			sValue = new GUIStyle(GUI.skin.label)
			{
				fontSize = 12,
				fontStyle = (FontStyle)1,
				alignment = (TextAnchor)5
			};
			sValue.normal.textColor = new Color(1f, 1f, 1f, 0.95f);
			sSmall = new GUIStyle(GUI.skin.label)
			{
				fontSize = 9,
				fontStyle = (FontStyle)2,
				alignment = (TextAnchor)3
			};
			sSmall.normal.textColor = new Color(1f, 1f, 1f, 0.4f);
			sAlert = new GUIStyle(GUI.skin.label)
			{
				fontSize = 10,
				fontStyle = (FontStyle)1,
				alignment = (TextAnchor)3
			};
			ready = true;
		}
	}

	private static Texture2D MakeTex(Color c)
	{
		Texture2D val = new Texture2D(1, 1, (TextureFormat)4, false);
		val.SetPixel(0, 0, c);
		val.Apply();
		((Object)val).hideFlags = (HideFlags)61;
		return val;
	}

	private static Color AccentFor(WeatherState s)
	{
		return (Color)(s switch
		{
			WeatherState.Rain => new Color(0.45f, 0.7f, 1f), 
			WeatherState.Storm => new Color(1f, 0.45f, 0.4f), 
			WeatherState.Fog => new Color(0.72f, 0.78f, 0.84f), 
			_ => new Color(1f, 0.85f, 0.3f), 
		});
	}

	private void OnGUI()
	{
		if ((ConfigManager.Instance != (Object)null && ConfigManager.Instance.IsOpen) || (Object)(object)Player.main == (Object)null || !IsScannerEquipped())
		{
			return;
		}
		WeatherManager instance = WeatherManager.Instance;
		if (instance == (Object)null)
		{
			return;
		}
		EnsureStyles();
		Color val = AccentFor(instance.TodayWeather);
		string text = null;
		string text2 = null;
		string text3 = null;
		Color red = Color.red;
		Color c = default(Color);
		c = new Color(1f, 0.5f, 0.3f);
		Color c2 = default(Color);
		c2 = new Color(1f, 0.6f, 0.2f);
		WaterspoutController instance2 = WaterspoutController.Instance;
		if (instance2 != (Object)null && instance2.IsActive)
		{
			float num = Vector3.Distance(((Component)Player.main).transform.position, instance2.Position);
			if (num < 600f)
			{
				text = string.Format(T("WATERSPOUT  {0:F0}m"), num);
			}
		}
		if (instance.CurrentIntensity > 2.7f)
		{
			text2 = T("SEVERE STORM");
		}
		if (instance.ForecastUnstable)
		{
			text3 = T("FORECAST UNSTABLE");
		}
		int num2 = ((text != null) ? 1 : 0) + ((text2 != null) ? 1 : 0) + ((text3 != null) ? 1 : 0);
		float num3 = 218f + (float)num2 * 16f + 8f;
		float num4 = (float)Screen.width - 252f - 20f;
		float num5 = 20f;
		GUI.depth = -500;
		GUI.color = Color.white;
		GUI.DrawTexture(new Rect(num4, num5, 252f, num3), (Texture)(object)panelTex);
		GUI.color = val;
		GUI.DrawTexture(new Rect(num4, num5, 2f, num3), (Texture)(object)Texture2D.whiteTexture);
		GUI.color = Color.white;
		Texture2D val2 = IconFor(instance.TodayWeather);
		GUI.color = val;
		if (val2 != (Object)null)
		{
			GUI.DrawTexture(new Rect(num4 + 8f, num5 + 6f, 24f, 24f), (Texture)(object)val2, (ScaleMode)2, true);
		}
		GUI.color = Color.white;
		GUI.Label(new Rect(num4 + 38f, num5 + 6f, 130f, 16f), T("WEATHER SCANNER"), sTitle);
		string text4 = "--:--";
		DayNightCycle main = DayNightCycle.main;
		if (main != (Object)null)
		{
			float num6 = main.GetDayScalar() * 24f + 6f;
			if (num6 >= 24f)
			{
				num6 -= 24f;
			}
			int num7 = Mathf.FloorToInt(num6);
			int num8 = Mathf.FloorToInt((num6 - (float)num7) * 60f);
			text4 = $"{num7:00}:{num8:00}";
		}
		GUI.Label(new Rect(num4 + 252f - 56f, num5 + 6f, 48f, 16f), text4, sValue);
		GUI.DrawTexture(new Rect(num4 + 8f, num5 + 30f, 236f, 1f), (Texture)(object)dividerTex);
		float num9 = num5 + 34f;
		DrawRow(num4, num9, T("TODAY"), T(instance.TodayWeather.ToString()).ToUpper(), val);
		num9 += 18f;
		DrawRow(num4, num9, T("TOMORROW"), T(instance.TomorrowWeather.ToString()).ToUpper(), Color.white);
		num9 += 18f;
		DrawRow(num4, num9, T("TEMP"), $"{instance.AirTemperature:F1} °C", Color.white);
		num9 += 18f;
		string arg = ((instance.PressureTrend > 0.15f) ? " ▲" : ((instance.PressureTrend < -0.15f) ? " ▼" : ""));
		Color valueColor = (Color)((instance.PressureTrend > 0.15f) ? new Color(0.5f, 1f, 0.6f) : ((instance.PressureTrend < -0.15f) ? new Color(1f, 0.6f, 0.3f) : Color.white));
		DrawRow(num4, num9, T("PRESSURE"), $"{instance.Pressure:F0} hPa{arg}", valueColor);
		num9 += 18f;
		DrawRow(num4, num9, T("WIND"), $"{instance.CompassHeading}  {instance.CurrentWindSpeedMs:F1} m/s", Color.white);
		num9 += 18f;
		DrawRow(num4, num9, T("HUMIDITY"), $"{instance.Humidity:F0} %", Color.white);
		num9 += 18f;
		num9 += 2f;
		GUI.Label(new Rect(num4 + 8f, num9, 150f, 12f), T("PRESSURE LOG"), sSmall);
		num9 += 12f;
		Rect val3 = default(Rect);
		val3 = new Rect(num4 + 8f, num9, 236f, 40f);
		GUI.DrawTexture(val3, (Texture)(object)barBgTex);
		if (pressureHist.Count >= 2)
		{
			float num10 = float.MaxValue;
			float num11 = float.MinValue;
			for (int i = 0; i < pressureHist.Count; i++)
			{
				if (pressureHist[i] < num10)
				{
					num10 = pressureHist[i];
				}
				if (pressureHist[i] > num11)
				{
					num11 = pressureHist[i];
				}
			}
			if (num11 - num10 < 1f)
			{
				num10 -= 0.5f;
				num11 += 0.5f;
			}
			Color c3 = default(Color);
			c3 = new Color(val.r, val.g, val.b, 0.9f);
			Vector2 b = default(Vector2);
			for (int j = 1; j < pressureHist.Count; j++)
			{
				float num12 = (float)(j - 1) / 89f;
				float num13 = (float)j / 89f;
				Vector2 a = new Vector2((val3).x + num12 * (val3).width, (val3).yMax - (pressureHist[j - 1] - num10) / (num11 - num10) * (val3).height);
				b = new Vector2((val3).x + num13 * (val3).width, (val3).yMax - (pressureHist[j] - num10) / (num11 - num10) * (val3).height);
				GUILine(a, b, c3, 1.5f);
			}
		}
		num9 += 46f;
		GUI.Label(new Rect(num4 + 8f, num9, 30f, 14f), T("DAY"), sSmall);
		Rect val4 = default(Rect);
		val4 = new Rect(num4 + 34f, num9 + 3f, 172f, 8f);
		GUI.DrawTexture(val4, (Texture)(object)barBgTex);
		GUI.color = new Color(val.r, val.g, val.b, 0.8f);
		GUI.DrawTexture(new Rect((val4).x, (val4).y, (val4).width * instance.DayProgress, (val4).height), (Texture)(object)Texture2D.whiteTexture);
		GUI.color = Color.white;
		GUI.Label(new Rect(num4 + 252f - 44f, num9, 36f, 14f), $"{instance.DayProgress * 100f:F0}%", sSmall);
		num9 += 18f;
		if (text != null)
		{
			DrawAlert(num4, num9, text, red);
			num9 += 16f;
		}
		if (text2 != null)
		{
			DrawAlert(num4, num9, text2, c);
			num9 += 16f;
		}
		if (text3 != null)
		{
			DrawAlert(num4, num9, text3, c2);
			num9 += 16f;
		}
	}

	private void DrawRow(float x, float y, string label, string value, Color valueColor)
	{
		GUI.Label(new Rect(x + 8f, y, 236f, 18f), label, sRow);
		GUI.color = valueColor;
		GUI.Label(new Rect(x + 8f, y, 236f, 18f), value, sValue);
		GUI.color = Color.white;
	}

	private void DrawAlert(float x, float y, string text, Color c)
	{
		float num = 0.6f + 0.4f * Mathf.Sin(Time.time * 4f);
		GUI.color = new Color(c.r, c.g, c.b, num);
		GUI.Label(new Rect(x + 8f, y, 236f, 16f), "⚠ " + text, sAlert);
		GUI.color = Color.white;
	}

	private static void GUILine(Vector2 a, Vector2 b, Color c, float w)
	{
		Matrix4x4 matrix = GUI.matrix;
		Vector2 val = b - a;
		GUIUtility.RotateAroundPivot(Mathf.Atan2(val.y, val.x) * 57.29578f, a);
		GUI.color = c;
		GUI.DrawTexture(new Rect(a.x, a.y, (val).magnitude, w), (Texture)(object)Texture2D.whiteTexture);
		GUI.matrix = matrix;
		GUI.color = Color.white;
	}

	private static Texture2D IconFor(WeatherState s)
	{
		return (Texture2D)(s switch
		{
			WeatherState.Rain => iconRain, 
			WeatherState.Storm => iconStorm, 
			WeatherState.Fog => iconFog, 
			_ => iconSun, 
		});
	}

	private static Texture2D BuildIcon(IconKind kind)
	{
		Texture2D val = new Texture2D(32, 32, (TextureFormat)4, false);
		((Texture)val).filterMode = (FilterMode)1;
		((Texture)val).wrapMode = (TextureWrapMode)1;
		((Object)val).hideFlags = (HideFlags)61;
		bool[] array = new bool[1024];
		if (kind == IconKind.Sun)
		{
			int num = 16;
			int num2 = 16;
			for (int i = 0; i < 32; i++)
			{
				for (int j = 0; j < 32; j++)
				{
					int num3 = j - num;
					int num4 = i - num2;
					if (num3 * num3 + num4 * num4 <= 36)
					{
						array[i * 32 + j] = true;
					}
				}
			}
			for (int k = 0; k < 8; k++)
			{
				float num5 = (float)k * (float)Math.PI / 4f;
				for (int l = 8; l <= 13; l++)
				{
					int num6 = num + Mathf.RoundToInt(Mathf.Cos(num5) * (float)l);
					int num7 = num2 + Mathf.RoundToInt(Mathf.Sin(num5) * (float)l);
					if (num6 >= 0 && num7 >= 0 && num6 < 32 && num7 < 32)
					{
						array[num7 * 32 + num6] = true;
					}
				}
			}
		}
		else
		{
			int[][] array2 = new int[3][]
			{
				new int[3] { 10, 12, 6 },
				new int[3] { 16, 9, 8 },
				new int[3] { 22, 12, 6 }
			};
			foreach (int[] obj in array2)
			{
				int num8 = obj[0];
				int num9 = obj[1];
				int num10 = obj[2];
				for (int n = 0; n < 32; n++)
				{
					for (int num11 = 0; num11 < 32; num11++)
					{
						int num12 = num11 - num8;
						int num13 = n - num9;
						if (num12 * num12 + num13 * num13 <= num10 * num10)
						{
							array[n * 32 + num11] = true;
						}
					}
				}
			}
			for (int num14 = 9; num14 < 15; num14++)
			{
				for (int num15 = 5; num15 < 27; num15++)
				{
					array[num14 * 32 + num15] = true;
				}
			}
			switch (kind)
			{
			case IconKind.Rain:
			{
				for (int num20 = 8; num20 < 26; num20 += 6)
				{
					for (int num21 = 17; num21 < 25; num21++)
					{
						array[num21 * 32 + num20] = true;
						if (num20 + 1 < 32)
						{
							array[num21 * 32 + num20 + 1] = true;
						}
					}
				}
				break;
			}
			case IconKind.Storm:
				array2 = new int[14][]
				{
					new int[2] { 16, 15 },
					new int[2] { 16, 16 },
					new int[2] { 15, 17 },
					new int[2] { 14, 18 },
					new int[2] { 15, 19 },
					new int[2] { 16, 19 },
					new int[2] { 17, 19 },
					new int[2] { 17, 20 },
					new int[2] { 16, 21 },
					new int[2] { 15, 22 },
					new int[2] { 14, 23 },
					new int[2] { 13, 24 },
					new int[2] { 13, 25 },
					new int[2] { 12, 26 }
				};
				foreach (int[] array3 in array2)
				{
					if (array3[0] >= 0 && array3[0] < 32 && array3[1] >= 0 && array3[1] < 32)
					{
						array[array3[1] * 32 + array3[0]] = true;
					}
				}
				break;
			case IconKind.Fog:
			{
				for (int num16 = 0; num16 < 3; num16++)
				{
					int num17 = 18 + num16 * 4;
					int num18 = 6 + num16 % 2 * 3;
					for (int num19 = num18; num19 < 26; num19++)
					{
						if ((num19 - num18) % 7 != 6 && num19 >= 0 && num19 < 32 && num17 < 32)
						{
							array[num17 * 32 + num19] = true;
						}
					}
				}
				break;
			}
			}
		}
		for (int num22 = 0; num22 < 32; num22++)
		{
			for (int num23 = 0; num23 < 32; num23++)
			{
				val.SetPixel(num23, 31 - num22, array[num22 * 32 + num23] ? Color.white : Color.clear);
			}
		}
		val.Apply();
		return val;
	}

	public static bool IsScannerEquipped()
	{
		if (!WeatherScannerItem.Registered)
		{
			return false;
		}
		Inventory main = Inventory.main;
		if (main == (Object)null || main.equipment == null)
		{
			return false;
		}
		try
		{
			if (main.equipment.GetCount(WeatherScannerItem.TechType) > 0)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}
}
