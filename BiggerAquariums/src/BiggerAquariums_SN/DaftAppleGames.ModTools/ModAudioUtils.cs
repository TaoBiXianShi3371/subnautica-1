using FMOD;
using Nautilus.Extensions;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.ModTools;

internal class ModAudioUtils
{
	public static void ConfigureEmitter(FMOD_CustomEmitter emitter, FMODAsset fmodAsset, ModLog modLog)
	{
		emitter.SetAsset(fmodAsset);
	}

	public static void RegisterSound(string clipName, string bus, ModAssetBundleUtils assetBundleUtils, ModLog modLog, float minDistance = 10f, float maxDistance = 200f, float fadeDuration = 0f, bool loop = false)
	{
		MODE mode = (MODE)((maxDistance >= 0f) ? 4210704 : 16392);
		if (loop)
		{
			mode = (MODE)((int)mode | 2);
		}
		Object objectFromAssetBundle = assetBundleUtils.GetObjectFromAssetBundle<AudioClip>(clipName, activeState: true);
		Sound sound = AudioUtils.CreateSound(objectFromAssetBundle as AudioClip, mode);
		if (maxDistance >= 0f)
		{
			sound.set3DMinMaxDistance(minDistance, maxDistance);
		}
		if (fadeDuration > 0f)
		{
			FModExtensions.AddFadeOut(sound, fadeDuration);
		}
		if (loop)
		{
			if (sound.getLength(out uint length, TIMEUNIT.PCM) == RESULT.OK && length > 0)
			{
				sound.setLoopPoints(0u, TIMEUNIT.PCM, length, TIMEUNIT.PCM);
			}
		}
		CustomSoundHandler.RegisterCustomSound(clipName, sound, bus);
	}
}
