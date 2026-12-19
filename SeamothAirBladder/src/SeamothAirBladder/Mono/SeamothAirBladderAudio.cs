using System.IO;
using SeamothAirBladder.Utilities;
using UnityEngine;

namespace SeamothAirBladder.Mono;

public class SeamothAirBladderAudio : MonoBehaviour
{
	private AudioSource inflateAudioSource;

	private AudioClip inflateClip;

	private Coroutine? fadeOutCoroutine;

	private AudioSource rechargeAudioSource;

	private AudioClip rechargeClip;

	private void Awake()
	{
		inflateAudioSource = SetupAudioSource(gameObject, 0.3f, loop: false);
		string inflatePath = Path.Combine("Assets", "Audio", "sfx_tool_airbladder_use_01.wav");
		inflateClip = ResourceHandler.LoadAudioClipFromFile(inflatePath);
		if (inflateClip == null)
		{
			Plugin.Log?.LogError("[SeamothAirBladderAudio] Failed to load air bladder AudioClip from " + inflatePath);
		}

		rechargeAudioSource = SetupAudioSource(gameObject, 0.15f, loop: false);
		string rechargePath = Path.Combine("Assets", "Audio", "sfx_tool_airbladder_equip_fillair_01.wav");
		rechargeClip = ResourceHandler.LoadAudioClipFromFile(rechargePath);
		if (rechargeClip == null)
		{
			Plugin.Log?.LogError("[SeamothAirBladderAudio] Failed to load recharge AudioClip from " + rechargePath);
		}
	}

	private static AudioSource SetupAudioSource(GameObject go, float volume, bool loop)
	{
		AudioSource source = go.AddComponent<AudioSource>();
		source.playOnAwake = false;
		source.spatialBlend = 1f;
		source.loop = loop;
		source.volume = volume;
		source.pitch = 1f;
		return source;
	}

	public void PlayInflateSound()
	{
		if (inflateAudioSource != null && inflateClip != null)
		{
			inflateAudioSource.Stop();
			inflateAudioSource.clip = inflateClip;
			inflateAudioSource.volume = 0.3f;
			inflateAudioSource.Play();
		}
		else
		{
			Plugin.Log?.LogWarning("[SeamothAirBladderAudio] Cannot play air bladder sound: AudioSource or AudioClip is null.");
		}
	}

	public void StopInflateSound()
	{
		if (inflateAudioSource != null && inflateAudioSource.isPlaying)
		{
			if (fadeOutCoroutine != null)
			{
				StopCoroutine(fadeOutCoroutine);
			}

			fadeOutCoroutine = StartCoroutine(AudioHandler.FadeOutAndStop(inflateAudioSource, 0.5f));
		}
	}

	public void PlayRechargeSound()
	{
		if (rechargeAudioSource != null && rechargeClip != null)
		{
			rechargeAudioSource.PlayOneShot(rechargeClip);
		}
	}
}
