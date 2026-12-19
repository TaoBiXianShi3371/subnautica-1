using System;
using System.IO;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AlterraBinoculars;

public static class BinocularsPrefab
{
	public static PrefabInfo Info { get; private set; }

	public static void Register()
	{
		Sprite icon = LoadInventoryIcon();
		PrefabInfo info = PrefabInfo.WithTechType("AlterraBinoculars", "Alterra Binoculars", "Precision Alterra optical binoculars with 2x, 8x, and 16x variable magnification, integrated laser rangefinder, and low-light underwater contrast enhancement.", "English", true, null)
			.WithSizeInInventory(new Vector2int(1, 1));
		if (icon != null)
		{
			info = info.WithIcon(icon);
		}
		else
		{
			Plugin.Log.LogWarning("Custom icon missing; falling back to vanilla Scanner icon.");
			info = info.WithIcon(SpriteManager.Get(TechType.Scanner));
		}
		Info = info;

		CustomPrefab prefab = new CustomPrefab(Info);
		CloneTemplate template = new CloneTemplate(Info, TechType.Flashlight)
		{
			ModifyPrefab = ConfigurePrefab
		};
		prefab.SetGameObject(template);
		RecipeData recipe = new RecipeData
		{
			craftAmount = 1,
			Ingredients =
			{
				new Ingredient(TechType.Titanium, 1),
				new Ingredient(TechType.Glass, 1)
			}
		};
		prefab.SetRecipe(recipe).WithFabricatorType(CraftTree.Type.Fabricator).WithStepsToFabricatorTab(new string[] { "Personal", "Tools" });
		prefab.SetPdaGroupCategory(TechGroup.Personal, TechCategory.Tools);
		prefab.SetEquipment(EquipmentType.Hand).WithQuickSlotType(QuickSlotType.Selectable);
		prefab.Register();
		KnownTechHandler.UnlockOnStart(Info.TechType);
	}

	private static Sprite LoadInventoryIcon()
	{
		string[] candidates = new string[]
		{
			Path.Combine(Plugin.AssetsFolder, "Binoculars icon.png"),
			Path.Combine(Plugin.AssetsFolder, "Binoculars_icon.png"),
			Path.Combine(Plugin.AssetsFolder, "icon.png")
		};
		foreach (string path in candidates)
		{
			if (!File.Exists(path))
			{
				continue;
			}
			try
			{
				Sprite sprite = ImageUtils.LoadSpriteFromFile(path, (TextureFormat)25);
				if (sprite != null)
				{
					return sprite;
				}
			}
			catch (Exception ex)
			{
				Plugin.Log.LogError("Failed to load inventory icon from '" + path + "': " + ex.Message);
			}
		}
		Plugin.Log.LogWarning("No inventory icon PNG found in '" + Plugin.AssetsFolder + "'.");
		return null;
	}

