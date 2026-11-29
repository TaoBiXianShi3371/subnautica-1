using HarmonyLib;
using MoreChipSlots.Configuration;
using MoreChipSlots.InfoObjects;
using UnityEngine;

namespace MoreChipSlots.Patches;

[HarmonyPatch(typeof(uGUI_Equipment))]
[HarmonyPatch("Awake")]
internal static class uGUI_Equipment_Awake_Patch
{
	[HarmonyPrefix]
	public static void Prefix(uGUI_Equipment __instance)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		uGUI_EquipmentSlot[] componentsInChildren = ((Component)__instance).GetComponentsInChildren<uGUI_EquipmentSlot>(true);
		uGUI_EquipmentSlot[] array = componentsInChildren;
		foreach (uGUI_EquipmentSlot val in array)
		{
			if (val.slot == ModInfo.SlotToCreate)
			{
				if (MoreChipsConfig.FourSlotNumberChoiceIndex.Value)
				{
					ModInfo.FourChipsLayout();
					CreateSlot(val, __instance, ModInfo.SlotName13, ModInfo.Chip4_9_Position);
					CreateSlot(val, __instance, ModInfo.SlotName14, ModInfo.Chip4_10_Position);
				}
				if (MoreChipsConfig.SixSlotNumberChoiceIndex.Value)
				{
					ModInfo.SixChipsLayout();
					CreateSlot(val, __instance, ModInfo.SlotName13, ModInfo.Chip6_9_Position);
					CreateSlot(val, __instance, ModInfo.SlotName14, ModInfo.Chip6_10_Position);
					CreateSlot(val, __instance, ModInfo.SlotName5, ModInfo.Chip6_5_Position);
					CreateSlot(val, __instance, ModInfo.SlotName6, ModInfo.Chip6_6_Position);
				}
				if (MoreChipsConfig.EightSlotNumberChoiceIndex.Value)
				{
					ModInfo.EightChipsLayout();
					CreateSlot(val, __instance, ModInfo.SlotName13, ModInfo.Chip8_9_Position);
					CreateSlot(val, __instance, ModInfo.SlotName14, ModInfo.Chip8_10_Position);
					CreateSlot(val, __instance, ModInfo.SlotName5, ModInfo.Chip8_5_Position);
					CreateSlot(val, __instance, ModInfo.SlotName6, ModInfo.Chip8_6_Position);
					CreateSlot(val, __instance, ModInfo.SlotName7, ModInfo.Chip8_7_Position);
					CreateSlot(val, __instance, ModInfo.SlotName8, ModInfo.Chip8_8_Position);
				}
				if (MoreChipsConfig.MoreHeadSlotsNumberChoiceIndex.Value)
				{
					ModInfo.HEADSLOT();
					CreateSlot(val, __instance, ModInfo.SlotName10, ModInfo.Head8_2_Position);
				}
				if (MoreChipsConfig.MoreBodySlotsNumberChoiceIndex.Value)
				{
					ModInfo.BODYSLOT();
					CreateSlot(val, __instance, ModInfo.SlotName12, ModInfo.Body8_2_Position);
				}
				if (MoreChipsConfig.MoreGloveSlotsNumberChoiceIndex.Value)
				{
					ModInfo.GLOVESLOT();
					CreateSlot(val, __instance, ModInfo.SlotName9, ModInfo.Glove8_2_Position);
				}
				if (MoreChipsConfig.MoreFootSlotsNumberChoiceIndex.Value)
				{
					ModInfo.FLIPPERSLOT();
					CreateSlot(val, __instance, ModInfo.SlotName11, ModInfo.Flipper8_2_Position);
				}
			}
		}
	}

	public static void CreateSlot(uGUI_EquipmentSlot slot, uGUI_Equipment __instance, string thisSlotName, Vector3 thisPosition)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = Object.Instantiate<GameObject>(((Component)slot).gameObject, ((Component)__instance).transform);
		uGUI_EquipmentSlot component = val.GetComponent<uGUI_EquipmentSlot>();
		component.slot = thisSlotName;
		((Object)((Component)component).gameObject).name = thisSlotName;
		((Component)component).gameObject.transform.localPosition = thisPosition;
	}
}
