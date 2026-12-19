using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace ShadowStalkerLeviathanMod;

[HarmonyPatch(typeof(LiveMixin), "TakeDamage")]
public static class LiveMixin_TakeDamage_ScaledSuitThorns_Patch
{
	private static bool isReflectingThorns = false;

	private static readonly Dictionary<int, float> lastThornsProcByAttacker = new Dictionary<int, float>();

	private const float AttackerDebounceSeconds = 0.2f;

	private static readonly FieldInfo MeleeTimeLastBiteField = AccessTools.Field(typeof(MeleeAttack), "timeLastBite");

	private static readonly Collider[] attackerOverlapBuffer = new Collider[64];

	[HarmonyPostfix]
	public static void Postfix(LiveMixin __instance, float originalDamage, Vector3 position, DamageType type, GameObject dealer)
	{
		if (isReflectingThorns || originalDamage <= 0f || (Object)(object)Player.main == (Object)null || (Object)(object)__instance == (Object)null || (Object)(object)__instance != (Object)(object)Player.main.liveMixin || !ScaledDiveSuitPrefab.IsWearingScaledDiveSuit(Player.main) || ((Object)(object)dealer == (Object)null && (int)type != 0 && (int)type != 4 && (int)type != 3 && (int)type != 8 && (int)type != 6 && (int)type != 5))
		{
			return;
		}
		LiveMixin val = ResolvePredatorAttacker(dealer, type, ((Component)Player.main).transform.position);
		if ((Object)(object)val == (Object)null || !val.IsAlive())
		{
			return;
		}
		int instanceID = ((Object)val).GetInstanceID();
		if (lastThornsProcByAttacker.TryGetValue(instanceID, out var value) && Time.time < value + 0.2f)
		{
			return;
		}
		lastThornsProcByAttacker[instanceID] = Time.time;
		if (lastThornsProcByAttacker.Count > 64)
		{
			lastThornsProcByAttacker.Clear();
			lastThornsProcByAttacker[instanceID] = Time.time;
		}
		isReflectingThorns = true;
		try
		{
			Vector3 val2 = ((position != Vector3.zero) ? position : ((Component)val).transform.position);
			val.TakeDamage(20f, val2, (DamageType)0, ((Component)Player.main).gameObject);
		}
		finally
		{
			isReflectingThorns = false;
		}
	}

	private static bool DidMeleeJustBite(MeleeAttack melee)
	{
		if ((Object)(object)melee == (Object)null || MeleeTimeLastBiteField == null)
		{
			return false;
		}
		object value = MeleeTimeLastBiteField.GetValue(melee);
		if (value is float)
		{
			return Time.time - (float)value <= 0.55f;
		}
		return false;
	}

	private static LiveMixin ResolvePredatorAttacker(GameObject dealer, DamageType type, Vector3 playerPos)
	{
		if ((Object)(object)dealer != (Object)null)
		{
			LiveMixin val = dealer.GetComponent<LiveMixin>() ?? dealer.GetComponentInParent<LiveMixin>() ?? dealer.GetComponentInChildren<LiveMixin>();
			if (IsValidPredatorTarget(val))
			{
				return val;
			}
		}
		LiveMixin val2 = null;
		float num = float.MaxValue;
		for (int i = 0; i < ShadowStalkerAI.allCreatures.Count; i++)
		{
			ShadowStalkerAI shadowStalkerAI = ShadowStalkerAI.allCreatures[i];
			if (!((Object)(object)shadowStalkerAI == (Object)null) && !((Object)(object)((Creature)shadowStalkerAI).liveMixin == (Object)null) && ((Creature)shadowStalkerAI).liveMixin.IsAlive())
			{
				ShadowStalkerMeleeAttack component = ((Component)shadowStalkerAI).GetComponent<ShadowStalkerMeleeAttack>();
				ShadowStalkerVehicleGrabber component2 = ((Component)shadowStalkerAI).GetComponent<ShadowStalkerVehicleGrabber>();
				bool flag = ((Object)(object)component != (Object)null && Time.time - component.LastAttackTime <= 0.55f) || ((Object)(object)component2 != (Object)null && component2.IsHoldingPlayer);
				float num2 = (shadowStalkerAI.isVoidTitan ? 48f : 26f);
				float num3 = Vector3.Distance(((Component)shadowStalkerAI).transform.position, playerPos);
				if (num3 <= num2 && flag && num3 < num)
				{
					val2 = ((Creature)shadowStalkerAI).liveMixin;
					num = num3;
				}
			}
		}
		if ((Object)(object)val2 != (Object)null)
		{
			return val2;
		}
		if ((int)type != 0 && (int)type != 4 && (int)type != 3 && (int)type != 8)
		{
			return null;
		}
		int num6 = Physics.OverlapSphereNonAlloc(playerPos, 14f, attackerOverlapBuffer, -1, (QueryTriggerInteraction)2);
		for (int i = 0; i < num6; i++)
		{
			ConsiderPredatorCollider(attackerOverlapBuffer[i], playerPos, ref val2, ref num);
		}
		if (num6 >= attackerOverlapBuffer.Length)
		{
			Collider[] array = Physics.OverlapSphere(playerPos, 14f, -1, (QueryTriggerInteraction)2);
			for (int j = 0; j < array.Length; j++)
			{
				ConsiderPredatorCollider(array[j], playerPos, ref val2, ref num);
			}
		}
		return val2;
	}

