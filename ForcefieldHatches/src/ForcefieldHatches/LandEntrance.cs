using System;
using System.Collections.Generic;
using UnityEngine;

namespace ForcefieldHatches;

internal static class LandEntrance
{
	public static BaseSurfaceModel Surface(UseableDiveHatch hatch)
	{
		Transform parent = hatch.transform.parent;
		if (parent == null || parent.name != "aboveWater" || parent.parent == null)
		{
			return null;
		}
		BaseSurfaceModel component = parent.parent.GetComponent<BaseSurfaceModel>();
		if (!(component != null) || !(component.aboveWaterModel == parent.gameObject))
		{
			return null;
		}
		return component;
	}

	private static Transform FindPart(Transform root, string prefix)
	{
		if (root != null)
		{
			foreach (Transform item in root)
			{
				if (item.name.StartsWith(prefix, StringComparison.Ordinal))
				{
					return item;
				}
			}
		}
		return null;
	}

	public static GameObject Attach(UseableDiveHatch hatch, BaseSurfaceModel surface, List<Renderer> hidden, out Transform bulkhead)
	{
		bulkhead = null;
		if (!Plugin.CustomModelEnabled.Value || !Plugin.CustomReplaceDome.Value || !Plugin.PhysicalPassage.Value || !CustomHatchModel.Available)
		{
			return null;
		}
		Transform transform = surface.aboveWaterModel.transform;
		Transform root = transform.Find("model");
		Transform transform2 = FindPart(root, "BaseCorridorExteriorCap_02");
		bulkhead = FindPart(root, "BaseCorridorBulkhead");
		if (transform2 == null || bulkhead == null)
		{
			return null;
		}
		Material[] array = CustomHatchModel.CachedMaterials;
		int layer = hatch.gameObject.layer;
		if (array == null && surface.underWaterModel != null)
		{
			SkinnedMeshRenderer[] componentsInChildren = surface.underWaterModel.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
			{
				Material sharedMaterial = skinnedMeshRenderer.sharedMaterial;
				if (!(sharedMaterial == null) && !(sharedMaterial.shader == null) && sharedMaterial.shader.name.Contains("MarmosetUBER") && !sharedMaterial.IsKeywordEnabled("FX_BUILDING"))
				{
					layer = skinnedMeshRenderer.gameObject.layer;
					array = CustomHatchModel.GetMaterials(sharedMaterial);
					break;
				}
			}
		}
		if (array == null)
		{
			return null;
		}
		Mesh landMesh = CustomHatchModel.LandMesh;
		if (landMesh == null)
		{
			return null;
		}
		Transform transform3 = hatch.transform.Find("ForcefieldHatch_CustomModel");
		GameObject gameObject = ((transform3 != null) ? transform3.gameObject : CustomHatchModel.Attach(transform, hatch.transform, layer, array));
		if (gameObject == null)
		{
			return null;
		}
		gameObject.transform.SetPositionAndRotation(transform.position, transform.rotation * Quaternion.Euler(0f, -90f, 0f));
		gameObject.GetComponent<MeshFilter>().sharedMesh = landMesh;
		MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
		component.sharedMaterials = array;
		component.enabled = true;
		Hide(transform2, hidden);
		Hide(bulkhead, hidden);
		return gameObject;
	}

	private static void Hide(Transform root, List<Renderer> hidden)
	{
		Renderer[] componentsInChildren = root.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer.enabled)
			{
				hidden?.Add(renderer);
				renderer.enabled = false;
			}
		}
	}
}
