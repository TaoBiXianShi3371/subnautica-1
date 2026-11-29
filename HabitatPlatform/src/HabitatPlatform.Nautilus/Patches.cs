using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using HarmonyLib;
using UnityEngine;

namespace HabitatPlatform
{
	static class Patches
	{
		static readonly HashSet<Collider> ignoredColliders = new();

		static readonly FieldInfo ghostModelField = typeof(Builder).GetField("ghostModel", BindingFlags.Static | BindingFlags.NonPublic);

		static GameObject ghostModel => ghostModelField?.GetValue(null) as GameObject;

		public static void addIgnored(Collider collider)
		{
			if (collider)
				ignoredColliders.Add(collider);
		}

		public static void addIgnored(IEnumerable<Collider> colliders)
		{
			foreach (Collider collider in colliders)
				addIgnored(collider);
		}

		public static void clearIgnored() => ignoredColliders.Clear();

		public static void apply()
		{
			Harmony harmony = new(Plugin.Guid);

			patch(harmony, AccessTools.Method(typeof(Builder), "GetOverlappedColliders",
					new[] { typeof(Vector3), typeof(Quaternion), typeof(Vector3), typeof(int), typeof(QueryTriggerInteraction), typeof(List<Collider>) }),
				postfix: nameof(builderGetOverlappedCollidersPostfix));

			patch(harmony, AccessTools.Method(typeof(Constructor), "GetItemSpawnPoint", new[] { typeof(TechType) }),
				prefix: nameof(constructorGetItemSpawnPointPrefix));

			// diagnostics for face pieces (hatches, windows, reinforcements)
			patch(harmony, AccessTools.Method(typeof(Base), "CanSetFace", new[] { typeof(Base.Face), typeof(Base.FaceType) }),
				postfix: nameof(canSetFacePostfix));

			patch(harmony, AccessTools.Method(typeof(BaseAddFaceGhost), "UpdatePlacement"),
				postfix: nameof(faceGhostUpdatePlacementPostfix));

			// Base.PickFace marches the ray through the cell grid and picks the wrong face when the
			// camera is inside the base bounds (which is always the case on the platform deck).
			// For platform bases we take the face from the collider hit instead.
			patch(harmony, AccessTools.Method(typeof(Base), "PickFace", new[] { typeof(Transform), typeof(Base.Face).MakeByRefType() }),
				prefix: nameof(pickFacePrefix));

			// diagnostics: why the placement is still not allowed (red ghost)
			patch(harmony, AccessTools.Method(typeof(Builder), "UpdateAllowed"), postfix: nameof(builderUpdateAllowedPostfix));
			patch(harmony, AccessTools.Method(typeof(Builder), "GetObstacles"), postfix: nameof(builderGetObstaclesPostfix));
			patch(harmony, AccessTools.Method(typeof(Builder), "TryPlace"), postfix: nameof(builderTryPlacePostfix));

			// the platform root has ImmuneToPropulsioncannon (an IObstacle), so every collider under
			// the platform - including the base pieces built on it - resolves to the platform as an
			// obstacle. That made everything red when placed on the deck.
			patch(harmony, AccessTools.Method(typeof(Builder), "FindObstacle", new[] { typeof(GameObject) }),
				postfix: nameof(findObstaclePostfix));

			// BaseSurfaceModel picks the above-water hatch model when the hatch is 1m above the water,
			// which is always the case on the platform. Force the underwater (dive) hatch model.
			patch(harmony, AccessTools.Method(typeof(BaseSurfaceModel), "Start"), postfix: nameof(baseSurfaceModelStartPostfix));

			// same for the placement ghost: the ghost itself is not under the platform,
			// so its target base is checked instead
			MethodInfo buildModel = typeof(BaseSurfaceModel)
				.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
				.FirstOrDefault(method => method.Name.EndsWith("BuildModel"));

			patch(harmony, buildModel, postfix: nameof(baseSurfaceModelBuildModelPostfix));

			// no support pillars under the rooms built on the platform
			patch(harmony, AccessTools.Method(typeof(BaseFoundationPiece), "IBaseAccessoryGeometry.BuildGeometry",
					new[] { typeof(Base), typeof(bool) }),
				prefix: nameof(baseFoundationPieceBuildGeometryPrefix));
		}

