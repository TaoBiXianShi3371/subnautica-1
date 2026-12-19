using System;
using System.Collections.Generic;
using UnityEngine;

namespace ForcefieldHatches;

internal static class ContainmentHatch
{
	public const float RadiusScale = 0.68f;

	private const float DepthScale = 0.38f;

	public static bool TryMount(UseableDiveHatch hatch, out Vector3 center)
	{
		string name = hatch.name;
		if (name.StartsWith("BaseLargeRoomWaterParkHatchShort", StringComparison.Ordinal))
		{
			center = new Vector3(2.02f, 0f, 0f);
		}
		else if (name.StartsWith("BaseLargeRoomWaterParkHatch", StringComparison.Ordinal))
		{
			center = new Vector3(2.52f, 0f, 0f);
		}
		else
		{
			if (!name.StartsWith("BaseWaterParkHatch", StringComparison.Ordinal))
			{
				center = default(Vector3);
				return false;
			}
			center = new Vector3(2.55f, -0.055f, 0f);
		}
		return hatch.isForWaterPark;
	}

	internal static void ApplyInteriorLighting(GameObject model, SubRoot room)
	{
		SkyApplier skyApplier = model.GetComponent<SkyApplier>();
		if (skyApplier == null)
		{
			skyApplier = model.AddComponent<SkyApplier>();
		}
		skyApplier.renderers = new Renderer[1] { model.GetComponent<MeshRenderer>() };
		skyApplier.dynamic = false;
		skyApplier.emissiveFromPower = true;
		skyApplier.SetSky(Skies.BaseInterior);
		if (room.interiorSky != null && skyApplier.InspectorApplySky != room.interiorSky)
		{
			skyApplier.SetCustomSky(room.interiorSky);
		}
	}

	public static GameObject Attach(UseableDiveHatch hatch, List<Renderer> hidden, out Vector3 center)
	{
		if (!TryMount(hatch, out center) || !Plugin.CustomModelEnabled.Value || !Plugin.CustomReplaceDome.Value || !CustomHatchModel.Available)
		{
			return null;
		}
		Transform transform = hatch.transform;
		Transform transform2 = transform.Find("BaseCorridorHatch/models/AlienContainmentPortal");
		MeshRenderer meshRenderer = ((transform2 != null) ? transform2.GetComponent<MeshRenderer>() : null);
		if (meshRenderer == null)
		{
			return null;
		}
		Material[] array = CustomHatchModel.CachedMaterials;
		if (array == null)
		{
			Material sharedMaterial = meshRenderer.sharedMaterial;
			if (sharedMaterial == null || sharedMaterial.shader == null || !sharedMaterial.shader.name.Contains("MarmosetUBER") || sharedMaterial.IsKeywordEnabled("FX_BUILDING"))
			{
				return null;
			}
			array = CustomHatchModel.GetMaterials(sharedMaterial);
		}
		if (array == null)
		{
			return null;
		}
		Transform transform3 = transform.Find("ForcefieldHatch_CustomModel");
		GameObject gameObject = ((transform3 != null) ? transform3.gameObject : CustomHatchModel.Attach(transform, transform, meshRenderer.gameObject.layer, array));
		if (gameObject == null)
		{
			return null;
		}
		gameObject.transform.localPosition = center - Vector3.right * (CustomHatchModel.Mesh.bounds.center.x * 0.38f);
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.localScale = new Vector3(0.38f, 0.68f, 0.68f);
		MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
		component.sharedMaterials = array;
		component.enabled = true;
		Renderer[] componentsInChildren = transform2.parent.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer.enabled && (!(renderer != meshRenderer) || renderer is SkinnedMeshRenderer))
			{
				hidden?.Add(renderer);
				renderer.enabled = false;
			}
		}
		return gameObject;
	}
}
