using System;
using HarmonyLib;
using UnityEngine;

namespace StimulantMod;

[HarmonyPatch(typeof(Survival), "Use")]
internal static class SurvivalUsePatch
{
	[HarmonyPrefix]
	private static bool Prefix(GameObject useObj, ref bool __result)
	{
		try
		{
			if (useObj == null)
			{
				return true;
			}

			TechType techType = CraftData.GetTechType(useObj);
			if (techType == TechType.None)
			{
				Pickupable component = useObj.GetComponent<Pickupable>();
				if (component != null)
				{
					techType = component.GetTechType();
				}
			}

			if (techType != StimulantPlugin.StimulantTech)
			{
				return true;
			}

			__result = StimulantPlugin.TryUseStimulant();
			return false;
		}
		catch (Exception)
		{
			// On any failure let the vanilla item handling run instead.
			return true;
		}
	}
}
