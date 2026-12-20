using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using FMODUnity;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using NautilusExpander;
using UWE;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using Object = UnityEngine.Object;

namespace AncientSword;

internal class SwordPrefab : ModPrefab_Craftable
{
	public static TechType TechTypeID { get; private set; }

	[SetsRequiredMembers]
	internal SwordPrefab()
		: base(
			"AncientSword",
			"Ancient Sword",
			"An ancient sword from Earth.\nFound in an ancient Precursor facility.\nDamage: 100\nAttack distance: 6 m\nNo power consumption\nNo durability",
			TechType.None,
			"WorldEntities/Doodads/Precursor/Prison/Relics/Alien_relic_08.prefab",
			TechType.Knife,
			TechGroup.Personal,
			TechCategory.Tools,
			EquipmentType.Hand,
			QuickSlotType.Passive,
			CraftData.BackgroundType.Normal,
			new Vector2int(1, 1),
			null)
	{
	}

	protected override void PrePatch()
	{
		LanguageHandler.RegisterLocalization("German", new Dictionary<string, string>
		{
			{ "AncientSword", "Altes Schwert" },
			{ "Tooltip_AncientSword", "Ein uraltes Schwert von der Erde.\nGefunden in einer alten Precursor-Anlage.\nSchaden: 100\nAngriffsreichweite: 6 m\nKein Stromverbrauch\nKeine Haltbarkeit" }
		});
		LanguageHandler.RegisterLocalization("French", new Dictionary<string, string>
		{
			{ "AncientSword", "Épée ancienne" },
			{ "Tooltip_AncientSword", "Une ancienne épée de la Terre.\nTrouvé dans une ancienne installation des Précurseurs.\nDégâts : 100\nPortée d'attaque : 6 m\nAucune consommation d'énergie\nAucune durabilité" }
		});
		LanguageHandler.RegisterLocalization("Hungarian", new Dictionary<string, string>
		{
			{ "AncientSword", "Ősi kard" },
			{ "Tooltip_AncientSword", "Egy ősi kard a Földről.\nEgy ősi idegen létesítményben találták.\nSebzés: 100\nTámadási távolság: 6 m\nNincs energiafogyasztás\nNincs tartósság" }
		});
	}

	protected override void PostPatch()
	{
		TechTypeID = Info.TechType;
	}

	protected override RecipeData GetRecipe()
	{
		var recipe = new RecipeData
		{
			craftAmount = 1
		};
		recipe.Ingredients.Add(new Ingredient(TechType.Titanium, 3));
		recipe.Ingredients.Add(new Ingredient(TechType.Copper, 2));
		recipe.Ingredients.Add(new Ingredient(TechType.Nickel, 2));
		recipe.Ingredients.Add(new Ingredient(TechType.Diamond, 2));
		return recipe;
	}

	protected override EncyData GetEncyclopediaData()
	{
		return null;
	}