		static bool baseFoundationPieceBuildGeometryPrefix(BaseFoundationPiece __instance, Base baseComp)
		{
			if (!baseComp || !baseComp.GetComponentInParent<HabitatPlatformTag>())
				return true;

			if (__instance.pillars != null)
			{
				foreach (BaseFoundationPiece.Pillar pillar in __instance.pillars)
				{
					if (pillar.root)
						pillar.root.SetActive(false);
				}
			}

			return false; // skip the vanilla pillar generation
		}

		static void baseSurfaceModelStartPostfix(BaseSurfaceModel __instance)
		{
			if (!__instance.GetComponentInParent<HabitatPlatformTag>())
				return;

			flipToUnderwater(__instance);

			// the game may toggle the models again later (base rebuild, ghost model, ...),
			// so keep the underwater variant active
			if (!__instance.GetComponent<UnderwaterHatchFix>())
				__instance.gameObject.AddComponent<UnderwaterHatchFix>();

			"hatch: using the underwater model".logInfo();
		}

		static void baseSurfaceModelBuildModelPostfix(BaseSurfaceModel __instance, bool isGhost)
		{
			// placed hatches on the platform (also the deconstruction ghost)
			if (__instance.GetComponentInParent<HabitatPlatformTag>() || isGhost && ghostTargetsPlatform())
				flipToUnderwater(__instance);
		}

		static bool ghostTargetsPlatform()
		{
			GameObject ghost = Patches.ghostModel;
			BaseGhost baseGhost = ghost? ghost.GetComponentInChildren<BaseGhost>(): null;
			Base targetBase = baseGhost? baseGhost.TargetBase: null;

			return targetBase && targetBase.GetComponentInParent<HabitatPlatformTag>();
		}

		static void flipToUnderwater(BaseSurfaceModel model)
		{
			if (model.aboveWaterModel)
				model.aboveWaterModel.SetActive(false);

			if (model.underWaterModel)
				model.underWaterModel.SetActive(true);
		}

		static void findObstaclePostfix(ref GameObject __result)
		{
			if (__result && __result.GetComponent<HabitatPlatformTag>())
				__result = null;
		}

		static int lastAllowedLogFrame = -1;
		static int lastObstaclesLogFrame = -1;

		static void builderUpdateAllowedPostfix(bool __result)
		{
			if (!isBuildingOnPlatform() || Time.frameCount == lastAllowedLogFrame)
				return;

			lastAllowedLogFrame = Time.frameCount;

			$"update allowed: result={__result} techType={Builder.lastTechType} canPlace={Builder.canPlace}".logDbg();
		}

		static void builderGetObstaclesPostfix(List<GameObject> results)
		{
			if (!isBuildingOnPlatform() || Time.frameCount == lastObstaclesLogFrame)
				return;

			lastObstaclesLogFrame = Time.frameCount;

			string obstacles = results == null || results.Count == 0?
				"none": string.Join(", ", results.Select(go => go? go.name: "null").ToArray());

			$"obstacles: {obstacles}".logDbg();
		}

		static void builderTryPlacePostfix(bool __result)
		{
			if (!isBuildingOnPlatform())
				return;

			$"try place: result={__result} techType={Builder.lastTechType}".logDbg();
		}

		static readonly int placeLayerMask = ~((1 << LayerMask.NameToLayer("Player")) | (1 << LayerMask.NameToLayer("Trigger")));

		static bool pickFacePrefix(Base __instance, Transform camera, out Base.Face face, ref bool __result)
		{
			face = default;

			if (!__instance || !camera || !__instance.GetComponentInParent<HabitatPlatformTag>())
				return true;

			// only face pieces (hatch, window, reinforcement); other ghosts (ladders, corridors)
			// expect different faces and keep using the vanilla logic
			BaseGhost ghost = Patches.ghostModel ? Patches.ghostModel.GetComponentInChildren<BaseGhost>(): null;

			if (ghost is not BaseAddFaceGhost faceGhost)
				return true;

			if (!Physics.Raycast(camera.position, camera.forward, out RaycastHit hit, 30f, placeLayerMask, QueryTriggerInteraction.Ignore))
				return true;

			if (hit.collider.GetComponentInParent<Base>() != __instance)
				return true;

			Vector3 localNormal = __instance.transform.InverseTransformDirection(hit.normal);
			Base.Direction direction = Base.NormalToDirection(localNormal);
			Int3 cell = __instance.WorldToGrid(hit.point - hit.normal * 0.4f);

			if (!__instance.IsCellValid(cell))
				return true;

			Base.Face candidate = new(cell, direction);

			if (!__instance.CanSetFace(candidate, faceGhost.faceType))
				return true; // let the game decide

			face = candidate;
			__result = true;

			$"pick face (platform): cell={cell} dir={direction} normal={hit.normal.ToString("F2")}".logDbg();

			return false;
		}

