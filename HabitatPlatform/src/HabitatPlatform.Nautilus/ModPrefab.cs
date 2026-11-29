using System;
using System.IO;
using System.Linq;

using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;

using UnityEngine;

namespace HabitatPlatform
{
	public class HabitatPlatformTag: MonoBehaviour {}

	static class ModPrefab
	{
		public static TechType techType { get; private set; } = TechType.None;

		static AssetBundle bundle;

		const float dx = 0.024f, dy = 0.030f;

		static readonly Vector3[] engineOffsets =
		{
			new ( dx, -dy, 0f),
			new ( dx,  dy, 0f),
			new (-dx,  dy, 0f),
			new (-dx, -dy, 0f)
		};

		public static void register()
		{
			loadBundle();

			Sprite icon = loadIcon();

			// display name and description come from the language files
			// (keys "HabitatPlatform" and "Tooltip_HabitatPlatform")
			PrefabInfo info = PrefabInfo.WithTechType
			(
				"HabitatPlatform",
				null,
				null,
				"English",
				true // unlock at start for now, so it can be tested easily
			);

			if (icon)
				info = info.WithIcon(icon);

			CustomPrefab prefab = new(info);
			prefab.SetGameObject(new CloneTemplate(info, TechType.RocketBase) { ModifyPrefab = modifyPrefab });

			prefab.SetRecipe(new RecipeData
			(
				new Ingredient(TechType.TitaniumIngot, 2),
				new Ingredient(TechType.ComputerChip, 1),
				new Ingredient(TechType.Lead, 4)
			))
			.WithFabricatorType(CraftTree.Type.Constructor)
			.WithStepsToFabricatorTab("Platforms");

			addPlatformsTab(icon);
			prefab.Register();

			techType = info.TechType;

			CraftDataHandler.AddToGroup(TechGroup.Constructor, TechCategory.Constructor, techType);

			$"registered {techType} (class ID: {info.ClassID}, prefab: {info.PrefabFileName})".logInfo();
		}

		static void addPlatformsTab(Sprite icon)
		{
			try
			{
				CraftTreeHandler.AddTabNode(CraftTree.Type.Constructor, "Platforms", Localization.get("Platforms"), icon);
			}
			catch (Exception e)
			{
				$"failed to add 'Platforms' tab: {e}".logError();
			}
		}

		static void loadBundle()
		{
			string path = Path.Combine(Plugin.ModFolder, "assets", "habitatplatform.assets");

			try
			{
				if (!File.Exists(path))
				{
					$"asset bundle not found: {path}".logError();
					return;
				}

				bundle = AssetBundle.LoadFromFile(path);
				$"asset bundle loaded ({(bundle? "ok": "null")})".logInfo();
			}
			catch (Exception e)
			{
				$"failed to load asset bundle: {e}".logError();
			}
		}

		static Sprite loadIcon()
		{
			try
			{
				string path = Path.Combine(Plugin.ModFolder, "assets", "habitatplatform.png");
				return File.Exists(path)? ImageUtils.LoadSpriteFromFile(path): null;
			}
			catch (Exception e)
			{
				$"failed to load icon: {e}".logWarn();
				return null;
			}
		}

		public static T loadAsset<T>(string name) where T: UnityEngine.Object
		{
			try
			{
				return bundle? bundle.LoadAsset<T>(name): null;
			}
			catch (Exception e)
			{
				$"failed to load asset '{name}': {e}".logError();
				return null;
			}
		}

		static void modifyPrefab(GameObject prefab)
		{
			$"modifying prefab {prefab.name}".logDbg();

			prefab.AddComponent<HabitatPlatformTag>();
			prefab.AddComponent<PlatformInitializer>();

			Safe.run(() => logComponents(prefab), "log components");

			Safe.run(() => adjustPlatform(prefab), "adjust platform");
			Safe.run(() => removeRocketStuff(prefab), "remove rocket stuff");
			Safe.run(() => fixLightmap(prefab), "fix lightmap");
			Safe.run(() => cleanupSkyAppliers(prefab), "cleanup sky appliers");
		}

