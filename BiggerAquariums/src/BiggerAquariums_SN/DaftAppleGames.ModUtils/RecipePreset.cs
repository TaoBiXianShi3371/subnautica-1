using System;
using System.Collections.Generic;
using Nautilus.Crafting;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.ModUtils;

[CreateAssetMenu(fileName = "RecipePreset", menuName = "Mods/Recipe Preset", order = 1)]
internal class RecipePreset : ScriptableObject
{
	[Serializable]
	private class RecipeHelperEntry
	{
		[SerializeField]
		internal TechType techType;

		[SerializeField]
		internal int amount;
	}

	[SerializeField]
	private List<RecipeHelperEntry> entries = new List<RecipeHelperEntry>();

	public RecipeData GetAsRecipeData()
	{
		List<Ingredient> list = new List<Ingredient>();
		foreach (RecipeHelperEntry entry in entries)
		{
			list.Add(new Ingredient(entry.techType, entry.amount));
		}
		return new RecipeData(list);
	}
}
