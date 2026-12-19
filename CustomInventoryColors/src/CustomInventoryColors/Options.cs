using System.Collections.Generic;
using Nautilus.Json;
using Nautilus.Options;

namespace CustomInventoryColors;

public class Options : ModOptions
{
	private readonly SaveOptions _savedOptions;

	public Options()
		: base("Inventory Color Customization")
	{
		_savedOptions = new SaveOptions();
		_savedOptions.Load(true);
		EnsureSettingsAreValid();
		BuildItems();
	}

	private void EnsureSettingsAreValid()
	{
		if (ColorChoiceManager.ColorChoices == null || _savedOptions == null || _savedOptions.BackgroundColorChoices == null)
		{
			return;
		}
		int count = ColorChoiceManager.ColorChoices.Count;
		string[] keys = new string[_savedOptions.BackgroundColorChoices.Count];
		_savedOptions.BackgroundColorChoices.Keys.CopyTo(keys, 0);
		foreach (string key in keys)
		{
			if (_savedOptions.BackgroundColorChoices[key] >= count)
			{
				_savedOptions.BackgroundColorChoices[key] = 0;
			}
		}
	}

	private void BuildItems()
	{
		AddBackgroundColorOption(new BackgroundType(CraftData.BackgroundType.Normal), "Normal Item Color");
		AddBackgroundColorOption(new BackgroundType(CraftData.BackgroundType.ExosuitArm), "Exosuit Arms Color");
		AddBackgroundColorOption(new BackgroundType(CraftData.BackgroundType.PlantWater), "Water Flora Color");
		AddBackgroundColorOption(new BackgroundType(CraftData.BackgroundType.PlantWaterSeed), "Water Seeds Color");
		AddBackgroundColorOption(new BackgroundType(CraftData.BackgroundType.PlantAir), "Air Flora Color");
		AddBackgroundColorOption(new BackgroundType(CraftData.BackgroundType.PlantAirSeed), "Air Seeds Color");
		AddBackgroundColorOption(new BackgroundType("Creatures"), "Creatures Color");
		AddBackgroundColorOption(new BackgroundType("Precursor"), "Precursor Items Color");
		AddBackgroundColorOption(new BackgroundType("Tools"), "Tools Color");
		AddBackgroundColorOption(new BackgroundType("Equipment"), "Equipment Color");
		AddBackgroundColorOption(new BackgroundType("Vehicles"), "Vehicle Color");
		AddBackgroundColorOption(new BackgroundType("Upgrade Modules"), "Upgrade Color");
		AddBackgroundColorOption(new BackgroundType("Buildable"), "Constructable Color");
		AddBackgroundColorOption(new BackgroundType("Machines"), "Machine Color");
		AddBackgroundColorOption(new BackgroundType("Food"), "Food Color");
		AddBackgroundColorOption(new BackgroundType("Drinks"), "Drink Color");
	}

	private void AddBackgroundColorOption(BackgroundType backgroundType, string label)
	{
		string id = backgroundType.GetData().ID;
		string[] colorChoiceNames = ColorChoiceManager.GetColorChoiceNames(backgroundType);
		int backgroundColorChoice = _savedOptions.GetBackgroundColorChoice(BackgroundDataManager.GetBackgroundData(backgroundType).ID);
		ModChoiceOption<string> option = ModChoiceOption<string>.Create(id, label, colorChoiceNames, backgroundColorChoice, "Only applies to newly picked up items while in-game.");
		option.OnChanged += OnChoiceChanged;
		AddItem(option);
	}

	private void OnChoiceChanged(object sender, ChoiceChangedEventArgs<string> eventArgs)
	{
		string id = eventArgs.Id;
		int value = ColorChoiceManager.ChoiceNameToIndex(id, eventArgs.Value);
		_savedOptions.BackgroundColorChoices ??= new Dictionary<string, int>();
		_savedOptions.BackgroundColorChoices[id] = value;
		_savedOptions.Save();
	}

	public int GetSelectedIndexForBackground(string backgroundType)
	{
		return _savedOptions.GetBackgroundColorChoice(backgroundType);
	}
}
