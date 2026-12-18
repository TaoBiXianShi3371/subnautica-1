using System;
using System.Collections;
using UWE;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.MoreAquariums;

[DefaultExecutionOrder(100)]
public class ApplyAquariumMaterial : MonoBehaviour
{
	public enum MaterialSetMode
	{
		SingleRenderer,
		AllChildRenderers,
		AllChildRenderersIncludingInactive
	}

	public enum MaterialType
	{
		ExteriorGlassWaterFix,
		VanillaAquariumGlass,
		ObservatoryGlassExterior,
		ObservatoryGlassInterior
	}

	private const string ExteriorGlassWaterFixMaterialName = "GlassExteriorWaterFix";

	private const string ExteriorGlassWaterFixShaderName = "UWE/GlassExteriorWaterFix";

	private const string VanillaAquariumGlassMaterialName = "Aquarium_glass";

	private const string ObservatoryExteriorGlassMaterialName = "Base_exterior_Room_Observatory_glass";

	private const string ObservatoryInteriorGlassMaterialName = "Base_interior_Room_Observatory_glass";

	[SerializeField]
	private MaterialSetMode materialSetMode;

	[SerializeField]
	private MaterialType materialType;

	[SerializeField]
	private bool runAtStart = true;

	[SerializeField]
	private Renderer targetRenderer;

	[SerializeField]
	private int[] materialIndices = new int[1];

	private static Material exteriorGlassWaterFixMaterial;

	private static Material vanillaAquariumGlassMaterial;

	private static Material observatoryExteriorGlassMaterial;

	private static Material observatoryInteriorGlassMaterial;

	private bool IsSingleRendererMode => materialSetMode == MaterialSetMode.SingleRenderer;

	private void OnValidate()
	{
		if (!(targetRenderer != null))
		{
			this.TryGetComponent<Renderer>(out targetRenderer);
		}
	}

	private void Start()
	{
		if (runAtStart)
		{
			AssignMaterials();
		}
	}

	public void AssignMaterials()
	{
		CoroutineHost.StartCoroutine(AssignMaterialsAsync());
	}

	private IEnumerator AssignMaterialsAsync()
	{
		Material material = null;
		yield return GetMaterialAsync(materialType, delegate(Material loadedMaterial)
		{
			material = loadedMaterial;
		});
		if ((material != null))
		{
			switch (materialSetMode)
			{
			case MaterialSetMode.SingleRenderer:
				ApplyToSingleRenderer(material);
				break;
			case MaterialSetMode.AllChildRenderers:
				ApplyToChildRenderers(material, includeInactive: false);
				break;
			case MaterialSetMode.AllChildRenderersIncludingInactive:
				ApplyToChildRenderers(material, includeInactive: true);
				break;
			}
		}
	}

	private void ApplyToSingleRenderer(Material material)
	{
		if (!(targetRenderer != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("ApplyAquariumMaterial on '" + this.name + "' has no target Renderer.");
			return;
		}
		Material[] materials = targetRenderer.materials;
		int[] array = materialIndices;
		foreach (int num in array)
		{
			if (num < 0 || num >= materials.Length)
			{
				MoreAquariumsPlugin.ModDebugLog.LogError($"Material index {num} is invalid for Renderer " + "'" + targetRenderer.name + "'.");
			}
			else
			{
				materials[num] = material;
			}
		}
		targetRenderer.materials = materials;
	}

	private void ApplyToChildRenderers(Material material, bool includeInactive)
	{
		Renderer[] componentsInChildren = this.GetComponentsInChildren<Renderer>(includeInactive);
		foreach (Renderer val in componentsInChildren)
		{
			Material[] materials = val.materials;
			for (int j = 0; j < materials.Length; j++)
			{
				materials[j] = material;
			}
			val.materials = materials;
		}
	}

	private static IEnumerator GetMaterialAsync(MaterialType requestedMaterialType, Action<Material> result)
	{
		switch (requestedMaterialType)
		{
		case MaterialType.ExteriorGlassWaterFix:
			result(GetExteriorGlassWaterFixMaterial());
			break;
		case MaterialType.VanillaAquariumGlass:
			yield return GetVanillaAquariumGlassMaterialAsync(result);
			break;
		case MaterialType.ObservatoryGlassExterior:
			result(GetLoadedMaterialByName("Base_exterior_Room_Observatory_glass", ref observatoryExteriorGlassMaterial));
			break;
		case MaterialType.ObservatoryGlassInterior:
			result(GetLoadedMaterialByName("Base_interior_Room_Observatory_glass", ref observatoryInteriorGlassMaterial));
			break;
		default:
			result(null);
			break;
		}
	}

	private static IEnumerator GetVanillaAquariumGlassMaterialAsync(Action<Material> result)
	{
		if ((vanillaAquariumGlassMaterial != null))
		{
			result(vanillaAquariumGlassMaterial);
			yield break;
		}
		CoroutineTask<GameObject> prefabTask = CraftData.GetPrefabForTechTypeAsync(TechType.Aquarium, true);
		yield return prefabTask;
		GameObject result2 = prefabTask.GetResult();
		if (!(result2 != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Could not load the vanilla Aquarium prefab for its glass material.");
			result(null);
			yield break;
		}
		Renderer[] componentsInChildren = result2.GetComponentsInChildren<Renderer>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Material[] sharedMaterials = componentsInChildren[i].sharedMaterials;
			foreach (Material val in sharedMaterials)
			{
				if ((val != null) && IsNamedMaterial(val, "Aquarium_glass"))
				{
					vanillaAquariumGlassMaterial = new Material(val)
					{
						name = "Aquarium_glass"
					};
					result(vanillaAquariumGlassMaterial);
					yield break;
				}
			}
		}
		MoreAquariumsPlugin.ModDebugLog.LogError("Could not find material 'Aquarium_glass' on the vanilla Aquarium prefab.");
		result(null);
	}

	private static bool IsNamedMaterial(Material material, string expectedName)
	{
		if (!(material.name == expectedName))
		{
			return material.name == expectedName + " (Instance)";
		}
		return true;
	}

	private static Material GetLoadedMaterialByName(string materialName, ref Material cachedMaterial)
	{
		if ((cachedMaterial != null))
		{
			return cachedMaterial;
		}
		Material[] array = Resources.FindObjectsOfTypeAll<Material>();
		foreach (Material val in array)
		{
			if ((val != null) && IsNamedMaterial(val, materialName))
			{
				cachedMaterial = new Material(val)
				{
					name = materialName
				};
				return cachedMaterial;
			}
		}
		MoreAquariumsPlugin.ModDebugLog.LogError("Could not find loaded material '" + materialName + "'.");
		return null;
	}

	private static Material GetExteriorGlassWaterFixMaterial()
	{
		if ((exteriorGlassWaterFixMaterial != null))
		{
			return exteriorGlassWaterFixMaterial;
		}
		Material[] array = Resources.FindObjectsOfTypeAll<Material>();
		foreach (Material val in array)
		{
			if ((val != null) && (val.shader != null) && val.shader.name == "UWE/GlassExteriorWaterFix")
			{
				exteriorGlassWaterFixMaterial = new Material(val)
				{
					name = "GlassExteriorWaterFix"
				};
				return exteriorGlassWaterFixMaterial;
			}
		}
		Shader val2 = Shader.Find("UWE/GlassExteriorWaterFix");
		if (!(val2 != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Could not find shader 'UWE/GlassExteriorWaterFix'.");
			return null;
		}
		exteriorGlassWaterFixMaterial = new Material(val2)
		{
			name = "GlassExteriorWaterFix"
		};
		return exteriorGlassWaterFixMaterial;
	}
}
