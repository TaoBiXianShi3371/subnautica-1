using System;
using BepInEx.Configuration;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Cyclone;

public class ConfigManager : MonoBehaviour
{
	public static ConfigManager Instance;

	public static ConfigEntry<float> MinClearMinutes;

	public static ConfigEntry<float> MaxClearMinutes;

	public static ConfigEntry<float> MinRainMinutes;

	public static ConfigEntry<float> MaxRainMinutes;

	public static ConfigEntry<float> MinStormMinutes;

	public static ConfigEntry<float> MaxStormMinutes;

	public static ConfigEntry<float> MinFogMinutes;

	public static ConfigEntry<float> MaxFogMinutes;

	public static ConfigEntry<float> RainParticles;

	public static ConfigEntry<float> FogDensity;

	public static ConfigEntry<float> SunDimFactor;

	public static ConfigEntry<float> MinThunderDelay;

	public static ConfigEntry<float> MaxThunderDelay;

	public static ConfigEntry<float> LightningStrikeChance;

	public static ConfigEntry<float> LightningSurviveChance;

	public static ConfigEntry<float> LightningFlashIntensity;

	public static ConfigEntry<float> WaveAmplitude;

	public static ConfigEntry<float> WindStrength;

	public static ConfigEntry<bool> EnableHudIcon;

	public static ConfigEntry<bool> EnableWeatherPrediction;

	public static ConfigEntry<float> ProbClear;

	public static ConfigEntry<float> ProbRain;

	public static ConfigEntry<float> ProbFog;

	public static ConfigEntry<bool> EnableLensDrops;

	public static ConfigEntry<float> LensDropsIntensity;

	public static ConfigEntry<bool> EnableSkyLightning;

	public static ConfigEntry<bool> EnableThunderDelay;

	public static ConfigEntry<bool> EnableHeatLightning;

	public static ConfigEntry<bool> EnableWaterRipples;

	public static ConfigEntry<bool> EnableMorningFog;

	public static ConfigEntry<float> MorningFogIntensity;

	public static ConfigEntry<bool> EnableMeteorShower;

	public static ConfigEntry<float> MeteorShowerChance;

	public static ConfigEntry<int> MeteorsPerShower;

	public static ConfigEntry<float> MeteorSpawnGap;

	private bool isOpen;

	private Rect windowRect = new Rect(40f, 40f, 720f, 640f);

	private int activeTab;

	private readonly string[] tabs = new string[6] { "WEATHER", "STORM", "PREDICTION", "HISTORY", "DEBUG", "ABOUT" };

	private Vector2 scrollPos = Vector2.zero;

	private static bool stylesReady;

	private static GUIStyle styleTitle;

	private static GUIStyle styleSubtitle;

	private static GUIStyle styleTabActive;

	private static GUIStyle styleTabIdle;

	private static GUIStyle styleSectionHeader;

	private static GUIStyle styleLabel;

	private static GUIStyle styleValue;

	private static GUIStyle styleHint;

	private static GUIStyle styleAbout;

	private static GUIStyle styleButton;

	private static Texture2D bgTex;

	private static Texture2D accentTex;

	private static Texture2D btnNormalTex;

	private static Texture2D btnHoverTex;

	private static Texture2D btnActiveTex;

	private static Texture2D histBgTex;

	private static Texture2D histBarBgTex;

	private static Texture2D histClearTex;

	private static Texture2D histRainTex;

	private static Texture2D histStormTex;

	private static Texture2D histFogTex;

	public bool IsOpen => isOpen;

	private static string T(string key)
	{
		return Localization.Translate(key);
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
	}

	private void OnDestroy()
	{
		if (Instance == (Object)(object)this)
		{
			Instance = null;
		}
	}

