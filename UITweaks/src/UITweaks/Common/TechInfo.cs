using System.Collections.Generic;
using Nautilus.Crafting;

namespace Common.Crafting
{
	// intermediate class for converting game/Nautilus recipes to/from a simple editable structure
	internal class TechInfo
	{
		public record Ing(TechType techType, int amount = 1);

		public int craftAmount { get; init; } = 1;
		public List<Ing> ingredients { get; init; } = new();
		public List<TechType> linkedItems { get; init; } = new();

		public TechInfo(params Ing[] ingredients)
		{
			this.ingredients.AddRange(ingredients);
		}

		public TechInfo(TechInfo techInfo) : this(techInfo.ingredients.ToArray())
		{
			craftAmount = techInfo.craftAmount;
			linkedItems.AddRange(techInfo.linkedItems);
		}

		public static implicit operator RecipeData(TechInfo techInfo)
		{
			if (techInfo == null)
				return null;

			RecipeData result = new()
			{
				craftAmount = techInfo.craftAmount,
				LinkedItems = new List<TechType>(techInfo.linkedItems)
			};

			foreach (var ing in techInfo.ingredients)
				result.Ingredients.Add(new Ingredient(ing.techType, ing.amount));

			return result;
		}

		public static implicit operator TechInfo(RecipeData recipeData)
		{
			if (recipeData == null)
				return null;

			TechInfo result = new()
			{
				craftAmount = recipeData.craftAmount,
				linkedItems = new List<TechType>(recipeData.LinkedItems)
			};

			if (recipeData.Ingredients != null)
				foreach (var ing in recipeData.Ingredients)
					result.ingredients.Add(new Ing(ing.techType, ing.amount));

			return result;
		}
	}
}
