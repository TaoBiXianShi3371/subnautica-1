using System;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Cyclone;

[DefaultExecutionOrder(33000)]
public class HeatLightning : MonoBehaviour
{
	public static HeatLightning Instance;

	private const float MIN_INTERVAL = 6f;

	private const float MAX_INTERVAL = 18f;

	private const float FLASH_LIFETIME = 0.25f;

	private const float BOLT_DIST_MIN = 1500f;

	private const float BOLT_DIST_MAX = 3000f;

	private Light heatLight;

	private float nextFlashTimer;

	private float flashTimer;

	private bool wasActive;

	private void Awake()
	{
		if (Instance != (Object)null)
		{
			Object.Destroy(this);
			return;
		}
		Instance = this;
		Object.DontDestroyOnLoad(((Component)this).gameObject);
		GameObject val = new GameObject("Cyclone_HeatLightning");
		val.transform.SetParent(((Component)this).transform, false);
		heatLight = val.AddComponent<Light>();
		heatLight.type = (LightType)1;
		heatLight.color = new Color(1f, 0.72f, 0.52f);
		heatLight.intensity = 0f;
		nextFlashTimer = Random.Range(6f, 18f);
	}

	private void OnDestroy()
	{
		if (Instance == (Object)(object)this)
		{
			Instance = null;
		}
	}

	private void LateUpdate()
	{
		bool flag = ShouldBeActive();
		if (flag && !wasActive)
		{
			wasActive = true;
			nextFlashTimer = Random.Range(1.5f, 4f);
		}
		else if (!flag && wasActive)
		{
			wasActive = false;
		}
		if (!flag)
		{
			if (heatLight != (Object)null)
			{
				heatLight.intensity = 0f;
			}
			return;
		}
		if (flashTimer > 0f)
		{
			flashTimer -= Time.deltaTime;
			if (flashTimer <= 0f && (Object)(object)heatLight != (Object)null)
			{
				heatLight.intensity = 0f;
			}
			return;
		}
		nextFlashTimer -= Time.deltaTime;
		if (nextFlashTimer <= 0f)
		{
			TriggerFlash();
			nextFlashTimer = Random.Range(6f, 18f);
		}
	}

	private bool ShouldBeActive()
	{
		if (!ConfigManager.EnableHeatLightning.Value)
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

	private void TriggerFlash()
	{
		if (heatLight != (Object)null)
		{
			float intensity = Random.Range(0.25f, 0.55f);
			heatLight.intensity = intensity;
			float num = Random.Range(0f, (float)Math.PI * 2f);
			((Component)heatLight).transform.rotation = Quaternion.Euler(20f, num * 57.29578f, 0f);
		}
		float num2 = Random.Range(1500f, 3000f);
		float num3 = Random.Range(0.3f, 0.45f);
		SkyLightningRenderer.Instance?.SpawnAtDistance(num2, num3);
		flashTimer = 0.25f;
	}
}
