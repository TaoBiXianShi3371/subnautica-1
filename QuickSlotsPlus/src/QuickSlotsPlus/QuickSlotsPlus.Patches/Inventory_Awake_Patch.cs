using HarmonyLib;
using QuickSlotsPlus.Utility;
using UnityEngine;

namespace QuickSlotsPlus.Patches;

[HarmonyPatch(typeof(Inventory), "Awake")]
public class Inventory_Awake_Patch
{
	public static void Postfix(Inventory __instance)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		int slotCount = QuickSlotsPlus.Options.slotCount;
		Player component = ((Component)__instance).GetComponent<Player>();
		PrivateAccess.InventoryQuickSlots(__instance) = new QuickSlots(((Component)__instance).gameObject, __instance.toolSocket, __instance.cameraSocket, __instance, component.rightHandSlot, slotCount);
		if ((Object)(object)((Component)__instance).gameObject.GetComponent<InputHandler>() == (Object)null)
		{
			((Component)__instance).gameObject.AddComponent<InputHandler>();
		}
	}
}
