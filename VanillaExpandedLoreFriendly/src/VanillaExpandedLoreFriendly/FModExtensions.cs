using FMOD;
using FMOD.Studio;
using Nautilus.Handlers;
using UnityEngine;
using Object = UnityEngine.Object;

namespace VanillaExpandedLoreFriendly;

public static class FModExtensions
{
	public static void SetVolume(this FMOD_CustomEmitter emitter, float amount)
	{
		Channel val = default(Channel);
		EventInstance evt = emitter.GetEventInstance();
		if (evt.isValid())
		{
			evt.setVolume(amount);
		}
		else if (CustomSoundHandler.TryGetCustomSoundChannel(emitter.GetInstanceID(), out val))
		{
			val.setVolume(amount);
		}
	}
}
