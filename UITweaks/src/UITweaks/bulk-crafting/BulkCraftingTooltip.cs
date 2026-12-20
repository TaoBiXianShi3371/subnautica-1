using System;
using System.Linq;
using System.Reflection;

using Common;
using Common.Crafting;

namespace UITweaks
{
	static partial class BulkCraftingTooltip
	{
		static TechType currentTechType;
		static TechInfo currentTechInfo, originalTechInfo;
		static int currentCraftAmount, currentCraftAmountMax;
		static bool recipeModified;

		// originalTechInfo.craftAmount can be zero in case we using only linked items
		static int originalCraftAmount =>
			originalTechInfo == null ? 0 : (originalTechInfo.craftAmount == 0 ? 1 : originalTechInfo.craftAmount);

		static PowerRelay currentPowerRelay;

		static string _writeAction(string key) =>
			$"\n<size=20><color=#ffffffff>{key}</color> - <color=#00ffffff>{L10n.str(L10n.ids_bulkCraftChangeAmount)}</color></size>";

		static readonly string[] actions =
		{
			"",
			_writeAction(Strings.Mouse.scrollUp),
			_writeAction(Strings.Mouse.scrollDown),
			_writeAction(Strings.Mouse.scrollUp + "/" + Strings.Mouse.scrollDown)
		};

		enum AmountActionHint { None = 0, Increase = 1, Decrease = 2, Both = 3 } // used as index for actions array

		static void init(TechType techType)
		{
			currentCraftAmount = 0;
			currentTechType = TechType.None;
			originalTechInfo = currentTechInfo = null;

			TechInfo techInfo = TechInfoUtils.getTechInfo(techType);
			if (techInfo == null)
			{
				currentCraftAmountMax = 0;
				return;
			}

			currentCraftAmountMax = getMaxAmount(techInfo);
			currentTechType = techType;
			originalTechInfo = techInfo;

			recipeModified = false;

			if (currentCraftAmountMax == 0)
				return;

			currentCraftAmount = 1;
			currentTechInfo = new TechInfo(techInfo);
			currentCraftAmountMax = Math.Min(currentCraftAmountMax, int.MaxValue);
		}

		static bool isAmountChanged(TechType techType) => techType == currentTechType && currentCraftAmount > 1;

		// if EasyCraft mod is installed we will use it to get count of available ingredients
		static readonly MethodInfo EasyCraft_GetPickupCount =
			Type.GetType("EasyCraft.ClosestItemContainers, EasyCraft")?
				.GetMethod("GetPickupCount", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, new[] { typeof(TechType) }, null);

		static int getCountAvailable(TechType techType)
		{
			if (EasyCraft_GetPickupCount != null)
			{
				try
				{
					if (EasyCraft_GetPickupCount.Invoke(null, new object[] { techType }) is int count)
						return count;
				}
				catch (Exception) { }
			}

			return Inventory.main.GetPickupCount(techType);
		}

		static int getMaxAmount(TechInfo techInfo)
		{
			int maxAmount = int.MaxValue;

			if (isCraftingRequiresResources())
			{
				foreach (var ing in techInfo.ingredients)
					maxAmount = Math.Min(maxAmount, getCountAvailable(ing.techType) / ing.amount);

				if (currentPowerRelay?.GetPower() > 5f)
					maxAmount = Math.Min(maxAmount, (int)(currentPowerRelay.GetPower() / 5f - 1f));
			}

			return maxAmount;
		}

		static void reset()
		{
			// restore the original recipe only if it was actually modified (avoids polluting untouched vanilla recipes)
			if (recipeModified && originalTechInfo != null && currentTechType != TechType.None)
				TechInfoUtils.setTechInfo(currentTechType, originalTechInfo);

			recipeModified = false;
			currentTechType = TechType.None;
			originalTechInfo = currentTechInfo = null;
			currentCraftAmount = 0;
		}

		static AmountActionHint getActionHint()
		{
			if (currentCraftAmountMax <= 1) return AmountActionHint.None;
			else if (currentCraftAmount == 1) return AmountActionHint.Increase;
			else if (currentCraftAmount == currentCraftAmountMax) return AmountActionHint.Decrease;
			else return AmountActionHint.Both;
		}

		static string getActionText() => actions[(int)getActionHint()];

		static bool changeAmount(int delta)
		{
			if (delta == 0 || currentCraftAmount == 0 || originalTechInfo == null)
				return false;

			if ((currentCraftAmount == 1 && delta == -1) || (currentCraftAmount == currentCraftAmountMax && delta == 1))
				return false;

			currentCraftAmount += delta;

			if (currentCraftAmount == 1)
			{
				// back to the unchanged recipe: restore exact original data
				currentTechInfo = new TechInfo(originalTechInfo);
				TechInfoUtils.setTechInfo(currentTechType, originalTechInfo);
				recipeModified = false;
				return true;
			}

			TechInfo.Ing[] ingsCurrent = originalTechInfo.ingredients.
				Select(ing => new TechInfo.Ing(ing.techType, ing.amount * currentCraftAmount)).ToArray();

			currentTechInfo = new(ingsCurrent)
			{
				craftAmount = originalCraftAmount * currentCraftAmount,
				linkedItems = originalTechInfo.linkedItems.ToList()
			};

			TechInfoUtils.setTechInfo(currentTechType, currentTechInfo);
			recipeModified = true;
			return true;
		}
	}
}
