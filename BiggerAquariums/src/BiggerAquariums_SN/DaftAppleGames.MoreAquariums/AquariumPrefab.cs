using System;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.MoreAquariums;

public abstract class AquariumPrefab
{
	private const TechType CloneTechType = TechType.Aquarium;

	internal static PrefabInfo RegisterInternal(string classId, string displayName, string description, string iconAssetName, string prefabAssetName, RecipeData recipeData, Action<GameObject> postConfigAction = null)
	{
		PrefabInfo val2 = PrefabInfo.WithTechType(classId, displayName, description, "English", true, (Assembly)null);
		Object objectFromAssetBundle = MoreAquariumsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Sprite>(iconAssetName, activeState: true);
		val2 = val2.WithIcon((Sprite)((objectFromAssetBundle is Sprite) ? objectFromAssetBundle : null));
		CustomPrefab val3 = new CustomPrefab(val2);
		PrefabTemplate gameObject = (PrefabTemplate)new CloneTemplate(val3.Info, TechType.Aquarium)
		{
			ModifyPrefab = delegate(GameObject go)
			{
				ConfigurePrefab(go, prefabAssetName, postConfigAction);
			}
		};
		val3.SetGameObject(gameObject);
		GadgetExtensions.SetRecipe((ICustomPrefab)val3, recipeData);
		GadgetExtensions.SetUnlock((ICustomPrefab)val3, TechType.Aquarium, 1).WithPdaGroupCategory(TechGroup.InteriorModules, TechCategory.InteriorModule);
		val3.Register();
		return val2;
	}

	private static void ConfigurePrefab(GameObject prefabGameObject, string prefabAssetName, Action<GameObject> postConfigAction = null)
	{
		GameObject prefabInstanceFromAssetBundle = MoreAquariumsPlugin.ModAssetUtils.GetPrefabInstanceFromAssetBundle(prefabAssetName, activeState: false);
		if (!(prefabInstanceFromAssetBundle != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Could not load Aquarium configuration prefab '" + prefabAssetName + "'.");
			return;
		}
		try
		{
			RoomAquariumConfigurator component = prefabInstanceFromAssetBundle.GetComponent<RoomAquariumConfigurator>();
			if (!(component != null))
			{
				MoreAquariumsPlugin.ModDebugLog.LogError("Aquarium configuration prefab '" + prefabAssetName + "' has no RoomAquariumConfigurator component.");
			}
			else
			{
				component.ConfigureAquariumPrefab(prefabGameObject, postConfigAction);
			}
		}
		finally
		{
			Object.Destroy(prefabInstanceFromAssetBundle);
		}
	}
}
