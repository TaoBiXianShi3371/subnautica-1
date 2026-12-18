using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace BuildingTweaks.Patches;

[HarmonyPatch]
internal class BaseGhost_Finish_Patch
{
	private static GameObject gameObject;

	private static GameObject parentObject;

	[HarmonyPatch(typeof(BaseGhost), "Finish")]
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		try
		{
			CodeMatcher matcher = new CodeMatcher(instructions)
				.MatchForward(true,
					new CodeMatch(OpCodes.Callvirt),
					new CodeMatch(OpCodes.Call),
					new CodeMatch(OpCodes.Stloc_1));

			if (!matcher.IsValid)
			{
				Main.Logger.LogError("Cannot find patch location in BaseGhost.Finish");
				return instructions;
			}

			matcher.Insert(
				new CodeInstruction(OpCodes.Ldarg_0),
				new CodeInstruction(OpCodes.Call, typeof(BaseGhost_Finish_Patch).GetMethod(nameof(CacheObject))));
			return matcher.InstructionEnumeration();
		}
		catch (Exception ex)
		{
			Main.Logger.LogError("BaseGhost.Finish transpiler failed: " + ex);
			return instructions;
		}
	}

	public static GameObject CacheObject(GameObject builtObject, BaseGhost baseGhost)
	{
		ConstructableBase componentInParent = baseGhost.GetComponentInParent<ConstructableBase>();
		Transform parent = componentInParent != null ? componentInParent.transform.parent : null;
		parentObject = parent != null ? parent.gameObject : null;
		gameObject = builtObject;
		return builtObject;
	}

	[HarmonyPatch(typeof(BaseGhost), "Finish")]
	[HarmonyPostfix]
	public static void Postfix()
	{
		try
		{
			if (gameObject != null && parentObject != null)
			{
				gameObject.transform.SetParent(parentObject.transform);
			}
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("BaseGhost_Finish_Patch.Postfix", ex);
		}
		finally
		{
			gameObject = null;
			parentObject = null;
		}
	}
}
