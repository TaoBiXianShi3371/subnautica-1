using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using UnityEngine;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(0.1f, 4.5f, new string[] { "sfx_creature_jellyfish_presence_01" })]
public class JellyfishModifier : BzCreatureModifier
{
	private const string Presence = "sfx_creature_jellyfish_presence_01";

	public override string[] ClassIds => new string[2] { "JellyFish", "JellyFish_small" };

	protected override void ModifyPrefab(GameObject prefab)
	{
		FMOD_CustomLoopingEmitter val = prefab.AddComponent<FMOD_CustomLoopingEmitter>();
		((FMOD_CustomEmitter)val).SetAsset(BzCreaturesAudio.GetBzCreatureFmodAsset("sfx_creature_jellyfish_presence_01"));
		((FMOD_CustomEmitter)val).followParent = true;
		((FMOD_CustomEmitter)val).playOnAwake = true;
	}
}
