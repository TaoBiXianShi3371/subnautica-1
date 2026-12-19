using System;
using System.Collections.Generic;
using UnityEngine;

namespace ArmorSuit.Mono;

internal class ArmorSuitDefense
{
	private readonly Dictionary<DamageType, DamageModifier> DamageModifiers = new Dictionary<DamageType, DamageModifier>();

	internal void SetUpDamageModifiers()
	{
		foreach (DamageType value in Enum.GetValues(typeof(DamageType)))
		{
			AddDamageModifier(value);
		}
	}

	private void AddDamageModifier(DamageType type)
	{
		DamageModifier modifier = Player.main.gameObject.AddComponent<DamageModifier>();
		modifier.damageType = type;
		modifier.multiplier = 1f;
		DamageModifiers.Add(type, modifier);
	}

	internal void EditDamageModifiers(ArmorSuitMono.DefenseInfo defenseInfo, float multiplier)
	{
		foreach (KeyValuePair<DamageType, DamageModifier> damageModifier in DamageModifiers)
		{
			if (defenseInfo.DamageTypes != null && defenseInfo.DamageTypes.Contains(damageModifier.Key))
			{
				damageModifier.Value.multiplier = multiplier;
			}
			else
			{
				damageModifier.Value.multiplier = 1f;
			}
		}
	}
}
