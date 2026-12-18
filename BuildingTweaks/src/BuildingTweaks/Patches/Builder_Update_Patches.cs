using System;
using HarmonyLib;
using UnityEngine;

namespace BuildingTweaks.Patches;

[HarmonyPatch]
public static class Builder_Update_Patches
{
	private static bool freeze;

	public static bool UpdatePlacement = true;

	private static Vector3 PlayerOrigin;

	private static Vector3 Origin;

	private static Quaternion OriginRotation;

	public static bool Freeze
	{
		get
		{
			return freeze;
		}
		set
		{
			if (freeze != value)
			{
				Time.timeScale = value ? 0f : 1f;
			}
			freeze = value;
		}
	}

	[HarmonyPatch(typeof(Builder), "Update")]
	[HarmonyPrefix]
	public static void Prefix()
	{
		try
		{
			if (Input.GetKeyDown(KeyCode.KeypadDivide))
			{
				UpdatePlacement = !UpdatePlacement;
				PlayerOrigin = Builder.GetAimTransform().position;
				Origin = GameAccess.BuilderPlacePosition();
				OriginRotation = GameAccess.BuilderPlaceRotation();
			}

			if (UpdatePlacement)
			{
				return;
			}

			GameObject ghostModel = GameAccess.BuilderGhostModel();
			if (ghostModel == null)
			{
				return;
			}

			Vector3 direction = Origin - PlayerOrigin;
			direction = new Vector3(direction.x, 0f, direction.z).normalized;
			float step = Time.deltaTime * 10f;
			Vector3 forwardStep = direction * step;
			Vector3 downStep = Vector3.Cross(Vector3.right, direction) * step;
			Vector3 rightStep = Vector3.Cross(Vector3.up, direction) * step;

			if (Input.GetKey(KeyCode.Keypad8))
			{
				Origin += forwardStep;
				PlayerOrigin += forwardStep;
			}
			if (Input.GetKey(KeyCode.Keypad2))
			{
				Origin -= forwardStep;
				PlayerOrigin -= forwardStep;
			}
			if (Input.GetKey(KeyCode.KeypadMinus))
			{
				Origin -= downStep;
				PlayerOrigin -= downStep;
			}
			if (Input.GetKey(KeyCode.KeypadPlus))
			{
				Origin += downStep;
				PlayerOrigin += downStep;
			}
			if (Input.GetKey(KeyCode.Keypad4))
			{
				Origin -= rightStep;
				PlayerOrigin -= rightStep;
			}
			if (Input.GetKey(KeyCode.Keypad6))
			{
				Origin += rightStep;
				PlayerOrigin += rightStep;
			}

			Vector3 forward;
			Vector3 up;
			if (GameAccess.BuilderForceUpright())
			{
				forward = ghostModel.transform.forward;
				forward.y = 0f;
				forward.Normalize();
				up = Vector3.up;
			}
			else
			{
				forward = ghostModel.transform.forward;
				up = ghostModel.transform.up;
			}

			OriginRotation = Quaternion.LookRotation(forward, up);
			if (GameAccess.BuilderRotationEnabled())
			{
				OriginRotation = Quaternion.AngleAxis(Builder.additiveRotation, up) * OriginRotation;
			}

			GameAccess.BuilderPlacePosition() = Origin;
			GameAccess.BuilderPlaceRotation() = OriginRotation;
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Builder_Update_Patches.Prefix", ex);
		}
	}

	[HarmonyPatch(typeof(ConstructableBase), "UpdateGhostModel")]
	[HarmonyPrefix]
	public static bool UpdateGhostModel_Prefix(ref bool geometryChanged, ref bool __result)
	{
		try
		{
			if (UpdatePlacement)
			{
				return true;
			}

			__result = true;
			geometryChanged = false;
			return false;
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Builder_Update_Patches.UpdateGhostModel", ex);
			return true;
		}
	}

	[HarmonyPatch(typeof(Builder), "SetDefaultPlaceTransform")]
	[HarmonyPrefix]
	public static bool SetDefaultPlaceTransform_Prefix()
	{
		return UpdatePlacement;
	}

	// Upstream declared this method [HarmonyPrefix]; a non-ref __result in a prefix is always
	// default(false), so Freeze/UpdatePlacement were never reset after a successful placement.
	[HarmonyPatch(typeof(Builder), "TryPlace")]
	[HarmonyPostfix]
	public static void TryPlace_Postfix(bool __result)
	{
		try
		{
			if (!__result)
			{
				return;
			}

			if (Freeze)
			{
				Freeze = false;
			}
			if (!UpdatePlacement)
			{
				UpdatePlacement = true;
			}
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Builder_Update_Patches.TryPlace", ex);
		}
	}

	[HarmonyPatch(typeof(Builder), "End")]
	[HarmonyPrefix]
	public static void End_Prefix()
	{
		try
		{
			if (GameAccess.BuilderPrefab() != null)
			{
				Freeze = false;
				UpdatePlacement = true;
			}
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Builder_Update_Patches.End", ex);
		}
	}
}
