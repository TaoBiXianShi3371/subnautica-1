using System.Collections.Generic;
using HarmonyLib;
using MoreChipSlots.Configuration;
using MoreChipSlots.InfoObjects;
using RamuneLib.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace MoreChipSlots.Patches;

[HarmonyPatch(typeof(Inventory))]
[HarmonyPatch("UnlockDefaultEquipmentSlots")]
internal static class Inventory_UnlockDefaultEquipmentSlots_Patch
{
	public static class SlotTextureMapping
	{
		public static readonly Dictionary<string, string> SlotToTextureName = new Dictionary<string, string>
		{
			{ "Body2", "Body" },
			{ "Flipper2", "Foots" },
			{ "Glove2", "Gloves" },
			{ "Head2", "Head" },
			{ "Tank2", "Tank" },
			{ "Chip9", "Chip" },
			{ "Chip10", "Chip" },
			{ "Chip5", "Chip" },
			{ "Chip6", "Chip" },
			{ "Chip7", "Chip" },
			{ "Chip8", "Chip" }
		};
	}

	[HarmonyPostfix]
	public static void Postfix(Inventory __instance)
	{
		if (MoreChipsConfig.FourSlotNumberChoiceIndex.Value)
		{
			DefineSlot(__instance.equipment, ModInfo.SlotName13, (EquipmentType)7);
			DefineSlot(__instance.equipment, ModInfo.SlotName14, (EquipmentType)7);
		}
		if (MoreChipsConfig.SixSlotNumberChoiceIndex.Value)
		{
			DefineSlot(__instance.equipment, ModInfo.SlotName13, (EquipmentType)7);
			DefineSlot(__instance.equipment, ModInfo.SlotName14, (EquipmentType)7);
			DefineSlot(__instance.equipment, ModInfo.SlotName5, (EquipmentType)7);
			DefineSlot(__instance.equipment, ModInfo.SlotName6, (EquipmentType)7);
		}
		if (MoreChipsConfig.EightSlotNumberChoiceIndex.Value)
		{
			DefineSlot(__instance.equipment, ModInfo.SlotName13, (EquipmentType)7);
			DefineSlot(__instance.equipment, ModInfo.SlotName14, (EquipmentType)7);
			DefineSlot(__instance.equipment, ModInfo.SlotName5, (EquipmentType)7);
			DefineSlot(__instance.equipment, ModInfo.SlotName6, (EquipmentType)7);
			DefineSlot(__instance.equipment, ModInfo.SlotName7, (EquipmentType)7);
			DefineSlot(__instance.equipment, ModInfo.SlotName8, (EquipmentType)7);
		}
		if (MoreChipsConfig.MoreHeadSlotsNumberChoiceIndex.Value)
		{
			DefineSlot(__instance.equipment, ModInfo.SlotName10, (EquipmentType)2);
		}
		if (MoreChipsConfig.MoreGloveSlotsNumberChoiceIndex.Value)
		{
			DefineSlot(__instance.equipment, ModInfo.SlotName9, (EquipmentType)4);
		}
		if (MoreChipsConfig.MoreBodySlotsNumberChoiceIndex.Value)
		{
			DefineSlot(__instance.equipment, ModInfo.SlotName12, (EquipmentType)3);
		}
		if (MoreChipsConfig.MoreFootSlotsNumberChoiceIndex.Value)
		{
			DefineSlot(__instance.equipment, ModInfo.SlotName11, (EquipmentType)5);
		}
		if (MoreChipsConfig.FourSlotNumberChoiceIndex.Value)
		{
			__instance.equipment.AddSlot(ModInfo.SlotName13);
			__instance.equipment.AddSlot(ModInfo.SlotName14);
		}
		if (MoreChipsConfig.SixSlotNumberChoiceIndex.Value)
		{
			__instance.equipment.AddSlot(ModInfo.SlotName13);
			__instance.equipment.AddSlot(ModInfo.SlotName14);
			__instance.equipment.AddSlot(ModInfo.SlotName5);
			__instance.equipment.AddSlot(ModInfo.SlotName6);
		}
		if (MoreChipsConfig.EightSlotNumberChoiceIndex.Value)
		{
			__instance.equipment.AddSlot(ModInfo.SlotName13);
			__instance.equipment.AddSlot(ModInfo.SlotName14);
			__instance.equipment.AddSlot(ModInfo.SlotName5);
			__instance.equipment.AddSlot(ModInfo.SlotName6);
			__instance.equipment.AddSlot(ModInfo.SlotName7);
			__instance.equipment.AddSlot(ModInfo.SlotName8);
		}
		if (MoreChipsConfig.MoreHeadSlotsNumberChoiceIndex.Value)
		{
			__instance.equipment.AddSlot(ModInfo.SlotName10);
		}
		if (MoreChipsConfig.MoreGloveSlotsNumberChoiceIndex.Value)
		{
			__instance.equipment.AddSlot(ModInfo.SlotName9);
		}
		if (MoreChipsConfig.MoreBodySlotsNumberChoiceIndex.Value)
		{
			__instance.equipment.AddSlot(ModInfo.SlotName12);
		}
		if (MoreChipsConfig.MoreFootSlotsNumberChoiceIndex.Value)
		{
			__instance.equipment.AddSlot(ModInfo.SlotName11);
		}
	}

	private static void DefineSlot(Equipment equipment, string slotName, EquipmentType slotType)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		// Awake already put these into Equipment.slotMapping; this is the icon pass.
		if (!Equipment.slotMapping.ContainsKey(slotName))
		{
			Equipment.slotMapping.Add(slotName, slotType);
			MainPatcher.logger.LogDebug($"Slot {slotName} defined with type {slotType}.");
			AssignSlotIcon(slotName);
		}
		else
		{
			MainPatcher.logger.LogDebug($"Slot {slotName} already in slotMapping (registered at startup).");
			AssignSlotIcon(slotName);
		}
	}

	private static void AssignSlotIcon(string slotName)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = GameObject.Find("uGUI_PDAScreen(Clone)/Content/InventoryTab/Equipment/" + slotName + "/Hint");
		if ((Object)(object)val != (Object)null)
		{
			Image component = val.GetComponent<Image>();
			if ((Object)(object)component != (Object)null)
			{
				if (SlotTextureMapping.SlotToTextureName.TryGetValue(slotName, out var value))
				{
					Texture2D texture = ImageUtils.GetTexture(value);
					if ((Object)(object)texture != (Object)null)
					{
						Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, (float)((Texture)texture).width, (float)((Texture)texture).height), new Vector2(0.5f, 0.5f));
						component.sprite = sprite;
						MainPatcher.logger.LogDebug("Assigned sprite to " + slotName);
					}
					else
					{
						MainPatcher.logger.LogError((object)("Texture is null for " + value));
					}
				}
				else
				{
					MainPatcher.logger.LogError((object)("No texture mapping found for " + slotName));
				}
			}
			else
			{
				MainPatcher.logger.LogError((object)("Renderer not found for " + slotName));
			}
		}
		else
		{
			MainPatcher.logger.LogError((object)("GameObject not found for " + slotName));
		}
	}
}
