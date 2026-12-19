using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace ForcefieldHatches;

[HarmonyPatch(typeof(BaseDeconstructable), "DeconstructionAllowed")]
internal static class DeconstructionAllowedPatch
{
	private static void Prefix(out List<Collider> __state)
	{
		__state = new List<Collider>();
		List<Collider> list = new List<Collider>();
		ForcefieldHatch.CollectAddedColliders(list);
		foreach (Collider item in list)
		{
			if (item != null && item.enabled)
			{
				item.enabled = false;
				__state.Add(item);
			}
		}
	}

	private static Exception Finalizer(Exception __exception, List<Collider> __state)
	{
		if (__state != null)
		{
			foreach (Collider item in __state)
			{
				if (item != null)
				{
					item.enabled = true;
				}
			}
		}
		return __exception;
	}
}
