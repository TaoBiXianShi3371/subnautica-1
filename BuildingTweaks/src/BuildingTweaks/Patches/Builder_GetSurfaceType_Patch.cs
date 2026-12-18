using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace BuildingTweaks.Patches;

[HarmonyPatch]
internal class Builder_GetSurfaceType_Patch
{
	[HarmonyPatch(typeof(Builder), "GetSurfaceType")]
	[HarmonyPostfix]
	public static void Postfix(ref SurfaceType __result)
	{
		try
		{
			List<SurfaceType> allowedSurfaceTypes = GameAccess.BuilderAllowedSurfaceTypes();
			if (allowedSurfaceTypes == null)
			{
				return;
			}

			switch (__result)
			{
				case SurfaceType.Ceiling:
					if (allowedSurfaceTypes.Contains(SurfaceType.Ceiling))
					{
						return;
					}
					if (allowedSurfaceTypes.Contains(SurfaceType.Ground))
					{
						__result = SurfaceType.Ground;
						return;
					}
					if (allowedSurfaceTypes.Contains(SurfaceType.Wall))
					{
						__result = SurfaceType.Wall;
						return;
					}
					break;
				case SurfaceType.Ground:
					if (allowedSurfaceTypes.Contains(SurfaceType.Ground))
					{
						return;
					}
					if (allowedSurfaceTypes.Contains(SurfaceType.Ceiling))
					{
						__result = SurfaceType.Ceiling;
						return;
					}
					if (allowedSurfaceTypes.Contains(SurfaceType.Wall))
					{
						__result = SurfaceType.Wall;
						return;
					}
					break;
				case SurfaceType.Wall:
					return;
			}

			ErrorMessage.AddMessage(Localization.Translate("Unknown Wall Situation"));
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Builder_GetSurfaceType_Patch.Postfix", ex);
		}
	}

	[HarmonyPatch(typeof(Builder), "SetPlaceOnSurface")]
	[HarmonyPrefix]
	public static void Prefix(RaycastHit hit)
	{
		try
		{
			List<SurfaceType> allowedSurfaceTypes = GameAccess.BuilderAllowedSurfaceTypes();
			GameObject prefab = GameAccess.BuilderPrefab();
			if (allowedSurfaceTypes == null || prefab == null)
			{
				return;
			}

			float normalY = hit.normal.y;
			SurfaceType realSurfaceType = normalY < -0.33f ? SurfaceType.Ceiling : (normalY < 0.33f ? SurfaceType.Wall : SurfaceType.Ground);
			Vector3 localScale = prefab.transform.localScale;
			Vector3 ghostScale = GameAccess.BuilderGhostModelScale();

			switch (realSurfaceType)
			{
				case SurfaceType.Ground:
					if (allowedSurfaceTypes.Contains(SurfaceType.Ground) || allowedSurfaceTypes.Contains(SurfaceType.Wall))
					{
						if (localScale.y < 0f)
						{
							localScale = new Vector3(localScale.x, localScale.y * -1f, localScale.z);
						}
						if (ghostScale.y < 0f)
						{
							ghostScale = new Vector3(ghostScale.x, ghostScale.y * -1f, ghostScale.z);
						}
					}
					else if (allowedSurfaceTypes.Contains(SurfaceType.Ceiling))
					{
						if (localScale.y > 0f)
						{
							localScale = new Vector3(localScale.x, localScale.y * -1f, localScale.z);
						}
						if (ghostScale.y > 0f)
						{
							ghostScale = new Vector3(ghostScale.x, ghostScale.y * -1f, ghostScale.z);
						}
						if (!GameAccess.BuilderForceUpright())
						{
							GameAccess.BuilderForceUpright() = true;
						}
					}
					break;
				case SurfaceType.Ceiling:
					if (allowedSurfaceTypes.Contains(SurfaceType.Ceiling) || allowedSurfaceTypes.Contains(SurfaceType.Wall))
					{
						if (localScale.y < 0f)
						{
							localScale = new Vector3(localScale.x, localScale.y * -1f, localScale.z);
						}
						if (ghostScale.y < 0f)
						{
							ghostScale = new Vector3(ghostScale.x, ghostScale.y * -1f, ghostScale.z);
						}
					}
					else if (allowedSurfaceTypes.Contains(SurfaceType.Ground))
					{
						if (localScale.y > 0f)
						{
							localScale = new Vector3(localScale.x, localScale.y * -1f, localScale.z);
						}
						if (ghostScale.y > 0f)
						{
							ghostScale = new Vector3(ghostScale.x, ghostScale.y * -1f, ghostScale.z);
						}
						if (!GameAccess.BuilderForceUpright())
						{
							GameAccess.BuilderForceUpright() = true;
						}
					}
					break;
				case SurfaceType.Wall:
					break;
				default:
					ErrorMessage.AddMessage(Localization.Translate("Unknown Wall Situation"));
					break;
			}

			prefab.transform.localScale = localScale;
			GameAccess.BuilderGhostModelScale() = ghostScale;
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Builder_GetSurfaceType_Patch.Prefix", ex);
		}
	}

	[HarmonyPatch(typeof(GrowingPlant), "SetScale")]
	[HarmonyPostfix]
	public static void Postfix(GrowingPlant __instance, Transform tr, float progress)
	{
		try
		{
			if (__instance == null || tr == null)
			{
				return;
			}

			if (Math.Abs(progress - 1f) > 0.01f || tr == GameAccess.GrowingPlantGrowingTransform(__instance))
			{
				return;
			}

			Plantable seed = __instance.seed;
			if (seed == null)
			{
				return;
			}

			Planter planter = seed.currentPlanter;
			if (planter == null)
			{
				return;
			}

			Transform planterTransform = planter.transform;
			if (planterTransform == null || planterTransform.localScale.y >= 0f)
			{
				return;
			}

			if (tr.localScale.y < 0f)
			{
				return;
			}

			Vector3 localScale = tr.localScale;
			localScale = new Vector3(localScale.x, localScale.y * -1f, localScale.z);
			tr.localScale = localScale;

			VFXPassYboundsToMat passYbounds = GameAccess.GrowingPlantPassYbounds(__instance);
			if (passYbounds != null)
			{
				passYbounds.UpdateWavingScale(tr.localScale);
			}
			else
			{
				VFXScaleWaving wavingScaler = GameAccess.GrowingPlantWavingScaler(__instance);
				if (wavingScaler != null)
				{
					wavingScaler.UpdateWavingScale(tr.localScale);
				}
			}
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Builder_GetSurfaceType_Patch.GrowingPlantPostfix", ex);
		}
	}
}
