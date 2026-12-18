using System.Collections.Generic;
using Nautilus.Assets;
using Nautilus.Crafting;

namespace CustomBatteries.Items;

internal class CustomPowerCell : CbCore
{
	private readonly CustomBattery baseBattery;

	protected override TechType PrefabType => (TechType)(base.UsingIonCellSkins ? 4209 : 43);

	protected override EquipmentType ChargerType => EquipmentType.PowerCellCharger;

	protected override string[] StepsToFabricatorTab => CbDatabase.PowCellCraftPath;

	public CustomPowerCell(string classId, bool ionCellSkins, CustomBattery customBattery)
		: base(classId, ionCellSkins)
	{
		baseBattery = customBattery;
	}

	public override RecipeData GetBlueprintRecipe()
	{
		List<Ingredient> list = new List<Ingredient>();
		PrefabInfo info = baseBattery.Info;
		list.Add(new Ingredient(info.TechType, 2));
		list.Add(new Ingredient((TechType)17, 1));
		List<Ingredient> list2 = list;
		CreateIngredients(base.Parts, list2);
		return new RecipeData
		{
			craftAmount = 1,
			Ingredients = list2
		};
	}

	protected override void AddToList()
	{
		CbDatabase.PowerCellItems.Add(this);
		HashSet<TechType> trackItems = CbDatabase.TrackItems;
		PrefabInfo info = base.Info;
		trackItems.Add(info.TechType);
	}
}
