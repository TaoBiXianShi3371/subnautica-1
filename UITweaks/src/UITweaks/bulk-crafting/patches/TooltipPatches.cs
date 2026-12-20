using System;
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

			// last tooltip passed to uGUI_Tooltip.Set and whether it currently shows a crafting recipe
			static ITooltip currentTooltip;
			static UnityEngine.Object currentTooltipObject;
			static bool tooltipIsRecipe;
			static bool errorLogged;

			// builds the initial recipe tooltip (also used when we refresh it after changing the craft amount).
			// mouse wheel polling is done per frame in pollMouseWheel() below.
			[HarmonyPostfix, Patch(typeof(TooltipFactory), "CraftRecipe")]
			static void updateRecipe(TechType techType, bool locked, TooltipData data)
			{
				tooltipIsRecipe = false;

				if (locked || data == null || !Settings.BulkCraftEnabled.Value)
					return;

				if (currentTreeType == CraftTree.Type.Constructor)
					return;

				if (techType != currentTechType)
					reset();

				if (currentTechType == TechType.None)
					init(techType);

				if (currentTechType == TechType.None || currentCraftAmountMax <= 0)
					return;

				tooltipIsRecipe = true;

				string action = getActionText();
				if (!string.IsNullOrEmpty(action))
					data.postfix.Append(action);
			}

			[HarmonyPrefix, Patch(typeof(uGUI_Tooltip), "Set")]
			static void rememberTooltip(ITooltip tooltip)
			{
				currentTooltip = tooltip;
				currentTooltipObject = tooltip as UnityEngine.Object;
				tooltipIsRecipe = false;
			}

			// uGUI_Tooltip.OnUpdate is called every frame via ManagedUpdate (PreCanvasTooltip queue) and is the only
			// place that copies the cached prefix/postfix strings to the TMP text components. Poll the mouse wheel
			// here while a recipe tooltip is shown; when the amount changes, rebuild the tooltip data with Set() so
			// the original OnUpdate below renders the updated quantity / ingredients / action hint in the same frame.
			[HarmonyPrefix, Patch(typeof(uGUI_Tooltip), "OnUpdate")]
			static void pollMouseWheel()
			{
				if (!tooltipIsRecipe || currentCraftAmountMax <= 1 || currentTooltip == null || currentTooltipObject == null)
					return;

				try
				{
					if (!Settings.BulkCraftEnabled.Value || currentTreeType == CraftTree.Type.Constructor)
						return;

					if (!GameAccess.tooltipVisible || currentTechType == TechType.None)
						return;

					int delta = InputHelper.getMouseWheelDir();
					if (delta == 0)
						return;

					if (!changeAmount(delta))
						return;

					uGUI_Tooltip.Set(currentTooltip);
				}
				catch (Exception e)
				{
					if (!errorLogged)
					{
						errorLogged = true;
						Log.msg(e, "Bulk crafting tooltip update failed");
					}
				}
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
				if (!GameAccess.tooltipVisible || !tooltipIsRecipe)
				{
					tooltipIsRecipe = false;

					if (currentTechType != TechType.None)
						reset();
				}
			}
		}
	}
}
