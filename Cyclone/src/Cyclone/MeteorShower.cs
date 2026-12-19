using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Cyclone;

public class MeteorShower : MonoBehaviour
{
	private class MeteorInstance
	{
		public GameObject obj;

		public LineRenderer line;

		public Vector3 velocity;

		public float life;
	}

	public static MeteorShower Instance;

	private const float CHECK_INTERVAL = 30f;

	private const float SPAWN_CHANCE = 0.08f;

	private const float METEOR_HEIGHT_MIN = 800f;

	private const float METEOR_HEIGHT_MAX = 1200f;

	private const float METEOR_DISTANCE_MIN = 2000f;

	private const float METEOR_DISTANCE_MAX = 5000f;

	private const float METEOR_SPEED = 400f;

	private const float METEOR_LIFETIME = 3f;

	private const int MAX_SIMULTANEOUS = 4;

	private const float WATER_KILL_Y = 0f;

	private Material meteorMat;

	private readonly List<MeteorInstance> activeMeteors = new List<MeteorInstance>();

	private float nextCheckTime;

	private bool showerActive;

	private int showerTotal;

	private int showerSpawned;

	private float nextSpawnIn;

	private void Awake()
	{
		if (Instance != (Object)null)
		{
			Object.Destroy(this);
			return;
		}
		Instance = this;
		Object.DontDestroyOnLoad(((Component)this).gameObject);
		Shader val = Shader.Find("Sprites/Default");
		if (val == (Object)null)
		{
			val = Shader.Find("Unlit/Color");
		}
		meteorMat = new Material(val);
		meteorMat.color = Color.white;
		meteorMat.renderQueue = 3500;
		if (meteorMat.HasProperty("_ZWrite"))
		{
			meteorMat.SetInt("_ZWrite", 0);
		}
		nextCheckTime = Time.time + Random.Range(30f, 60f);
	}

	private void OnDestroy()
	{
		if (Instance == (Object)(object)this)
		{
			Instance = null;
		}
		ClearMeteors();
	}

	private void LateUpdate()
	{
		UpdateMeteors();
		if (showerActive)
		{
			nextSpawnIn -= Time.deltaTime;
			if (nextSpawnIn <= 0f && showerSpawned < showerTotal)
			{
				if (activeMeteors.Count < 4)
				{
					SpawnMeteor();
					showerSpawned++;
					float num = ((ConfigManager.MeteorSpawnGap != null) ? Mathf.Clamp(ConfigManager.MeteorSpawnGap.Value, 0.5f, 10f) : 2.5f);
					nextSpawnIn = num * Random.Range(0.6f, 1.6f);
				}
				else
				{
					nextSpawnIn = 0.5f;
				}
			}
			if (showerSpawned >= showerTotal)
			{
				showerActive = false;
			}
		}
		if (Time.time < nextCheckTime)
		{
			return;
		}
		nextCheckTime = Time.time + 30f;
		if (ShouldBeActive())
		{
			float num2 = ((ConfigManager.MeteorShowerChance != null) ? ConfigManager.MeteorShowerChance.Value : 0.08f);
			if (Random.value < num2)
			{
				TriggerShower();
			}
		}
	}

	private bool ShouldBeActive()
	{
		if (ConfigManager.EnableMeteorShower != null && !ConfigManager.EnableMeteorShower.Value)
		{
			return false;
		}
		if (Player.main == (Object)null)
		{
			return false;
		}
		if (Player.main.IsUnderwater())
		{
			return false;
		}
		if (ShelterHelper.IsPlayerSheltered())
		{
			return false;
		}
		WeatherManager instance = WeatherManager.Instance;
		if (instance == (Object)null)
		{
			return false;
		}
		if (instance.CurrentIntensity > 0.5f)
		{
			return false;
		}
		return IsNight();
	}

	private bool IsNight()
	{
		DayNightCycle main = DayNightCycle.main;
		if (main == (Object)null)
		{
			return false;
		}
		return main.GetLightScalar() < 0.35f;
	}

	public void ForceTrigger()
	{
		TriggerShower();
	}