	private static void ConsiderPredatorCollider(Collider col, Vector3 playerPos, ref LiveMixin best, ref float bestScore)
	{
		if ((Object)(object)col == (Object)null)
		{
			return;
		}
		LiveMixin componentInParent = ((Component)col).GetComponentInParent<LiveMixin>();
		if (!IsValidPredatorTarget(componentInParent))
		{
			return;
		}
		bool flag2 = DidMeleeJustBite(((Component)componentInParent).GetComponentInChildren<MeleeAttack>() ?? ((Component)componentInParent).GetComponentInParent<MeleeAttack>());
		bool flag3 = (Object)(object)((Component)componentInParent).GetComponent<Bleeder>() != (Object)null || (Object)(object)((Component)componentInParent).GetComponent<LavaLarva>() != (Object)null;
		float num4 = Vector3.Distance(col.ClosestPoint(playerPos), playerPos);
		float num5 = num4 - (flag2 ? 100f : 0f) - (flag3 ? 60f : 0f);
		if ((flag2 || flag3 || num4 <= 5.5f) && num5 < bestScore)
		{
			bestScore = num5;
			best = componentInParent;
		}
	}

	private static bool IsValidPredatorTarget(LiveMixin live)
	{
		if ((Object)(object)live == (Object)null || (Object)(object)((Component)live).gameObject == (Object)null)
		{
			return false;
		}
		GameObject gameObject = ((Component)live).gameObject;
		if ((Object)(object)Player.main != (Object)null && ((Object)(object)gameObject == (Object)(object)((Component)Player.main).gameObject || (Object)(object)gameObject.transform.root == (Object)(object)((Component)Player.main).transform.root))
		{
			return false;
		}
		if ((Object)(object)gameObject.GetComponentInParent<Player>() != (Object)null)
		{
			return false;
		}
		if ((Object)(object)gameObject.GetComponentInParent<Vehicle>() != (Object)null || (Object)(object)gameObject.GetComponentInParent<SubRoot>() != (Object)null)
		{
			return false;
		}
		if ((Object)(object)gameObject.GetComponentInParent<Base>() != (Object)null || (Object)(object)gameObject.GetComponentInParent<Constructable>() != (Object)null)
		{
			return false;
		}
		if ((Object)(object)gameObject.GetComponentInParent<ShadowStalkerAI>() != (Object)null)
		{
			return true;
		}
		if ((Object)(object)gameObject.GetComponentInParent<Creature>() != (Object)null || (Object)(object)gameObject.GetComponentInChildren<Creature>() != (Object)null)
		{
			return true;
		}
		if ((Object)(object)gameObject.GetComponentInParent<MeleeAttack>() != (Object)null || (Object)(object)gameObject.GetComponentInChildren<MeleeAttack>() != (Object)null)
		{
			return true;
		}
		if ((Object)(object)gameObject.GetComponentInParent<Bleeder>() != (Object)null || (Object)(object)gameObject.GetComponentInParent<LavaLarva>() != (Object)null)
		{
			return true;
		}
		if ((Object)(object)gameObject.GetComponentInParent<Warper>() != (Object)null)
		{
			return true;
		}
		return false;
	}
}