	private static void ConfigurePrefab(GameObject prefab)
	{
		try
		{
			PlayerTool[] tools = prefab.GetComponents<PlayerTool>();
			for (int i = 0; i < tools.Length; i++)
			{
				Object.DestroyImmediate(tools[i]);
			}
			EnergyMixin energyMixin = prefab.GetComponent<EnergyMixin>();
			if (energyMixin != null)
			{
				Object.DestroyImmediate(energyMixin);
			}
			Light[] lights = prefab.GetComponentsInChildren<Light>(true);
			for (int i = 0; i < lights.Length; i++)
			{
				Object.DestroyImmediate(lights[i].gameObject);
			}
			VFXVolumetricLight[] volumetricLights = prefab.GetComponentsInChildren<VFXVolumetricLight>(true);
			for (int i = 0; i < volumetricLights.Length; i++)
			{
				Object.DestroyImmediate(volumetricLights[i]);
			}
			FPModel fpModel = prefab.GetComponent<FPModel>();
			GameObject viewModel = (fpModel != null) ? fpModel.viewModel : null;
			GameObject propModel = (fpModel != null) ? fpModel.propModel : null;
			MeshRenderer[] meshRenderers = prefab.GetComponentsInChildren<MeshRenderer>(true);
			for (int i = 0; i < meshRenderers.Length; i++)
			{
				Object.DestroyImmediate(meshRenderers[i]);
			}
			MeshFilter[] meshFilters = prefab.GetComponentsInChildren<MeshFilter>(true);
			for (int i = 0; i < meshFilters.Length; i++)
			{
				Object.DestroyImmediate(meshFilters[i]);
			}
			SkinnedMeshRenderer[] skinnedRenderers = prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			for (int i = 0; i < skinnedRenderers.Length; i++)
			{
				Object.DestroyImmediate(skinnedRenderers[i]);
			}
			GameObject worldRoot = (propModel != null) ? propModel : new GameObject("BinocularsWorldModel");
			worldRoot.transform.SetParent(prefab.transform, false);
			worldRoot.transform.localPosition = Vector3.zero;
			worldRoot.transform.localRotation = Quaternion.identity;
			worldRoot.transform.localScale = Vector3.one;
			GameObject worldVisual = BinocularsModelLoader.CreateBinocularsModel("WorldVisual");
			worldVisual.transform.SetParent(worldRoot.transform, false);
			worldVisual.transform.localPosition = Vector3.zero;
			worldVisual.transform.localRotation = Quaternion.identity;
			worldVisual.transform.localScale = Vector3.one;

			GameObject viewRoot = (viewModel != null) ? viewModel : new GameObject("BinocularsViewModel");
			viewRoot.transform.SetParent(prefab.transform, false);
			viewRoot.transform.localPosition = Vector3.zero;
			viewRoot.transform.localRotation = Quaternion.identity;
			viewRoot.transform.localScale = Vector3.one;
			GameObject viewVisual = BinocularsModelLoader.CreateBinocularsModel("FirstPersonVisual");
			viewVisual.transform.SetParent(viewRoot.transform, false);
			viewVisual.transform.localPosition = new Vector3(0f, -0.02f, 0.04f);
			viewVisual.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
			viewVisual.transform.localScale = Vector3.one * 0.85f;

			if (fpModel == null)
			{
				fpModel = prefab.AddComponent<FPModel>();
			}
			fpModel.propModel = worldRoot;
			fpModel.viewModel = viewRoot;

			Collider[] colliders = prefab.GetComponentsInChildren<Collider>(true);
			for (int i = 0; i < colliders.Length; i++)
			{
				Object.DestroyImmediate(colliders[i]);
			}
			BoxCollider boxCollider = prefab.AddComponent<BoxCollider>();
			boxCollider.center = new Vector3(0f, 0.012f, 0f);
			boxCollider.size = new Vector3(0.282f, 0.122f, 0.24f);

			Pickupable pickupable = Radical.EnsureComponent<Pickupable>(prefab);
			pickupable.isPickupable = true;
			Rigidbody rigidbody = Radical.EnsureComponent<Rigidbody>(prefab);
			rigidbody.mass = 1.2f;
			rigidbody.useGravity = false;
			rigidbody.isKinematic = true;
			WorldForces worldForces = Radical.EnsureComponent<WorldForces>(prefab);
			worldForces.useRigidbody = rigidbody;
			worldForces.underwaterGravity = 1.5f;
			worldForces.aboveWaterGravity = 9.81f;
			worldForces.underwaterDrag = 2f;

			AlterraBinocularsTool tool = Radical.EnsureComponent<AlterraBinocularsTool>(prefab);
			tool.mainCollider = boxCollider;
			tool.pickupable = pickupable;
			tool.hasAnimations = true;
			tool.ikAimRightArm = true;
			tool.ikAimLeftArm = false;
			tool.useLeftAimTargetOnPlayer = false;
			tool.BinocularsViewVisual = viewVisual;

			SkyApplier skyApplier = Radical.EnsureComponent<SkyApplier>(prefab);
			skyApplier.renderers = prefab.GetComponentsInChildren<Renderer>(true);
			skyApplier.anchorSky = Skies.Auto;
			skyApplier.dynamic = true;

			MaterialUtils.ApplySNShaders(prefab, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
			BinocularsModelLoader.ReapplyEmissiveOverrides(prefab);
		}
		catch (Exception ex)
		{
			Plugin.Log.LogError("Error configuring AlterraBinoculars prefab: " + ex);
		}
	}
}