	public static void BindConfig(ConfigFile cfg)
	{
		MinClearMinutes = cfg.Bind<float>("Weather", "MinClearMinutes", 8f, "Min clear time");
		MaxClearMinutes = cfg.Bind<float>("Weather", "MaxClearMinutes", 15f, "Max clear time");
		MinRainMinutes = cfg.Bind<float>("Weather", "MinRainMinutes", 3f, "Min rain time");
		MaxRainMinutes = cfg.Bind<float>("Weather", "MaxRainMinutes", 8f, "Max rain time");
		MinStormMinutes = cfg.Bind<float>("Weather", "MinStormMinutes", 2f, "Min storm time");
		MaxStormMinutes = cfg.Bind<float>("Weather", "MaxStormMinutes", 5f, "Max storm time");
		MinFogMinutes = cfg.Bind<float>("Weather", "MinFogMinutes", 2f, "Min fog time");
		MaxFogMinutes = cfg.Bind<float>("Weather", "MaxFogMinutes", 6f, "Max fog time");
		ProbClear = cfg.Bind<float>("Weather", "ProbClear", 0.55f, "Chance for Clear day (0..1)");
		ProbRain = cfg.Bind<float>("Weather", "ProbRain", 0.25f, "Chance for Rain day (0..1)");
		ProbFog = cfg.Bind<float>("Weather", "ProbFog", 0.1f, "Chance for Fog day (0..1)");
		RainParticles = cfg.Bind<float>("Effects", "RainParticlesPerSec", 2500f, "Rain particles per sec");
		FogDensity = cfg.Bind<float>("Effects", "FogDensity", 0.012f, "Fog density during Fog weather");
		SunDimFactor = cfg.Bind<float>("Effects", "SunDimFactor", 0.35f, "Sun dim factor");
		MinThunderDelay = cfg.Bind<float>("Storm", "MinThunderDelay", 6f, "Min seconds between lightning");
		MaxThunderDelay = cfg.Bind<float>("Storm", "MaxThunderDelay", 22f, "Max seconds between lightning");
		LightningStrikeChance = cfg.Bind<float>("Storm", "LightningStrikeChance", 0.005f, "Chance lightning hits player");
		LightningSurviveChance = cfg.Bind<float>("Storm", "LightningSurviveChance", 0.012f, "Chance to survive strike");
		LightningFlashIntensity = cfg.Bind<float>("Storm", "LightningFlashIntensity", 1f, "Multiplier for the bright screen flash (0.1 to 3.0)");
		WaveAmplitude = cfg.Bind<float>("Storm", "WaveAmplitude", 1.6f, "Wave amplitude multiplier");
		WindStrength = cfg.Bind<float>("Storm", "WindStrength", 1f, "Wind strength multiplier");
		EnableHudIcon = cfg.Bind<bool>("UI", "EnableHudIcon", true, "Show weather icon on HUD");
		EnableWeatherPrediction = cfg.Bind<bool>("UI", "EnableWeatherPrediction", true, "Enable weather scanner item");
		EnableLensDrops = cfg.Bind<bool>("UI", "EnableLensDrops", true, "Show raindrops on camera lens");
		LensDropsIntensity = cfg.Bind<float>("UI", "LensDropsIntensity", 1f, "Lens drops opacity multiplier");
		EnableSkyLightning = cfg.Bind<bool>("Effects", "EnableSkyLightning", true, "Draw visual lightning bolts");
		EnableThunderDelay = cfg.Bind<bool>("Realism", "EnableThunderDelay", true, "Realistic thunder delay");
		EnableHeatLightning = cfg.Bind<bool>("Realism", "EnableHeatLightning", true, "Distant storm at night");
		EnableWaterRipples = cfg.Bind<bool>("Realism", "EnableWaterRipples", true, "Ripple rings on water surface");
		EnableMorningFog = cfg.Bind<bool>("Realism", "EnableMorningFog", true, "Enable morning sea fog");
		MorningFogIntensity = cfg.Bind<float>("Realism", "MorningFogIntensity", 1f, "Morning fog strength multiplier (0..2)");
		EnableMeteorShower = cfg.Bind<bool>("Realism", "EnableMeteorShower", true, "Enable meteor shower events on clear nights");
		MeteorShowerChance = cfg.Bind<float>("Realism", "MeteorShowerChance", 0.08f, "Natural chance per 30s check on clear night (0..1)");
		MeteorsPerShower = cfg.Bind<int>("Realism", "MeteorsPerShower", 20, "Total meteors per shower event (3-40)");
		MeteorSpawnGap = cfg.Bind<float>("Realism", "MeteorSpawnGap", 2.5f, "Average seconds between meteor falls in a shower (0.5-10)");
	}

	private void Update()
	{
		if (Input.GetKeyDown((KeyCode)127))
		{
			if (!isOpen)
			{
				OpenMenu();
			}
			else
			{
				CloseMenu();
			}
		}
	}

