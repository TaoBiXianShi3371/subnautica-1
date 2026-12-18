using System;
using System.Collections.Generic;

namespace NautilusExpander;

public class ModdedTechTypeHelper
{
	public readonly Dictionary<TechType, EquipmentType> TypeDefCache = new Dictionary<TechType, EquipmentType>();

	public readonly Dictionary<string, TechType> FoundModdedTechTypes = new Dictionary<string, TechType>();

	public bool modTechTypeScanComplete { get; private set; }

	public ModdedTechTypeHelper()
	{
		SearchForModdedTechTypes();
	}

	private void SearchForModdedTechTypes()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int[] array = (int[])Enum.GetValues(typeof(TechType));
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] >= 10005)
			{
				TechType val = (TechType)array[i];
				string key = TechTypeExtensions.AsString(val, false);
				EquipmentType equipmentType = TechData.GetEquipmentType(val);
				FoundModdedTechTypes.Add(key, val);
				TypeDefCache.Add(val, equipmentType);
				num++;
			}
		}
		modTechTypeScanComplete = true;
	}

	public bool IsModdedTechType(string techName)
	{
		return FoundModdedTechTypes.ContainsKey(techName);
	}

	public bool IsModdedTechType(TechType techType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return FoundModdedTechTypes.ContainsValue(techType);
	}

	public bool GetModdedTechTypeCount(out int count)
	{
		if (modTechTypeScanComplete)
		{
			count = FoundModdedTechTypes.Count;
			return true;
		}
		count = 0;
		return false;
	}
}
