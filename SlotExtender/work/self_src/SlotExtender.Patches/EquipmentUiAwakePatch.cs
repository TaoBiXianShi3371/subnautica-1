using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace SlotExtender.Patches;

[HarmonyPatch(typeof(uGUI_Equipment), "Awake")]
internal static class EquipmentUiAwakePatch
{
	[HarmonyPrefix]
	private static void Prefix(uGUI_Equipment __instance)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		Transform transform = ((Component)__instance).transform;
		Dictionary<string, uGUI_EquipmentSlot> dictionary = new Dictionary<string, uGUI_EquipmentSlot>();
		uGUI_EquipmentSlot[] componentsInChildren = ((Component)transform).GetComponentsInChildren<uGUI_EquipmentSlot>(true);
		foreach (uGUI_EquipmentSlot val in componentsInChildren)
		{
			if (!string.IsNullOrEmpty(val.slot) && !dictionary.ContainsKey(val.slot))
			{
				dictionary.Add(val.slot, val);
			}
		}
		foreach (UiSlot uiSlot in SlotHelper.UiSlots)
		{
			if (!dictionary.TryGetValue(uiSlot.SlotName, out var value))
			{
				if (!uiSlot.Clone)
				{
					continue;
				}
				GameObject val2 = FindTemplate(dictionary, uiSlot.Template);
				if ((Object)(object)val2 == (Object)null)
				{
					continue;
				}
				GameObject val3 = Object.Instantiate<GameObject>(val2, transform, false);
				((Object)val3).name = uiSlot.NodeName;
				value = val3.GetComponent<uGUI_EquipmentSlot>();
				if ((Object)(object)value == (Object)null)
				{
					Object.Destroy((Object)(object)val3);
					continue;
				}
				value.slot = uiSlot.SlotName;
				dictionary.Add(uiSlot.SlotName, value);
			}
			((Graphic)value).rectTransform.anchoredPosition = uiSlot.Position;
		}
		MoveVehicleImage(transform, "SeamothModule1/Seamoth");
		MoveVehicleImage(transform, "ExosuitModule1/Exosuit");
		if (SlotConfig.CyclopsExtraSlots)
		{
			MoveVehicleImage(transform, "CyclopsModule1/Cyclops");
		}
	}

	[HarmonyPostfix]
	private static void Postfix(uGUI_Equipment __instance)
	{
		if ((Object)(object)((Component)__instance).GetComponent<SlotLabelOverlay>() == (Object)null)
		{
			((Component)__instance).gameObject.AddComponent<SlotLabelOverlay>();
		}
	}

	private static GameObject FindTemplate(Dictionary<string, uGUI_EquipmentSlot> existing, SlotTemplate template)
	{
		if (!existing.TryGetValue(template switch
		{
			SlotTemplate.Chip => "Chip1", 
			SlotTemplate.ArmLeft => "ExosuitArmLeft", 
			SlotTemplate.ArmRight => "ExosuitArmRight", 
			_ => "SeamothModule2", 
		}, out var value))
		{
			return null;
		}
		return ((Component)value).gameObject;
	}

	private static void MoveVehicleImage(Transform root, string path)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Transform val = root.Find(path);
		if ((Object)(object)val != (Object)null)
		{
			val.localPosition = Vector2.op_Implicit(SlotLayouts.VehicleImage);
		}
	}
}
