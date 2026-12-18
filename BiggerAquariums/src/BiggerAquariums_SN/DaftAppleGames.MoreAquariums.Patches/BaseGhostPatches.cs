using HarmonyLib;
using UnityEngine;

namespace DaftAppleGames.MoreAquariums.Patches;

[HarmonyPatch(typeof(BaseGhost))]
internal class BaseGhostPatches
{
	private const float PlacementPositionToleranceSqr = 0.25f;

	private static Base pendingBase;

	private static Int3 pendingCell;

	private static Vector3 pendingPosition;

	private static bool aquariumPlacementPending;

	[HarmonyPatch("OnPlace")]
	[HarmonyPrefix]
	private static void OnPlace_Prefix(BaseGhost __instance)
	{
		if ((__instance.GetComponent<BaseAquariumGhost>() != null))
		{
			pendingBase = __instance.TargetBase;
			pendingCell = __instance.TargetOffset;
			pendingPosition = __instance.transform.position;
			aquariumPlacementPending = (pendingBase != null);
		}
	}

	internal static bool TryConsumeAquariumPlacement(Base generatedBase, TechType recipe, Int3.Bounds bounds, Vector3 generatedPosition)
	{
		if (!aquariumPlacementPending || recipe != TechType.BaseObservatory || generatedBase != pendingBase)
		{
			return false;
		}
		bool flag = ContainsCell(bounds, pendingCell);
		Vector3 val = generatedPosition - pendingPosition;
		bool flag2 = val.sqrMagnitude <= 0.25f;
		if (!flag && !flag2)
		{
			return false;
		}
		aquariumPlacementPending = false;
		pendingBase = null;
		return true;
	}

	private static bool ContainsCell(Int3.Bounds bounds, Int3 cell)
	{
		if (cell.x >= bounds.mins.x && cell.x <= bounds.maxs.x && cell.y >= bounds.mins.y && cell.y <= bounds.maxs.y && cell.z >= bounds.mins.z)
		{
			return cell.z <= bounds.maxs.z;
		}
		return false;
	}
}
