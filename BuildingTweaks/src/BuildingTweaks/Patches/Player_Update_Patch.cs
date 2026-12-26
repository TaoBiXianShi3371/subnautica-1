using System;
using System.Collections;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace BuildingTweaks.Patches;

[HarmonyPatch(typeof(Player), "Update")]
public static class Player_Update_Patch
{
	private const string AttachMessageKey = "Attach as target override = {0}";
	private const string FullOverrideMessageKey = "Full Override = {0}";
	private const string WaterparkMessageKey = "Press {0} to exit waterpark if you cant reach the exit.";
	private const string ErrorMessageKey = "Error in Player_Update_Patch : {0}";

	private static bool builderModuleChecked;

	private static TechType builderModuleTechType = TechType.None;

	private static readonly Collider[] WaterparkHatchBuffer = new Collider[32];

	private static ErrorMessage cachedErrorMessageMain;

	private static IList cachedMessages;

	private static string attachFalseText;

	private static string attachTrueText;

	private static string fullFalseText;

	private static string fullTrueText;

	private static bool builderMessagesShown;

	[HarmonyPostfix]
	public static void Postfix(Player __instance)
	{
		try
		{
			if (__instance == null)
			{
				return;
			}

			EnsurePositioning(__instance);

			DevConsole devConsole = GameAccess.DevConsoleInstance();
			if (devConsole != null && GameAccess.DevConsoleState(devConsole))
			{
				return;
			}

			if (!builderModuleChecked)
			{
				builderModuleChecked = true;
				TechTypeExtensions.FromString("BuilderModule", out builderModuleTechType, true);
			}

			bool holdingBuilder = false;
			Vehicle vehicle = __instance.GetVehicle();
			if (vehicle != null)
			{
				InventoryItem slotItem = vehicle.GetSlotItem(vehicle.GetActiveSlotID());
				Pickupable module = slotItem != null ? slotItem.item : null;
				holdingBuilder = module != null && module.GetTechType() == builderModuleTechType;
			}
			else
			{
				PlayerTool heldTool = Inventory.main != null ? Inventory.main.GetHeldTool() : null;
				holdingBuilder = heldTool != null && heldTool.pickupable != null && heldTool.pickupable.GetTechType() == TechType.Builder;
			}

			if (holdingBuilder)
			{
				builderMessagesShown = true;
				ProcessMSG(AttachText(Main.Config.AttachToTarget), true);
				ProcessMSG(FullText(Main.Config.FullOverride), true);

				if (Input.GetKeyDown(Main.Config.AttachToTargetToggle))
				{
					ProcessMSG(AttachText(Main.Config.AttachToTarget), false);
					Main.Config.AttachToTarget = !Main.Config.AttachToTarget;
					ProcessMSG(AttachText(Main.Config.AttachToTarget), true);
				}

				if (Input.GetKeyDown(Main.Config.FullOverrideToggle))
				{
					ProcessMSG(FullText(Main.Config.FullOverride), false);
					Main.Config.FullOverride = !Main.Config.FullOverride;
					if (GameAccess.BuilderPrefab() != null && !Builder.canPlace)
					{
						Color value = Main.Config.FullOverride ? GameAccess.BuilderPlaceColorAllow() : GameAccess.BuilderPlaceColorDeny();
						GameObject ghostModel = GameAccess.BuilderGhostModel();
						if (ghostModel != null)
						{
							IBuilderGhostModel[] components = ghostModel.GetComponents<IBuilderGhostModel>();
							for (int i = 0; i < components.Length; i++)
							{
								components[i].UpdateGhostModelColor(true, ref value);
							}
						}
						Material material = GameAccess.BuilderGhostStructureMaterial();
						if (material != null)
						{
							material.SetColor(ShaderPropertyID._Tint, value);
						}
					}
					ProcessMSG(FullText(Main.Config.FullOverride), true);
				}
			}
			else
			{
				ClearMsgs();
			}
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Player_Update_Patch", ex);
			ProcessMSG(Localization.Format(ErrorMessageKey, ex.Message), true);
		}
	}

