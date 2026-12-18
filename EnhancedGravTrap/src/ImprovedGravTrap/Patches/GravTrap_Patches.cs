using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using ImprovedGravTrap.Monobehaviours;
using UnityEngine;

namespace ImprovedGravTrap.Patches;

[HarmonyPatch(typeof(Gravsphere))]
internal static class GravTrap_Patches
{
	[HarmonyPatch("OnTriggerEnter")]
	[HarmonyTranspiler]
	private static IEnumerable<CodeInstruction> OnTriggerEnter_Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		CodeMatch match = new CodeMatch((CodeInstruction i) => i.opcode == OpCodes.Ldc_I4_S);
		CodeMatcher matcher = new CodeMatcher(instructions).MatchForward(false, match);
		if (matcher.IsInvalid)
		{
			return matcher.InstructionEnumeration();
		}
		return matcher.Advance(-3)
			.SetOpcodeAndAdvance(OpCodes.Nop)
			.SetOpcodeAndAdvance(OpCodes.Nop)
			.SetOpcodeAndAdvance(OpCodes.Nop)
			.SetOpcodeAndAdvance(OpCodes.Nop)
			.SetOpcodeAndAdvance(OpCodes.Nop)
			.InstructionEnumeration();
	}

	[HarmonyPatch("ApplyGravitation")]
	[HarmonyTranspiler]
	private static IEnumerable<CodeInstruction> ApplyGravitation_Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		CodeMatch attractableListMatch = new CodeMatch((CodeInstruction i) => i.opcode == OpCodes.Ldfld && ((FieldInfo)i.operand).Name == "attractableList");
		CodeMatch callvirtMatch = new CodeMatch((CodeInstruction i) => i.opcode == OpCodes.Callvirt);
		CodeMatch fifteenMatch = new CodeMatch((CodeInstruction i) => i.opcode == OpCodes.Ldc_R4 && (float)i.operand == 15f);
		CodeMatcher matcher = new CodeMatcher(instructions);

		matcher.MatchForward(false, fifteenMatch);
		if (matcher.IsInvalid)
		{
			return matcher.InstructionEnumeration();
		}
		matcher.SetInstructionAndAdvance(new CodeInstruction(OpCodes.Ldarg_0))
			.Insert(Transpilers.EmitDelegate<Func<Gravsphere, float>>(GetMaxForce));

		matcher.MatchForward(false, fifteenMatch);
		if (matcher.IsInvalid)
		{
			return matcher.InstructionEnumeration();
		}
		matcher.SetInstructionAndAdvance(new CodeInstruction(OpCodes.Ldarg_0))
			.Insert(Transpilers.EmitDelegate<Func<Gravsphere, float>>(GetMaxMassStable));

		matcher.MatchForward(false, attractableListMatch, callvirtMatch);
		if (matcher.IsInvalid)
		{
			return matcher.InstructionEnumeration();
		}
		matcher.Advance(1)
			.InsertAndAdvance(new CodeInstruction(OpCodes.Ldarg_0))
			.SetInstruction(Transpilers.EmitDelegate<Func<List<Rigidbody>, Gravsphere, int>>(GetAllowedIterations));
		return matcher.InstructionEnumeration();
	}

	public static int GetAllowedIterations(List<Rigidbody> rbs, Gravsphere gravsphere)
	{
		int num = 12;
		if (gravsphere.GetComponent<EnhancedGravSphere>() != null)
		{
			num = Main_Plugin.EnhancedMaxObjects.Value;
		}
		return Mathf.Min(rbs.Count, num);
	}

	private static float GetMaxForce(Gravsphere sphere)
	{
		if (sphere.TryGetComponent(out EnhancedGravSphere _))
		{
			return Main_Plugin.EnhancedMaxForce.Value;
		}
		return 15f;
	}

	private static float GetMaxMassStable(Gravsphere sphere)
	{
		if (sphere.TryGetComponent(out EnhancedGravSphere _))
		{
			return Main_Plugin.EnhancedMaxMassStable.Value;
		}
		return 15f;
	}

	private static int GetMaxObjects(Gravsphere sphere)
	{
		if (sphere.TryGetComponent(out EnhancedGravSphere _))
		{
			return Main_Plugin.EnhancedMaxObjects.Value;
		}
		return 12;
	}

	[HarmonyPatch(typeof(QuickSlots), "SetAnimationState")]
	[HarmonyPrefix]
	private static bool Animation_Patch(QuickSlots __instance, string toolName)
	{
		if (toolName != ImprovedTrap_Craftable.techType.ToString().ToLower())
		{
			return true;
		}
		GameAccess.SetAnimationState(__instance, "gravsphere");
		return false;
	}

	[HarmonyPatch("OnTriggerEnter")]
	[HarmonyPostfix]
	private static void TriggerEnterPostfix(Gravsphere __instance, Collider collider)
	{
		if (!__instance.TryGetComponent(out EnhancedGravSphere enhancedGravSphere))
		{
			return;
		}
		Rigidbody componentInHierarchy = UWE.Utils.GetComponentInHierarchy<Rigidbody>(collider.gameObject);
		if (componentInHierarchy)
		{
			GravTrapObjectsType component = __instance.GetComponent<GravTrapObjectsType>();
			if (component != null && component.IsValidTarget(collider.gameObject) && !componentInHierarchy.isKinematic)
			{
				enhancedGravSphere.bufferedAttractables.Add(componentInHierarchy);
			}
		}
	}
}
