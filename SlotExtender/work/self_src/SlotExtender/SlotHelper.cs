using System.Collections.Generic;
using UnityEngine;

namespace SlotExtender;

internal static class SlotHelper
{
	private const string SeamothPrefix = "SeamothModule";

	private const string ExosuitPrefix = "ExosuitModule";

	private const string CyclopsPrefix = "Module";

	private const string ChipPrefix = "Chip";

	internal const EquipmentType SeamothArmEquipmentType = 100;

	internal static readonly List<UiSlot> UiSlots = new List<UiSlot>();

	internal static string[] ChipExtraSlotIds { get; private set; }

	internal static string[] SeamothSlotIds { get; private set; }

	internal static string[] ExosuitSlotIds { get; private set; }

	internal static string[] CyclopsExtraSlotIds { get; private set; }

	internal static bool CyclopsEnabled => SlotConfig.CyclopsExtraSlots;

	internal static void Initialize()
	{
		int extraModuleSlots = SlotConfig.ExtraModuleSlots;
		ChipExtraSlotIds = new string[2];
		for (int i = 0; i < ChipExtraSlotIds.Length; i++)
		{
			ChipExtraSlotIds[i] = "Chip" + (i + 3);
		}
		CyclopsExtraSlotIds = new string[extraModuleSlots];
		for (int j = 0; j < extraModuleSlots; j++)
		{
			CyclopsExtraSlotIds[j] = "Module" + (6 + j + 1);
		}
		List<string> list = new List<string> { "SeamothModule1", "SeamothModule2", "SeamothModule3", "SeamothModule4" };
		for (int k = 0; k < extraModuleSlots; k++)
		{
			list.Add("SeamothModule" + (4 + k + 1));
		}
		if (SlotConfig.SeamothArmSlots)
		{
			list.Add("SeamothArmLeft");
			list.Add("SeamothArmRight");
		}
		SeamothSlotIds = list.ToArray();
		List<string> list2 = new List<string> { "ExosuitArmLeft", "ExosuitArmRight", "ExosuitModule1", "ExosuitModule2", "ExosuitModule3", "ExosuitModule4" };
		for (int l = 0; l < extraModuleSlots; l++)
		{
			list2.Add("ExosuitModule" + (4 + l + 1));
		}
		ExosuitSlotIds = list2.ToArray();
		RegisterSlotMapping();
		BuildUiSlots();
	}

	private static void RegisterSlotMapping()
	{
		string[] chipExtraSlotIds = ChipExtraSlotIds;
		for (int i = 0; i < chipExtraSlotIds.Length; i++)
		{
			Map(chipExtraSlotIds[i], (EquipmentType)7);
		}
		for (int j = 4; j < 12; j++)
		{
			Map("SeamothModule" + (j + 1), (EquipmentType)13);
			Map("ExosuitModule" + (j + 1), (EquipmentType)14);
		}
		if (SlotConfig.SeamothArmSlots)
		{
			Map("SeamothArmLeft", (EquipmentType)100);
			Map("SeamothArmRight", (EquipmentType)100);
		}
		if (SlotConfig.CyclopsExtraSlots)
		{
			for (int k = 6; k < 6 + SlotConfig.ExtraModuleSlots; k++)
			{
				Map("Module" + (k + 1), (EquipmentType)8);
			}
		}
	}

	private static void Map(string slot, EquipmentType type)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (!Equipment.slotMapping.ContainsKey(slot))
		{
			Equipment.slotMapping.Add(slot, type);
		}
	}

	private static void BuildUiSlots()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		UiSlots.Clear();
		for (int i = 0; i < ChipExtraSlotIds.Length; i++)
		{
			UiSlots.Add(new UiSlot
			{
				NodeName = ChipExtraSlotIds[i],
				SlotName = ChipExtraSlotIds[i],
				Position = SlotLayouts.Chips[i % SlotLayouts.Chips.Length],
				Template = SlotTemplate.Chip,
				Clone = true
			});
		}
		BuildVehicleSlots("SeamothModule", 4);
		BuildVehicleSlots("ExosuitModule", 4);
		BuildArmSlots("ExosuitArmLeft", "ExosuitArmRight");
		if (SlotConfig.SeamothArmSlots)
		{
			BuildArmSlots("SeamothArmLeft", "SeamothArmRight");
		}
		if (SlotConfig.CyclopsExtraSlots)
		{
			BuildCyclopsSlots();
		}
	}

	private static void BuildVehicleSlots(string prefix, int vanillaCount)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Vector2[] slots = SlotLayouts.Slots;
		for (int i = 0; i < 12; i++)
		{
			string text = prefix + (i + 1);
			bool flag = i < vanillaCount;
			UiSlots.Add(new UiSlot
			{
				NodeName = text,
				SlotName = text,
				Position = slots[i % slots.Length],
				Template = SlotTemplate.Module,
				Clone = !flag,
				LabelIndex = i
			});
		}
	}

	private static void BuildArmSlots(string left, string right)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		Vector2[] arms = SlotLayouts.Arms;
		UiSlots.Add(new UiSlot
		{
			NodeName = left,
			SlotName = left,
			Position = arms[0],
			Template = SlotTemplate.ArmLeft,
			Clone = !ExistsVanilla(left)
		});
		UiSlots.Add(new UiSlot
		{
			NodeName = right,
			SlotName = right,
			Position = arms[1],
			Template = SlotTemplate.ArmRight,
			Clone = !ExistsVanilla(right)
		});
	}

	private static bool ExistsVanilla(string node)
	{
		return node.StartsWith("Exosuit");
	}

	private static void BuildCyclopsSlots()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Vector2[] slots = SlotLayouts.Slots;
		Vector2[] arms = SlotLayouts.Arms;
		for (int i = 0; i < 6 + SlotConfig.ExtraModuleSlots; i++)
		{
			bool flag = i < 6;
			Vector2 position = ((i >= slots.Length) ? arms[(i - slots.Length) % arms.Length] : slots[i]);
			UiSlots.Add(new UiSlot
			{
				NodeName = "CyclopsModule" + (i + 1),
				SlotName = "Module" + (i + 1),
				Position = position,
				Template = SlotTemplate.Module,
				Clone = !flag
			});
		}
	}
}
