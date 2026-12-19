using System.IO;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Extensions;
using Nautilus.Handlers;
using RamuneLib.Utils;
using UnityEngine;

namespace Ramune.RamunesWorkbench.Prefabs.Buildables;

public static class RamunesWorkbench
{
	public static FabricatorGadget fabricator;

	public static CraftTree.Type craftTreeType;

	public static CustomPrefab Prefab = CreatePrefab();

	private static CustomPrefab CreatePrefab()
	{
		// Upstream resolved these keys through Language.main.Get at static init time; this is the same lookup with an English fallback.
		CustomPrefab prefab = new CustomPrefab(
			"RamunesWorkbench",
			Localization.GetWorkbenchName(),
			Localization.GetWorkbenchDescription(),
			ImageUtils.GetSprite("RamunesWorkbench"));

		prefab.SetPdaGroupCategoryAfter(TechGroup.InteriorModules, TechCategory.InteriorModule, TechType.Workbench);

		string recipePath = JsonUtils.GetJsonRecipePath("RamunesWorkbench");
		if (File.Exists(recipePath))
		{
			prefab.SetRecipe(JsonUtils.GetJsonRecipeDataOrDefault(recipePath));
		}
		else
		{
			Ramune.RamunesWorkbench.RamunesWorkbench.logger?.LogError("Could not find JSON recipe file at path: " + recipePath);
		}

		fabricator = prefab.CreateFabricator(out _);
		KnownTechHandler.UnlockOnStart(prefab.Info.TechType);
		return prefab;
	}

	public static void Register()
	{
		craftTreeType = fabricator.CraftTreeType;
		FabricatorTemplate template = new FabricatorTemplate(Prefab.Info, craftTreeType)
		{
			FabricatorModel = FabricatorTemplate.Model.Workbench,
			ModifyPrefab = delegate(GameObject go)
			{
				Renderer rend = go.GetComponentInChildren<Renderer>();
				if (rend != null)
				{
					Material material = rend.material;
					material.SetTexture(ShaderPropertyID._MainTex, ImageUtils.GetTexture("RamunesWorkbench.Texture"));
					material.SetTexture(ShaderPropertyID._SpecTex, ImageUtils.GetTexture("RamunesWorkbench.Texture"));
					material.SetTexture(ShaderPropertyID._Illum, ImageUtils.GetTexture("RamunesWorkbench.Illum"));
					material.EnableKeyword("MARMO_EMISSION");
				}

				Workbench workbench = go.GetComponent<Workbench>();
				if (workbench != null)
				{
					Monos.RamunesWorkbench mono = go.AddComponent<Monos.RamunesWorkbench>().CopyComponent(workbench);
					Object.DestroyImmediate(workbench);
					mono.renderer = rend;
				}
			}
		};

		Prefab.SetGameObject(template);
		Prefab.Register();
		CraftHandler.Initialize();
	}
}
