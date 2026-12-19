using UnityEngine;

namespace BelowZeroCreatures.MonoBehaviours;

public static class BzCreatureVoiceExtensions
{
	public static BzCreatureVoice WithCallAnimationVariants(this BzCreatureVoice voice, int maxCallVariant, int minCallVariant = 1)
	{
		voice.minCallVariant = minCallVariant;
		voice.maxCallVariant = maxCallVariant;
		return voice;
	}

	public static BzCreatureVoice WithCallAnimationMatchingSoundIndex(this BzCreatureVoice voice)
	{
		voice.callVariantMatchesSoundIndex = true;
		voice.minCallVariant = 1;
		return voice;
	}

	public static BzCreatureVoice WithChildEmitterTransform(this BzCreatureVoice voice, Transform emitterTransform)
	{
		voice.emitterTransform = emitterTransform;
		return voice;
	}

	public static void CompleteAndApply(this BzCreatureVoice voice)
	{
		FMOD_CustomEmitter val = ((Component)voice.emitterTransform).gameObject.AddComponent<FMOD_CustomEmitter>();
		val.followParent = true;
		val.playOnAwake = false;
		voice.emitter = val;
	}
}
