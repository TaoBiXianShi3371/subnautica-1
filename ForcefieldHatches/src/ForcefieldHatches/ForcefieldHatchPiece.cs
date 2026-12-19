using System;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;

namespace ForcefieldHatches;

internal static class ForcefieldHatchPiece
{
	public static TechType TechType { get; private set; }

	public static void Register()
	{
		PrefabInfo info = PrefabInfo.WithTechType("ForcefieldHatch", "Forcefield Hatch", "A hatch sealed by a precursor-style forcefield instead of a door. Walk or swim through it. Fits base entrances and alien containment tanks.", "English", unlockAtStart: true);
		TechType = info.TechType;
		CustomPrefab customPrefab = new CustomPrefab(info);
		CloneTemplate cloneTemplate = new CloneTemplate(info, TechType.BaseHatch);
		cloneTemplate.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate.ModifyPrefab, (Action<GameObject>)delegate(GameObject go)
		{
			ConstructableBase component = go.GetComponent<ConstructableBase>();
			if (component != null)
			{
				component.techType = info.TechType;
			}
		});
		customPrefab.SetGameObject(cloneTemplate);
		customPrefab.SetRecipe(new RecipeData(new Ingredient(TechType.Titanium, 2), new Ingredient(TechType.WiringKit, 1)));
		customPrefab.SetPdaGroupCategoryAfter(TechGroup.BasePieces, TechCategory.BasePiece, TechType.BaseHatch);
		customPrefab.Register();
	}
}
