using System;
using System.Diagnostics.CodeAnalysis;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Crafting;
using Nautilus.Handlers;
using UnityEngine;

namespace ResourceMonitor.Game_Items;

public class ResourceMonitorScreenLarge : ResourceMonitorScreenGeneric
{
	public static readonly string CLASS_ID = "ResourceMonitorBuildableLarge";

	public static readonly string NICE_NAME = "Resource Monitor Screen Large";

	public static readonly string DESCRIPTION = "Track how many resources you have stored away in your sea base on one handy large screen.";

	public static readonly Vector3 SCALE = new Vector3(2.3f, 2.3f, 1f);

	[SetsRequiredMembers]
	public ResourceMonitorScreenLarge()
		: base(CLASS_ID, NICE_NAME, DESCRIPTION)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		GadgetExtensions.SetPdaGroupCategory((ICustomPrefab)(object)this, TechGroup.InteriorModules, TechCategory.InteriorModule);
		PrefabInfo info = ((CustomPrefab)this).Info;
		KnownTechHandler.AddRequirementForUnlock((info).TechType, (TechType)1500);
		GadgetExtensions.SetRecipe((ICustomPrefab)(object)this, new RecipeData((Ingredient[])(object)new Ingredient[3]
		{
			new Ingredient((TechType)15, GetNumberOfIngredientsRequired()),
			new Ingredient((TechType)44, GetNumberOfIngredientsRequired()),
			new Ingredient((TechType)34, GetNumberOfIngredientsRequired())
		}));
		((CustomPrefab)this).SetGameObject((Func<GameObject>)GetGameObject);
		((CustomPrefab)this).Register();
	}

	public new GameObject GetGameObject()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		GameObject gameObject = base.GetGameObject();
		gameObject.transform.localScale = SCALE;
		return gameObject;
	}

	protected override int GetNumberOfIngredientsRequired()
	{
		return 2;
	}
}
