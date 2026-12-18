using System.Text;
using HarmonyLib;
using ImprovedGravTrap.Monobehaviours;
using UnityEngine;

namespace ImprovedGravTrap.Patches;

[HarmonyPatch]
internal static class GUI_Patches
{
	private static class TypeListSwitcher
	{
		public static string GetAdvanceKey()
		{
			return GameInput.GetBinding(GameInput.PrimaryDevice, GameInput.Button.Deconstruct, GameInput.BindingSet.Primary);
		}

		public static int GetListChangeDelta()
		{
			if (Main_Plugin.UseScrollWheel.Value)
			{
				if (Input.GetAxis("Mouse ScrollWheel") > 0f)
				{
					return 1;
				}
				if (Input.GetAxis("Mouse ScrollWheel") < 0f)
				{
					return -1;
				}
			}
			return GameInput.GetButtonDown(GameInput.Button.Deconstruct) ? 1 : 0;
		}
	}

	[HarmonyPatch(typeof(TooltipFactory), "ItemCommons")]
	[HarmonyPostfix]
	private static void ItemCommons_Postfix(StringBuilder sb, TechType techType, GameObject obj)
	{
		if (!techType.IsEnhancedGravTrap())
		{
			return;
		}
		GravTrapObjectsType gravTrapObjectsType = Radical.EnsureComponent<GravTrapObjectsType>(obj);
		int listChangeDelta = TypeListSwitcher.GetListChangeDelta();
		gravTrapObjectsType.techTypeListIndex = gravTrapObjectsType.techTypeListIndex + listChangeDelta;
		GameAccess.WriteDescription(sb, Localization.Format("Allowed type = {0}", gravTrapObjectsType.GetCurrentListName()));
		StorageContainer container = obj.GetComponentInChildren<StorageContainer>();
		if (container == null || IngameMenu.main == null || IngameMenu.main.selected || !GameInput.GetButtonDown(GameInput.Button.AltTool))
		{
			return;
		}
		PDA pDA = Player.main.GetPDA();
		if (!container.GetOpen())
		{
			pDA.ui.OnClosePDA();
			container.Open(obj.transform);
			GameAccess.SetStorageOpen(container, true);
			pDA.ui.OnOpenPDA(PDATab.Inventory);
			pDA.ui.Select(false);
			pDA.ui.OnPDAOpened();
			GameAccess.SetOnCloseCallback(pDA, delegate(PDA pda)
			{
				GameAccess.CloseStoragePDA(container, pda);
			});
		}
		else
		{
			pDA.ui.OnClosePDA();
			Inventory.main.ClearUsedStorage();
			GameAccess.CloseStoragePDA(container, Player.main.pda);
			pDA.ui.OnOpenPDA(PDATab.Inventory);
			pDA.ui.Select(false);
			pDA.ui.OnPDAOpened();
		}
	}

	[HarmonyPatch(typeof(TooltipFactory), "ItemActions")]
	[HarmonyPostfix]
	private static void ItemActions_Postfix(StringBuilder sb, InventoryItem item)
	{
		if (item.techType.IsEnhancedGravTrap())
		{
			GameAccess.WriteAction(sb, GameInput.FormatButton(GameInput.Button.Deconstruct, false), Localization.Translate("Switch object's type"));
			StorageContainer componentInChildren = item.item.GetComponentInChildren<StorageContainer>();
			if (componentInChildren != null)
			{
				GameAccess.WriteAction(sb, GameInput.FormatButton(GameInput.Button.AltTool, false), Localization.Translate(componentInChildren.GetOpen() ? "Close Storage" : "Open Storage"));
			}
		}
	}

	[HarmonyPatch(typeof(Pickupable), "OnHandHover")]
	[HarmonyPostfix]
	private static void Pickupable_OnHandHover_Postfix(Pickupable __instance)
	{
		if (__instance != null && __instance.GetTechType().IsEnhancedGravTrap())
		{
			GravTrapObjectsType component = __instance.gameObject.GetComponent<GravTrapObjectsType>();
			if (component != null)
			{
				HandReticle.main.SetText(HandReticle.TextType.Use, Localization.Format("Advance mode ({0})", component.GetCurrentListName()), false, GameInput.Button.Deconstruct);
			}
		}
	}
}
