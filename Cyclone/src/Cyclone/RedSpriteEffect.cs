using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Cyclone;

[DefaultExecutionOrder(33000)]
public class RedSpriteEffect : MonoBehaviour
{
	public static RedSpriteEffect Instance;

	private const float CHECK_INTERVAL = 4f;

	private const float SPAWN_CHANCE = 0.009f;

	private const float FLASH_LIFETIME = 0.35f;

	private const float SPRITE_HEIGHT = 300f;

	private const float SPRITE_DISTANCE_MIN = 700f;

	private const float SPRITE_DISTANCE_MAX = 1400f;

	private Light spriteLight;

	private float nextCheckTime;

	private float flashTimer;

	private readonly List<LineRenderer> spriteLines = new List<LineRenderer>();

	private Material spriteMat;

	private void Awake()
	{
		if (Instance != (Object)null)
		{
			Object.Destroy(this);
			return;
		}
		Instance = this;
		Object.DontDestroyOnLoad(((Component)this).gameObject);
		GameObject val = new GameObject("Cyclone_RedSprite");
		val.transform.SetParent(((Component)this).transform, false);
		spriteLight = val.AddComponent<Light>();
		spriteLight.type = (LightType)1;
		spriteLight.color = new Color(1f, 0.25f, 0.22f);
		spriteLight.intensity = 0f;
		Shader val2 = Shader.Find("Sprites/Default");
		if (val2 == (Object)null)
		{
			val2 = Shader.Find("Unlit/Color");
		}
		if (val2 == (Object)null)
		{
			val2 = Shader.Find("Unlit/Texture");
		}
		spriteMat = new Material(val2);
		spriteMat.color = Color.white;
		spriteMat.renderQueue = 3500;
		if (spriteMat.HasProperty("_ZWrite"))
		{
			spriteMat.SetInt("_ZWrite", 0);
		}
		if (spriteMat.HasProperty("_ZTest"))
		{
			spriteMat.SetInt("_ZTest", 8);
		}
		nextCheckTime = Time.time + Random.Range(4f, 8f);
	}

	private void OnDestroy()
	{
		if (Instance == (Object)(object)this)
		{
			Instance = null;
		}
		ClearLines();
	}

	private void LateUpdate()
	{
		if (flashTimer > 0f)
		{
			flashTimer -= Time.deltaTime;
			float num = Mathf.Clamp01(flashTimer / 0.35f);
			if (spriteLight != (Object)null)
			{
				spriteLight.intensity = 0.08f * num;
			}
			foreach (LineRenderer spriteLine in spriteLines)
			{
				if (!(spriteLine == (Object)null))
				{
					Color startColor = spriteLine.startColor;
					startColor.a = 0.55f * num;
					spriteLine.startColor = startColor;
					spriteLine.endColor = startColor;
				}
			}
			if (flashTimer <= 0f)
			{
				if (spriteLight != (Object)null)
				{
					spriteLight.intensity = 0f;
				}
				ClearLines();
			}
		}
		else if (!(Time.time < nextCheckTime))
		{
			nextCheckTime = Time.time + 4f;
			WeatherManager instance = WeatherManager.Instance;
			if (!(instance == (Object)null) && instance.TodayWeather == WeatherState.Storm && !(instance.CurrentIntensity < 2.7f) && !(Player.main == (Object)null) && !Player.main.IsUnderwater() && !ShelterHelper.IsPlayerSheltered() && Random.value < 0.009f)
			{
				TriggerSprite();
			}
		}
	}

	private void TriggerSprite()
	{
		if (!(spriteLight == (Object)null))
		{
			spriteLight.intensity = Random.Range(0.06f, 0.14f);
			float num = Random.Range(0f, (float)Math.PI * 2f);
			((Component)spriteLight).transform.rotation = Quaternion.Euler(60f, num * 57.29578f, 0f);
			BuildSpriteVisual(num);
			flashTimer = 0.35f;
		}
	}

	public void ForceTrigger()
	{
		if (!(spriteLight == (Object)null))
		{
			TriggerSprite();
		}
	}

	private void BuildSpriteVisual(float directionAngle)
	{
		if (Player.main == (Object)null)
		{
			return;
		}
		ClearLines();
		Vector3 position = ((Component)Player.main).transform.position;
		float num = Random.Range(700f, 1400f);
		Vector3 val = position + new Vector3(Mathf.Cos(directionAngle) * num, 300f, Mathf.Sin(directionAngle) * num);
		Color color = default(Color);
		color = new Color(0.95f, 0.2f, 0.25f, 0.55f);
		int num2 = Random.Range(8, 13);
		for (int i = 0; i < num2; i++)
		{
			float num3 = (float)i / (float)num2 * (float)Math.PI * 2f;
			float num4 = Random.Range(8f, 20f);
			Vector3 val2 = val + new Vector3(Mathf.Cos(num3) * num4, Random.Range(-5f, 5f), Mathf.Sin(num3) * num4);
			float num5 = Random.Range(40f, 90f);
			Vector3 val3 = val2 + Vector3.down * num5 + new Vector3(Random.Range(-15f, 15f), 0f, Random.Range(-15f, 15f));
			int num6 = 4;
			List<Vector3> list = new List<Vector3>(num6 + 1);
			for (int j = 0; j <= num6; j++)
			{
				float num7 = (float)j / (float)num6;
				Vector3 item = Vector3.Lerp(val2, val3, num7);
				float num8 = Mathf.Sin(num7 * (float)Math.PI) * 5f;
				item.x += Random.Range(0f - num8, num8);
				item.z += Random.Range(0f - num8, num8);
				list.Add(item);
			}
			spriteLines.Add(CreateLine(list, color, Random.Range(0.8f, 1.8f)));
		}
		for (int k = 0; k < 3; k++)
		{
			Vector3 val4 = val + new Vector3(Random.Range(-6f, 6f), Random.Range(-3f, 3f), Random.Range(-6f, 6f));
			Vector3 item2 = val4 + Vector3.down * Random.Range(10f, 20f);
			List<Vector3> pts = new List<Vector3> { val4, item2 };
			spriteLines.Add(CreateLine(pts, new Color(1f, 0.4f, 0.45f, 0.75f), 2f));
		}
	}

	private LineRenderer CreateLine(List<Vector3> pts, Color color, float width)
	{
		GameObject val = new GameObject("SpriteLine");
		val.transform.position = Vector3.zero;
		LineRenderer obj = val.AddComponent<LineRenderer>();
		obj.useWorldSpace = true;
		obj.positionCount = pts.Count;
		obj.SetPositions(pts.ToArray());
		obj.startWidth = width;
		obj.endWidth = width * 0.4f;
		obj.numCapVertices = 2;
		((Renderer)obj).shadowCastingMode = (ShadowCastingMode)0;
		((Renderer)obj).receiveShadows = false;
		((Renderer)obj).allowOcclusionWhenDynamic = false;
		((Renderer)obj).material = spriteMat;
		obj.startColor = color;
		obj.endColor = new Color(color.r, color.g, color.b, 0f);
		return obj;
	}

	private void ClearLines()
	{
		for (int i = 0; i < spriteLines.Count; i++)
		{
			if (spriteLines[i] != (Object)null && (Object)(object)((Component)spriteLines[i]).gameObject != (Object)null)
			{
				Object.Destroy(((Component)spriteLines[i]).gameObject);
			}
		}
		spriteLines.Clear();
	}
}
