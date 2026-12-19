using ComponentPortFramework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BelowZeroCreatures.CreatureModifiers.System;

public abstract class BzCreatureModifier
{
	public abstract string[] ClassIds { get; }

	protected virtual string HoldAnimationParam => "peeper";

	protected abstract void ModifyPrefab(GameObject prefab);

	public void ApplyModifications(GameObject prefab)
	{
		LazyDropToolFix component = prefab.GetComponent<LazyDropToolFix>();
		if ((Object)(object)component != (Object)null)
		{
			component.customAnimToolName = HoldAnimationParam;
		}
		ModifyPrefab(prefab);
	}

	protected void AddMeleeAttackSound(GameObject prefab, FMODAsset asset, float interval, Transform bone = null)
	{
		Transform val = prefab.transform;
		if (bone != null)
		{
			val = bone;
		}
		FMOD_StudioEventEmitter val2 = ((Component)val).gameObject.AddComponent<FMOD_StudioEventEmitter>();
		val2.path = asset.path;
		val2.minInterval = interval;
		prefab.GetComponent<MeleeAttack>().attackSound = val2;
	}
}
