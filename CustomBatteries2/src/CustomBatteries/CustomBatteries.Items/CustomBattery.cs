using System.Collections.Generic;
using Nautilus.Assets;
using Nautilus.Crafting;

namespace CustomBatteries.Items;

internal class CustomBattery : CbCore
{
	protected override TechType PrefabType => (TechType)(base.UsingIonCellSkins ? 4210 : 504);

	protected override EquipmentType ChargerType => EquipmentType.BatteryCharger;

	protected override string[] StepsToFabricatorTab => CbDatabase.BatteryCraftPath;

	public CustomBattery(string classId, bool ionCellSkins)
		: base(classId, ionCellSkins)
	{
	}

	public override RecipeData GetBlueprintRecipe()
	{
		List<Ingredient> list = new List<Ingredient>();
		CreateIngredients(base.Parts, list);
		if (list.Count == 0)
		{
			list.Add(new Ingredient((TechType)16, 1));
		}
		return new RecipeData
		{
			craftAmount = 1,
			Ingredients = list
		};
	}

	protected override void AddToList()
	{
		CbDatabase.BatteryItems.Add(this);
		HashSet<TechType> trackItems = CbDatabase.TrackItems;
		PrefabInfo info = base.Info;
		trackItems.Add(info.TechType);
	}
}
