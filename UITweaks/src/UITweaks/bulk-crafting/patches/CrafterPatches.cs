using HarmonyLib;

namespace UITweaks
{
	using Common;
	using Common.Crafting;
	using Common.Harmony;

	static partial class BulkCraftingTooltip
	{
		[OptionalPatch, PatchClass]
		static class CrafterPatches
		{
			static bool prepare() => Settings.BulkCraftEnabled.Value;

			[HarmonyPrefix, Patch(typeof(Crafter), "Craft")]
			static void craftFixDuration(TechType techType, ref float duration)
			{
				if (Settings.ChangeCraftDuration.Value && isAmountChanged(techType))
					duration *= currentCraftAmount;
			}

			[HarmonyPrefix, Patch(typeof(CrafterLogic), "Craft")]
			static void craftUpdateCache(CrafterLogic __instance, TechType techType)
			{
				if (isAmountChanged(techType))
					crafterCache[__instance] = currentTechInfo;
			}

			[HarmonyPostfix, Patch(typeof(CrafterLogic), "Craft")]
			static void craftFixAmount(CrafterLogic __instance, TechType techType)
			{
				if (isAmountChanged(techType) && originalTechInfo != null && originalTechInfo.craftAmount == 0)
					__instance.numCrafted = 0;
			}

			[HarmonyPrefix, Patch(typeof(GhostCrafter), "Craft")]
			static void craftFixEnergyConsumption(GhostCrafter __instance, TechType techType)
			{
				if (!Settings.ChangePowerConsumption.Value)
					return;

				if (isAmountChanged(techType) && GameAccess.ghostCrafterPowerRelay(__instance) is PowerRelay powerRelay)
					CrafterLogic.ConsumeEnergy(powerRelay, (currentCraftAmount - 1) * 5f); // and 5f also consumed in the vanilla method
			}

			[HarmonyPostfix, Patch(typeof(CrafterLogic), "ResetCrafter")]
			static void reset(CrafterLogic __instance) => crafterCache.Remove(__instance);

			static readonly System.Collections.Generic.Dictionary<CrafterLogic, TechInfo> crafterCache = new();
		}
	}
}
