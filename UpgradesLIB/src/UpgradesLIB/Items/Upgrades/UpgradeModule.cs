using System;
using System.Collections.Generic;
using System.Linq;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;
using UpgradesLIB.Items.Equipment;

namespace UpgradesLIB.Items.Upgrades;

public class UpgradeModule
{
    private List<Ingredient> _ingredients;

    public readonly List<float> Multipliers;

    public PrefabInfo Info { get; private set; }

    public TechType TechType { get; private set; }

    public string ClassID { get; private set; }

    public UpgradeModule(PrefabInfo info)
    {
        Info = info;
        TechType = info.TechType;
        ClassID = info.ClassID;
        Multipliers = new List<float> { 0f };
    }

    public UpgradeModule(PrefabInfo info, params IEnumerable<float> multipliers)
    {
        Info = info;
        TechType = info.TechType;
        ClassID = info.ClassID;
        Multipliers = multipliers.ToList();
    }

    public UpgradeModule(PrefabInfo info, List<Ingredient> ingredients)
    {
        Info = info;
        TechType = info.TechType;
        ClassID = info.ClassID;
        _ingredients = ingredients;
        Multipliers = new List<float> { 0f };
    }

    public UpgradeModule(PrefabInfo info, List<Ingredient> ingredients, params IEnumerable<float> multipliers)
    {
        Info = info;
        TechType = info.TechType;
        ClassID = info.ClassID;
        _ingredients = ingredients;
        Multipliers = multipliers.ToList();
    }

    public void Register(EquipmentType type, TechType toolTech, IEnumerable<string> tabs, TechCategory cat = TechCategory.Misc, TechGroup group = TechGroup.Personal, List<Ingredient> ingredients = null, params IEnumerable<float> multipliers)
    {
        if (_ingredients == null && ingredients == null)
        {
            _ingredients = new List<Ingredient>
            {
                new Ingredient(TechType.Titanium, 2)
            };
        }
        else if (_ingredients == null && ingredients != null)
        {
            _ingredients = ingredients;
        }
        List<float> list = multipliers.ToList();
        if (list.Count > 0)
        {
            Multipliers.AddRange(list);
        }
        CustomPrefab prefab = new CustomPrefab(Info);
        CloneTemplate template = new CloneTemplate(Info, TechType.VehiclePowerUpgradeModule);
        template.ModifyPrefab += delegate (GameObject obj)
        {
            MultiplierIdentifier multiplierIdentifier = Radical.EnsureComponent<MultiplierIdentifier>(obj);
            multiplierIdentifier.Multipliers.AddRange(Multipliers);
        };
        prefab.SetGameObject(template);
        List<string> path = new List<string> { "Tools" };
        path.AddRange(tabs ?? Array.Empty<string>());
        prefab.SetRecipe(new RecipeData
        {
            craftAmount = 1,
            Ingredients = _ingredients
        }).WithFabricatorType(Handheldprefab.HandheldfabTreeType).WithStepsToFabricatorTab(path.ToArray()).WithCraftingTime(5f);
        prefab.SetUnlock(toolTech, 1);
        prefab.SetEquipment(type);
        prefab.SetPdaGroupCategory(group, cat);
        prefab.Register();
    }
}
