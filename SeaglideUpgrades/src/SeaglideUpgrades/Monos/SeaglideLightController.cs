using Nautilus.Assets;
using Ramune.SeaglideUpgrades.Prefabs.Deployables;
using UnityEngine;

namespace Ramune.SeaglideUpgrades.Monos;

public class SeaglideLightController : MonoBehaviour
{
	public Seaglide seaglide;

	public Light[] lights;

	public TechType techType;

	public float defaultRange = 200f;

	public float defaultIntensity = 0.9f;

	public float defaultConeSize = 70f;

	public void Start()
	{
		seaglide = GetComponent<Seaglide>();
		if (seaglide == null || seaglide.toggleLights == null || seaglide.toggleLights.lightsParent == null)
		{
			return;
		}

		lights = seaglide.toggleLights.lightsParent.GetComponentsInChildren<Light>(true);
		if (lights == null || lights.Length == 0)
		{
			return;
		}

		SeaglideLightControllerManager.Add(this);
		foreach (Light light in lights)
		{
			if (light != null)
			{
				light.gameObject.SetActive(true);
			}
		}

		TechType type = techType;
		if (type == SeaglideMK1.Prefab.Info.TechType)
		{
			Config.OnChangeMK1();
			return;
		}

		if (type == SeaglideMK2.Prefab.Info.TechType)
		{
			Config.OnChangeMK2();
			return;
		}

		if (type == SeaglideMK3.Prefab.Info.TechType)
		{
			Config.OnChangeMK3();
		}
	}

	public void OnDestroy()
	{
		SeaglideLightControllerManager.Remove(this, techType);
	}

	public void Apply(Color color, float range, float intensity, float conesize)
	{
		if (lights == null || lights.Length == 0)
		{
			return;
		}

		foreach (Light light in lights)
		{
			if (light != null)
			{
				light.color = color;
				light.range = defaultRange * range;
				light.intensity = defaultIntensity * intensity;
				light.spotAngle = defaultConeSize * conesize;
			}
		}
	}
}
