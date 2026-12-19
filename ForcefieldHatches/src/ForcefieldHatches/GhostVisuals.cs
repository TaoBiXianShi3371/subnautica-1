using System;
using System.Collections.Generic;
using UnityEngine;

namespace ForcefieldHatches;

internal static class GhostVisuals
{
	public static void Apply(Transform root, Base realBase, bool placed = false)
	{
		if (!Plugin.CustomModelEnabled.Value || !Plugin.CustomReplaceDome.Value || !CustomHatchModel.Available)
		{
			return;
		}
		if (realBase != null)
		{
			CustomHatchModel.FindHullTemplate(realBase);
		}
		List<string> list = new List<string>();
		string[] array = (Plugin.CustomHideParts.Value ?? "").Split(',');
		foreach (string text in array)
		{
			if (text.Trim().Length > 0)
			{
				list.Add(text.Trim());
			}
		}
		UseableDiveHatch[] componentsInChildren = root.GetComponentsInChildren<UseableDiveHatch>(includeInactive: true);
		foreach (UseableDiveHatch useableDiveHatch in componentsInChildren)
		{
			if (useableDiveHatch.isForEscapePod || useableDiveHatch.enterOnly || useableDiveHatch.name.ToLowerInvariant().Contains("ladder"))
			{
				continue;
			}
			if (useableDiveHatch.isForWaterPark)
			{
				ContainmentHatch.Attach(useableDiveHatch, null, out var _);
				continue;
			}
			BaseSurfaceModel baseSurfaceModel = LandEntrance.Surface(useableDiveHatch);
			if (baseSurfaceModel != null)
			{
				LandEntrance.Attach(useableDiveHatch, baseSurfaceModel, null, out var _);
				continue;
			}
			int layer = useableDiveHatch.gameObject.layer;
			Material[] array2 = CustomHatchModel.CachedMaterials;
			if (array2 == null)
			{
				SkinnedMeshRenderer[] componentsInChildren2 = useableDiveHatch.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
				foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren2)
				{
					Material sharedMaterial = skinnedMeshRenderer.sharedMaterial;
					if (sharedMaterial != null && sharedMaterial.shader != null && sharedMaterial.shader.name.Contains("MarmosetUBER") && !sharedMaterial.IsKeywordEnabled("FX_BUILDING"))
					{
						layer = skinnedMeshRenderer.gameObject.layer;
						array2 = CustomHatchModel.GetMaterials(sharedMaterial);
						break;
					}
				}
			}
			if (array2 == null)
			{
				continue;
			}
			Transform transform = useableDiveHatch.transform;
			while (transform.parent != null && transform.parent.GetComponent<BaseCell>() == null)
			{
				transform = transform.parent;
			}
			Transform transform2 = useableDiveHatch.transform.Find("ForcefieldHatch_CustomModel");
			GameObject gameObject = ((transform2 != null) ? transform2.gameObject : CustomHatchModel.Attach(transform, useableDiveHatch.transform, layer, array2));
			if (gameObject == null)
			{
				continue;
			}
			CustomHatchModel.Mount mount = CustomHatchModel.Align(gameObject.transform, useableDiveHatch.transform);
			if (placed && mount == CustomHatchModel.Mount.End && transform.name.StartsWith("BaseObservatoryHatch", StringComparison.Ordinal))
			{
				ObservatoryBuildTarget.Ensure(gameObject.transform);
			}
			gameObject.GetComponent<MeshRenderer>().sharedMaterials = array2;
			Renderer[] componentsInChildren3 = useableDiveHatch.GetComponentsInChildren<Renderer>(includeInactive: true);
			foreach (Renderer renderer in componentsInChildren3)
			{
				if (renderer.gameObject == gameObject)
				{
					continue;
				}
				if (renderer is SkinnedMeshRenderer)
				{
					renderer.enabled = false;
					continue;
				}
				foreach (string item in list)
				{
					if (renderer.name.StartsWith(item))
					{
						renderer.enabled = false;
						break;
					}
				}
			}
		}
	}

	internal static bool IsForcefield(BaseGhost ghost)
	{
		ConstructableBase componentInParent = ghost.GetComponentInParent<ConstructableBase>();
		if (componentInParent != null)
		{
			return componentInParent.techType == ForcefieldHatchPiece.TechType;
		}
		return false;
	}
}
