using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Cyclone;

public class SkyLightningRenderer : MonoBehaviour
{
	private class BoltInstance
	{
		public List<LineRenderer> lines = new List<LineRenderer>();

		public float life;

		public float baseAlpha;
	}

	public static SkyLightningRenderer Instance;

	private const int MAX_BOLTS = 6;

	private const int SEGMENTS = 16;

	private const float HEIGHT = 220f;

	private const float LIFETIME = 0.28f;

	private const float RADIUS_SPAWN = 350f;

	private const float MIN_DIST_FROM_PLAYER = 50f;

	private Material boltMat;

	private readonly List<BoltInstance> active = new List<BoltInstance>();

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
		if (val == (Object)null)
		{
			val = Shader.Find("Unlit/Texture");
		}
		boltMat = new Material(val);
		boltMat.color = Color.white;
		boltMat.renderQueue = 3500;
		if (boltMat.HasProperty("_ZWrite"))
		{
			boltMat.SetInt("_ZWrite", 0);
		}
		if (boltMat.HasProperty("_ZTest"))
		{
			boltMat.SetInt("_ZTest", 8);
		}
	}

	private void OnDestroy()
	{
		if (Instance == (Object)(object)this)
		{
			Instance = null;
		}
	}

	public void SpawnRandomBolt()
	{
		if (ConfigManager.EnableSkyLightning.Value && active.Count < 6 && !(Player.main == (Object)null))
		{
			float distance = Random.Range(50f, 350f);
			SpawnAtDistance(distance);
		}
	}

	public void SpawnAtDistance(float distance, float alpha = 0.95f)
	{
		if (ConfigManager.EnableSkyLightning.Value && active.Count < 6 && !(Player.main == (Object)null))
		{
			Vector3 position = ((Component)Player.main).transform.position;
			float num = Random.Range(0f, (float)Math.PI * 2f);
			Vector3 groundPos = position + new Vector3(Mathf.Cos(num), 0f, Mathf.Sin(num)) * distance;
			groundPos.y = 0f;
			float widthMult = Mathf.Lerp(1f, 3.5f, Mathf.Clamp01((distance - 100f) / 2000f));
			SpawnBolt(groundPos, alpha, widthMult);
		}
	}

	public void SpawnAtPosition(Vector3 groundPos)
	{
		if (ConfigManager.EnableSkyLightning.Value)
		{
			SpawnBolt(groundPos, 0.95f, 1f);
			SpawnImpactLight(groundPos);
		}
	}

	private void SpawnBolt(Vector3 groundPos, float alpha, float widthMult)
	{
		BoltInstance boltInstance = new BoltInstance();
		boltInstance.baseAlpha = alpha;
		Vector3 start = groundPos + Vector3.up * 220f;
		List<Vector3> list = BuildZigzag(start, groundPos, 16);
		boltInstance.lines.Add(CreateLine(list, 1.4f * widthMult, alpha));
		int num = Random.Range(2, 5);
		for (int i = 0; i < num; i++)
		{
			int index = Random.Range(2, Mathf.Max(3, 13));
			Vector3 val = list[index];
			float num2 = Random.Range(0f, (float)Math.PI * 2f);
			float num3 = Random.Range(30f, 90f);
			Vector3 end = val + new Vector3(Mathf.Cos(num2) * num3, 0f - Random.Range(20f, 70f), Mathf.Sin(num2) * num3);
			int segs = Random.Range(5, 9);
			List<Vector3> pts = BuildZigzag(val, end, segs);
			boltInstance.lines.Add(CreateLine(pts, 0.7f * widthMult, alpha * 0.75f));
		}
		boltInstance.life = 0.28f;
		active.Add(boltInstance);
	}

	private List<Vector3> BuildZigzag(Vector3 start, Vector3 end, int segs)
	{
		List<Vector3> list = new List<Vector3>(segs + 1);
		for (int i = 0; i <= segs; i++)
		{
			float num = (float)i / (float)segs;
			Vector3 item = Vector3.Lerp(start, end, num);
			float num2 = Mathf.Sin(num * (float)Math.PI) * 14f;
			item.x += Random.Range(0f - num2, num2);
			item.z += Random.Range(0f - num2, num2);
			list.Add(item);
		}
		return list;
	}

	private LineRenderer CreateLine(List<Vector3> pts, float width, float alpha)
	{
		GameObject val = new GameObject("BoltLine");
		val.transform.position = Vector3.zero;
		LineRenderer obj = val.AddComponent<LineRenderer>();
		obj.useWorldSpace = true;
		obj.positionCount = pts.Count;
		obj.SetPositions(pts.ToArray());
		obj.startWidth = width;
		obj.endWidth = width * 0.5f;
		obj.numCapVertices = 2;
		obj.numCornerVertices = 2;
		((Renderer)obj).shadowCastingMode = (ShadowCastingMode)0;
		((Renderer)obj).receiveShadows = false;
		((Renderer)obj).material = boltMat;
		((Renderer)obj).allowOcclusionWhenDynamic = false;
		Color val2 = default(Color);
		val2 = new Color(0.9f, 0.95f, 1f, alpha);
		obj.startColor = val2;
		obj.endColor = val2;
		return obj;
	}

	private void SpawnImpactLight(Vector3 pos)
	{
		GameObject val = new GameObject("LightningImpactLight");
		val.transform.position = pos + Vector3.up * 8f;
		Light obj = val.AddComponent<Light>();
		obj.type = (LightType)2;
		obj.range = 60f;
		obj.intensity = 6f;
		obj.color = new Color(0.85f, 0.9f, 1f);
		Object.Destroy((Object)val, 0.15f);
	}

	private void Update()
	{
		for (int num = active.Count - 1; num >= 0; num--)
		{
			BoltInstance boltInstance = active[num];
			boltInstance.life -= Time.deltaTime;
			float num2 = Mathf.Clamp01(boltInstance.life / 0.28f);
			float num3 = 0.8f + Random.value * 0.4f;
			float a = Mathf.Clamp01(num2 * num3 * boltInstance.baseAlpha);
			foreach (LineRenderer line in boltInstance.lines)
			{
				if (!(line == (Object)null))
				{
					Color startColor = line.startColor;
					startColor.a = a;
					line.startColor = startColor;
					line.endColor = startColor;
				}
			}
			if (boltInstance.life <= 0f)
			{
				foreach (LineRenderer line2 in boltInstance.lines)
				{
					if (line2 != (Object)null && (Object)(object)((Component)line2).gameObject != (Object)null)
					{
						Object.Destroy(((Component)line2).gameObject);
					}
				}
				active.RemoveAt(num);
			}
		}
	}
}