	private void TriggerShower()
	{
		showerTotal = ((ConfigManager.MeteorsPerShower != null) ? ConfigManager.MeteorsPerShower.Value : 20);
		showerSpawned = 0;
		nextSpawnIn = 0f;
		showerActive = true;
	}

	private void SpawnMeteor()
	{
		if (!(Player.main == (Object)null))
		{
			float num = Random.Range(0f, (float)Math.PI * 2f);
			float num2 = Random.Range(2000f, 5000f);
			float num3 = Random.Range(800f, 1200f);
			Vector3 val = ((Component)Player.main).transform.position + new Vector3(Mathf.Cos(num) * num2, num3, Mathf.Sin(num) * num2);
			Vector3 val2 = val + new Vector3(Random.Range(-500f, 500f), 0f - Random.Range(300f, 600f), Random.Range(-500f, 500f)) - val;
			Vector3 velocity = (val2).normalized * 400f;
			MeteorInstance meteorInstance = new MeteorInstance();
			meteorInstance.obj = new GameObject("Cyclone_Meteor");
			meteorInstance.obj.transform.position = val;
			meteorInstance.line = meteorInstance.obj.AddComponent<LineRenderer>();
			meteorInstance.line.useWorldSpace = true;
			meteorInstance.line.positionCount = 2;
			meteorInstance.line.SetPosition(0, val);
			meteorInstance.line.SetPosition(1, val);
			meteorInstance.line.startWidth = 2f;
			meteorInstance.line.endWidth = 0.3f;
			meteorInstance.line.numCapVertices = 2;
			((Renderer)meteorInstance.line).shadowCastingMode = (ShadowCastingMode)0;
			((Renderer)meteorInstance.line).receiveShadows = false;
			((Renderer)meteorInstance.line).material = meteorMat;
			((Renderer)meteorInstance.line).allowOcclusionWhenDynamic = false;
			Color val3 = default(Color);
			val3 = new Color(0.95f, 0.88f, 0.7f, 0.45f);
			meteorInstance.line.startColor = val3;
			meteorInstance.line.endColor = new Color(val3.r, val3.g, val3.b, 0f);
			meteorInstance.velocity = velocity;
			meteorInstance.life = 3f;
			activeMeteors.Add(meteorInstance);
		}
	}

	private void UpdateMeteors()
	{
		bool flag = (Object)(object)Camera.main != (Object)null && ((Component)Camera.main).transform.position.y < -0.5f;
		for (int num = activeMeteors.Count - 1; num >= 0; num--)
		{
			MeteorInstance meteorInstance = activeMeteors[num];
			meteorInstance.life -= Time.deltaTime;
			if (meteorInstance.life <= 0f || (Object)(object)meteorInstance.obj == (Object)null)
			{
				if (meteorInstance.obj != (Object)null)
				{
					Object.Destroy(meteorInstance.obj);
				}
				activeMeteors.RemoveAt(num);
			}
			else
			{
				Vector3 val = meteorInstance.obj.transform.position + meteorInstance.velocity * Time.deltaTime;
				if (val.y <= 0f)
				{
					Object.Destroy(meteorInstance.obj);
					activeMeteors.RemoveAt(num);
				}
				else
				{
					meteorInstance.obj.transform.position = val;
					Vector3 val2 = val - meteorInstance.velocity * 0.15f;
					meteorInstance.line.SetPosition(0, val);
					meteorInstance.line.SetPosition(1, val2);
					float num2 = Mathf.Clamp01(meteorInstance.life / 3f);
					Color startColor = meteorInstance.line.startColor;
					startColor.a = 0.45f * num2;
					meteorInstance.line.startColor = startColor;
					startColor.a = 0f;
					meteorInstance.line.endColor = startColor;
					((Renderer)meteorInstance.line).enabled = !flag;
				}
			}
		}
	}

	private void ClearMeteors()
	{
		for (int i = 0; i < activeMeteors.Count; i++)
		{
			if (activeMeteors[i].obj != (Object)null)
			{
				Object.Destroy(activeMeteors[i].obj);
			}
		}
		activeMeteors.Clear();
	}
}