		static void patch(Harmony harmony, MethodInfo target, string prefix = null, string postfix = null)
		{
			if (target == null)
			{
				$"patch target not found ({prefix ?? postfix})".logError();
				return;
			}

			try
			{
				harmony.Patch(target,
					prefix == null? null: new HarmonyMethod(typeof(Patches).GetMethod(prefix, BindingFlags.Static | BindingFlags.NonPublic)),
					postfix == null? null: new HarmonyMethod(typeof(Patches).GetMethod(postfix, BindingFlags.Static | BindingFlags.NonPublic)));

				$"patched {target.DeclaringType?.Name}.{target.Name}".logDbg();
			}
			catch (Exception e)
			{
				$"failed to patch {target.DeclaringType?.Name}.{target.Name}: {e}".logError();
			}
		}

		static bool isBuildingOnPlatform()
		{
			GameObject ghost = Patches.ghostModel;

			if (!ghost)
				return false;

			BaseGhost baseGhost = ghost.GetComponent<BaseGhost>();
			Base targetBase = baseGhost? baseGhost.TargetBase: null;

			return targetBase && targetBase.GetComponentInParent<HabitatPlatformTag>();
		}

		// the platform's own colliders must not block building on it
		static void builderGetOverlappedCollidersPostfix(List<Collider> results)
		{
			if (!isBuildingOnPlatform())
				return;

			results.RemoveAll(collider => collider &&
				(ignoredColliders.Contains(collider) || isPlatformStructure(collider)));
		}

		// colliders that belong to the platform itself (hull, deck, terminal),
		// but not to the base built on it (rooms, corridors)
		static bool isPlatformStructure(Collider collider)
		{
			if (!collider.GetComponentInParent<HabitatPlatformTag>())
				return false;

			return collider.GetComponentInParent<Base>() == null;
		}

		// the platform is spawned at the same place as the rocket base
		static bool constructorGetItemSpawnPointPrefix(Constructor __instance, TechType techType, ref Transform __result)
		{
			if (techType != ModPrefab.techType)
				return true;

			__result = __instance.GetItemSpawnPoint(TechType.RocketBase);
			return false;
		}

		static int lastHatchLogFrame = -1;
		static int lastFaceGhostLogFrame = -1;

		// diagnostics: why a hatch can't be placed on the platform
		static void canSetFacePostfix(Base __instance, Base.Face srcStart, Base.FaceType faceType, bool __result)
		{
			if (faceType != Base.FaceType.Hatch)
				return;

			if (!__instance || !__instance.GetComponentInParent<HabitatPlatformTag>())
				return;

			if (Time.frameCount == lastHatchLogFrame)
				return;

			lastHatchLogFrame = Time.frameCount;

			string cellType = __instance.GetCell(srcStart.cell).ToString();
			string faceNow = __instance.GetFace(srcStart).ToString();

			$"hatch check: cell={srcStart.cell} dir={srcStart.direction} cellType={cellType} face={faceNow} allowed={__result} basePosY={__instance.transform.position.y:F2}".logDbg();
		}

		static void faceGhostUpdatePlacementPostfix(BaseGhost __instance, bool __result, bool positionFound, bool geometryChanged)
		{
			if (__instance is not BaseAddFaceGhost)
				return;

			Base targetBase = __instance.TargetBase;

			if (!targetBase || !targetBase.GetComponentInParent<HabitatPlatformTag>())
				return;

			if (Time.frameCount == lastFaceGhostLogFrame)
				return;

			lastFaceGhostLogFrame = Time.frameCount;

			string info =
				$"face ghost: result={__result} positionFound={positionFound} geometryChanged={geometryChanged} " +
				$"targetBase={(targetBase? targetBase.name: "null")} basePos={targetBase.transform.position.ToString("F2")} " +
				$"ghostPos={__instance.transform.position.ToString("F2")} " +
				$"playerPos={(Player.main? Player.main.transform.position.ToString("F2"): "null")}";

			info.logInfo();
		}
	}
}
