using System.Reflection;
using BepInEx.Logging;
using UnityEngine;

namespace ComponentPortFramework;

public static class CreatureFixUtils
{
	// Fields that were publicized in the author's build of Assembly-CSharp; the real game
	// assembly keeps them private, so write them through cached reflection handles.
	private static readonly FieldInfo TraitsAnimatorField =
		typeof(Creature).GetField("traitsAnimator", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo AggressiveCreatureField =
		typeof(AggressiveWhenSeeTarget).GetField("creature", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly FieldInfo WaterParkDataField =
		typeof(WaterParkCreature).GetField("data", BindingFlags.Instance | BindingFlags.NonPublic);

	public static void FixCreatureComponentIssues(Component component, ILogger logger)
	{
		Creature val = component as Creature;
		if (val != null)
		{
			LiveMixin liveMixin = (val.liveMixin = val.GetComponent<LiveMixin>());
			if (TraitsAnimatorField != null)
			{
				TraitsAnimatorField.SetValue(val, null);
				TraitsAnimatorField.SetValue(val, val.GetComponentInChildren<Animator>());
			}
			DeadAnimationOnEnable[] componentsInChildren = val.GetComponentsInChildren<DeadAnimationOnEnable>(true);
			foreach (DeadAnimationOnEnable val2 in componentsInChildren)
			{
				val2.liveMixin = liveMixin;
			}
		}
		AnimateByVelocity val3 = component as AnimateByVelocity;
		if (val3 != null)
		{
			val3.animator = val3.GetComponentInChildren<Animator>();
		}
		WorldForces val4 = component as WorldForces;
		if (val4 != null)
		{
			val4.handleGravity = true;
		}
		MeleeAttack val5 = component as MeleeAttack;
		if (val5 != null)
		{
			OnTouch[] componentsInChildren2 = val5.gameObject.GetComponentsInChildren<OnTouch>(true);
			if (componentsInChildren2 != null)
			{
				OnTouch[] array = componentsInChildren2;
				OnTouchFixer onTouchFixer = default(OnTouchFixer);
				foreach (OnTouch val6 in array)
				{
					if (val6.gameObject.TryGetComponent<OnTouchFixer>(out onTouchFixer))
					{
						logger.Log((LogLevel)4, "Trying to add multiple MeleeAttack callbacks to a single OnTouch component");
					}
					else
					{
						onTouchFixer = val6.gameObject.AddComponent<OnTouchFixer>();
					}
					onTouchFixer.onTouch = val6;
					onTouchFixer.melee = val5;
				}
			}
		}
		if (component is LazyDropToolFix lazyDropToolFix)
		{
			lazyDropToolFix.drawSound = null;
			lazyDropToolFix.drawSoundUnderwater = null;
			lazyDropToolFix.hitBleederSound = null;
			lazyDropToolFix.holsterSoundAboveWater = null;
			lazyDropToolFix.holsterSoundUnderwater = null;
			lazyDropToolFix.reloadSound = null;
		}
		AggressiveWhenSeeTarget val7 = component as AggressiveWhenSeeTarget;
		if (val7 != null && AggressiveCreatureField != null)
		{
			AggressiveCreatureField.SetValue(val7, val7.GetComponent<Creature>());
		}
		if (component is AggressiveWhenSeePlayer val8 && AggressiveCreatureField != null)
		{
			AggressiveCreatureField.SetValue(val8, val8.GetComponent<Creature>());
		}
		WaterParkCreature val9 = component as WaterParkCreature;
		if (val9 != null && WaterParkDataField != null)
		{
			WaterParkDataField.SetValue(val9, null);
		}
		NibbleMeat val10 = component as NibbleMeat;
		if (val10 != null)
		{
			val10.NibbleMeatFX = null;
		}
	}
}