	private static void EnsurePositioning(Player player)
	{
		SubRoot currentSub = player.GetCurrentSub();
		if (currentSub != null && currentSub is BaseRoot && player.playerController.velocity.y < -20f)
		{
			RespawnPoint respawnPoint = currentSub.gameObject.GetComponentInChildren<RespawnPoint>();
			if (respawnPoint != null)
			{
				player.SetPosition(respawnPoint.GetSpawnPosition());
				return;
			}
		}

		EscapePod escapePod = player.currentEscapePod;
		if (escapePod != null && player.playerController.velocity.y < -20f)
		{
			Transform spawn = escapePod.playerSpawn;
			if (spawn != null)
			{
				player.SetPosition(spawn.position, spawn.rotation);
			}
		}

		WaterPark waterPark = player.currentWaterPark;
		if (waterPark == null || waterPark.GetComponentInParent<Creature>() == null)
		{
			return;
		}

		player.SetPosition(waterPark.transform.position);
		string binding = GameInput.GetBinding(GameInput.PrimaryDevice, GameInput.Button.Exit, GameInput.BindingSet.Primary);
		string message = Localization.Format(WaterparkMessageKey, binding);
		if (!GameInput.GetButtonDown(GameInput.Button.Exit))
		{
			ProcessMSG(message, true);
			return;
		}

		int count = Physics.OverlapSphereNonAlloc(player.transform.position, 3f, WaterparkHatchBuffer, 1, QueryTriggerInteraction.UseGlobal);
		UseableDiveHatch diveHatch = null;
		for (int i = 0; i < count; i++)
		{
			Collider hitCollider = WaterparkHatchBuffer[i];
			if (hitCollider == null)
			{
				continue;
			}

			UseableDiveHatch hatch = hitCollider.gameObject.GetComponentInParent<UseableDiveHatch>();
			if (hatch != null && hatch.isForWaterPark)
			{
				diveHatch = hatch;
				break;
			}
		}

		if (diveHatch != null)
		{
			if (diveHatch.enterCinematicController != null)
			{
				GameAccess.DiveHatchStartCinematicMode(diveHatch, diveHatch.enterCinematicController, player);
			}

			if (!string.IsNullOrEmpty(diveHatch.enterCustomGoalText)
				&& (!diveHatch.customGoalWithLootOnly || (Inventory.main != null && Inventory.main.GetTotalItemCount() > 0)))
			{
				if (GoalManager.main != null)
				{
					GoalManager.main.OnCustomGoalEvent(diveHatch.enterCustomGoalText);
				}
			}

			if (diveHatch.secureInventory && Inventory.Get() != null)
			{
				Inventory.Get().SecureItems(true);
			}
		}

		ProcessMSG(message, false);
	}

	private static void ClearMsgs()
	{
		if (!builderMessagesShown && !Main.Config.AttachToTarget && !Main.Config.FullOverride)
		{
			return;
		}

		ProcessMSG(AttachText(Main.Config.AttachToTarget), false);
		ProcessMSG(FullText(Main.Config.FullOverride), false);
		Main.Config.AttachToTarget = false;
		Main.Config.FullOverride = false;
		ProcessMSG(AttachText(false), false);
		ProcessMSG(FullText(false), false);
		builderMessagesShown = false;
	}

	private static string AttachText(bool value)
	{
		if (value)
		{
			return attachTrueText ?? (attachTrueText = Localization.Format(AttachMessageKey, value, Main.Config.AttachToTargetToggle));
		}

		return attachFalseText ?? (attachFalseText = Localization.Format(AttachMessageKey, value, Main.Config.AttachToTargetToggle));
	}

	private static string FullText(bool value)
	{
		if (value)
		{
			return fullTrueText ?? (fullTrueText = Localization.Format(FullOverrideMessageKey, value, Main.Config.FullOverrideToggle));
		}

		return fullFalseText ?? (fullFalseText = Localization.Format(FullOverrideMessageKey, value, Main.Config.FullOverrideToggle));
	}

	private static void ProcessMSG(string msg, bool active)
	{
		if (string.IsNullOrEmpty(msg))
		{
			return;
		}

		try
		{
			object existingMessage = FindExistingMessage(msg);
			if (active)
			{
				if (existingMessage != null)
				{
					TextMeshProUGUI entry = GameAccess.ErrorMessageEntry(existingMessage);
					if (entry != null)
					{
						entry.text = msg;
					}
					if (GameAccess.ErrorMessageTimeEnd(existingMessage) <= Time.time + 1f)
					{
						GameAccess.ErrorMessageTimeEnd(existingMessage) += Time.deltaTime;
					}
				}
				else
				{
					ErrorMessage.AddMessage(msg);
				}
			}
			else if (existingMessage != null && GameAccess.ErrorMessageTimeEnd(existingMessage) > Time.time)
			{
				GameAccess.ErrorMessageTimeEnd(existingMessage) = Time.time;
			}
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Player_Update_Patch.ProcessMSG", ex);
		}
	}

	private static object FindExistingMessage(string msg)
	{
		ErrorMessage main = GameAccess.ErrorMessageMain();
		if (main == null)
		{
			return null;
		}

		if (!ReferenceEquals(main, cachedErrorMessageMain))
		{
			cachedErrorMessageMain = main;
			cachedMessages = GameAccess.GetMessages(main);
		}

		if (cachedMessages == null)
		{
			return null;
		}

		for (int i = 0; i < cachedMessages.Count; i++)
		{
			object message = cachedMessages[i];
			if (message != null && string.Equals(GameAccess.ErrorMessageText(message), msg, StringComparison.Ordinal))
			{
				return message;
			}
		}

		return null;
	}
}