	private void LateUpdate()
	{
		if (isOpen)
		{
			if ((int)Cursor.lockState != 0)
			{
				Cursor.lockState = (CursorLockMode)0;
			}
			if (!Cursor.visible)
			{
				Cursor.visible = true;
			}
		}
	}

	private void OpenMenu()
	{
		isOpen = true;
		Cursor.lockState = (CursorLockMode)0;
		Cursor.visible = true;
	}

	private void CloseMenu()
	{
		isOpen = false;
		Cursor.lockState = (CursorLockMode)1;
		Cursor.visible = false;
	}

	private static void EnsureStyles()
	{
		if (!stylesReady)
		{
			bgTex = MakeTex(new Color(0.05f, 0.08f, 0.12f, 0.96f));
			accentTex = MakeTex(new Color(0.2f, 0.75f, 0.95f, 1f));
			btnNormalTex = MakeTex(new Color(0.12f, 0.22f, 0.32f, 1f));
			btnHoverTex = MakeTex(new Color(0.2f, 0.4f, 0.55f, 1f));
			btnActiveTex = MakeTex(new Color(0.1f, 0.3f, 0.45f, 1f));
			histBgTex = MakeTex(new Color(0.06f, 0.1f, 0.15f, 1f));
			histBarBgTex = MakeTex(new Color(0.1f, 0.14f, 0.2f, 0.6f));
			histClearTex = MakeTex(new Color(1f, 0.85f, 0.3f, 1f));
			histRainTex = MakeTex(new Color(0.45f, 0.65f, 1f, 1f));
			histStormTex = MakeTex(new Color(0.35f, 0.38f, 0.45f, 1f));
			histFogTex = MakeTex(new Color(0.75f, 0.8f, 0.85f, 1f));
			styleTitle = new GUIStyle(GUI.skin.label)
			{
				fontSize = 22,
				fontStyle = (FontStyle)1,
				alignment = (TextAnchor)4
			};
			styleTitle.normal.textColor = new Color(0.4f, 0.9f, 1f);
			styleSubtitle = new GUIStyle(GUI.skin.label)
			{
				fontSize = 11,
				fontStyle = (FontStyle)2,
				alignment = (TextAnchor)4
			};
			styleSubtitle.normal.textColor = new Color(0.6f, 0.7f, 0.8f);
			styleTabActive = new GUIStyle(GUI.skin.button)
			{
				fontSize = 11,
				fontStyle = (FontStyle)1,
				alignment = (TextAnchor)4
			};
			styleTabActive.normal.textColor = Color.white;
			styleTabActive.normal.background = MakeTex(new Color(0.18f, 0.55f, 0.75f, 1f));
			styleTabActive.hover.background = MakeTex(new Color(0.22f, 0.65f, 0.85f, 1f));
			styleTabActive.active.background = MakeTex(new Color(0.15f, 0.45f, 0.65f, 1f));
			styleTabIdle = new GUIStyle(styleTabActive);
			styleTabIdle.normal.background = MakeTex(new Color(0.1f, 0.16f, 0.22f, 1f));
			styleTabIdle.hover.background = MakeTex(new Color(0.15f, 0.25f, 0.32f, 1f));
			styleTabIdle.normal.textColor = new Color(0.75f, 0.85f, 0.95f);
			styleSectionHeader = new GUIStyle(GUI.skin.label)
			{
				fontSize = 14,
				fontStyle = (FontStyle)1
			};
			styleSectionHeader.normal.textColor = new Color(0.4f, 0.9f, 1f);
			styleLabel = new GUIStyle(GUI.skin.label)
			{
				fontSize = 12
			};
			styleLabel.normal.textColor = new Color(0.85f, 0.9f, 0.95f);
			styleValue = new GUIStyle(GUI.skin.label)
			{
				fontSize = 12,
				fontStyle = (FontStyle)1,
				alignment = (TextAnchor)5
			};
			styleValue.normal.textColor = new Color(1f, 0.85f, 0.3f);
			styleHint = new GUIStyle(GUI.skin.label)
			{
				fontSize = 10,
				fontStyle = (FontStyle)2,
				wordWrap = true
			};
			styleHint.normal.textColor = new Color(0.55f, 0.65f, 0.75f);
			styleAbout = new GUIStyle(GUI.skin.label)
			{
				fontSize = 12,
				wordWrap = true
			};
			styleAbout.normal.textColor = new Color(0.85f, 0.9f, 0.95f);
			styleButton = new GUIStyle(GUI.skin.button)
			{
				fontSize = 13,
				fontStyle = (FontStyle)1,
				alignment = (TextAnchor)4
			};
			styleButton.normal.textColor = Color.white;
			styleButton.normal.background = btnNormalTex;
			styleButton.hover.background = btnHoverTex;
			styleButton.active.background = btnActiveTex;
			stylesReady = true;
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

	private void OnGUI()
	{
		if (isOpen)
		{
			GUI.depth = -10000;
			EnsureStyles();
			GUI.color = new Color(0f, 0f, 0f, 0.55f);
			GUI.DrawTexture(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height), (Texture)(object)Texture2D.whiteTexture);
			GUI.color = Color.white;
			windowRect = GUI.Window(24330, windowRect, new GUI.WindowFunction(DrawWindow), "", GUIStyle.none);
		}
	}

	private void DrawWindow(int id)
	{
		GUI.DrawTexture(new Rect(0f, 0f, (windowRect).width, (windowRect).height), (Texture)(object)bgTex);
		GUI.DrawTexture(new Rect(0f, 0f, (windowRect).width, 3f), (Texture)(object)accentTex);
		GUI.Label(new Rect(0f, 10f, (windowRect).width, 30f), T("CYCLONE - WEATHER CONTROL"), styleTitle);
		GUI.Label(new Rect(0f, 38f, (windowRect).width, 20f), T("v0.1.7   -   Press Delete to close"), styleSubtitle);
		GUI.DrawTexture(new Rect(20f, 64f, (windowRect).width - 40f, 1f), (Texture)(object)accentTex);
		float num = ((windowRect).width - 40f) / (float)tabs.Length;
		for (int i = 0; i < tabs.Length; i++)
		{
			GUIStyle val = ((activeTab == i) ? styleTabActive : styleTabIdle);
			if (GUI.Button(new Rect(20f + (float)i * num, 74f, num - 2f, 30f), T(tabs[i]), val))
			{
				activeTab = i;
			}
		}
		GUILayout.BeginArea(new Rect(20f, 114f, (windowRect).width - 40f, (windowRect).height - 150f));
		scrollPos = GUILayout.BeginScrollView(scrollPos, Array.Empty<GUILayoutOption>());
		switch (activeTab)
		{
		case 0:
			DrawWeatherTab();
			break;
		case 1:
			DrawStormTab();
			break;
		case 2:
			DrawPredictionTab();
			break;
		case 3:
			DrawHistoryTab();
			break;
		case 4:
			DrawDebugTab();
			break;
		case 5:
			DrawAboutTab();
			break;
		}
		GUILayout.EndScrollView();
		GUILayout.EndArea();
		GUI.DrawTexture(new Rect(0f, (windowRect).height - 30f, (windowRect).width, 1f), (Texture)(object)accentTex);
		GUI.Label(new Rect(20f, (windowRect).height - 24f, (windowRect).width - 40f, 20f), T("Settings saved to BepInEx/config/"), styleHint);
		GUI.DragWindow(new Rect(0f, 0f, (windowRect).width, 60f));
	}

	private void DrawWeatherTab()
	{
		GUILayout.Label(T("-- CLEAR --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		DrawSlider("Min clear time (min)", MinClearMinutes, 0.5f, 30f, "f1");
		DrawSlider("Max clear time (min)", MaxClearMinutes, 0.5f, 60f, "f1");
		if (MinClearMinutes.Value > MaxClearMinutes.Value)
		{
			MinClearMinutes.Value = MaxClearMinutes.Value;
		}
		GUILayout.Space(12f);
		GUILayout.Label(T("-- RAIN --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		DrawSlider("Min rain time (min)", MinRainMinutes, 0.5f, 20f, "f1");
		DrawSlider("Max rain time (min)", MaxRainMinutes, 0.5f, 40f, "f1");
		if (MinRainMinutes.Value > MaxRainMinutes.Value)
		{
			MinRainMinutes.Value = MaxRainMinutes.Value;
		}
		GUILayout.Space(12f);
		GUILayout.Label(T("-- STORM --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		DrawSlider("Min storm time (min)", MinStormMinutes, 0.5f, 15f, "f1");
		DrawSlider("Max storm time (min)", MaxStormMinutes, 0.5f, 30f, "f1");
		if (MinStormMinutes.Value > MaxStormMinutes.Value)
		{
			MinStormMinutes.Value = MaxStormMinutes.Value;
		}
		GUILayout.Space(12f);
		GUILayout.Label(T("-- FOG (4th weather type) --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		DrawSlider("Min fog time (min)", MinFogMinutes, 0.5f, 20f, "f1");
		DrawSlider("Max fog time (min)", MaxFogMinutes, 0.5f, 40f, "f1");
		if (MinFogMinutes.Value > MaxFogMinutes.Value)
		{
			MinFogMinutes.Value = MaxFogMinutes.Value;
		}
		DrawSlider("Fog density (Fog weather)", FogDensity, 0.002f, 0.03f, "f3");
		GUILayout.Space(12f);
		GUILayout.Label(T("-- DAY PROBABILITY --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		DrawSlider("Clear day chance", ProbClear, 0f, 1f, "f2");
		DrawSlider("Rain day chance", ProbRain, 0f, 1f, "f2");
		DrawSlider("Fog day chance", ProbFog, 0f, 0.5f, "f2");
		float num = Mathf.Max(0f, 1f - (ProbClear.Value + ProbRain.Value + ProbFog.Value));
		GUILayout.Label(string.Format(T("Storm day chance (remainder): {0:F0}%"), num * 100f), styleHint, Array.Empty<GUILayoutOption>());
		GUILayout.Space(12f);
		GUILayout.Label(T("-- VISUAL EFFECTS --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		DrawSlider("Rain density (particles/s)", RainParticles, 200f, 8000f, "f0");
		DrawSlider("Sun dim factor (storm)", SunDimFactor, 0f, 1f, "f2");
		GUILayout.Space(12f);
		GUILayout.Label(T("-- MORNING FOG --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		bool flag = GUILayout.Toggle(EnableMorningFog.Value, T("  Morning sea fog (05:00-09:30)"), Array.Empty<GUILayoutOption>());
		if (flag != EnableMorningFog.Value)
		{
			EnableMorningFog.Value = flag;
		}
		if (EnableMorningFog.Value)
		{
			DrawSlider("Morning fog intensity", MorningFogIntensity, 0f, 2f, "f2");
		}
	}

	private void DrawStormTab()
	{
		GUILayout.Label(T("-- LIGHTNING --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		DrawSlider("Min delay between strikes (s)", MinThunderDelay, 2f, 60f, "f1");
		DrawSlider("Max delay between strikes (s)", MaxThunderDelay, 2f, 120f, "f1");
		if (MinThunderDelay.Value > MaxThunderDelay.Value)
		{
			MinThunderDelay.Value = MaxThunderDelay.Value;
		}
		GUILayout.Space(6f);
		DrawPercentSlider("Chance to strike player", LightningStrikeChance, 0f, 0.1f);
		DrawPercentSlider("Chance to survive a strike", LightningSurviveChance, 0f, 0.5f);
		DrawSlider("Flash brightness multiplier", LightningFlashIntensity, 0.1f, 3f, "f2");
		GUILayout.Space(12f);
		GUILayout.Label(T("-- WIND & WAVES --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		DrawSlider("Wind strength multiplier", WindStrength, 0f, 5f, "f2");
		DrawSlider("Wave amplitude multiplier", WaveAmplitude, 1f, 5f, "f2");
		GUILayout.Space(12f);
		GUILayout.Label(T("-- VISUAL --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		bool flag = GUILayout.Toggle(EnableSkyLightning.Value, T("  Sky lightning bolts (LineRenderer)"), Array.Empty<GUILayoutOption>());
		if (flag != EnableSkyLightning.Value)
		{
			EnableSkyLightning.Value = flag;
		}
		bool flag2 = GUILayout.Toggle(EnableLensDrops.Value, T("  Raindrops on camera lens"), Array.Empty<GUILayoutOption>());
		if (flag2 != EnableLensDrops.Value)
		{
			EnableLensDrops.Value = flag2;
		}
		DrawSlider("Lens drops intensity", LensDropsIntensity, 0f, 2f, "f2");
		GUILayout.Space(12f);
		GUILayout.Label(T("-- REALISM --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		bool flag3 = GUILayout.Toggle(EnableThunderDelay.Value, T("  Realistic thunder delay (speed of sound)"), Array.Empty<GUILayoutOption>());
		if (flag3 != EnableThunderDelay.Value)
		{
			EnableThunderDelay.Value = flag3;
		}
		bool flag4 = GUILayout.Toggle(EnableHeatLightning.Value, T("  Heat lightning at night"), Array.Empty<GUILayoutOption>());
		if (flag4 != EnableHeatLightning.Value)
		{
			EnableHeatLightning.Value = flag4;
		}
		bool flag5 = GUILayout.Toggle(EnableWaterRipples.Value, T("  Rain ripples on water surface"), Array.Empty<GUILayoutOption>());
		if (flag5 != EnableWaterRipples.Value)
		{
			EnableWaterRipples.Value = flag5;
		}
		GUILayout.Space(12f);
		GUILayout.Label(T("-- METEOR SHOWER (live tuning) --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		bool flag6 = GUILayout.Toggle(EnableMeteorShower.Value, T("  Meteor shower events on clear nights"), Array.Empty<GUILayoutOption>());
		if (flag6 != EnableMeteorShower.Value)
		{
			EnableMeteorShower.Value = flag6;
		}
		if (EnableMeteorShower.Value)
		{
			DrawPercentSlider("Natural chance per 30s check", MeteorShowerChance, 0f, 0.3f);
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(T("Meteors per shower event"), styleLabel, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Width(240f) });
			GUILayout.Label(MeteorsPerShower.Value.ToString(), styleValue, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Width(70f) });
			GUILayout.EndHorizontal();
			int num = (int)GUILayout.HorizontalSlider((float)MeteorsPerShower.Value, 3f, 40f, Array.Empty<GUILayoutOption>());
			if (num != MeteorsPerShower.Value)
			{
				MeteorsPerShower.Value = num;
			}
			GUILayout.Space(4f);
			DrawSlider("Fall interval between meteors (s)", MeteorSpawnGap, 0.5f, 10f, "f1");
			GUILayout.Label(T("All values apply instantly - no restart needed."), styleHint, Array.Empty<GUILayoutOption>());
		}
	}

	private void DrawPredictionTab()
	{
		GUILayout.Label(T("-- WEATHER SCANNER --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		bool flag = GUILayout.Toggle(EnableWeatherPrediction.Value, T("  Enable weather prediction item"), Array.Empty<GUILayoutOption>());
		if (flag != EnableWeatherPrediction.Value)
		{
			EnableWeatherPrediction.Value = flag;
		}
		GUILayout.Space(6f);
		GUILayout.Label(T("Recipe: 1 Titanium, 1 Wiring Kit, 1 Copper, 1 Glass.\nLocation: Fabricator -> Personal -> Equipment."), styleHint, Array.Empty<GUILayoutOption>());
		GUILayout.Space(12f);
		GUILayout.Label(T("-- HUD --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		bool flag2 = GUILayout.Toggle(EnableHudIcon.Value, T("  Show weather icon on HUD"), Array.Empty<GUILayoutOption>());
		if (flag2 != EnableHudIcon.Value)
		{
			EnableHudIcon.Value = flag2;
		}
	}

	private void DrawHistoryTab()
	{
		GUILayout.Label(T("-- LAST 5 IN-GAME DAYS --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		WeatherManager instance = WeatherManager.Instance;
		if (instance == (Object)null)
		{
			GUILayout.Label(T("No data"), styleLabel, Array.Empty<GUILayoutOption>());
			return;
		}
		int[] dayHistory = instance.DayHistory;
		Rect rect = GUILayoutUtility.GetRect(620f, 220f);
		GUI.DrawTexture(rect, (Texture)(object)histBgTex);
		float num = ((rect).width - 60f) / 5f - 12f;
		float num2 = (rect).height - 60f;
		for (int i = 0; i < 5; i++)
		{
			int num3 = dayHistory[i];
			string text = num3 switch
			{
				2 => T("Storm"), 
				1 => T("Rain"), 
				0 => T("Clear"), 
				_ => T("Fog"), 
			};
			float num4 = num2 * num3 switch
			{
				2 => 1f, 
				1 => 0.55f, 
				0 => 0.15f, 
				_ => 0.35f, 
			};
			float num5 = (rect).x + 20f + (float)i * (num + 12f);
			float num6 = (rect).y + (rect).height - 40f - num4;
			Texture2D val = (Texture2D)(num3 switch
			{
				2 => histStormTex, 
				1 => histRainTex, 
				0 => histClearTex, 
				_ => histFogTex, 
			});
			GUI.DrawTexture(new Rect(num5, (rect).y + (rect).height - 40f - num2, num, num2), (Texture)(object)histBarBgTex);
			GUI.DrawTexture(new Rect(num5, num6, num, num4), (Texture)(object)val);
			string text2 = ((i == 0) ? T("TODAY") : $"-{i}d");
			GUI.Label(new Rect(num5, (rect).y + (rect).height - 34f, num, 18f), text2, styleHint);
			GUI.Label(new Rect(num5, num6 - 20f, num, 18f), text, (i == 0) ? styleValue : styleHint);
		}
		GUILayout.Space(14f);
		GUILayout.Label(T("-- CURRENT DAY --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		float currentIntensity = instance.CurrentIntensity;
		string arg = ((instance.TodayWeather == WeatherState.Fog) ? T("Fog") : ((currentIntensity < 0.5f) ? T("Clear") : ((currentIntensity < 1.5f) ? T("Cloudy") : ((!(currentIntensity < 2.5f)) ? T("Storm") : T("Rain")))));
		GUILayout.Label(string.Format(T("Weather target: {0}"), T(instance.TodayWeather.ToString())), styleLabel, Array.Empty<GUILayoutOption>());
		GUILayout.Label(string.Format(T("Intensity: {0:F2} / 3.00   ({1})"), currentIntensity, arg), styleLabel, Array.Empty<GUILayoutOption>());
		GUILayout.Label(string.Format(T("Temperature: {0:F1} °C"), instance.AirTemperature), styleLabel, Array.Empty<GUILayoutOption>());
		GUILayout.Label(string.Format(T("Day duration: {0:F0} sec"), instance.CurrentDayDuration), styleLabel, Array.Empty<GUILayoutOption>());
	}

	private void DrawDebugTab()
	{
		GUILayout.Label(T("-- FORCE WEATHER --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		if (GUILayout.Button(T("CLEAR"), styleButton, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(34f) }))
		{
			WeatherManager.Instance?.ForceWeather(WeatherState.Clear);
		}
		if (GUILayout.Button(T("RAIN"), styleButton, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(34f) }))
		{
			WeatherManager.Instance?.ForceWeather(WeatherState.Rain);
		}
		if (GUILayout.Button(T("STORM"), styleButton, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(34f) }))
		{
			WeatherManager.Instance?.ForceWeather(WeatherState.Storm);
		}
		if (GUILayout.Button(T("FOG"), styleButton, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(34f) }))
		{
			WeatherManager.Instance?.ForceWeather(WeatherState.Fog);
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(8f);
		if (GUILayout.Button(T("TRIGGER RAINBOW"), styleButton, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(30f) }))
		{
			RainbowController.Instance?.Trigger();
		}
		if (GUILayout.Button(T("SPAWN SKY BOLT (test)"), styleButton, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(30f) }))
		{
			SkyLightningRenderer.Instance?.SpawnRandomBolt();
		}
		GUILayout.Space(14f);
		GUILayout.Label(T("-- LIGHTNING TEST --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		if (GUILayout.Button(T("STRIKE PLAYER (forced)"), styleButton, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(34f) }))
		{
			LightningStrikeSystem.Instance?.ForceStrikePlayer();
		}
		GUILayout.Space(14f);
		GUILayout.Label(T("-- RED SPRITE TEST --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		if (GUILayout.Button(T("SPAWN RED SPRITE"), styleButton, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(34f) }))
		{
			RedSpriteEffect.Instance?.ForceTrigger();
		}
		GUILayout.Space(14f);
		GUILayout.Label(T("-- WATERSPOUT --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		WaterspoutController instance = WaterspoutController.Instance;
		bool flag = (Object)(object)instance != (Object)null && instance.IsActive;
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUI.enabled = !flag;
		if (GUILayout.Button(T("SPAWN WATERSPOUT"), styleButton, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(34f) }))
		{
			instance?.ForceSpawn();
		}
		GUI.enabled = flag;
		if (GUILayout.Button(T("DESPAWN"), styleButton, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(34f) }))
		{
			instance?.ForceDespawn();
		}
		GUI.enabled = true;
		GUILayout.EndHorizontal();
		GUILayout.Space(14f);
		GUILayout.Label(T("-- METEOR SHOWER --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		if (GUILayout.Button(T("TRIGGER METEOR SHOWER"), styleButton, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(34f) }))
		{
			MeteorShower.Instance?.ForceTrigger();
		}
		GUILayout.Space(14f);
		GUILayout.Label(T("-- ITEM GIVING --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		if (GUILayout.Button(T("GIVE WEATHER SCANNER"), styleButton, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(38f) }))
		{
			WeatherScannerItem.GiveToPlayer();
		}
		GUILayout.Space(14f);
		GUILayout.Label(T("-- INFO --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(6f);
		WeatherManager instance2 = WeatherManager.Instance;
		if (instance2 != (Object)null)
		{
			GUILayout.Label(string.Format(T("Today: {0}"), T(instance2.TodayWeather.ToString())), styleLabel, Array.Empty<GUILayoutOption>());
			GUILayout.Label(string.Format(T("Tomorrow: {0}"), T(instance2.TomorrowWeather.ToString())), styleLabel, Array.Empty<GUILayoutOption>());
			GUILayout.Label(string.Format(T("Intensity: {0:F2}"), instance2.CurrentIntensity), styleLabel, Array.Empty<GUILayoutOption>());
			GUILayout.Label(string.Format(T("Temp: {0:F1} °C"), instance2.AirTemperature), styleLabel, Array.Empty<GUILayoutOption>());
			GUILayout.Label(string.Format(T("Wind: {0:F1} m/s"), instance2.CurrentWindSpeedMs), styleLabel, Array.Empty<GUILayoutOption>());
			GUILayout.Label(string.Format(T("Fog amount: {0:F0}%"), instance2.FogAmount * 100f), styleLabel, Array.Empty<GUILayoutOption>());
		}
	}

	private void DrawAboutTab()
	{
		GUILayout.Label(T("-- ABOUT --"), styleSectionHeader, Array.Empty<GUILayoutOption>());
		GUILayout.Space(8f);
		GUILayout.Label(T("Cyclone adds a dynamic weather cycle to the surface of Planet 4546B.\n\n* Weather changes each in-game day\n* Four weather types: Clear / Rain / Storm / Fog\n* Fog = dense visibility fog WITHOUT rain\n* Rain drops break on water surface and roofs\n* Realistic thunder delay using speed of sound formula\n* Speed of sound depends on air temperature\n* Sky lightning bolts (LineRenderer)\n* Raindrops on camera lens\n* Heat lightning at night\n* Red sprites during storms\n* Rain ripples on water surface\n* Rainbow after each storm\n* Waterspout during heavy storms\n* Meteor shower events (count & interval tunable live)\n* Weather Scanner chip with barograph\n* Reduced solar panel output during storms\n* Configurable via this menu\n\nPress Delete anytime to close this window."), styleAbout, Array.Empty<GUILayoutOption>());
	}

	private void DrawSlider(string label, ConfigEntry<float> entry, float min, float max, string fmt)
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(T(label), styleLabel, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Width(240f) });
		GUILayout.Label(entry.Value.ToString(fmt), styleValue, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Width(70f) });
		GUILayout.EndHorizontal();
		float num = GUILayout.HorizontalSlider(entry.Value, min, max, Array.Empty<GUILayoutOption>());
		if (Mathf.Abs(num - entry.Value) > 0.0001f)
		{
			entry.Value = num;
		}
		GUILayout.Space(4f);
	}

	private void DrawPercentSlider(string label, ConfigEntry<float> entry, float min, float max)
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(T(label), styleLabel, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Width(240f) });
		GUILayout.Label($"{entry.Value * 100f:F2}%", styleValue, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Width(70f) });
		GUILayout.EndHorizontal();
		float num = GUILayout.HorizontalSlider(entry.Value, min, max, Array.Empty<GUILayoutOption>());
		if (Mathf.Abs(num - entry.Value) > 1E-06f)
		{
			entry.Value = num;
		}
		GUILayout.Space(4f);
	}
}
