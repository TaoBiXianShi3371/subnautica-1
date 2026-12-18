using HarmonyLib;
using Nautilus.Assets;
using UnityEngine;

namespace DaftAppleGames.MoreAquariums.Patches;

[HarmonyPatch(typeof(BaseDeconstructable))]
internal class BaseDeconstructablePatches
{
	[HarmonyPatch("MakeCellDeconstructable")]
	[HarmonyPostfix]
	private static void MakeCellDeconstructable_Postfix(Transform geometry, Int3.Bounds bounds, TechType recipe, BaseDeconstructable __result)
	{
		if (!(__result != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError($"MakeCellDeconstructable returned no component for recipe {recipe}, " + $"bounds {bounds}, geometry {geometry}.");
			return;
		}
		bool flag = BaseGhostPatches.TryConsumeAquariumPlacement(__result.GetComponentInParent<Base>(), recipe, bounds, __result.transform.position);
		bool flag2 = recipe == TechType.BaseObservatory && BaseAquariumPersistence.ContainsLocation(__result.transform.position);
		if (flag || flag2)
		{
			if (flag)
			{
				BaseAquariumPersistence.AddLocation(__result.transform.position);
			}
			PrefabInfo prefabInfo = ObservatoryAquariumPrefab.PrefabInfo;
			BaseDeconstructableAccess.SetRecipe(__result, prefabInfo.TechType);
			ObservatoryAquariumPrefab.ConfigureCompletedBasePiece(__result.gameObject);
		}
	}

	[HarmonyPatch("DeconstructionAllowed")]
	[HarmonyPrefix]
	private static bool DeconstructionAllowed_Prefix(BaseDeconstructable __instance, ref bool __result, ref string reason)
	{
		TechType recipe = BaseDeconstructableAccess.GetRecipe(__instance);
		PrefabInfo prefabInfo = ObservatoryAquariumPrefab.PrefabInfo;
		if (recipe != prefabInfo.TechType)
		{
			return true;
		}
		Aquarium component = __instance.GetComponent<Aquarium>();
		if (!(component != null) || !(component.storageContainer != null) || component.storageContainer.container == null || component.storageContainer.IsEmpty())
		{
			return true;
		}
		reason = Language.main.Get("DeconstructNonEmptyStorageContainerError");
		__result = false;
		return false;
	}

	[HarmonyPatch("Deconstruct")]
	[HarmonyPrefix]
	private static void Deconstruct_Prefix(BaseDeconstructable __instance)
	{
		TechType recipe = BaseDeconstructableAccess.GetRecipe(__instance);
		PrefabInfo prefabInfo = ObservatoryAquariumPrefab.PrefabInfo;
		if (recipe == prefabInfo.TechType)
		{
			BaseAquariumPersistence.RemoveLocation(__instance.transform.position);
		}
	}
}
