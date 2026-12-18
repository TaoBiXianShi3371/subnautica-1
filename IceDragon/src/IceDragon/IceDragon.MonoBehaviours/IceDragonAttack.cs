using ECCLibrary.Mono;
using IceDragon.Registration;
using UnityEngine;

namespace IceDragon.MonoBehaviours;

public class IceDragonAttack : AttackLastTarget
{
	public CreatureVoice voice;

	public bool isBaby;

	public override void StartPerform(Creature creature, float time)
	{
		((AttackLastTarget)this).StartPerform(creature, time);
		if (!isBaby && Time.time > voice.TimeLastPlayed + 6f)
		{
			voice.emitter.SetAsset(ModAudio.Snarl);
			voice.emitter.Play();
			voice.BlockIdleSoundsForTime(10f);
		}
	}
}
