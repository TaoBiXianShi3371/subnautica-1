using System.IO;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Handlers;
using RamuneLib.Utils;
using UnityEngine;

namespace Ramune.RamunesWorkbench.Prefabs.Miscellaneous;

public static class NoCompatibleMods
{
	public static CustomPrefab Prefab = CreatePrefab();

	private static CustomPrefab CreatePrefab()
	{
		CustomPrefab prefab = new CustomPrefab(
			"NoCompatibleMods",
			"No compatible mods",
			"Install <color=#ffc600>compatible mods</color> for items to appear in this workbench.",
			SpriteManager.Get(TechType.None));

		string recipePath = JsonUtils.GetJsonRecipePath("NoCompatibleMods");
		if (File.Exists(recipePath))
		{
			prefab.SetRecipe(JsonUtils.GetJsonRecipeDataOrDefault(recipePath));
		}
		else
		{
			Ramune.RamunesWorkbench.RamunesWorkbench.logger?.LogError("Could not find JSON recipe file at path: " + recipePath);
		}

		KnownTechHandler.UnlockOnStart(prefab.Info.TechType);
		return prefab;
	}

	public static void Register()
	{
		Prefab.SetGameObject(new CloneTemplate(Prefab.Info, TechType.Aerogel));
		Prefab.Register();
	}
}
