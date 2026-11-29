using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

using HarmonyLib;
using UWE;
using UnityEngine;
using UnityEngine.UI;

namespace HabitatPlatform
{
	public class PlatformInitializer: MonoBehaviour
	{
		static readonly AccessTools.FieldRef<BaseGhost, Base> targetBaseRef = AccessTools.FieldRefAccess<BaseGhost, Base>("targetBase");

		static readonly Vector3 floorPos = new (0.05f, 2.863f, 0.065f);
		static readonly Vector3 floorScale = new (42.44f, 0.1f, 34.51f);

		// the Base origin is placed one cell below the platform floor, so that the first empty
		// cell layer (the room layer) sits exactly on the floor plate
		public const float roomLayerOffset = 1.46f; // measured in game: room layer sits on the floor plate

		static readonly Vector3 firstFoundationPos = new
		(
			13.7f,
			floorPos.y + floorScale.y * 0.5f - Base.cellSize.y * Base.CellSize[1].y - roomLayerOffset,
			7.5f
		);

		static bool hierarchyLogged;

		IEnumerator Start()
		{
			yield return null; // wait for VFXConstructing to be initialized

			VFXConstructing vfx = null;
			Safe.run(() => vfx = GetComponentInChildren<VFXConstructing>(true), "find VFXConstructing");

			bool constructing = vfx && vfx.constructed < 1f;
			$"PlatformInitializer: constructed={(vfx? vfx.constructed: -1f)} constructing={constructing}".logInfo();

			if (!hierarchyLogged)
			{
				hierarchyLogged = true;
				("platform hierarchy:\n" + gameObject.hierarchyString(4)).logInfo();
			}

			if (constructing)
			{
				Safe.run(() => gameObject.AddComponent<RigidbodyKinematicFixer>(), "add RigidbodyKinematicFixer");
			}
			else
			{
				Safe.run(() => RigidbodyKinematicFixer.disablePhysics(gameObject), "disable physics");
			}

			// foundations are added to the platform's Base to have a grid to build on
			// (also when the platform was spawned directly, e.g. via console)
			yield return addFoundations();

			if (constructing && vfx)
			{
				float startTime = Time.time;

				while (vfx.constructed < 1f)
				{
					if (Time.time - startTime > 60f) // don't wait forever if construction got stuck
					{
						$"PlatformInitializer: construction is taking too long (constructed={vfx.constructed}), continuing".logWarn();
						break;
					}

					yield return null;
				}
			}

			Safe.run(addFloor, "add floor");
			Safe.run(processChildren, "process children");

			"PlatformInitializer: finished".logInfo();

			Destroy(this);
		}

		// the platform is based on the rocket base prefab which has no Base component at all,
		// so we create a Base object and fill it with foundations to have a grid to build on
		IEnumerator addFoundations()
		{
			// the platform already has the Base created by us (e.g. after loading a save)
			if (GetComponentsInChildren<Base>(true).Length > 0)
			{
				"addFoundations: platform already has a buildable Base, skipping".logInfo();
				yield break;
			}

			// load the foundation prefab first: the Base must be filled with cells in the same frame
			// it is created, otherwise components like BasePowerRelay fail on an empty base
			CoroutineTask<GameObject> task = CraftData.GetPrefabForTechTypeAsync(TechType.BaseFoundation);
			yield return task;

			GameObject foundationPrefab = task.GetResult();

			if (!foundationPrefab)
			{
				"addFoundations: foundation prefab not found".logError();
				yield break;
			}

			// use the same base prefab the game uses for base ghosts
			GameObject basePrefab = BaseGhost.GetBasePrefab();

			if (!basePrefab)
			{
				yield return BaseGhost.InitializeAsync();
				basePrefab = BaseGhost.GetBasePrefab();
			}

			if (!basePrefab)
			{
				"addFoundations: Base prefab not found".logError();
				yield break;
			}

			GameObject baseObject = null;
			Safe.run(() => baseObject = Instantiate(basePrefab), "instantiate Base");

			if (!baseObject)
				yield break;

			Base platformBase = baseObject.GetComponent<Base>();

			if (!platformBase)
			{
				"addFoundations: created Base object has no Base component".logError();
				Destroy(baseObject);
				yield break;
			}

			Safe.run(() => LargeWorld.main?.streamer.cellManager.RegisterEntity(baseObject), "register Base entity");

			baseObject.transform.SetParent(transform, false);
			baseObject.transform.localPosition = firstFoundationPos;

			GameObject foundation = null;
			Safe.run(() => foundation = Instantiate(foundationPrefab), "instantiate foundation ghost");

			if (!foundation)
				yield break;

			ConstructableBase csBase = foundation.GetComponent<ConstructableBase>();
			BaseGhost baseGhost = csBase?.model?.GetComponent<BaseGhost>();

			if (!csBase || !baseGhost)
			{
				"addFoundations: ConstructableBase/BaseGhost not found".logError();
				Destroy(foundation);
				yield break;
			}

			Safe.run(() =>
			{
				Base ghostBase = baseGhost.GhostBase;
				ghostBase.SetSize(Base.CellSize[2]);
				ghostBase.SetCell(Int3.zero, Base.CellType.Foundation);

				targetBaseRef(baseGhost) = platformBase;
				csBase.transform.SetParent(platformBase.transform, false);
			}, "setup foundation ghost");

			int added = 0;

			for (int x = 0; x < 4; x++)
			{
				for (int z = 0; z < 3; z++)
				{
					bool ok = Safe.run(() =>
					{
						csBase.transform.localPosition = new Vector3(-10f * x, 0f, -10f * z);

						Base ghostBase = baseGhost.GhostBase;
						baseGhost.targetOffset = platformBase.WorldToGrid(baseGhost.transform.position);
						platformBase.CopyFrom(ghostBase, ghostBase.Bounds, baseGhost.targetOffset); // actual foundation creating
					}, $"add foundation ({x},{z})");

					if (ok)
						added++;
				}
			}

			$"addFoundations: added {added} foundations".logInfo();

			if (baseObject)
			{
				Int3.Bounds bounds = platformBase.Bounds;

				string info =
					$"base object: pos={baseObject.transform.position.ToString("F2")} " +
					$"cellBounds={bounds.mins}..{bounds.maxs} anchor={platformBase.GetAnchor()}";

				info.logInfo();
			}

			Destroy(foundation);
		}

