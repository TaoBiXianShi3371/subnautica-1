using UnityEngine;

namespace ForcefieldHatches;

internal static class FittedPassage
{
	private const float Clearance = 0.04f;

	private static int PlayerMask => ~((1 << LayerID.Player) | (1 << LayerID.OnlyVehicle));

	public static float ExitDepth => Mathf.Clamp(Plugin.WalkOutTrigger.Value, 0f, 0.8f);

	public static float EntryDepth(PlayerController controller)
	{
		float num = Mathf.Max(controller.controllerRadius + Plugin.CustomInnerOffset.Value + 0.04f, Mathf.Clamp(Plugin.EnterDepth.Value, 0f, 1.5f));
		if (!Plugin.WalkOut.Value)
		{
			return num;
		}
		return Mathf.Max(num, ExitDepth + 0.12f);
	}

	public static bool WalkingOut(PlayerController controller, Vector3 axis, float minDot = 0.1f)
	{
		Transform forwardReference = controller.forwardReference;
		if (forwardReference == null)
		{
			return false;
		}
		Vector3 moveDirection = GameInput.GetMoveDirection();
		moveDirection.y = 0f;
		if (moveDirection.sqrMagnitude < 0.01f)
		{
			return false;
		}
		return Vector3.Dot(Quaternion.Euler(0f, forwardReference.rotation.eulerAngles.y, 0f) * moveDirection.normalized, axis) > minDot;
	}

	internal static bool ClearSwimLane(PlayerController pc, Vector3 from, Vector3 to, float bore)
	{
		float num = pc.swimheight - pc.cameraOffset;
		float controllerRadius = pc.controllerRadius;
		if (bore < Mathf.Max(controllerRadius, num * 0.5f) + 0.04f || !Fits(from, num, controllerRadius) || !Fits(to, num, controllerRadius))
		{
			return false;
		}
		Vector3 vector = Vector3.up * Mathf.Max(0f, num * 0.5f - controllerRadius);
		Vector3 vector2 = to - from;
		RaycastHit hitInfo;
		return !Physics.CapsuleCast(from - vector, from + vector, controllerRadius + 0.01f, vector2.normalized, out hitInfo, vector2.magnitude, PlayerMask, QueryTriggerInteraction.Ignore);
	}

	internal static bool Fits(Vector3 center, float height, float radius)
	{
		Vector3 vector = Vector3.up * Mathf.Max(0f, height * 0.5f - radius);
		return !Physics.CheckCapsule(center - vector, center + vector, radius + 0.01f, PlayerMask, QueryTriggerInteraction.Ignore);
	}

	internal static bool TryStand(PlayerController pc, Vector3 column, float expectedFloor, bool stepped, out Vector3 target)
	{
		target = default(Vector3);
		if (!Physics.Raycast(column, Vector3.down, out var hitInfo, 2f, PlayerMask, QueryTriggerInteraction.Ignore) || hitInfo.normal.y < 0.7f || hitInfo.point.y > expectedFloor + 0.35f || hitInfo.point.y < expectedFloor - (stepped ? 0.55f : 0.35f))
		{
			return false;
		}
		float num = pc.standheight - pc.cameraOffset;
		float num2 = (pc.controllerRadius + 0.04f) / hitInfo.normal.y - pc.controllerRadius;
		Vector3 vector = hitInfo.point + Vector3.up * num2;
		Vector3 vector2 = vector + Vector3.up * (num * 0.5f);
		if (!Fits(vector2, num, pc.controllerRadius))
		{
			if (!stepped || !Fits(vector2 + Vector3.up * 0.08f, num, pc.controllerRadius))
			{
				return false;
			}
			vector += Vector3.up * 0.08f;
		}
		target = vector + Vector3.up * pc.standheight;
		return true;
	}

	public static bool TryEnter(Player player, UseableDiveHatch hatch, SubRoot room, Vector3 axis, Vector3 onAxis, bool stepped)
	{
		PlayerController playerController = player.playerController;
		Vector3 position = player.transform.position;
		bool flag = !room.IsUnderwater(position);
		Vector3 target = position;
		if (flag)
		{
			float expectedFloor = hatch.insideSpawn.transform.position.y - playerController.standheight;
			Vector3 column = new Vector3(position.x, onAxis.y, position.z);
			if (!TryStand(playerController, column, expectedFloor, stepped, out target) && !TryStand(playerController, onAxis, expectedFloor, stepped, out target))
			{
				return false;
			}
			float num = Mathf.Clamp(0f - Vector3.Dot(playerController.velocity, axis), 0f, playerController.walkRunForwardMaxSpeed);
			playerController.velocity = -axis * num;
		}
		EnterExitHelper.Enter(hatch.gameObject, player, isForEscapePod: false, setCurrentSubForced: true);
		if (flag)
		{
			float b = playerController.standheight - playerController.cameraOffset - playerController.groundController.GetControllerHeight();
			Vector3 vector = target - Vector3.up * Mathf.Max(0f, b);
			bool flag2 = !room.IsUnderwater(vector);
			if (flag2)
			{
				player.SetPosition(vector);
			}
			if (Plugin.InstantStand.Value || !flag2)
			{
				playerController.ForceControllerSize();
				player.SetPosition(target);
			}
			else
			{
				playerController.activeController.SetVelocity(playerController.velocity);
			}
		}
		return true;
	}

	public static void HoldOutsideEntry(Player player, Vector3 axis, float overshoot)
	{
		PlayerController playerController = player.playerController;
		float num = 0f - Vector3.Dot(playerController.velocity, axis);
		if (!(num <= 0f) && !(overshoot > 0.45f))
		{
			float num2 = playerController.swimheight - playerController.cameraOffset;
			Vector3 vector = player.transform.position + axis * (overshoot + 0.08f);
			if (Fits(vector - Vector3.up * (num2 * 0.5f + playerController.cameraOffset), num2, playerController.controllerRadius))
			{
				player.SetPosition(vector);
			}
			playerController.velocity += axis * num;
			playerController.activeController.SetVelocity(playerController.velocity);
		}
	}

	public static bool TryWalkOut(Player player, UseableDiveHatch hatch, Vector3 axis, Vector3 onAxis, float bore)
	{
		PlayerController playerController = player.playerController;
		float num = playerController.swimheight - playerController.cameraOffset;
		float num2 = bore - Mathf.Max(num * 0.5f, playerController.controllerRadius) - 0.04f;
		if (num2 < 0f)
		{
			return false;
		}
		Vector3 vector = Vector3.up * (num * 0.5f + playerController.cameraOffset);
		Vector3 vector2 = onAxis + Vector3.ClampMagnitude(player.transform.position - vector - onAxis, num2);
		if (!Fits(vector2, num, playerController.controllerRadius))
		{
			vector2 = onAxis;
			if (!Fits(vector2, num, playerController.controllerRadius))
			{
				return false;
			}
		}
		playerController.velocity = axis * 2f;
		EnterExitHelper.Exit(hatch.transform, player, isForEscapePod: false, isForWaterPark: false);
		playerController.ForceControllerSize();
		player.SetPosition(vector2 + vector);
		playerController.activeController.SetVelocity(playerController.velocity);
		return true;
	}
}
