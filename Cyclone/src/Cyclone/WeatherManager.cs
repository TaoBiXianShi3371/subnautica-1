using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Networking;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Cyclone;

[DefaultExecutionOrder(32000)]
public class WeatherManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass125_0
	{
		public AudioClip clip;

		internal void _003CLoadAllAudio_003Eb__2(AudioClip c)
		{
			clip = c;
		}
	}

	[CompilerGenerated]
	private sealed class _003CLoadAllAudio_003Ed__125 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WeatherManager _003C_003E4__this;

		private _003C_003Ec__DisplayClass125_0 _003C_003E8__1;

		private string _003Cdir_003E5__2;

		private string[] _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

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
		public _003CLoadAllAudio_003Ed__125(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003E8__1 = null;
			_003Cdir_003E5__2 = null;
			_003C_003E7__wrap2 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			WeatherManager CS_0024_003C_003E8__locals0 = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Cdir_003E5__2 = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
				_003C_003E2__current = CS_0024_003C_003E8__locals0.LoadAudio(Path.Combine(_003Cdir_003E5__2, "rain.wav"), delegate(AudioClip c)
				{
					CS_0024_003C_003E8__locals0.rainClip = c;
				});
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = CS_0024_003C_003E8__locals0.LoadAudio(Path.Combine(_003Cdir_003E5__2, "wind.wav"), delegate(AudioClip c)
				{
					CS_0024_003C_003E8__locals0.windClip = c;
				});
				_003C_003E1__state = 2;
				return true;
			case 2:
			{
				_003C_003E1__state = -1;
				string[] files = Directory.GetFiles(_003Cdir_003E5__2, "thunder*.wav");
				Array.Sort(files);
				_003C_003E7__wrap2 = files;
				_003C_003E7__wrap3 = 0;
				break;
			}
			case 3:
				_003C_003E1__state = -1;
				if (_003C_003E8__1.clip != (Object)null)
				{
					CS_0024_003C_003E8__locals0.thunderClips.Add(_003C_003E8__1.clip);
				}
				_003C_003E8__1 = null;
				_003C_003E7__wrap3++;
				break;
			}
			if (_003C_003E7__wrap3 < _003C_003E7__wrap2.Length)
			{
				string path = _003C_003E7__wrap2[_003C_003E7__wrap3];
				_003C_003E8__1 = new _003C_003Ec__DisplayClass125_0();
				_003C_003E8__1.clip = null;
				_003C_003E2__current = CS_0024_003C_003E8__locals0.LoadAudio(path, delegate(AudioClip c)
				{
					_003C_003E8__1.clip = c;
				});
				_003C_003E1__state = 3;
				return true;
			}
			_003C_003E7__wrap2 = null;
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

	[CompilerGenerated]
	private sealed class _003CLoadAudio_003Ed__126 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string path;

		public Action<AudioClip> onLoaded;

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
		public _003CLoadAudio_003Ed__126(int _003C_003E1__state)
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
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					if (!File.Exists(path))
					{
						return false;
					}
					_003Cuwr_003E5__2 = UnityWebRequestMultimedia.GetAudioClip("file://" + path, (AudioType)20);
					_003C_003E1__state = -3;
					_003C_003E2__current = _003Cuwr_003E5__2.SendWebRequest();
					_003C_003E1__state = 1;
					return true;
				case 1:
					_003C_003E1__state = -3;
					if (string.IsNullOrEmpty(_003Cuwr_003E5__2.error))
					{
						onLoaded(DownloadHandlerAudioClip.GetContent(_003Cuwr_003E5__2));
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

	[CompilerGenerated]
	private sealed class _003CThunderWithDelay_003Ed__147 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WeatherManager _003C_003E4__this;

		public float distance;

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
		public _003CThunderWithDelay_003Ed__147(int _003C_003E1__state)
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
			WeatherManager weatherManager = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				float num2 = 331.3f + 0.606f * weatherManager.AirTemperature;
				float num3 = distance / num2;
				if (num3 > 0.01f)
				{
					_003C_003E2__current = (object)new WaitForSeconds(num3);
					_003C_003E1__state = 1;
					return true;
				}
				break;
			}
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			AudioClip val = weatherManager.PickRandomThunder();
			if (val == (Object)null || (Object)(object)weatherManager.thunderSource == (Object)null)
			{
				return false;
			}
			float depth = 0f;
			if (Player.main != (Object)null)
			{
				depth = Player.main.GetDepth();
			}
			float num4 = DepthAttenuation(depth) * ShelterThunderMul();
			if (num4 <= 0.001f)
			{
				return false;
			}
			float num5 = Mathf.Clamp01(1f - (distance - 100f) / 1400f);
			float volume = Mathf.Lerp(0.35f, 1f, num5) * num4;
			float num6 = Mathf.Lerp(0.55f, 1f, num5);
			weatherManager.thunderSource.volume = volume;
			weatherManager.thunderSource.pitch = num6 * Random.Range(0.95f, 1.05f);
			weatherManager.thunderSource.PlayOneShot(val, Random.Range(0.9f, 1.1f));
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

	public static WeatherManager Instance;

	private const float TRANSITION_RATE = 0.15f;

	private const string PREF_TODAY = "Cyclone_Today";

	private const string PREF_TOMORROW = "Cyclone_Tomorrow";

	private const string PREF_TIMER = "Cyclone_DayTimer";

	private const string PREF_HISTORY = "Cyclone_Hist_";

	private const float RAIN_SPAWN_HEIGHT = 42f;

	private const float THUNDER_MAX_DEPTH = 30f;

	private const float WATER_KILL_Y = 0.05f;

	private static readonly string[] CompassNames = new string[8] { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };

	private float dayTimer;

	private float saveTimer;

	private GameObject rainObj;

	private ParticleSystem rainPS;

	private ParticleSystemRenderer rainRenderer;

	private ParticleSystem.Particle[] _pbuf;

	private AudioSource rainSource;

	private AudioSource windSource;

	private AudioSource thunderSource;

	private AudioClip rainClip;

	private AudioClip windClip;

	private readonly List<AudioClip> thunderClips = new List<AudioClip>();

	private Light lightningLight;

	private float nextLightningTimer;

	private float flashTimer;

	private Transform playerTransform;

	private bool initialized;

	private Texture2D rainTex;

	private WeatherState lastWeatherState;

	private bool _underwaterBaselineValid;

	private Color _baseAmbient = Color.white;

	private Color _baseFogColor = Color.black;

	private float _baseFogDensity;

	private float _baseReflection = 1f;

	private float _baseAmbientIntensity = 1f;

	private Color _lastWrittenAmbient = Color.black;

	private float _lastWrittenFog;

	private const float DEPTH_FADE = 2.5f;

	private const float DARKEN_RAIN = 0.35f;

	private const float DARKEN_STORM = 0.8f;

	private static readonly float[] FOG_DENS_ABOVE = new float[4] { 0.0002f, 0.0008f, 0.002f, 0.0034f };

	private const float MORNING_FOG_MAX_DENSITY = 0.01f;

	private static readonly Color RAIN_DAY_COL = new Color(0.9f, 0.94f, 1f, 0.95f);

	private static readonly Color RAIN_NIGHT_COL = new Color(0.75f, 0.82f, 0.95f, 0.8f);

	private static readonly Color STORM_DAY_COL = new Color(0.92f, 0.95f, 1f, 0.95f);

	private static readonly Color STORM_NIGHT_COL = new Color(0.7f, 0.75f, 0.88f, 0.75f);

	private static readonly Color FOG_WEATHER_COLOR = new Color(0.62f, 0.66f, 0.7f, 1f);

	private const float CLEAR_THRESHOLD = 0.15f;

	private float lastPressure = 1013f;

	private float pressureUpdateTimer;

	private float windDirChangeTimer;

	private Vector3 targetWindDir = Vector3.forward;

	private float fogAmount;

	public WeatherState TodayWeather { get; private set; }

	public WeatherState TomorrowWeather { get; private set; }

	public float CurrentIntensity { get; private set; }

	public float AirTemperature { get; private set; } = 25f;


	public float Pressure { get; private set; } = 1013f;


	public float PressureTrend { get; private set; }

	public Vector3 WindDirection { get; private set; } = Vector3.forward;


	public string CompassHeading { get; private set; } = "N";


	public bool ForecastUnstable { get; private set; }

	public float Humidity { get; private set; } = 60f;


	public float FogAmount => fogAmount;

	public float DayProgress
	{
		get
		{
			if (!(CurrentDayDuration > 0f))
			{
				return 0f;
			}
			return Mathf.Clamp01(dayTimer / CurrentDayDuration);
		}
	}

	public int[] DayHistory { get; private set; } = new int[5];


	public Light LightningLightRef => lightningLight;

	public AudioSource ThunderSourceRef => thunderSource;

	public AudioClip ThunderClipRef
	{
		get
		{
			if (thunderClips.Count <= 0)
			{
				return null;
			}
			return thunderClips[0];
		}
	}

	public float CurrentDayDuration { get; private set; } = 1200f;


	public float CurrentWindSpeedMs { get; private set; }

	private void Awake()
	{
		if (Instance != (Object)null)
		{
			Object.Destroy(this);
			return;
		}
		Instance = this;
		Object.DontDestroyOnLoad(((Component)this).gameObject);
		rainSource = ((Component)this).gameObject.AddComponent<AudioSource>();
		rainSource.loop = true;
		rainSource.volume = 0f;
		rainSource.spatialBlend = 0f;
		windSource = ((Component)this).gameObject.AddComponent<AudioSource>();
		windSource.loop = true;
		windSource.volume = 0f;
		windSource.spatialBlend = 0f;
		thunderSource = ((Component)this).gameObject.AddComponent<AudioSource>();
		thunderSource.spatialBlend = 0f;
		GameObject val = new GameObject("Cyclone_Lightning");
		val.transform.SetParent(((Component)this).transform, false);
		lightningLight = val.AddComponent<Light>();
		lightningLight.type = (LightType)1;
		lightningLight.color = new Color(0.85f, 0.87f, 1f);
		lightningLight.intensity = 0f;
		rainTex = CreateRainTexture();
	}

	private void OnDestroy()
	{
		if (Instance == (Object)(object)this)
		{
			Instance = null;
		}
	}

	private void OnEnable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, (Delegate)new Camera.CameraCallback(OnCameraPreCull));
	}

	private void OnDisable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, (Delegate)new Camera.CameraCallback(OnCameraPreCull));
	}

	private void OnCameraPreCull(Camera cam)
	{
		if (initialized && !(cam == (Object)null) && !(cam != (Object)(object)Camera.main) && !(Player.main == (Object)null))
		{
			ApplyAtmosphere(cam);
			float num = 0f - ((Component)cam).transform.position.y;
			if (num < 0f)
			{
				num = 0f;
			}
			if (num > 0.05f || Player.main.IsUnderwater())
			{
				ApplyUnderwaterDarkness(CurrentIntensity, num);
			}
			else
			{
				_underwaterBaselineValid = false;
			}
		}
	}

	private Texture2D CreateRainTexture()
	{
		Texture2D val = new Texture2D(64, 64, (TextureFormat)4, false);
		for (int i = 0; i < 64; i++)
		{
			for (int j = 0; j < 64; j++)
			{
				float num = Mathf.Abs((float)j - 32f) / 32f;
				float num2 = Mathf.Clamp01(1f - Mathf.Pow(num, 0.4f));
				float num3 = Mathf.Sin((float)i / 64f * (float)Math.PI);
				val.SetPixel(j, i, new Color(1f, 1f, 1f, num2 * num3));
			}
		}
		val.Apply();
		((Texture)val).wrapMode = (TextureWrapMode)1;
		((Texture)val).filterMode = (FilterMode)1;
		((Object)val).hideFlags = (HideFlags)61;
		return val;
	}

	private float GetDayDurationFor(WeatherState state)
	{
		return state switch
		{
			WeatherState.Storm => Mathf.Max(30f, Random.Range(ConfigManager.MinStormMinutes.Value, ConfigManager.MaxStormMinutes.Value) * 60f), 
			WeatherState.Rain => Mathf.Max(30f, Random.Range(ConfigManager.MinRainMinutes.Value, ConfigManager.MaxRainMinutes.Value) * 60f), 
			WeatherState.Fog => Mathf.Max(30f, Random.Range(ConfigManager.MinFogMinutes.Value, ConfigManager.MaxFogMinutes.Value) * 60f), 
			_ => Mathf.Max(30f, Random.Range(ConfigManager.MinClearMinutes.Value, ConfigManager.MaxClearMinutes.Value) * 60f), 
		};
	}

	private void LoadSavedWeather()
	{
		bool num = PlayerPrefs.HasKey("Cyclone_Today") && PlayerPrefs.HasKey("Cyclone_Tomorrow");
		bool flag = PlayerPrefs.HasKey("Cyclone_Hist_0");
		if (num)
		{
			TodayWeather = (WeatherState)PlayerPrefs.GetInt("Cyclone_Today");
			TomorrowWeather = (WeatherState)PlayerPrefs.GetInt("Cyclone_Tomorrow");
			dayTimer = PlayerPrefs.GetFloat("Cyclone_DayTimer", 0f);
		}
		else
		{
			TodayWeather = PickRandomWeather();
			TomorrowWeather = PickRandomWeather();
			dayTimer = 0f;
		}
		if (flag)
		{
			for (int i = 0; i < DayHistory.Length; i++)
			{
				DayHistory[i] = PlayerPrefs.GetInt("Cyclone_Hist_" + i, 0);
			}
		}
		else
		{
			for (int j = 0; j < DayHistory.Length; j++)
			{
				DayHistory[j] = (int)PickRandomWeather();
			}
		}
		DayHistory[0] = (int)TodayWeather;
		CurrentIntensity = WeatherToIntensity(TodayWeather);
		CurrentDayDuration = GetDayDurationFor(TodayWeather);
		SaveWeather();
	}

	private void SaveWeather()
	{
		PlayerPrefs.SetInt("Cyclone_Today", (int)TodayWeather);
		PlayerPrefs.SetInt("Cyclone_Tomorrow", (int)TomorrowWeather);
		PlayerPrefs.SetFloat("Cyclone_DayTimer", dayTimer);
		for (int i = 0; i < DayHistory.Length; i++)
		{
			PlayerPrefs.SetInt("Cyclone_Hist_" + i, DayHistory[i]);
		}
		PlayerPrefs.Save();
	}

	private void OnApplicationQuit()
	{
		SaveWeather();
	}

	private WeatherState PickRandomWeather()
	{
		float num = Mathf.Clamp01(ConfigManager.ProbClear.Value);
		float num2 = Mathf.Clamp01(ConfigManager.ProbRain.Value);
		float num3 = Mathf.Clamp01(ConfigManager.ProbFog.Value);
		float value = Random.value;
		if (value < num)
		{
			return WeatherState.Clear;
		}
		if (value < num + num2)
		{
			return WeatherState.Rain;
		}
		if (value < num + num2 + num3)
		{
			return WeatherState.Fog;
		}
		return WeatherState.Storm;
	}

	private float WeatherToIntensity(WeatherState s)
	{
		return s switch
		{
			WeatherState.Rain => 2f, 
			WeatherState.Storm => 3f, 
			WeatherState.Fog => 1f, 
			_ => 0f, 
		};
	}

	[IteratorStateMachine(typeof(_003CLoadAllAudio_003Ed__125))]
	private IEnumerator LoadAllAudio()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CLoadAllAudio_003Ed__125(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(_003CLoadAudio_003Ed__126))]
	private IEnumerator LoadAudio(string path, Action<AudioClip> onLoaded)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CLoadAudio_003Ed__126(0)
		{
			path = path,
			onLoaded = onLoaded
		};
	}

	private AudioClip PickRandomThunder()
	{
		if (thunderClips.Count == 0)
		{
			return null;
		}
		if (thunderClips.Count == 1)
		{
			return thunderClips[0];
		}
		return thunderClips[Random.Range(0, thunderClips.Count)];
	}

	public void ForceWeather(WeatherState state)
	{
		TodayWeather = state;
		CurrentDayDuration = GetDayDurationFor(state);
		dayTimer = 0f;
	}

	private void UpdateFogWeather()
	{
		float num = ((TodayWeather == WeatherState.Fog) ? 1f : 0f);
		fogAmount = Mathf.MoveTowards(fogAmount, num, Time.deltaTime / 20f);
	}

	private void Update()
	{
		if (!initialized)
		{
			initialized = true;
			LoadSavedWeather();
			((MonoBehaviour)this).StartCoroutine(LoadAllAudio());
			return;
		}
		PhysicsEntry.TryUnlock();
		if (playerTransform == (Object)null && (Object)(object)Player.main != (Object)null)
		{
			playerTransform = ((Component)Player.main).transform;
		}
		float num = WeatherToIntensity(TodayWeather);
		CurrentIntensity = Mathf.MoveTowards(CurrentIntensity, num, 0.15f * Time.deltaTime);
		UpdateAtmospherePhysics();
		UpdateFogWeather();
		dayTimer += Time.deltaTime;
		if (dayTimer >= CurrentDayDuration)
		{
			dayTimer = 0f;
			AdvanceDay();
		}
		saveTimer += Time.deltaTime;
		if (saveTimer >= 30f)
		{
			saveTimer = 0f;
			SaveWeather();
		}
		if (DayHistory[0] != (int)TodayWeather)
		{
			DayHistory[0] = (int)TodayWeather;
		}
		if ((lastWeatherState == WeatherState.Storm || lastWeatherState == WeatherState.Rain) && TodayWeather == WeatherState.Clear)
		{
			RainbowController.Instance?.Trigger();
		}
		if (TodayWeather != 0)
		{
			RainbowController.Instance?.Hide();
		}
		lastWeatherState = TodayWeather;
		UpdateRain();
		UpdateWind();
		UpdateLightning();
	}

	private void UpdateAtmospherePhysics()
	{
		float num = Mathf.Lerp(25f, 15f, Mathf.Clamp01(CurrentIntensity / 3f));
		AirTemperature = Mathf.MoveTowards(AirTemperature, num, Time.deltaTime * 0.5f);
		float num2 = Mathf.Lerp(1013f, 990f, Mathf.Clamp01(CurrentIntensity / 3f));
		Pressure = Mathf.MoveTowards(Pressure, num2, Time.deltaTime * 2f);
		float num3 = Mathf.Lerp(45f, 98f, Mathf.Clamp01(CurrentIntensity / 3f));
		Humidity = Mathf.MoveTowards(Humidity, num3, Time.deltaTime * 2f);
		pressureUpdateTimer += Time.deltaTime;
		if (pressureUpdateTimer >= 5f)
		{
			PressureTrend = (Pressure - lastPressure) / 5f;
			lastPressure = Pressure;
			pressureUpdateTimer = 0f;
			ForecastUnstable = Mathf.Abs(PressureTrend) > 0.5f;
		}
		windDirChangeTimer -= Time.deltaTime;
		if (windDirChangeTimer <= 0f)
		{
			windDirChangeTimer = Random.Range(15f, 30f);
			float num4 = Random.Range(0f, (float)Math.PI * 2f);
			targetWindDir = new Vector3(Mathf.Cos(num4), 0f, Mathf.Sin(num4));
		}
		Vector3 val = Vector3.Slerp(WindDirection, targetWindDir, Time.deltaTime * 0.2f);
		WindDirection = (val).normalized;
		float num5 = Mathf.Atan2(WindDirection.x, WindDirection.z) * 57.29578f;
		if (num5 < 0f)
		{
			num5 += 360f;
		}
		int num6 = Mathf.RoundToInt(num5 / 45f) % 8;
		CompassHeading = CompassNames[num6];
	}

	private void ApplyUnderwaterDarkness(float t, float camDepth)
	{
		if (t < 0.5f)
		{
			if (_underwaterBaselineValid)
			{
				RenderSettings.ambientLight = _baseAmbient;
				RenderSettings.fogColor = _baseFogColor;
				RenderSettings.fogDensity = _baseFogDensity;
				RenderSettings.reflectionIntensity = _baseReflection;
				RenderSettings.ambientIntensity = _baseAmbientIntensity;
				_underwaterBaselineValid = false;
			}
			return;
		}
		Color ambientLight = RenderSettings.ambientLight;
		float fogDensity = RenderSettings.fogDensity;
		if (!_underwaterBaselineValid || Vector4.Distance(new Vector4(ambientLight.r, ambientLight.g, ambientLight.b, ambientLight.a), new Vector4(_lastWrittenAmbient.r, _lastWrittenAmbient.g, _lastWrittenAmbient.b, _lastWrittenAmbient.a)) > 0.003f || Mathf.Abs(fogDensity - _lastWrittenFog) > 0.0005f)
		{
			_baseAmbient = ambientLight;
			_baseFogColor = RenderSettings.fogColor;
			_baseFogDensity = fogDensity;
			_baseReflection = RenderSettings.reflectionIntensity;
			_baseAmbientIntensity = RenderSettings.ambientIntensity;
			_underwaterBaselineValid = true;
		}
		float num = ((!(t < 2f)) ? Mathf.Lerp(0.35f, 0.8f, t - 2f) : Mathf.Lerp(0f, 0.35f, t - 0.5f));
		float num2 = Mathf.Clamp01(camDepth / 2.5f);
		num *= num2;
		float num3 = 1f - num;
		Color val = default(Color);
		val = new Color(_baseAmbient.r * num3, _baseAmbient.g * num3, _baseAmbient.b * num3, 1f);
		Color fogColor = new Color(_baseFogColor.r * num3, _baseFogColor.g * num3, _baseFogColor.b * num3, 1f);
		RenderSettings.ambientLight = val;
		RenderSettings.fogColor = fogColor;
		RenderSettings.fogDensity = _baseFogDensity * (1f + num * 2.5f);
		RenderSettings.reflectionIntensity = _baseReflection * (1f - num * 0.75f);
		RenderSettings.ambientIntensity = _baseAmbientIntensity * (1f - num * 0.55f);
		_lastWrittenAmbient = val;
		_lastWrittenFog = RenderSettings.fogDensity;
	}

	private void ApplyAtmosphere(Camera cam)
	{
		float num = Mathf.Clamp(CurrentIntensity, 0f, 3f);
		float morningFogAmount = GetMorningFogAmount();
		bool flag = ((Component)cam).transform.position.y < -0.3f;
		bool flag2 = num >= 0.15f;
		bool flag3 = !flag2 && morningFogAmount > 0.001f;
		bool flag4 = fogAmount > 0.001f;
		if (!flag2 && !flag3 && !flag4)
		{
			RenderSettings.fog = false;
			RenderSettings.fogDensity = 0.0002f;
			return;
		}
		float num2 = 0f;
		if (flag2)
		{
			int num3 = Mathf.Clamp(Mathf.FloorToInt(num), 0, 2);
			int num4 = Mathf.Min(num3 + 1, 3);
			float num5 = Mathf.Clamp01(num - (float)num3);
			num2 = Mathf.Lerp(FOG_DENS_ABOVE[num3], FOG_DENS_ABOVE[num4], num5);
		}
		if (flag3)
		{
			float num6 = 0.01f * ConfigManager.MorningFogIntensity.Value * morningFogAmount;
			num2 = Mathf.Max(num2, num6);
		}
		if (flag4)
		{
			float num7 = Mathf.Lerp(FOG_DENS_ABOVE[0], ConfigManager.FogDensity.Value, fogAmount);
			num2 = Mathf.Max(num2, num7);
		}
		RenderSettings.fog = true;
		RenderSettings.fogMode = (FogMode)3;
		RenderSettings.fogDensity = num2;
		if (flag4 && !flag)
		{
			RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, FOG_WEATHER_COLOR, fogAmount * 0.6f);
		}
	}

	private float GetMorningFogAmount()
	{
		if (!ConfigManager.EnableMorningFog.Value)
		{
			return 0f;
		}
		if (CurrentIntensity > 0.5f)
		{
			return 0f;
		}
		DayNightCycle main = DayNightCycle.main;
		if (main == (Object)null)
		{
			return 0f;
		}
		float num = main.GetDayScalar() * 24f + 6f;
		if (num >= 24f)
		{
			num -= 24f;
		}
		if (num < 5f || num > 9.5f)
		{
			return 0f;
		}
		if (num < 6.5f)
		{
			return (num - 5f) / 1.5f;
		}
		if (num < 8.5f)
		{
			return 1f;
		}
		return 1f - (num - 8.5f) / 1f;
	}

	private void AdvanceDay()
	{
		for (int num = DayHistory.Length - 1; num > 0; num--)
		{
			DayHistory[num] = DayHistory[num - 1];
		}
		TodayWeather = TomorrowWeather;
		TomorrowWeather = PickRandomWeather();
		DayHistory[0] = (int)TodayWeather;
		CurrentDayDuration = GetDayDurationFor(TodayWeather);
		SaveWeather();
	}

	private Color GetRainColor()
	{
		float num = 1f;
		if (DayNightCycle.main != (Object)null)
		{
			num = Mathf.Clamp01(DayNightCycle.main.GetLightScalar());
		}
		if (TodayWeather == WeatherState.Storm)
		{
			return Color.Lerp(STORM_NIGHT_COL, STORM_DAY_COL, num);
		}
		return Color.Lerp(RAIN_NIGHT_COL, RAIN_DAY_COL, num);
	}

	private void KillBelowWater()
	{
		if (rainPS == (Object)null)
		{
			return;
		}
		int particleCount = rainPS.particleCount;
		if (particleCount <= 0)
		{
			return;
		}
		if (_pbuf == null || _pbuf.Length < particleCount)
		{
			_pbuf = (ParticleSystem.Particle[])(object)new ParticleSystem.Particle[Mathf.Max(2048, particleCount * 2)];
		}
		int particles = rainPS.GetParticles(_pbuf);
		bool flag = false;
		for (int i = 0; i < particles; i++)
		{
			ParticleSystem.Particle val = _pbuf[i];
			if (val.remainingLifetime > 0f && val.position.y <= 0.05f)
			{
				val.remainingLifetime = 0f;
				_pbuf[i] = val;
				flag = true;
			}
		}
		if (flag)
		{
			rainPS.SetParticles(_pbuf, particles);
		}
	}

	private void UpdateRain()
	{
		float num = Mathf.Clamp01((CurrentIntensity - 1f) / 2f);
		bool num2 = num > 0.03f;
		if (num2 && (Object)(object)rainObj == (Object)null)
		{
			StartRain();
		}
		if (!num2 && (Object)(object)rainObj != (Object)null)
		{
			StopRain();
		}
		if (rainObj == (Object)null || (Object)(object)rainPS == (Object)null || (Object)(object)playerTransform == (Object)null)
		{
			return;
		}
		Camera main = Camera.main;
		bool enabled = ((main != (Object)null) ? ((Component)main).transform.position : playerTransform.position).y >= -0.3f;
		float num3 = 42f;
		float ceilingDistance = ShelterHelper.GetCeilingDistance();
		if (ceilingDistance > 0f)
		{
			num3 = Mathf.Max(42f, ceilingDistance + 8f);
		}
		rainObj.transform.position = playerTransform.position + Vector3.up * num3;
		rainObj.transform.rotation = Quaternion.identity;
		float num4 = Mathf.Clamp01((CurrentIntensity - 2f) / 1f);
		ParticleSystem.MainModule main2 = rainPS.main;
		ParticleSystem.EmissionModule emission = rainPS.emission;
		float num5 = ((num < 0.5f) ? Mathf.Lerp(1f, 2f, num * 2f) : Mathf.Lerp(2f, 2.5f, (num - 0.5f) * 2f));
		float num6 = ConfigManager.RainParticles.Value * 0.15f * num;
		(emission).rateOverTime = (Mathf.Clamp(num6 * num5, 20f, 2000f));
		(main2).gravityModifier = (Mathf.Lerp(4f, 12f, num4));
		(main2).startSize = (Mathf.Lerp(0.06f, 0.09f, num4));
		(main2).startColor = (GetRainColor());
		if (rainRenderer != (Object)null)
		{
			((Renderer)rainRenderer).enabled = enabled;
			rainRenderer.lengthScale = 2f;
			rainRenderer.velocityScale = 0.02f;
		}
		KillBelowWater();
		if (rainSource != (Object)null && (Object)(object)rainClip != (Object)null)
		{
			float num7 = 1f + num4 * 0.4f;
			float num8 = ((Player.main != (Object)null) ? Player.main.GetDepth() : 0f);
			bool flag = num8 > 0.3f;
			bool flag2 = ShelterHelper.IsPlayerSheltered();
			float num9 = (flag ? (0.15f * Mathf.Clamp01(1f - num8 / 8f)) : ((!flag2) ? 1f : 0.3f));
			float num10 = num * 0.85f * num7 * num9;
			rainSource.volume = Mathf.MoveTowards(rainSource.volume, num10, Time.deltaTime * 0.6f);
			rainSource.pitch = (flag ? 0.7f : (flag2 ? 0.85f : 1f));
			if (rainSource.volume > 0.01f && !rainSource.isPlaying)
			{
				rainSource.clip = rainClip;
				rainSource.Play();
			}
			else if (rainSource.volume <= 0.01f && rainSource.isPlaying)
			{
				rainSource.Stop();
			}
		}
	}

	private void StartRain()
	{
		rainObj = new GameObject("Cyclone_Rain");
		rainObj.transform.SetParent(((Component)this).transform, false);
		rainObj.transform.rotation = Quaternion.identity;
		rainObj.layer = LayerMask.NameToLayer("Default");
		rainPS = rainObj.AddComponent<ParticleSystem>();
		ParticleSystem.MainModule main = rainPS.main;
		(main).loop = true;
		(main).startLifetime = (3f);
		(main).startSpeed = (0f);
		(main).startSize = (0.06f);
		(main).startColor = (GetRainColor());
		(main).maxParticles = 8000;
		(main).simulationSpace = (ParticleSystemSimulationSpace)1;
		(main).gravityModifier = (4f);
		ParticleSystem.ShapeModule shape = rainPS.shape;
		(shape).shapeType = (ParticleSystemShapeType)5;
		(shape).scale = new Vector3(90f, 0.5f, 90f);
		ParticleSystem.EmissionModule emission = rainPS.emission;
		(emission).rateOverTime = (Mathf.Clamp(ConfigManager.RainParticles.Value * 0.1f, 50f, 300f));
		ParticleSystem.CollisionModule collision = rainPS.collision;
		(collision).enabled = true;
		(collision).type = (ParticleSystemCollisionType)1;
		(collision).mode = (ParticleSystemCollisionMode)0;
		(collision).quality = (ParticleSystemCollisionQuality)0;
		(collision).maxCollisionShapes = 1024;
		(collision).lifetimeLoss = (1f);
		(collision).radiusScale = 2f;
		(collision).dampen = (1f);
		(collision).bounce = (0f);
		(collision).enableDynamicColliders = true;
		int num = LayerMask.NameToLayer("Player");
		int num2 = -1;
		if (num >= 0)
		{
			num2 &= ~(1 << num);
		}
		(collision).collidesWith = (num2);
		ParticleSystemRenderer component = rainObj.GetComponent<ParticleSystemRenderer>();
		rainRenderer = component;
		component.renderMode = (ParticleSystemRenderMode)1;
		component.velocityScale = 0.02f;
		component.lengthScale = 2f;
		Shader val = Shader.Find("Legacy Shaders/Particles/Alpha Blended");
		if (val == (Object)null)
		{
			val = Shader.Find("Particles/Standard Unlit");
		}
		if (val == (Object)null)
		{
			val = Shader.Find("Sprites/Default");
		}
		if (val != (Object)null)
		{
			Material val2 = new Material(val);
			val2.mainTexture = (Texture)(object)rainTex;
			val2.color = Color.white;
			if (val2.HasProperty("_TintColor"))
			{
				val2.SetColor("_TintColor", Color.white);
			}
			val2.renderQueue = 3000;
			((Renderer)component).material = val2;
		}
		rainPS.Play();
	}

	private void StopRain()
	{
		if (rainObj != (Object)null)
		{
			Object.Destroy(rainObj);
		}
		rainObj = null;
		rainPS = null;
		rainRenderer = null;
		_pbuf = null;
	}

	private void UpdateWind()
	{
		float num = ((CurrentIntensity < 0.5f) ? Random.Range(1f, 5f) : ((CurrentIntensity < 1.5f) ? Random.Range(3f, 7f) : ((!(CurrentIntensity < 2.5f)) ? ((Random.value < 0.15f) ? Random.Range(18f, 25f) : Random.Range(10f, 18f)) : Random.Range(5f, 10f))));
		float num2 = num * ConfigManager.WindStrength.Value;
		if (WaterspoutController.Instance != (Object)null && WaterspoutController.Instance.IsActive && (Object)(object)Player.main != (Object)null)
		{
			float num3 = Vector3.Distance(((Component)Player.main).transform.position, WaterspoutController.Instance.Position);
			if (num3 < 100f)
			{
				float num4 = 1f - Mathf.Clamp01(num3 / 100f);
				num2 = Mathf.Max(num2, Mathf.Lerp(30f, 50f, num4));
			}
		}
		CurrentWindSpeedMs = Mathf.Lerp(CurrentWindSpeedMs, num2, Time.deltaTime * 0.3f);
		if (windSource == (Object)null || (Object)(object)windClip == (Object)null)
		{
			return;
		}
		bool num5 = ((Player.main != (Object)null) ? Player.main.GetDepth() : 0f) > 0.3f;
		bool flag = ShelterHelper.IsPlayerSheltered();
		float num6 = (num5 ? 0f : (flag ? 0.35f : 1f));
		float num7 = 0f;
		if (!num5)
		{
			if (CurrentIntensity > 2.5f)
			{
				num7 = 0.55f;
			}
			else if (CurrentIntensity > 1.5f)
			{
				num7 = 0.15f;
			}
		}
		num7 *= num6;
		windSource.volume = Mathf.MoveTowards(windSource.volume, num7, Time.deltaTime * 0.4f);
		if (windSource.volume > 0.01f && !windSource.isPlaying)
		{
			windSource.clip = windClip;
			windSource.Play();
		}
		else if (windSource.volume <= 0.01f && windSource.isPlaying)
		{
			windSource.Stop();
		}
	}

	private void UpdateLightning()
	{
		if (CurrentIntensity < 2.7f)
		{
			return;
		}
		if (flashTimer > 0f)
		{
			flashTimer -= Time.deltaTime;
			if (flashTimer <= 0f && (Object)(object)lightningLight != (Object)null)
			{
				lightningLight.intensity = 0f;
			}
		}
		nextLightningTimer -= Time.deltaTime;
		if (nextLightningTimer <= 0f)
		{
			TriggerLightning();
			nextLightningTimer = Random.Range(ConfigManager.MinThunderDelay.Value, ConfigManager.MaxThunderDelay.Value);
		}
	}

	private void TriggerLightning()
	{
		bool flag = (Object)(object)Player.main != (Object)null && Player.main.GetDepth() > 40f;
		if (lightningLight != (Object)null && !flag)
		{
			lightningLight.intensity = 4f * ConfigManager.LightningFlashIntensity.Value;
		}
		flashTimer = 0.12f;
		float distance = Random.Range(100f, 1500f);
		SkyLightningRenderer.Instance?.SpawnAtDistance(distance);
		if (ConfigManager.EnableThunderDelay != null && ConfigManager.EnableThunderDelay.Value)
		{
			((MonoBehaviour)this).StartCoroutine(ThunderWithDelay(distance));
		}
		else
		{
			PlayThunderImmediate();
		}
		LightningStrikeSystem.Instance?.TryStrikePlayer();
	}

	private static float DepthAttenuation(float depth)
	{
		float num = Mathf.Clamp01(1f - depth / 30f);
		return num * num;
	}

	private static float ShelterThunderMul()
	{
		if (Player.main == (Object)null)
		{
			return 1f;
		}
		if (ShelterHelper.IsPlayerSheltered())
		{
			return 0.7f;
		}
		return 1f;
	}

	private void PlayThunderImmediate()
	{
		AudioClip val = PickRandomThunder();
		if (!(val == (Object)null) && !(thunderSource == (Object)null))
		{
			float depth = 0f;
			if (Player.main != (Object)null)
			{
				depth = Player.main.GetDepth();
			}
			float num = DepthAttenuation(depth) * ShelterThunderMul();
			if (!(num <= 0.001f))
			{
				thunderSource.volume = num;
				thunderSource.pitch = Random.Range(0.95f, 1.05f);
				thunderSource.PlayOneShot(val, Random.Range(0.85f, 1.15f));
			}
		}
	}

	[IteratorStateMachine(typeof(_003CThunderWithDelay_003Ed__147))]
	private IEnumerator ThunderWithDelay(float distance)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CThunderWithDelay_003Ed__147(0)
		{
			_003C_003E4__this = this,
			distance = distance
		};
	}
}