		void addFloor()
		{
			GameObject floorPrefab = ModPrefab.loadAsset<GameObject>("floor");

			if (!floorPrefab)
			{
				"addFloor: floor prefab not found in asset bundle".logWarn();
				return;
			}

			GameObject floor = Instantiate(floorPrefab, transform);
			floor.transform.localPosition = floorPos;
			floor.transform.localRotation = Quaternion.identity;
			floor.transform.localScale = floorScale;

			$"addFloor: pos={floor.transform.position.ToString("F2")} scale={floorScale}".logInfo();

			Renderer renderer = floor.GetComponent<Renderer>();

			if (renderer && renderer.material)
			{
				Material material = renderer.material;

				try
				{
					material.shader = Shader.Find("MarmosetUBER");
					material.DisableKeyword("UWE_LIGHTMAP");
					material.DisableKeyword("_EMISSION");
					material.DisableKeyword("_NORMALMAP");

					material.SetTexture("_SpecTex", material.GetTexture("_MainTex"));
					material.SetTextureScale("_SpecTex", material.mainTextureScale);
					material.SetTextureScale("_BumpMap", material.mainTextureScale);
				}
				catch (Exception e)
				{
					$"addFloor: failed to setup material: {e}".logWarn();
				}

				SkyApplier skyApplier = GetComponent<SkyApplier>();

				if (skyApplier)
				{
					skyApplier.renderers = skyApplier.renderers.Append(renderer).ToArray();
					skyApplier.RefreshDirtySky();
				}

				floor.ensureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
				Patches.addIgnored(floor.GetComponent<Collider>());
			}
		}

		void processChildren()
		{
			GameObject constructorPlatform = gameObject.child("Base/RocketConstructorPlatform");

			if (constructorPlatform)
				constructorPlatform.SetActive(true); // to enable colliders for terminal

			// disabling building and customization screens
			GameObject guiScreen = gameObject.child("Base/BuildTerminal/GUIScreen");

			if (!guiScreen)
			{
				"processChildren: terminal screen not found".logWarn();
			}
			else
			{
				uGUI_RocketBuildScreen rocketBuildScreen = guiScreen.GetComponent<uGUI_RocketBuildScreen>();

				if (rocketBuildScreen)
				{
					if (rocketBuildScreen.buildScreen)
						rocketBuildScreen.buildScreen.SetActive(false);

					if (rocketBuildScreen.customizeScreen)
						rocketBuildScreen.customizeScreen.SetActive(false);

					if (rocketBuildScreen.buildAnimationScreen)
					{
						rocketBuildScreen.buildAnimationScreen.SetActive(true);

						foreach (Image image in rocketBuildScreen.buildAnimationScreen.GetComponentsInChildren<Image>(true))
							image.enabled = false;
					}
				}

				uGUI_BuildBotScreen buildBotScreen = guiScreen.GetComponent<uGUI_BuildBotScreen>();

				if (buildBotScreen)
				{
					buildBotScreen.enabled = false;

					if (buildBotScreen.constructingText)
						buildBotScreen.constructingText.text = "";
				}
			}

			// ignoring platform colliders for builder so they don't interfere with building
			GameObject collisions = gameObject.child("Base/BaseCollisions");

			if (collisions)
			{
				foreach (Transform child in collisions.transform)
					Patches.addIgnored(child.GetComponents<Collider>());
			}

			// ignoring colliders for outer ladders
			GameObject ladders = gameObject.child("Base/Triggers");

			if (ladders)
			{
				for (int i = 1; i <= 6; i++)
				{
					GameObject ladder = ladders.child($"outerLadders{i}");

					if (ladder)
						Patches.addIgnored(ladder.GetComponentsInChildren<Collider>(true));
				}
			}

			"processChildren: done".logInfo();
		}

		// component that enables physics right after construction, so the platform can fall into the water
		// component disables physics during the construction and for already constructed platforms
		class RigidbodyKinematicFixer: MonoBehaviour
		{
			Rigidbody rb;

			float timeBuildCompleted;
			const float delayForDisablingPhysics = 5f;

			public static Rigidbody disablePhysics(GameObject go)
			{
				Rigidbody rb = go.GetComponent<Rigidbody>();

				if (!rb)
					return null;

				rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
				rb.isKinematic = true;

				return rb;
			}

			void Awake() => rb = disablePhysics(gameObject);

			void SubConstructionComplete()
			{
				if (!rb)
					return;

				rb.isKinematic = false;
				timeBuildCompleted = Time.time;
			}

			void FixedUpdate()
			{
				if (rb && !rb.isKinematic && timeBuildCompleted + delayForDisablingPhysics < Time.time && (rb.velocity.sqrMagnitude < 0.5f || timeBuildCompleted + 20f < Time.time))
				{
					rb.isKinematic = true;
					Destroy(this);
				}
			}
		}
	}
}
