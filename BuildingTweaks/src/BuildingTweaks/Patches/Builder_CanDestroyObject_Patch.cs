using System;
using HarmonyLib;
using UnityEngine;

namespace BuildingTweaks.Patches;

[HarmonyPatch(typeof(Builder), "CanDestroyObject")]
public static class Builder_CanDestroyObject_Patch
{
	private static readonly string[] Blacklist = { "override", "aurora", "crashedship", "starship" };

	[HarmonyPostfix]
	public static void Postfix(GameObject go, ref bool __result)
	{
		try
		{
			if (!__result || go == null)
			{
				return;
			}

			if (go.GetComponentInParent<Creature>() != null
				|| go.GetComponentInParent<BaseGhost>() != null
				|| go.GetComponentInParent<Constructable>() != null
				|| go.GetComponentInParent<EscapePod>() != null)
			{
				__result = false;
				return;
			}

			GameObject target = UWE.Utils.GetEntityRoot(go);
			if (target == null)
			{
				target = go;
			}
			if (target == null)
			{
				return;
			}

			string targetName = target.name;
			for (int i = 0; i < Blacklist.Length; i++)
			{
				if (targetName.IndexOf(Blacklist[i], StringComparison.OrdinalIgnoreCase) >= 0)
				{
					__result = false;
					return;
				}
			}
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Builder_CanDestroyObject_Patch", ex);
		}
	}
}
