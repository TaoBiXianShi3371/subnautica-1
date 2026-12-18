using System;
using System.Collections.Generic;
using System.Reflection;
using Common;
using CustomBatteries.Items;
using Nautilus.Assets;
using UnityEngine;

namespace CustomBatteries.API;

public abstract class CbItem
{
	private TechType _techType = (TechType)0;

	public int EnergyCapacity { get; set; } = -1;


	public string ID { get; set; }

	public string Name { get; set; }

	public string FlavorText { get; set; }

	public List<TechType> CraftingMaterials { get; set; } = new List<TechType>();


	public TechType UnlocksWith { get; set; } = (TechType)0;


	public Sprite CustomIcon { get; set; }

	public CBModelData CBModelData { get; set; }

	public Action<GameObject> EnhanceGameObject { get; set; }

	public bool AddToFabricator { get; set; } = true;


	public TechType TechType
	{
		get
		{
			if ((int)_techType == 0)
			{
				throw new InvalidOperationException("The Patch method must be called before you can access the TechType value.");
			}
			return _techType;
		}
	}

	internal void Patch(ItemTypes itemType, string name)
	{
		string text = string.Empty;
		if (EnergyCapacity <= 0)
		{
			text = text + "Missing required data 'EnergyCapacity" + Environment.NewLine;
		}
		if (string.IsNullOrEmpty(ID))
		{
			text = text + "Missing required data 'ID'" + Environment.NewLine;
		}
		if (string.IsNullOrEmpty(Name))
		{
			text = text + "Missing required data 'Name'" + Environment.NewLine;
		}
		if (string.IsNullOrEmpty(FlavorText))
		{
			text += "Missing required data 'FlavorText'";
		}
		if (!string.IsNullOrEmpty(text))
		{
			string text2 = "Unable to patch:" + Environment.NewLine + text;
			QuickLogger.Error(text2);
			throw new InvalidOperationException(text2);
		}
		CustomItem customItem = new CustomItem(this, itemType)
		{
			Info = PrefabInfo.WithTechType(ID, Name, FlavorText, "English", (int)UnlocksWith == 0, (Assembly)null),
			PluginPackName = name,
			FriendlyName = Name,
			Description = FlavorText,
			PowerCapacity = EnergyCapacity,
			RequiredForUnlock = UnlocksWith,
			Parts = CraftingMaterials
		};
		customItem.Patch();
		PrefabInfo info = customItem.Info;
		_techType = info.TechType;
	}
}
