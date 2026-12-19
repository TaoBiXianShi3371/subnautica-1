using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ShadowStalkerLeviathanMod;

public class AneksisShipBehaviour : MonoBehaviour
{
	private Vector3 basePos;

	private bool enableHover;

	private float phase;

	private readonly List<Transform> plumes = new List<Transform>();

	private readonly List<Vector3> plumeBaseScales = new List<Vector3>();

	private readonly List<Light> engineLights = new List<Light>();

	private readonly List<Light> strobeLights = new List<Light>();

	private readonly List<float> strobeOffsets = new List<float>();

	public void Initialize(Vector3 spawnPos, bool hover, Material plumeMat)
	{
		basePos = spawnPos;
		enableHover = hover;
		phase = Random.Range(0f, 10f);
		AddEnginePlume(new Vector3(0f, 0.5f, -200.5f), 23f, 66f, plumeMat, addLight: true);
		AddEnginePlume(new Vector3(-68f, -1.5f, -194.5f), 22f, 62f, plumeMat, addLight: true);
		AddEnginePlume(new Vector3(68f, -1.5f, -194.5f), 22f, 62f, plumeMat, addLight: true);
		AddEnginePlume(new Vector3(-22f, -1.5f, -191.5f), 12f, 36f, plumeMat, addLight: false);
		AddEnginePlume(new Vector3(22f, -1.5f, -191.5f), 12f, 36f, plumeMat, addLight: false);
		AddEnginePlume(new Vector3(-14.5f, 13.5f, -184.5f), 8.5f, 26f, plumeMat, addLight: false);
		AddEnginePlume(new Vector3(14.5f, 13.5f, -184.5f), 8.5f, 26f, plumeMat, addLight: false);
		AddStrobe(new Vector3(-106.5f, 18f, -118f), new Color(1f, 0.16f, 0.1f), 55f, 0f);
		AddStrobe(new Vector3(106.5f, 18f, -118f), new Color(0.15f, 1f, 0.35f), 55f, 0f);
		AddStrobe(new Vector3(0f, 56.5f, -108f), new Color(1f, 0.78f, 0.25f), 70f, 0.5f);
		AddStrobe(new Vector3(0f, -2f, 200.5f), new Color(1f, 0.9f, 0.65f), 60f, 0.25f);
	}

	private void AddEnginePlume(Vector3 localPos, float diameter, float length, Material mat, bool addLight)
	{
		GameObject val = GameObject.CreatePrimitive((PrimitiveType)0);
		((Object)val).name = "FusionPlume";
		Collider component = val.GetComponent<Collider>();
		if ((Object)(object)component != (Object)null)
		{
			Object.DestroyImmediate((Object)(object)component);
		}
		val.transform.SetParent(((Component)this).transform, false);
		val.transform.localPosition = localPos + new Vector3(0f, 0f, (0f - length) * 0.42f);
		Vector3 val2 = default(Vector3);
		val2 = new Vector3(diameter, diameter, length);
		val.transform.localScale = val2;
		Renderer component2 = val.GetComponent<Renderer>();
		if ((Object)(object)component2 != (Object)null && (Object)(object)mat != (Object)null)
		{
			component2.sharedMaterial = mat;
			component2.shadowCastingMode = (ShadowCastingMode)0;
			component2.receiveShadows = false;
		}
		plumes.Add(val.transform);
		plumeBaseScales.Add(val2);
		if (addLight)
		{
			GameObject val3 = new GameObject("EngineGlowLight");
			val3.transform.SetParent(((Component)this).transform, false);
			val3.transform.localPosition = localPos + new Vector3(0f, 0f, -14f);
			Light val4 = val3.AddComponent<Light>();
			val4.type = (LightType)2;
			val4.color = new Color(1f, 0.72f, 0.2f);
			val4.range = 120f;
			val4.intensity = 3.2f;
			val4.shadows = (LightShadows)0;
			engineLights.Add(val4);
		}
	}

	private void AddStrobe(Vector3 localPos, Color col, float range, float offset)
	{
		GameObject val = new GameObject("NavStrobe");
		val.transform.SetParent(((Component)this).transform, false);
		val.transform.localPosition = localPos;
		Light val2 = val.AddComponent<Light>();
		val2.type = (LightType)2;
		val2.color = col;
		val2.range = range;
		val2.intensity = 2.8f;
		val2.shadows = (LightShadows)0;
		strobeLights.Add(val2);
		strobeOffsets.Add(offset);
	}

	private void Update()
	{
		float num = Time.time + phase;
		if (enableHover)
		{
			float num2 = Mathf.Sin(num * 0.42f) * 1.35f;
			((Component)this).transform.position = basePos + new Vector3(0f, num2, 0f);
		}
		float num3 = 0.92f + 0.08f * Mathf.Sin(num * 17f) + 0.04f * Mathf.Sin(num * 31f);
		for (int i = 0; i < plumes.Count; i++)
		{
			if (!((Object)(object)plumes[i] == (Object)null))
			{
				Vector3 val = plumeBaseScales[i];
				plumes[i].localScale = new Vector3(val.x * (0.97f + 0.03f * num3), val.y * (0.97f + 0.03f * num3), val.z * num3);
			}
		}
		for (int j = 0; j < engineLights.Count; j++)
		{
			if ((Object)(object)engineLights[j] != (Object)null)
			{
				engineLights[j].intensity = 3.2f * num3;
			}
		}
		for (int k = 0; k < strobeLights.Count; k++)
		{
			if (!((Object)(object)strobeLights[k] == (Object)null))
			{
				float num4 = Mathf.Repeat(num * 0.45f + strobeOffsets[k], 1f);
				bool flag = num4 < 0.07f || (num4 > 0.14f && num4 < 0.2f);
				strobeLights[k].intensity = (flag ? 4.2f : 0.35f);
			}
		}
	}
}
