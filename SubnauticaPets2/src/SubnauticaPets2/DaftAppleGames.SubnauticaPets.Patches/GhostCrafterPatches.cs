using DaftAppleGames.SubnauticaPets.BaseParts;
using DaftAppleGames.SubnauticaPets.Pets;
using HarmonyLib;
using UnityEngine;

namespace DaftAppleGames.SubnauticaPets.Patches;

[HarmonyPatch(typeof(GhostCrafter))]
internal class GhostCrafterPatches
{
	[HarmonyPatch("Craft")]
	[HarmonyPrefix]
	public static bool Craft_Prefix(GhostCrafter __instance, TechType techType, float duration)
	{
		if (Pet.IsPetTechType(techType))
		{
			SubnauticaPetsPlugin.SelectedCreaturePetType = techType;
		}
		return true;
	}

	[HarmonyPatch("OnCraftingEnd")]
	[HarmonyPrefix]
	public static bool OnCraftingEnd_Prefix(GhostCrafter __instance)
	{
		CrafterLogic logic = ((Crafter)__instance).logic;
		TechType craftingTechType = logic.craftingTechType;
		if (Pet.IsPetTechType(craftingTechType))
		{
			PetFabricator component = ((Component)__instance).GetComponent<PetFabricator>();
			if ((component) != null)
			{
				logic.ResetCrafter();
				component.SpawnPet(craftingTechType);
				return false;
			}
		}
		return true;
	}
}
