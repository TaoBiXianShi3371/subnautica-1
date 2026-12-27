using System.Reflection;
using HarmonyLib;
using UWE;
using UnityEngine;

namespace LightSaberModN.Items.Equipment;

public class LightSaber : Knife
{
	// Knife.IsValidTarget is private in the real Assembly-CSharp; the upstream DLL was built against a
	// publicized copy. Cache the MethodInfo once and invoke it on each hit.
	private static readonly MethodInfo IsValidTargetMethod =
		AccessTools.Method(typeof(Knife), "IsValidTarget", new[] { typeof(LiveMixin) });

	private AudioSource saberAudio;

	private AudioClip[] slashes;

	private AudioClip[] impacts;

	public override string animToolName => TechTypeExtensions.AsString(TechType.HeatBlade, true);

	protected override int GetUsesPerHit()
	{
		return 1;
	}

	public override void Awake()
	{
		base.Awake();
		Rigidbody rigidbody = gameObject.GetComponent<Rigidbody>();
		if (rigidbody == null)
		{
			rigidbody = gameObject.AddComponent<Rigidbody>();
		}
		rigidbody.isKinematic = true;
		Collider component = gameObject.GetComponent<Collider>();
		if (component != null)
		{
			component.isTrigger = true;
		}
		damageType = DamageType.Heat;
		// Silence the inherited HeatBlade FMOD sounds (attack/miss/draw/holster); they bypass
		// saberAudio.volume and were the main reason the saber stayed too loud at low settings.
		attackSound = null;
		underwaterMissSound = null;
		surfaceMissSound = null;
		drawSound = null;
		drawSoundUnderwater = null;
		holsterSoundAboveWater = null;
		holsterSoundUnderwater = null;
		reloadSound = null;
		hitBleederSound = null;
		firstUseSound = null;
		saberAudio = gameObject.GetComponent<AudioSource>();
		if (saberAudio == null)
		{
			saberAudio = gameObject.AddComponent<AudioSource>();
			saberAudio.spatialBlend = 1f;
		}
		slashes = new AudioClip[3] { Plugin.lightsaberslash1, Plugin.lightsaberslash2, Plugin.lightsaberslash3 };
		impacts = new AudioClip[3] { Plugin.lightsaberimpact1, Plugin.lightsaberimpact2, Plugin.lightsaberimpact3 };
		if (Plugin.lightsaberconstant != null)
		{
			saberAudio.clip = Plugin.lightsaberconstant;
			saberAudio.loop = true;
		}
		saberAudio.volume = Plugin.VanillaSoundVolume * Plugin.fSaberSoundVolume.Value / 10f;
		ApplyBrightness();
	}

	private void ApplyBrightness()
	{
		float brightness = Plugin.fSaberBrightness.Value / 10f;
		Light[] lights = GetComponentsInChildren<Light>(true);
		for (int i = 0; i < lights.Length; i++)
		{
			lights[i].intensity *= brightness;
		}

		Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
		for (int i = 0; i < renderers.Length; i++)
		{
			Material[] materials = renderers[i].materials;
			for (int j = 0; j < materials.Length; j++)
			{
				Material material = materials[j];
				if (material.HasProperty("_EmissionColor"))
				{
					Color emission = material.GetColor("_EmissionColor");
					emission.r *= brightness;
					emission.g *= brightness;
					emission.b *= brightness;
					material.SetColor("_EmissionColor", emission);
				}
			}
		}
	}

	public override void OnDraw(Player p)
	{
		base.OnDraw(p);
		if (saberAudio != null && !saberAudio.isPlaying)
		{
			saberAudio.Play();
		}
	}

	public override void OnHolster()
	{
		base.OnHolster();
		if (saberAudio != null)
		{
			saberAudio.Pause();
		}
	}

	public override void OnToolUseAnim(GUIHand hand)
	{
		if (saberAudio != null && slashes != null && slashes.Length > 0)
		{
			AudioClip slash = slashes[Random.Range(0, slashes.Length)];
			if (slash != null)
			{
				saberAudio.PlayOneShot(slash);
			}
		}
		base.OnToolUseAnim(hand);
		if (Player.main == null)
		{
			return;
		}
		GameObject target = null;
		Vector3 position = default(Vector3);
		UWE.Utils.TraceFPSTargetPosition(Player.main.gameObject, attackDist, ref target, ref position, true);
		if (target == null)
		{
			return;
		}
		LiveMixin liveMixin = target.GetComponentInParent<LiveMixin>();
		if (liveMixin == null || !IsValidTarget(liveMixin))
		{
			return;
		}
		if (saberAudio != null && impacts != null && impacts.Length > 0)
		{
			AudioClip impact = impacts[Random.Range(0, impacts.Length)];
			if (impact != null)
			{
				saberAudio.PlayOneShot(impact);
			}
		}
	}

	private static bool IsValidTarget(LiveMixin liveMixin)
	{
		return IsValidTargetMethod != null && (bool)IsValidTargetMethod.Invoke(null, new object[] { liveMixin });
	}
}
