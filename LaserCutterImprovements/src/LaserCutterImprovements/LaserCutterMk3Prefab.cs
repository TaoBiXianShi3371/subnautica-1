using System;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;

namespace LaserCutterImprovements;

public class LaserCutterMk3Prefab
{
	public static TechType laserCutterMk3TechType;

	public static void Patch()
	{
		Sprite icon = SpriteManager.Get(TechType.LaserCutter);
		PrefabInfo info = PrefabInfo
			.WithTechType("LaserCutterMk3", "Laser Cutter Mk3", "Increases laser power output to allow it to cut a variety of materials.", "English", false, null)
			.WithIcon(icon)
			.WithSizeInInventory(new Vector2int(1, 1));
		laserCutterMk3TechType = info.TechType;
		CloneTemplate template = new CloneTemplate(info, TechType.LaserCutter);
		template.ModifyPrefab += delegate(GameObject gameObject)
		{
			UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<LaserCutter>());
			LaserCutterMk3 laserCutterMk = Radical.EnsureComponent<LaserCutterMk3>(gameObject);
			laserCutterMk.laserEnergyCost = 0f;
			laserCutterMk.ikAimRightArm = true;
			laserCutterMk.laserCutSound = gameObject.GetComponent<FMODASRPlayer>();
			laserCutterMk.fxControl = gameObject.GetComponentInChildren<VFXController>();
			laserCutterMk.fxLight = gameObject.GetComponentInChildren<Light>(true);
			laserCutterMk.mainCollider = gameObject.GetComponent<CapsuleCollider>();
			laserCutterMk.drawSound = ScriptableObject.CreateInstance<FMODAsset>();
			laserCutterMk.drawSound.path = "event:/tools/lasercutter/deploy";
			laserCutterMk.firstUseSound = gameObject.GetComponent<FMOD_CustomEmitter>();
			laserCutterMk.pickupable = gameObject.GetComponent<Pickupable>();
		};
		RecipeData recipe = new RecipeData
		{
			craftAmount = 1,
			Ingredients =
			{
				new Ingredient(LaserCutterMk2Prefab.laserCutterMk2TechType, 1),
				new Ingredient(TechType.ComputerChip, 1),
				new Ingredient(TechType.Magnetite, 1),
				new Ingredient(TechType.Sulphur, 1),
				new Ingredient(TechType.AluminumOxide, 1),
				new Ingredient(TechType.Diamond, 1)
			}
		};
		CustomPrefab prefab = new CustomPrefab(info);
		prefab.SetGameObject(template);
		prefab.SetUnlock(TechType.LaserCutter, 1);
		prefab.SetEquipment(EquipmentType.Hand).WithQuickSlotType(QuickSlotType.Selectable);
		prefab.SetPdaGroupCategory(TechGroup.Personal, TechCategory.Tools);
		prefab.SetRecipe(recipe).WithFabricatorType(CraftTree.Type.Workbench).WithCraftingTime(3f);
		prefab.Register();
	}
}
