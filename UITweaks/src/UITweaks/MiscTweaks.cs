using System.Collections;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace UITweaks
{
	using Common;
	using Common.Harmony;

	internal static class MiscTweaks
	{
		[OptionalPatch, PatchClass]
		static class BuilderMenuHotkeys
		{
			static bool prepare() => Settings.BuilderMenuHotkeys.Value;

			static readonly MethodInfo setCurrentTab =
				typeof(uGUI_BuilderMenu).GetMethod("SetCurrentTab", BindingFlags.Instance | BindingFlags.NonPublic);

			[HarmonyPostfix, Patch(typeof(uGUI_BuilderMenu), "GetToolbarTooltip")]
			static void modifyTooltip(int index, TooltipData data)
			{
				if (!Settings.showToolbarHotkeys)
					return;

				string text = $"<size=25><color=#ADF8FFFF>{index + 1}</color> - </size>";
				data.prefix.Insert(0, text);
			}

			[HarmonyPostfix, Patch(typeof(uGUI_BuilderMenu), "Open")]
			static void openMenu(uGUI_BuilderMenu __instance) =>
				UnityHelper.startCoroutine(_builderMenuTabHotkeys(__instance));

			static IEnumerator _builderMenuTabHotkeys(uGUI_BuilderMenu menu)
			{
				while (menu != null && menu.state)
				{
					for (int i = 0; i < 5; i++)
					{
						if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + i)))
							setCurrentTab?.Invoke(menu, new object[] { i });
					}

					yield return null;
				}
			}
		}

		// add game slot info to the load buttons
		[OptionalPatch, PatchClass]
		static class MainMenuLoadPanel_UpdateLoadButtonState_Patch
		{
			static bool prepare() => Settings.ShowSaveSlotID.Value;

			[HarmonyPostfix, Patch(typeof(MainMenuLoadPanel), "UpdateLoadButtonState")]
			static void postfix(MainMenuLoadButton lb)
			{
				if (lb == null || lb.saveGameLengthText == null || string.IsNullOrEmpty(lb.saveGame))
					return;

				lb.saveGameLengthText.text += $" | {lb.saveGame}";
			}
		}

		// don't show messages while loading
		[OptionalPatch, PatchClass]
		static class ErrorMessage_AddError_Patch
		{
			static bool prepare() => Settings.HideMessagesWhileLoading.Value;

			[HarmonyPrefix, Patch(typeof(ErrorMessage), "AddError")]
			static bool prefix() => !GameUtils.isLoadingState;
		}
	}
}