		static void logComponents(GameObject prefab)
		{
			$"root components: {prefab.componentList()}".logInfo();

			GameObject baseChild = prefab.child("Base");
			$"Base child: {(baseChild? "found": "NOT FOUND")}".logInfo();

			if (baseChild)
				$"Base child components: {baseChild.componentList()}".logInfo();

			string info =
				$"HasConstructable: {prefab.GetComponent<Constructable>() != null}, " +
				$"HasBase: {prefab.GetComponentInChildren<Base>(true) != null}, " +
				$"HasVFXConstructing: {prefab.GetComponentInChildren<VFXConstructing>(true) != null}, " +
				$"HasRigidbody: {prefab.GetComponent<Rigidbody>() != null}";

			info.logInfo();
		}

		// the platform mesh itself: move engines to the corners, remove barrels
		static void adjustPlatform(GameObject prefab)
		{
			GameObject platform = prefab.child("Base/rocketship_platform/Rocket_Geo/Rocketship_platform");

			if (!platform)
			{
				"platform mesh not found (Base/rocketship_platform/Rocket_Geo/Rocketship_platform)".logError();
				return;
			}

			for (int i = 1; i <= 4; i++)
			{
				Transform engine = platform.transform.Find($"Rocketship_platform_power_0{i}");

				if (engine)
					engine.localPosition = engineOffsets[i - 1];
				else
					$"engine {i} not found".logWarn();
			}

			for (int i = 1; i <= 4; i++)
				platform.destroyChild($"rocketship_platform_barrel_01_0{i}");

			// removing inner ladders with colliders
			GameObject triggers = prefab.child("Base/Triggers");

			if (triggers)
			{
				for (int i = 1; i <= 4; i++)
					triggers.destroyChild($"innerLadder{i}");
			}

			// removing collider for barrels
			GameObject collision = prefab.child("Base/RocketConstructorPlatform/Model/Collision");

			if (collision)
			{
				BoxCollider[] colliders = collision.GetComponents<BoxCollider>();

				if (colliders.Length > 1)
					UnityEngine.Object.DestroyImmediate(colliders[1]);
			}
		}

		static void removeRocketStuff(GameObject prefab)
		{
			prefab.destroyChildren
			(
				"Base_Ladder", "Stage01", "Stage02", "Stage03",
				"ElevatorPosition_Top", "ElevatorPosition_Bottom",
				"AudioHolder", "AtmosphereVolume", "EndSequence", "SkyBaseGlass", "SkyBaseInterior"
			);

			prefab.destroyComponent<Rocket>();
			prefab.destroyComponent<GameInfoIcon>();
			prefab.destroyComponent<PingInstance>();
			prefab.destroyComponent<RocketPreflightCheckManager>();
			prefab.destroyComponentsInChildren<RocketConstructor>();
		}

		static void fixLightmap(GameObject prefab)
		{
			Texture2D lightmap = loadAsset<Texture2D>("platform_lightmap");

			if (!lightmap)
			{
				"platform_lightmap texture not found in bundle".logWarn();
				return;
			}

			foreach (Renderer renderer in prefab.GetComponentsInChildren<Renderer>(true))
			{
				foreach (Material material in renderer.materials)
				{
					if (material && material.GetTexture("_Lightmap")?.name == "Rocketship_exterior_platform_lightmap")
						material.SetTexture("_Lightmap", lightmap);
				}
			}
		}

		static void cleanupSkyAppliers(GameObject prefab)
		{
			SkyApplier[] skyAppliers = prefab.GetComponents<SkyApplier>();

			if (skyAppliers.Length == 0)
				return;

			skyAppliers[0].renderers = skyAppliers[0].renderers.Where(rend => rend != null).ToArray();

			for (int i = 1; i < skyAppliers.Length; i++) // keep only first one, others are for the interior
				UnityEngine.Object.DestroyImmediate(skyAppliers[i]);
		}
	}
}
