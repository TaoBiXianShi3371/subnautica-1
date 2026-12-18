using System;
using System.Collections.Generic;
using System.IO;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Crafting;
using Nautilus.Json.Converters;
using Newtonsoft.Json;
using Ramune.SeaglideUpgrades;

namespace RamuneLib.Utils;

internal static class JsonUtils
{
	internal static Dictionary<string, RecipeData> RecipeDataCache = new Dictionary<string, RecipeData>();

	internal static readonly RecipeData DefaultRecipeData = new RecipeData
	{
		Ingredients = new List<Ingredient>(1)
		{
			new Ingredient(TechType.None, 1)
		},
		craftAmount = 1
	};

	internal static string RecipeFolder =>
		Path.Combine(Path.GetDirectoryName(typeof(JsonUtils).Assembly.Location) ?? string.Empty, "Recipes");

	internal static string GetJsonRecipePath(string filename, string extension = ".json")
	{
		return Path.Combine(RecipeFolder, filename + extension);
	}

	internal static bool TryGetJsonRecipeData(string path, out RecipeData recipeData)
	{
		recipeData = null;
		if (RecipeDataCache.TryGetValue(path, out RecipeData cached))
		{
			recipeData = cached;
			return true;
		}

		if (!File.Exists(path))
		{
			SeaglideUpgrades.logger?.LogError("Could not find file for recipe at: " + path);
			return false;
		}

		try
		{
			string text = File.ReadAllText(path);
			recipeData = JsonConvert.DeserializeObject<RecipeData>(text, new CustomEnumConverter());
			if (recipeData == null)
			{
				SeaglideUpgrades.logger?.LogError("Invalid RecipeData file at: " + path);
				return false;
			}

			RecipeDataCache[path] = recipeData;
			return true;
		}
		catch (Exception ex)
		{
			SeaglideUpgrades.logger?.LogError($"Failed to read recipe data at '{path}': {ex}");
			return false;
		}
	}

	internal static RecipeData GetJsonRecipeDataOrDefault(string path)
	{
		return TryGetJsonRecipeData(path, out RecipeData recipeData) ? recipeData : DefaultRecipeData;
	}

	internal static void ApplyJsonRecipe(CustomPrefab customPrefab, string filename)
	{
		string path = GetJsonRecipePath(filename);
		if (!File.Exists(path))
		{
			SeaglideUpgrades.logger?.LogError("Could not find JSON recipe file at path: " + path);
			return;
		}

		customPrefab.SetRecipe(GetJsonRecipeDataOrDefault(path));
	}
}