	protected override IEnumerator ModifyGameObjectAsync(IOut<bool> success)
	{
		Transform modelTransform = GameObjectClone.transform.Find("alien_relic_08_world_rot/alien_relic_08_hlpr/alien_relic_08_ctrl/alien_relic_08");
		if (modelTransform == null)
		{
			AncientSword.Log.LogError("Ancient Sword: relic mesh not found in Alien_relic_08 prefab.");
			success.Set(false);
			yield break;
		}

		GameObject swordModel = modelTransform.gameObject;
		swordModel.transform.SetParent(GameObjectClone.transform, false);
		swordModel.name = "sword_model";
		swordModel.transform.localPosition = new Vector3(0.06f, 0.27f, 0.05f);
		swordModel.transform.localRotation = Quaternion.Euler(350f, 265f, 172f);
		swordModel.transform.localScale = new Vector3(0.63f, 0.63f, 0.63f);

		GameObject colliderContainer = new GameObject("collider_container");
		colliderContainer.transform.SetParent(GameObjectClone.transform, false);
		colliderContainer.transform.localPosition = new Vector3(0f, 0.13f, 0.02f);
		colliderContainer.transform.localScale = new Vector3(1f, 1f, 1f);
		colliderContainer.transform.localRotation = Quaternion.Euler(7f, 358f, 355f);
		BoxCollider boxCollider = Radical.EnsureComponent<BoxCollider>(colliderContainer);
		boxCollider.size = new Vector3(0.13f, 0.83f, 0.05f);
		boxCollider.center = new Vector3(0f, 0.12f, 0f);

		Object.DestroyImmediate(Radical.FindChild(GameObjectClone, "Cube"));
		Object.DestroyImmediate(Radical.FindChild(GameObjectClone, "alien_relic_08_world_rot"));
		Object.DestroyImmediate(GameObjectClone.GetComponent<ImmuneToPropulsioncannon>());
		Object.DestroyImmediate(GameObjectClone.GetComponent<CapsuleCollider>());
		Object.DestroyImmediate(GameObjectClone.GetComponent<EntityTag>());
		PrefabIdentifier prefabIdentifier = Radical.EnsureComponent<PrefabIdentifier>(GameObjectClone);
		prefabIdentifier.ClassId = Info.ClassID;
		TechTag techTag = Radical.EnsureComponent<TechTag>(GameObjectClone);
		techTag.type = Info.TechType;
		Radical.EnsureComponent<Pickupable>(GameObjectClone).isPickupable = true;
		Radical.EnsureComponent<LargeWorldEntity>(GameObjectClone).cellLevel = LargeWorldEntity.CellLevel.Near;
		Radical.EnsureComponent<VFXSurface>(GameObjectClone);
		Radical.EnsureComponent<EcoTarget>(GameObjectClone);
		Radical.EnsureComponent<FMOD_CustomEmitter>(GameObjectClone);
		Radical.EnsureComponent<StudioEventEmitter>(GameObjectClone);
		SkyApplier skyApplier = Radical.EnsureComponent<SkyApplier>(GameObjectClone);
		// The clone is instantiated deactivated; include inactive children or the renderer list is empty.
		skyApplier.renderers = GameObjectClone.GetComponentsInChildren<MeshRenderer>(true);
		skyApplier.anchorSky = Skies.Auto;
		Rigidbody rigidbody = Radical.EnsureComponent<Rigidbody>(GameObjectClone);
		rigidbody.useGravity = false;
		WorldForces worldForces = Radical.EnsureComponent<WorldForces>(GameObjectClone);
		worldForces.underwaterGravity = 1f;
		worldForces.handleGravity = true;
		worldForces.aboveWaterDrag = 1f;
		worldForces.underwaterDrag = 1E-05f;
		worldForces.handleDrag = true;
		worldForces.useRigidbody = rigidbody;
		VFXFabricating vfxFabricating = Radical.EnsureComponent<VFXFabricating>(swordModel);
		vfxFabricating.localMinY = -0.4f;
		vfxFabricating.localMaxY = 0.2f;
		vfxFabricating.posOffset = new Vector3(-0.054f, 0f, -0.06f);
		vfxFabricating.eulerOffset = new Vector3(0f, 0f, 90f);
		vfxFabricating.scaleFactor = 1f;

		AncientSwordHandler component = Radical.EnsureComponent<AncientSwordHandler>(GameObjectClone);
		IPrefabRequest request = PrefabDatabase.GetPrefabForFilenameAsync("WorldEntities/Tools/Knife.prefab");
		yield return request;
		if (request == null || !request.TryGetPrefab(out GameObject knifePrefab) || knifePrefab == null)
		{
			AncientSword.Log.LogError("Ancient Sword: cannot load [Knife] prefab.");
			success.Set(false);
			yield break;
		}

		Knife knife = knifePrefab.GetComponent<Knife>();
		if (knife == null)
		{
			AncientSword.Log.LogError("Ancient Sword: [Knife] prefab has no Knife component.");
			success.Set(false);
			yield break;
		}

		component.mainCollider = boxCollider;
		component.socket = PlayerTool.Socket.RightHand;
		component.ikAimRightArm = true;
		component.attackSound = Object.Instantiate(knife.attackSound, GameObjectClone.transform);
		component.underwaterMissSound = Object.Instantiate(knife.underwaterMissSound, GameObjectClone.transform);
		component.surfaceMissSound = Object.Instantiate(knife.surfaceMissSound, GameObjectClone.transform);
		success.Set(true);
	}

	protected override CrafTreeTypesData GetCraftTreeTypesData()
	{
		return new CrafTreeTypesData(new List<CraftTreeType>
		{
			new CraftTreeType(CraftTree.Type.Fabricator, new[] { "Personal", "Tools" })
		});
	}

	protected override TabNode GetTabNodeData()
	{
		return null;
	}

	protected override Sprite GetItemSprite()
	{
		return ImageUtils.LoadSpriteFromFile(Main.modFolder + "/Assets/AncientSword.png", (TextureFormat)25);
	}
}
