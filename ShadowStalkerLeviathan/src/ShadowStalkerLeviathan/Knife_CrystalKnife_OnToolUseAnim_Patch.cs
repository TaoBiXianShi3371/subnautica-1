using HarmonyLib;
using UWE;
using UnityEngine;

namespace ShadowStalkerLeviathanMod;

[HarmonyPatch(typeof(Knife), "OnToolUseAnim")]
public static class Knife_CrystalKnife_OnToolUseAnim_Patch
{
	public struct CrystalHitState
	{
		public bool isCrystalKnife;

		public LiveMixin liveMixin;

		public Transform anchorTransform;

		public Vector3 hitPos;

		public Vector3 hitNormal;

		public bool wasAliveBeforeHit;
	}

	[HarmonyPrefix]
	public static void Prefix(Knife __instance, out CrystalHitState __state)
	{
		__state = default(CrystalHitState);
		if (!CrystalKnifePrefab.IsCrystalKnife((PlayerTool)(object)__instance))
		{
			return;
		}
		__state.isCrystalKnife = true;
		__instance.damage = 50f;
		if ((Object)(object)Player.main == (Object)null)
		{
			return;
		}
		GameObject val = null;
		Vector3 val2 = Vector3.zero;
		UWE.Utils.TraceFPSTargetPosition(((Component)Player.main).gameObject, __instance.attackDist, ref val, ref val2, true);
		if ((Object)(object)val == (Object)null)
		{
			InteractionVolumeUser component = ((Component)Player.main).gameObject.GetComponent<InteractionVolumeUser>();
			if ((Object)(object)component != (Object)null)
			{
				InteractionVolume mostRecent = component.GetMostRecent();
				if ((Object)(object)mostRecent != (Object)null)
				{
					val = ((Component)mostRecent).gameObject;
					val2 = val.transform.position;
				}
			}
		}
		if ((Object)(object)val == (Object)null)
		{
			return;
		}
		LiveMixin val3 = SystemExtensions.FindAncestor<LiveMixin>(val);
		if ((Object)(object)val3 == (Object)null)
		{
			val3 = val.GetComponentInParent<LiveMixin>();
		}
		if ((Object)(object)val3 == (Object)null || !val3.IsAlive() || !CrystalBurnWoundTracker.IsCreatureTarget(val3))
		{
			return;
		}
		Vector3 hitNormal = Vector3.up;
		Transform transform = val.transform;
		if ((Object)(object)MainCamera.camera != (Object)null)
		{
			Vector3 position = ((Component)MainCamera.camera).transform.position;
			Vector3 val4 = val2 - position;
			float magnitude = (val4).magnitude;
			if (magnitude > 0.05f)
			{
				Vector3 val5 = val4 / magnitude;
				hitNormal = -val5;
				RaycastHit[] array = Physics.RaycastAll(position, val5, magnitude + 0.6f, -1, (QueryTriggerInteraction)2);
				float num = float.MaxValue;
				float num2 = float.MaxValue;
				bool flag = false;
				for (int i = 0; i < array.Length; i++)
				{
					Collider collider = (array[i]).collider;
					if ((Object)(object)collider == (Object)null || (Object)(object)((Component)collider).transform.root == (Object)(object)((Component)Player.main).transform.root || (Object)(object)((Component)collider).GetComponentInParent<LiveMixin>() != (Object)(object)val3)
					{
						continue;
					}
					if (!collider.isTrigger)
					{
						if ((array[i]).distance < num)
						{
							num = (array[i]).distance;
							val2 = (array[i]).point;
							hitNormal = (array[i]).normal;
							transform = ((Component)collider).transform;
							flag = true;
						}
					}
					else if (!flag && (array[i]).distance < num2)
					{
						num2 = (array[i]).distance;
						val2 = (array[i]).point;
						hitNormal = (array[i]).normal;
						transform = ((Component)collider).transform;
					}
				}
			}
		}
		__state.liveMixin = val3;
		__state.anchorTransform = transform;
		__state.hitPos = val2;
		__state.hitNormal = hitNormal;
		__state.wasAliveBeforeHit = true;
	}

	[HarmonyPostfix]
	public static void Postfix(CrystalHitState __state)
	{
		if (__state.isCrystalKnife && __state.wasAliveBeforeHit && !((Object)(object)__state.liveMixin == (Object)null))
		{
			CrystalBurnWoundTracker.ApplyCrystalBurnHit(__state.liveMixin, __state.anchorTransform, __state.hitPos, __state.hitNormal);
		}
	}
}
