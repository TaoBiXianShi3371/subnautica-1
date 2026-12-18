using System;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;

namespace LaserCutterImprovements;

public class LaserCutterMk2Prefab
{
	public static TechType laserCutterMk2TechType;

	public static TechType techType;

	public static void Patch()
	{
		Sprite icon = SpriteManager.Get(TechType.LaserCutter);
		PrefabInfo info = PrefabInfo
			.WithTechType("LaserCutterMk2", "Laser Cutter Mk2", "Removes built-in safety features, allowing the Laser Cutter to be used on organic targets.", "English", false, null)
			.WithIcon(icon)
			.WithSizeInInventory(new Vector2int(1, 1));
		laserCutterMk2TechType = info.TechType;
		CloneTemplate template = new CloneTemplate(info, TechType.LaserCutter);
		template.ModifyPrefab += delegate(GameObject gameObject)
		{
			UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<LaserCutter>());
			LaserCutterMk2 laserCutterMk = Radical.EnsureComponent<LaserCutterMk2>(gameObject);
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
				new Ingredient(TechType.LaserCutter, 1),
				new Ingredient(TechType.WiringKit, 1)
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
