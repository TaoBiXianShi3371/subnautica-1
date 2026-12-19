using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UWE;
using UnityEngine;

namespace Ramune.RamunesWorkbench.Monos;

public class RamunesWorkbench : Workbench
{
	// Workbench.fxSparksInstances is private in the shipping assembly.
	private static readonly FieldInfo FxSparksInstancesField = AccessTools.Field(typeof(Workbench), "fxSparksInstances");

	public Renderer renderer;

	public Light light;

	public List<Coroutine> coroutines = new List<Coroutine>();

	public float duration = 3.5f;

	public float initial = 1.5f;

	public float result = -0.05f;

	public float elapsed = 0f;

	public bool isIncreasing = true;

	public bool fxSet = false;

	public Color initialColor = new Color(0.75f, 0.45f, 1f);

	public override void Awake()
	{
		base.Awake();
		if (Ramune.RamunesWorkbench.RamunesWorkbench.config.light)
		{
			light = Radical.EnsureComponent<Light>(gameObject);
			light.intensity = 0f;
			light.range = 1.7f;
			light.color = initialColor;
			light.enabled = true;
		}

		GameObject[] laserBeams = base.fxLaserBeam;
		if (laserBeams != null)
		{
			foreach (GameObject beam in laserBeams)
			{
				if (beam == null)
				{
					continue;
				}

				MeshRenderer meshRenderer = beam.GetComponent<MeshRenderer>();
				if (meshRenderer != null)
				{
					meshRenderer.material.color = initialColor;
				}
			}
		}

		CoroutineHost.StartCoroutine(WaitForFX());
	}

	public void Update()
	{
		if (renderer != null && Ramune.RamunesWorkbench.RamunesWorkbench.config.animation)
		{
			elapsed += Time.deltaTime;
			float progress = Mathf.Clamp01(elapsed / duration);
			float glow = isIncreasing ? Mathf.Lerp(result, initial, progress) : Mathf.Lerp(initial, result, progress);
			renderer.material.SetFloat(ShaderPropertyID._GlowStrength, glow);
			if (elapsed >= duration)
			{
				isIncreasing = !isIncreasing;
				elapsed = 0f;
			}
		}
	}

	protected override void OnOpenedChanged(bool opened)
	{
		base.OnOpenedChanged(opened);
		if (animator != null)
		{
			animator.SetBool(AnimatorHashID.open_workbench, opened);
		}

		FMODUWE.PlayOneShot(opened ? openSound : closeSound, soundOrigin.position);
		if (!Ramune.RamunesWorkbench.RamunesWorkbench.config.light || light == null)
		{
			return;
		}

		// Stop the previous fade on this component instead of CoroutineHost (which does not own it).
		for (int i = 0; i < coroutines.Count; i++)
		{
			if (coroutines[i] != null)
			{
				StopCoroutine(coroutines[i]);
			}
		}
		coroutines.Clear();

		if (opened)
		{
			coroutines.Add(StartCoroutine(FadeLight(light.intensity, 10f, 1.7f)));
		}
		else
		{
			coroutines.Add(StartCoroutine(FadeLight(light.intensity, 0f, 0.4f)));
		}
	}

	public IEnumerator FadeLight(float from, float to, float duration)
	{
		float fadeElapsed = 0f;
		while (fadeElapsed < duration)
		{
			if (light != null)
			{
				light.intensity = Mathf.Lerp(from, to, fadeElapsed / duration);
			}
			fadeElapsed += Time.deltaTime;
			yield return null;
		}

		if (light != null)
		{
			light.intensity = to;
		}
	}

	public IEnumerator WaitForFX()
	{
		if (FxSparksInstancesField == null)
		{
			yield break;
		}

		while (GetSparkInstances() == null)
		{
			yield return null;
		}

		SetColorsForFX();
	}

	public void SetColorsForFX()
	{
		GameObject[] sparks = GetSparkInstances();
		if (sparks == null)
		{
			return;
		}

		foreach (GameObject spark in sparks)
		{
			if (spark == null)
			{
				continue;
			}

			ParticleSystem system = spark.GetComponent<ParticleSystem>();
			if (system != null)
			{
				system.startColor = initialColor;
			}

			ParticleSystem[] childSystems = spark.GetComponentsInChildren<ParticleSystem>(true);
			foreach (ParticleSystem child in childSystems)
			{
				if (child == null)
				{
					continue;
				}

				child.startColor = initialColor;
			}
		}
	}

	private GameObject[] GetSparkInstances()
	{
		return FxSparksInstancesField?.GetValue(this) as GameObject[];
	}
}
