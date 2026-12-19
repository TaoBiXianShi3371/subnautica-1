using System;
using System.Collections.Generic;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Utility;
using UnityEngine;

namespace UpgradesLIB.Items.Equipment;

public class Handheldprefab
{
    public static CustomPrefab Handheldfab;

    public static PrefabInfo HandheldfabInfo;

    public static FabricatorGadget HandheldfabGadget;

    public static Vector3 PostScaleValue;

    public static CraftTree.Type HandheldfabTreeType;

    public static void Register()
    {
        HandheldfabInfo = PrefabInfo.WithTechType("HandHeldToolsFabricator", "Hand Held Upgrades Fabricator", "The hand held fabricator for Upgrades that are specific to tools and equipment.", "English", false, null)
            .WithIcon(SpriteManager.Get(TechType.Fabricator));
        Handheldfab = new CustomPrefab(HandheldfabInfo);
        HandheldfabGadget = HeldThings();
        FabricatorTemplate template = new FabricatorTemplate(HandheldfabInfo, HandheldfabTreeType)
        {
            FabricatorModel = FabricatorTemplate.Model.Fabricator,
            ModifyPrefab = delegate (GameObject prefab)
            {
                GameObject model = prefab;
                model.transform.localScale = Vector3.one / 2f;
                PostScaleValue = model.transform.localScale;
                HandHeldFabricator handHeldFabricator = prefab.AddComponent<HandHeldFabricator>();
                List<TechType> compatibleBatteries = new List<TechType>
                {
                    TechType.Battery,
                    TechType.PrecursorIonBattery
                };
                handHeldFabricator.relay = prefab.AddComponent<HandHeldRelay>();
                handHeldFabricator.relay.dontConnectToRelays = true;
                handHeldFabricator.battery = PrefabUtils.AddEnergyMixin<HandHeldBatterySource>(prefab, "'I don't really get why it exists, it just decreases the chance of a collision from like 9.399613e-55% to like 8.835272e-111%, both are very small numbers' - Lee23", TechType.Battery, compatibleBatteries, null, "BatterySlot");
                handHeldFabricator.fab = prefab.GetComponent<Fabricator>();
                prefab.AddComponent<Pickupable>();
                prefab.AddComponent<Rigidbody>();
                PrefabUtils.AddWorldForces(prefab, 5f, 1f, 1f, false);
                GameObject modelChild = Radical.FindChild(prefab, "submarine_fabricator_01");
                PrefabUtils.AddVFXFabricating(prefab, modelChild.name, -0.1f, 0.2f, new Vector3(0f, 0.05f, 0f), 0.5f, new Vector3(-90f, 0f, 0f));
                FPModel fpModel = prefab.AddComponent<FPModel>();
                fpModel.viewModel = modelChild;
                GameObject propModel = UnityEngine.Object.Instantiate(modelChild, prefab.transform);
                fpModel.propModel = propModel;
                modelChild.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
                modelChild.transform.localPosition = new Vector3(0f, 0f, 0.15f);
            }
        };
        Handheldfab.SetGameObject(template);
        Handheldfab.SetRecipe(new RecipeData
        {
            craftAmount = 1,
            Ingredients = new List<Ingredient>
            {
                new Ingredient(TechType.Titanium, 2),
                new Ingredient(TechType.Battery, 1),
                new Ingredient(TechType.Copper, 1),
                new Ingredient(TechType.JeweledDiskPiece, 2)
            }
        }).WithFabricatorType(CraftTree.Type.Fabricator).WithStepsToFabricatorTab("Personal", "Tools").WithCraftingTime(3f);
        Handheldfab.SetUnlock(TechType.Fabricator, 1);
        Handheldfab.SetEquipment(EquipmentType.Hand);
        Handheldfab.SetPdaGroupCategory(Plugin.equipmentupgrademodules, Plugin.upgradelib);
        Handheldfab.Register();
    }

    private static FabricatorGadget HeldThings()
    {
        FabricatorGadget gadget = Handheldfab.CreateFabricator(out HandheldfabTreeType);
        gadget.AddTabNode("Equipment", "Equipment", SpriteManager.Get(TechType.Fabricator), "English", null)
            .AddTabNode("Tools", "Tools", SpriteManager.Get(TechType.Fabricator), "English", null);
        return gadget;
    }
}
