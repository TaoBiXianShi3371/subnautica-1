using System.Linq;
using FMOD;
using Nautilus.Extensions;
using Nautilus.FMod;
using Nautilus.FMod.Interfaces;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;

namespace KallieʼsPropPack;

public static class PropPackAudio
{
	private const string AmbienceBus = "bus:/master/SFX_for_pause/PDA_pause/all/SFX/backgrounds";

	private static AssetBundle Bundle => Plugin.Bundle;

	internal static void RegisterAudio()
	{
		RegisterAmbience("SCL_Ambience", "scl ambiance");
		RegisterAmbience("FrozenSCL_Ambience", "FrozenSclAmbience");
		RegisterAmbience("LushCaveAmbience", "LushCaveAmbience");
		RegisterTentacleHitSound();
	}

	private static void RegisterAmbience(string id, string clipName, float fadeOutDuration = 2f, string bus = AmbienceBus)
	{
		Sound sound = AudioUtils.CreateSound(Bundle.LoadAsset<AudioClip>(clipName), (MODE)16394);
		FModExtensions.AddFadeOut(sound, fadeOutDuration);
		CustomSoundHandler.RegisterCustomSound(id, sound, bus);
	}

	private static void RegisterTentacleHitSound()
	{
		Sound[] sounds = AudioUtils.CreateSounds(new AudioClip[2]
		{
			Bundle.LoadAsset<AudioClip>("TentacleHit1"),
			Bundle.LoadAsset<AudioClip>("TentacleHit2")
		}, (MODE)4210704).ToArray();
		for (int i = 0; i < sounds.Length; i++)
		{
			sounds[i].set3DMinMaxDistance(5f, 40f);
		}
		FModMultiSounds multiSounds = new FModMultiSounds(sounds, AudioUtils.BusPaths.SFX, true);
		CustomSoundHandler.RegisterCustomSound("SclTentacleHit", (IFModSound)(object)multiSounds);
	}
}
