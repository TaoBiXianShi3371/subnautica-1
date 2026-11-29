using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace SlotExtender.Patches;

[HarmonyPatch(typeof(Equipment), "AllowedToAdd", new Type[]
{
	typeof(string),
	typeof(Pickupable),
	typeof(bool)
})]
internal static class EquipmentAllowedToAddPatch
{
	private const string SeamothPrefix = "SeamothModule";

	private static FieldInfo _hatchState;

	[HarmonyPrefix]
	private static bool Prefix(Equipment __instance, string slot, Pickupable pickupable, bool verbose, ref bool __result)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		if (__instance == null || (Object)(object)pickupable == (Object)null || string.IsNullOrEmpty(slot))
		{
			return true;
		}
		TechType techType = pickupable.GetTechType();
		int num = SeamothSlotIndex(slot);
		if ((int)techType == 2109 && num >= 4)
		{
			__result = false;
			Notify(verbose, "Slot Extender:\nTorpedo module not allowed for this slot!");
			return false;
		}
		if ((int)techType != 2103)
		{
			return true;
		}
		GameObject owner = __instance.owner;
		if ((Object)(object)owner == (Object)null)
		{
			return true;
		}
		if ((Object)(object)owner.GetComponent<Exosuit>() != (Object)null)
		{
			if (__instance.GetCount((TechType)2103) >= 4)
			{
				__result = false;
				Notify(verbose, "Slot Extender:\nStorage module limit reached!");
				return false;
			}
			return true;
		}
		SeaMoth component = owner.GetComponent<SeaMoth>();
		if ((Object)(object)component == (Object)null || num < 0 || num < 4)
		{
			return true;
		}
		int num2 = 4;
		if (num2 <= 0 || num >= 4 + num2)
		{
			__result = false;
			Notify(verbose, "Slot Extender:\nStorage module not allowed for this slot!");
			return false;
		}
		if (((Vehicle)component).GetSlotItem(num) != null)
		{
			__result = false;
			return false;
		}
		int num3 = num % num2;
		if (component.storageInputs != null && num3 < component.storageInputs.Length && IsHatchEnabled(component.storageInputs[num3]))
		{
			__result = false;
			if (verbose)
			{
				int num4 = ((num >= num2) ? (num - num2) : (num + num2));
				ErrorMessage.AddMessage(string.Format(Localization.Get("Slot Extender:\nStorage module is already in the slot {0}"), num4 + 1));
			}
			return false;
		}
		__result = true;
		return false;
	}

	private static bool IsHatchEnabled(SeamothStorageInput hatch)
	{
		if (_hatchState == null)
		{
			_hatchState = AccessTools.Field(typeof(SeamothStorageInput), "state");
		}
		if (_hatchState != null)
		{
			return (bool)_hatchState.GetValue(hatch);
		}
		return false;
	}

	private static void Notify(bool verbose, string key)
	{
		if (verbose)
		{
			ErrorMessage.AddMessage(Localization.Get(key));
		}
	}

	private static int SeamothSlotIndex(string slot)
	{
		if (!slot.StartsWith("SeamothModule"))
		{
			return -1;
		}
		if (!int.TryParse(slot.Substring("SeamothModule".Length), out var result))
		{
			return -1;
		}
		return result - 1;
	}
}
