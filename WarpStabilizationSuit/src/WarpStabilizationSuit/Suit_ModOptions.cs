using System;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Options;
using WarpStabilizationSuit.Items;

namespace WarpStabilizationSuit;

internal class Suit_ModOptions : ModOptions
{
	public Suit_ModOptions()
		: base("Warp Stabilization Suit Options")
	{
		OptionsPanelHandler.RegisterModOptions(this);

		ModToggleOption harderRecipeOption = Main_Plugin.UseHardRecipe.ToModToggleOption();
		harderRecipeOption.OnChanged += OnHarderRecipeOptionChanged;
		AddItem(harderRecipeOption);
	}

	private void OnHarderRecipeOptionChanged(object sender, ToggleChangedEventArgs e)
	{
		try
		{
			if (Main_Plugin.UseHardRecipe != null)
			{
				Main_Plugin.UseHardRecipe.Value = e.Value;
			}
			if (Suit_Craftable.techType == TechType.None)
			{
				return;
			}
			RecipeData recipe = e.Value ? Main_Plugin.hardSuitRecipe : Main_Plugin.easySuitRecipe;
			if (recipe != null)
			{
				CraftDataHandler.SetRecipeData(Suit_Craftable.techType, recipe);
			}
		}
		catch (Exception ex)
		{
			Main_Plugin.logger?.LogWarning("Failed to switch the Warp Stabilization Suit recipe: " + ex.Message);
		}
	}
}
