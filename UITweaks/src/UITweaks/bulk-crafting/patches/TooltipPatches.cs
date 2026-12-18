using HarmonyLib;

namespace UITweaks
{
	using Common;
	using Common.Harmony;

	static partial class BulkCraftingTooltip
	{
		[OptionalPatch, PatchClass]
		static class TooltipPatches
		{
			static bool prepare() => Settings.BulkCraftEnabled.Value;

			static CraftTree.Type currentTreeType;

			[HarmonyPostfix, Patch(typeof(TooltipFactory), "CraftRecipe")]
			static void updateRecipe(TechType techType, bool locked, TooltipData data)
			{
				if (locked || data == null || !Settings.BulkCraftEnabled.Value)
					return;

				if (currentTreeType == CraftTree.Type.Constructor)
					return;

				if (techType != currentTechType)
					reset();

				if (currentTechType == TechType.None)
					init(techType);

				if (currentCraftAmountMax <= 0)
					return;

				changeAmount(InputHelper.getMouseWheelDir());

				string action = getActionText();
				if (!string.IsNullOrEmpty(action))
					data.postfix.Append(action);
			}

			[HarmonyPrefix, Patch(typeof(uGUI_CraftingMenu), "Open")]
			static void openCraftingMenu(CraftTree.Type treeType, ITreeActionReceiver receiver)
			{
				currentTreeType = treeType;
				currentPowerRelay = Settings.ChangePowerConsumption.Value && receiver is GhostCrafter ghost ?
					GameAccess.ghostCrafterPowerRelay(ghost) : null;
			}

			[HarmonyPostfix, Patch(typeof(uGUI_Tooltip), "OnUpdate")]
			static void checkVisible()
			{
				if (!GameAccess.tooltipVisible && currentTechType != TechType.None)
					reset();
			}
		}
	}
}
