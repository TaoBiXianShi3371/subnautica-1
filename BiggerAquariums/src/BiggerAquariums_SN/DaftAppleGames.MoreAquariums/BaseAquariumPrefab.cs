using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;

namespace DaftAppleGames.MoreAquariums;

public abstract class BaseAquariumPrefab
{
	private const TechType CloneTechType = TechType.BaseObservatory;

	internal static PrefabInfo RegisterInternal(string classId, string displayName, string description, string iconAssetName, RecipeData recipeData)
	{
		PrefabInfo info = PrefabInfo.WithTechType(classId, displayName, description, "English", true, (Assembly)null);
		Object objectFromAssetBundle = MoreAquariumsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Sprite>(iconAssetName, activeState: true);
		info = info.WithIcon((Sprite)((objectFromAssetBundle is Sprite) ? objectFromAssetBundle : null));
		CustomPrefab val2 = new CustomPrefab(info);
		CloneTemplate gameObject = new CloneTemplate(val2.Info, TechType.BaseObservatory)
		{
			ModifyPrefab = delegate(GameObject prefabGameObject)
			{
				ConfigureClonedPrefab(prefabGameObject, displayName, info.TechType);
			}
		};
		val2.SetGameObject((PrefabTemplate)gameObject);
		GadgetExtensions.SetRecipe((ICustomPrefab)val2, recipeData);
		GadgetExtensions.SetPdaGroupCategoryAfter((ICustomPrefab)val2, TechGroup.BasePieces, TechCategory.BasePiece, TechType.BaseObservatory);
		val2.Register();
		return info;
	}

	private static void ConfigureClonedPrefab(GameObject prefabGameObject, string displayName, TechType techType)
	{
		if (!(prefabGameObject != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Could not create the " + displayName + " Observatory clone.");
			return;
		}
		BaseDeconstructable[] componentsInChildren = prefabGameObject.GetComponentsInChildren<BaseDeconstructable>(true);
		BaseDeconstructable[] array = componentsInChildren;
		for (int i = 0; i < array.Length; i++)
		{
			BaseDeconstructableAccess.SetRecipe(array[i], techType);
		}
		Constructable component = prefabGameObject.GetComponent<Constructable>();
		if (!(component != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("The " + displayName + " Observatory clone has no Constructable component.");
			return;
		}
		if (!(component.model != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("The " + displayName + " Observatory clone has no construction model.");
			return;
		}
		if (!(component.model.GetComponent<BaseAquariumGhost>() != null))
		{
			component.model.AddComponent<BaseAquariumGhost>();
		}
	}
}
