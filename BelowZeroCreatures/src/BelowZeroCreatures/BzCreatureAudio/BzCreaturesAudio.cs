using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using BZtoSNLoader;
using BZtoSNLoader.Extensions;
using FMOD;
using FMODUnity;
using Nautilus.FMod;
using Nautilus.FMod.Interfaces;
using Nautilus.Handlers;
using Nautilus.Utility;

namespace BelowZeroCreatures.BzCreatureAudio;

internal static class BzCreaturesAudio
{
	public const string PathPrefix = "bz_creatures_mod_";

	private const string CreaturesBus = "bus:/master/SFX_for_pause/PDA_pause/all/SFX/creatures";

	private static readonly MODE Mode = (MODE)4196624;

	public static void RegisterAudio()
	{
		IEnumerable<SoundRequest> allRequestedBelowZeroSounds = BzSoundRequestLocator.GetAllRequestedBelowZeroSounds();
		int requestCount = 0;
		foreach (SoundRequest request in allRequestedBelowZeroSounds)
		{
			requestCount++;
			BZAudioLoader.FMODRaw[] array = new BZAudioLoader.FMODRaw[request.BzSounds.Length];
			for (int i = 0; i < request.BzSounds.Length; i++)
			{
				array[i] = new BZAudioLoader.FMODRaw(request.BzSounds[i]);
			}
			BZAudioLoader.RequestWaitScreenLoadAudio(array, delegate(BZAudioLoader.RawNameResult[] results)
			{
				RegisterSound(request, results.Select((BZAudioLoader.RawNameResult r) => r.data).ToArray());
			});
		}
		Plugin.Logger.LogInfo((object)$"Queued {requestCount} Below Zero sound event(s) for wait screen loading");
	}

	public static FMODAsset GetBzCreatureFmodAsset(string pathWithoutPrefix)
	{
		return AudioUtils.GetFmodAsset("bz_creatures_mod_" + pathWithoutPrefix, (string)null);
	}

	private static void RegisterSound(SoundRequest request, ReadOnlyMemory<byte>[] soundData)
	{
		string text = "bz_creatures_mod_" + request.EventName;
		string[] bzSounds = request.BzSounds;
		if (soundData.Length != bzSounds.Length)
		{
			throw new ArgumentException("Number of sounds received does not match number of sounds specified in Sound Request");
		}
		if (bzSounds.Length == 1)
		{
			ReadOnlyMemory<byte> val = soundData[0];
			CREATESOUNDEXINFO val2 = default(CREATESOUNDEXINFO);
			val2.cbsize = Marshal.SizeOf<CREATESOUNDEXINFO>();
			val2.length = (uint)val.Length;
			CREATESOUNDEXINFO val3 = val2;
			Sound val4 = default(Sound);
			FmodExtensions.createSound(RuntimeManager.CoreSystem, val, Mode, ref val3, out val4);
			(val4).set3DMinMaxDistance(request.MinDistance, request.MaxDistance);
			CustomSoundHandler.RegisterCustomSound(text, val4, "bus:/master/SFX_for_pause/PDA_pause/all/SFX/creatures");
			return;
		}
		Sound[] array = (Sound[])(object)new Sound[bzSounds.Length];
		Sound val7 = default(Sound);
		for (int i = 0; i < bzSounds.Length; i++)
		{
			ReadOnlyMemory<byte> val5 = soundData[i];
			CREATESOUNDEXINFO val2 = default(CREATESOUNDEXINFO);
			val2.cbsize = Marshal.SizeOf<CREATESOUNDEXINFO>();
			val2.length = (uint)val5.Length;
			CREATESOUNDEXINFO val6 = val2;
			FmodExtensions.createSound(RuntimeManager.CoreSystem, val5, Mode, ref val6, out val7);
			(val7).set3DMinMaxDistance(request.MinDistance, request.MaxDistance);
			array[i] = val7;
		}
		FModMultiSounds val8 = new FModMultiSounds(array, "bus:/master/SFX_for_pause/PDA_pause/all/SFX/creatures", true);
		CustomSoundHandler.RegisterCustomSound(text, (IFModSound)(object)val8);
	}
}
