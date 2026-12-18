using System;
using System.Collections.Generic;
using System.Linq;
using FMOD;
using Nautilus.Extensions;
using Nautilus.FMod;
using Nautilus.FMod.Interfaces;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;
using Object = UnityEngine.Object;

namespace IceDragon.Registration;

public static class ModAudio
{
	private const string ReverbBus = "bus:/master/SFX_for_pause/PDA_pause/all/SFX/reverbsend";

	public static FMODAsset Roar { get; } = AudioUtils.GetFmodAsset("IceDragonRoar", (string)null);


	public static FMODAsset BabyRoar { get; } = AudioUtils.GetFmodAsset("IceDragonBabyRoar", (string)null);


	public static FMODAsset Snarl { get; } = AudioUtils.GetFmodAsset("IceDragonSnarl", (string)null);


	public static FMODAsset Bite { get; } = AudioUtils.GetFmodAsset("IceDragonBite", (string)null);


	public static FMODAsset BabyFlinch { get; } = AudioUtils.GetFmodAsset("IceDragonFlinch", (string)null);


	public static FMODAsset BabyBite { get; } = AudioUtils.GetFmodAsset("IceDragonBabyBite", (string)null);


	public static FMODAsset ShootIce { get; } = AudioUtils.GetFmodAsset("IceDragonShootIce", (string)null);


	public static FMODAsset IceExplode { get; } = AudioUtils.GetFmodAsset("IceDragonProjectileShoot", (string)null);


	public static FMODAsset VehicleAttack { get; } = AudioUtils.GetFmodAsset("IceDragonVehicleAttack", (string)null);


	public static FMODAsset BiomeMusic { get; } = AudioUtils.GetFmodAsset("IceSpikesMusic", (string)null);


	public static void RegisterAudio()
	{
		RegisterDragonSound(Roar, 10f, 400f, new string[5] { "icedragon_new_roar_1", "icedragon_new_roar_2", "icedragon_new_roar_3", "icedragon_new_roar_4", "icedragon_new_roar_5" });
		RegisterDragonSound(BabyRoar, 5f, 80f, new string[5] { "icedragon_new_roar_1", "icedragon_new_roar_2", "icedragon_new_roar_3", "icedragon_new_roar_4", "icedragon_new_roar_5" });
		RegisterDragonSound(Snarl, 10f, 120f, new string[4] { "icedragon_snarl1", "icedragon_snarl2", "icedragon_snarl3", "icedragon_snarl4" });
		RegisterDragonSound(BabyFlinch, 3f, 20f, new string[3] { "ice_dragon_baby_flinch_01", "ice_dragon_baby_flinch_02", "ice_dragon_baby_flinch_03" });
		RegisterDragonSound(Bite, 10f, 40f, new string[1] { "icedragon_bite" });
		RegisterDragonSound(BabyBite, 4f, 20f, new string[1] { "icedragon_bite" });
		RegisterDragonSound(ShootIce, "IceDragonProjectileShoot", 8f, 100f, AudioUtils.BusPaths.UnderwaterCreatures);
		RegisterDragonSound(IceExplode, "IceProjectileShatter", 5f, 40f, AudioUtils.BusPaths.SFX);
		RegisterDragonSound(VehicleAttack, "IceDragonVehicleAttack", 8f, 70f, AudioUtils.BusPaths.SFX);
		RegisterMusic(BiomeMusic, "IceSpikes");
	}

	private static void RegisterDragonSound(FMODAsset asset, string clipName, float minDistance, float maxDistance, string bus = "bus:/master/SFX_for_pause/PDA_pause/all/SFX/reverbsend")
	{
		Sound val = AudioUtils.CreateSound(ModRegistration.Assets.LoadAsset<AudioClip>(clipName), (MODE)4210704);
		((Sound)val).set3DMinMaxDistance(minDistance, maxDistance);
		CustomSoundHandler.RegisterCustomSound(asset.path, val, bus);
	}

	private static void RegisterDragonSound(FMODAsset asset, float minDistance, float maxDistance, string[] clipNames)
	{
		List<AudioClip> clipList = new List<AudioClip>();
		SystemExtensions.ForEach<string>((IEnumerable<string>)clipNames, (Action<string>)delegate(string clipName)
		{
			clipList.Add(ModRegistration.Assets.LoadAsset<AudioClip>(clipName));
		});
		IEnumerable<Sound> enumerable = AudioUtils.CreateSounds((IEnumerable<AudioClip>)clipList, (MODE)((maxDistance >= 0f) ? 4210704 : 16392));
		SystemExtensions.ForEach<Sound>(enumerable, (Action<Sound>)delegate(Sound sound)
		{
			if (maxDistance >= 0f)
			{
				((Sound)sound).set3DMinMaxDistance(minDistance, maxDistance);
			}
		});
		FModMultiSounds val = new FModMultiSounds(enumerable.ToArray(), "bus:/master/SFX_for_pause/PDA_pause/all/SFX/reverbsend", true);
		CustomSoundHandler.RegisterCustomSound(asset.path, (IFModSound)(object)val);
	}

	private static void RegisterMusic(FMODAsset asset, string clipName, float fadeOutDuration = 3f, bool useSoundEffectsBus = false, bool looping = false)
	{
		MODE val = (MODE)16392;
		if (looping)
		{
			val = (MODE)((int)val | 2);
		}
		Sound val2 = AudioUtils.CreateSound(ModRegistration.Assets.LoadAsset<AudioClip>(clipName), val);
		if (fadeOutDuration > Mathf.Epsilon)
		{
			FModExtensions.AddFadeOut(val2, fadeOutDuration);
		}
		CustomSoundHandler.RegisterCustomSound(asset.id, val2, useSoundEffectsBus ? "bus:/master/SFX_for_pause/PDA_pause/all" : AudioUtils.BusPaths.Music);
	}
}
