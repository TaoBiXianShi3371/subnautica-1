using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace BuildingTweaks.Patches;

[HarmonyPatch(typeof(Builder), "TryPlace")]
internal class Builder_TryPlace_Patch
{
	[HarmonyTranspiler]
	public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		try
		{
			CodeMatcher matcher = new CodeMatcher(instructions)
				.MatchForward(false,
					new CodeMatch(OpCodes.Ldloc_0),
					new CodeMatch(OpCodes.Ldc_I4_0),
					new CodeMatch(OpCodes.Ldc_I4_1));

			if (matcher.IsInvalid)
			{
				Main.Logger.LogError("Cannot find patch location 1 in Builder.TryPlace");
				return instructions;
			}

			matcher.Advance(1);
			matcher.Insert(new CodeInstruction(OpCodes.Call, typeof(Builder_TryPlace_Patch).GetMethod(nameof(SetBaseParent))));

			List<OpCode> opCodes = new List<OpCode> { OpCodes.Ldloc_2, OpCodes.Ldloc_3 };
			matcher.MatchForward(false,
				new CodeMatch(instruction => opCodes.Contains(instruction.opcode)),
				new CodeMatch(OpCodes.Callvirt),
				new CodeMatch(OpCodes.Dup));

			if (matcher.IsInvalid)
			{
				Main.Logger.LogError("Cannot find patch location 2 in Builder.TryPlace");
				return instructions;
			}

			matcher.Advance(1);
			matcher.Set(OpCodes.Call, typeof(Builder_TryPlace_Patch).GetMethod(nameof(SetParent)));
			return matcher.InstructionEnumeration();
		}
		catch (Exception ex)
		{
			Main.Logger.LogError("Builder.TryPlace transpiler failed: " + ex);
			return instructions;
		}
	}

	public static ConstructableBase SetBaseParent(ConstructableBase constructableBase)
	{
		try
		{
			if (constructableBase == null)
			{
				return constructableBase;
			}

			BaseGhost baseGhost = constructableBase.gameObject.GetComponentInChildren<BaseGhost>();
			GameObject placementTarget = GameAccess.BuilderPlacementTarget();
			if (Main.Config.AttachToTarget && baseGhost != null && baseGhost.TargetBase == null && placementTarget != null)
			{
				GameObject target = UWE.Utils.GetEntityRoot(placementTarget);
				if (target == null)
				{
					target = placementTarget;
				}

				LargeWorldEntity largeWorldEntity;
				if (target.TryGetComponent(out largeWorldEntity))
				{
					largeWorldEntity.cellLevel = LargeWorldEntity.CellLevel.Global;
					GameAccess.LargeWorldInitialCellLevel(largeWorldEntity) = LargeWorldEntity.CellLevel.Global;
					if (LargeWorldStreamer.main != null && LargeWorldStreamer.main.cellManager != null)
					{
						LargeWorldStreamer.main.cellManager.RegisterEntity(largeWorldEntity);
					}
				}

				Collider builtCollider;
				if (constructableBase.gameObject.TryGetComponent(out builtCollider))
				{
					Collider[] colliders = target.GetComponentsInChildren<Collider>();
					if (colliders != null)
					{
						for (int i = 0; i < colliders.Length; i++)
						{
							Physics.IgnoreCollision(colliders[i], builtCollider);
						}
					}
				}

				constructableBase.transform.SetParent(target.transform);
			}
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Builder_TryPlace_Patch.SetBaseParent", ex);
		}

		return constructableBase;
	}

	public static Transform SetParent(GameObject builtObject)
	{
		try
		{
			if (builtObject == null)
			{
				return null;
			}

			LargeWorldEntity largeWorldEntity = builtObject.GetComponent<LargeWorldEntity>();
			if (largeWorldEntity == null)
			{
				largeWorldEntity = builtObject.AddComponent<LargeWorldEntity>();
				largeWorldEntity.cellLevel = LargeWorldEntity.CellLevel.Medium;
			}
			else if (builtObject.name.Contains("Transmitter"))
			{
				largeWorldEntity.cellLevel = LargeWorldEntity.CellLevel.Global;
				GameAccess.LargeWorldInitialCellLevel(largeWorldEntity) = LargeWorldEntity.CellLevel.Global;
			}

			GameObject placementTarget = GameAccess.BuilderPlacementTarget();
			GameObject ghostModel = GameAccess.BuilderGhostModel();
			if (Main.Config.AttachToTarget && Builder_Update_Patches.Freeze && ghostModel != null && ghostModel.transform.parent == null)
			{
				Transform aimTransform = Builder.GetAimTransform();
				RaycastHit hit;
				if (Physics.Raycast(aimTransform.position, aimTransform.forward, out hit, GameAccess.BuilderPlaceMaxDistance(), GameAccess.BuilderPlaceLayerMask().value, QueryTriggerInteraction.Ignore))
				{
					placementTarget = hit.collider.gameObject;
					GameAccess.BuilderPlacementTarget() = placementTarget;
				}
			}

			if (Main.Config.AttachToTarget || (placementTarget != null && builtObject.GetComponent<ConstructableBase>() == null))
			{
				GameObject targetRoot = null;
				if (placementTarget != null)
				{
					targetRoot = UWE.Utils.GetEntityRoot(placementTarget);
					if (targetRoot == null)
					{
						targetRoot = placementTarget;
					}
				}

				GameObject finalTarget = GetFinalTarget(targetRoot);
				if (finalTarget != null)
				{
					Collider[] builtColliders = builtObject.GetComponentsInChildren<Collider>(true);
					Collider[] targetColliders = finalTarget.GetComponentsInChildren<Collider>(true);
					if (builtColliders != null && targetColliders != null)
					{
						for (int i = 0; i < builtColliders.Length; i++)
						{
							for (int j = 0; j < targetColliders.Length; j++)
							{
								Physics.IgnoreCollision(targetColliders[j], builtColliders[i]);
							}
						}
					}

					if (builtObject.name.Contains("Transmitter") && placementTarget.GetComponentInParent<Base>() == null)
					{
						LargeWorldEntity targetEntity;
						if (finalTarget.TryGetComponent(out targetEntity))
						{
							targetEntity.cellLevel = LargeWorldEntity.CellLevel.Global;
							GameAccess.LargeWorldInitialCellLevel(targetEntity) = LargeWorldEntity.CellLevel.Global;
							if (LargeWorldStreamer.main != null && LargeWorldStreamer.main.cellManager != null)
							{
								LargeWorldStreamer.main.cellManager.RegisterEntity(targetEntity);
							}
						}
					}

					builtObject.transform.SetParent(finalTarget.transform);
				}

				Main.Config.AttachToTarget = false;
			}
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Builder_TryPlace_Patch.SetParent", ex);
		}

		return builtObject.transform;
	}

	private static GameObject GetFinalTarget(GameObject placementTarget)
	{
		if (placementTarget == null)
		{
			return null;
		}

		Pickupable pickupable = placementTarget.GetComponentInParent<Pickupable>();
		if (pickupable != null)
		{
			return pickupable.gameObject;
		}

		Creature creature = placementTarget.GetComponentInParent<Creature>();
		if (creature != null)
		{
			return creature.gameObject;
		}

		SubRoot subRoot = placementTarget.GetComponentInParent<SubRoot>();
		if (subRoot != null)
		{
			return subRoot.modulesRoot != null ? subRoot.modulesRoot.gameObject : null;
		}

		Vehicle vehicle = placementTarget.GetComponentInParent<Vehicle>();
		if (vehicle != null)
		{
			return vehicle.modulesRoot != null ? vehicle.modulesRoot.gameObject : null;
		}

		EscapePod escapePod = placementTarget.GetComponentInParent<EscapePod>();
		if (escapePod != null)
		{
			return escapePod.gameObject;
		}

		return null;
	}
}
