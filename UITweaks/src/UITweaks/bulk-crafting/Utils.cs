using Common.Crafting;
using Nautilus.Handlers;

namespace UITweaks
{
	static partial class BulkCraftingTooltip
	{
		static bool isCraftingRequiresResources() => GameModeUtils.RequiresIngredients();

		static class TechInfoUtils
		{
			public static TechInfo getTechInfo(TechType techType) => CraftDataHandler.GetRecipeData(techType);

			public static void setTechInfo(TechType techType, TechInfo techInfo) =>
				CraftDataHandler.SetRecipeData(techType, techInfo);
		}
	}
}
