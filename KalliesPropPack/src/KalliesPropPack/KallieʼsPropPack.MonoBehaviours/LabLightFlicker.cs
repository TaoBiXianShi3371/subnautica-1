using System.Collections.Generic;
using UnityEngine;

namespace KallieʼsPropPack.MonoBehaviours;

public class LabLightFlicker : MonoBehaviour, IManagedUpdateBehaviour, IManagedBehaviour
{
	private static readonly int GlowStrength = Shader.PropertyToID("_GlowStrength");

	private static readonly int GlowStrengthNight = Shader.PropertyToID("_GlowStrengthNight");

	public bool forceLightOff;

	public float minFlickerSpeed = 0.04f;

	public float maxFlickerSpeed = 0.2f;

	public float minLightIntensity = 0.1f;

	public float maxLightIntensity = 1f;

	public Renderer[] renderers;

	public Light[] lights;

	private const float MinFlickerDurationForNoFlashing = 0.5f;

	private const float MaxFlickerDurationForNoFlashing = 0.8f;

	private float _timeNextChange;

	private List<Material> _materials = new List<Material>();

	private float[] _defaultLightIntensities;

	public int managedUpdateIndex { get; set; }

	private void Start()
	{
		Renderer[] array = renderers;
		foreach (Renderer val in array)
		{
			_materials.AddRange(val.materials);
		}
		_defaultLightIntensities = new float[lights.Length];
		for (int j = 0; j < lights.Length; j++)
		{
			_defaultLightIntensities[j] = lights[j].intensity;
		}
		if (forceLightOff)
		{
			foreach (Material material in _materials)
			{
				SetMaterialBrightness(material, 0f);
			}
			SetLightBrightness(0f);
		}
	}

	public string GetProfileTag()
	{
		return "TRP:LabLightFlicker";
	}

	public void ManagedUpdate()
	{
		if (forceLightOff || Time.time < _timeNextChange)
		{
			return;
		}
		float num = Random.Range(minLightIntensity, maxLightIntensity);
		SetLightBrightness(num);
		foreach (Material material in _materials)
		{
			SetMaterialBrightness(material, num);
		}
		if (MiscSettings.flashes)
		{
			_timeNextChange = Time.time + Random.Range(minFlickerSpeed, maxFlickerSpeed);
		}
		else
		{
			_timeNextChange = Time.time + Random.Range(0.5f, 0.8f);
		}
	}

	private void SetLightBrightness(float intensity)
	{
		for (int i = 0; i < lights.Length; i++)
		{
			lights[i].intensity = intensity * _defaultLightIntensities[i];
		}
	}

	private void OnEnable()
	{
		if (!forceLightOff)
		{
			BehaviourUpdateUtils.Register((IManagedUpdateBehaviour)(object)this);
		}
	}

	private void OnDisable()
	{
		BehaviourUpdateUtils.Deregister((IManagedUpdateBehaviour)(object)this);
	}

	private void OnDestroy()
	{
		if (_materials == null)
		{
			return;
		}
		foreach (Material material in _materials)
		{
			Object.Destroy((Object)(object)material);
		}
	}

	private static void SetMaterialBrightness(Material material, float brightness)
	{
		if (material != null)
		{
			material.SetFloat(GlowStrength, brightness);
			material.SetFloat(GlowStrengthNight, brightness);
		}
	}
}
