using System;
using HarmonyLib;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;
using WarpStabilizationSuit.Items;

namespace WarpStabilizationSuit;

[HarmonyPatch(typeof(Player))]
internal static class EncySetup
{
	private const string EncyKey = "WarpStabilizationSuit";

	private static bool registered;

	[HarmonyPatch("Start")]
	[HarmonyPostfix]
	private static void Patch()
	{
		EnsureRegistered();
		UnlockLegacyEncyclopedia();
	}

	private static void EnsureRegistered()
	{
		if (registered)
		{
			return;
		}
		registered = true;
		try
		{
			Texture2D bannerImage = ImageUtils.LoadTextureFromFile(Main_Plugin.AssetsFolderPath + "/warpStabilizationEncyBanner.png", TextureFormat.BC7);
			Sprite popupImage = ImageUtils.LoadSpriteFromFile(Main_Plugin.AssetsFolderPath + "/warpStabilizationPopup.png", TextureFormat.BC7);
			LanguageHandler.SetLanguageLine("Tech/Equipment", "Warp Stabilization Suit", "English");
			PDAHandler.AddEncyclopediaEntry(EncyKey, "Tech/Equipment", "Warp Stabilization Suit",
				"Using technology scanned from alien \"Warpers\" this suit has been designed to prevent teleportation from unknown sources. \n\n-While wearing this suit warpers' teleportation technology will not be effective. \n-It will not be possible to be warped out of vehicles. \n-Warpers will most likely use other methods to attack.",
				bannerImage, popupImage, PDAHandler.UnlockImportant);
		}
		catch (Exception ex)
		{
			Main_Plugin.logger?.LogWarning("Could not register the PDA encyclopedia entry: " + ex.Message);
		}
	}

	// Old saves that scanned or killed a Warper before this mod was installed get the blueprint from
	// the Nautilus analysis entry, but the original PDAScanner.Unlock patch never runs for them.
	private static void UnlockLegacyEncyclopedia()
	{
		try
		{
			if (Suit_Craftable.techType != TechType.None && KnownTech.Contains(Suit_Craftable.techType) && !PDAEncyclopedia.ContainsEntry(EncyKey))
			{
				PDAEncyclopedia.Add(EncyKey, true);
			}
		}
		catch (Exception ex)
		{
			Main_Plugin.logger?.LogWarning("Could not unlock the legacy encyclopedia entry: " + ex.Message);
		}
	}
}
