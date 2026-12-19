using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using EquippableItemIcons.API;
using Nautilus.Utility;
using UWE;
using UnityEngine;
using UtilityStuffs;
using WarpChip.Monobehaviours;

namespace WarpChip;

internal class WarpChipFunction : MonoBehaviour
{
	private static readonly FMODAsset teleportSound = Utility.GetFmodAsset("event:/creature/warper/portal_open");

	private const float MaxTeleportDistance = 25f;
	private const float teleportWallOffset = 1f;
	private const float chargeToggleThreshold = 5f;

	public static ActivatedEquippableItem itemIcon;

	public static ChargableEquippableItem chargingIcon;

	private Player player;

	private bool justTeleportedToBase;

	private float teleportDistanceOutside => Mathf.Clamp(QMod.config.DefaultWarpDistanceOutside, 0f, MaxTeleportDistance);

	private float teleportDistanceInside => Mathf.Clamp(QMod.config.DefaultWarpDistanceInside, 0f, MaxTeleportDistance);

	private float teleportCooldown => Mathf.Clamp(QMod.config.DefaultWarpCooldown, 0.1f, 20f);

	private static string AssetsFolder => Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets");

	public void Awake()
	{
		SetUpIcons();
		player = GetComponent<Player>();
	}

	public void SetUpIcons()
	{
		if (itemIcon == null)
		{
			itemIcon = new ActivatedEquippableItem("WarpChipIcon", ImageUtils.LoadSpriteFromFile(Path.Combine(AssetsFolder, "WarpChipIconRotate.png"), TextureFormat.BC7), WarpChipItem.thisTechType);
			itemIcon.activateKey = QMod.config.ControlKey;
			itemIcon.MaxCharge = 5f;
			itemIcon.ChargeRate = itemIcon.MaxCharge / teleportCooldown;
			itemIcon.DrainRate = 0f;
			itemIcon.ActivateSound = teleportSound;
			itemIcon.DeactivateSound = null;
			itemIcon.OnKeyDown = false;
			itemIcon.itemTechTypes.Add(UltimateWarpChip.thisTechType, EquipmentType.Chip);
			itemIcon.activationType = ActivatedEquippableItem.ActivationType.OnceOff;
			itemIcon.AutoIconFade = false;
			Registries.RegisterHudItemIcon(itemIcon);
		}

		itemIcon.DetailedCanActivate += CanActivate;
		itemIcon.DetailedActivate += TryTeleport;

		if (chargingIcon == null)
		{
			chargingIcon = new ChargableEquippableItem("WarpChargeIcon", null, WarpChipItem.thisTechType);
			chargingIcon.ChargingReleasedSound = teleportSound;
			chargingIcon.ChargingStartSound = null;
			chargingIcon.itemTechTypes.Add(UltimateWarpChip.thisTechType, EquipmentType.Chip);
			chargingIcon.ShouldMakeIcon = false;
			chargingIcon.activateKey = QMod.config.ControlKey;
			chargingIcon.AutoIconFade = false;
			chargingIcon.IsIconActive += () => false;
			chargingIcon.MinChargeRequiredToTrigger = chargingIcon.MaxCharge;
			chargingIcon.AutoReleaseOnMaxCharge = true;
			// The charging item has no icon of its own: it renders its fill into itemIcon's UI objects.
			// Its container is deliberately left unset (upstream pointed it at itemIcon.container, but
			// the Equippable Item Icons 1.4.1 layout pass hides every inactive icon's container at the
			// end of a layout refresh, which would hide the shared warp chip icon).
			chargingIcon.itemIconObject = itemIcon.itemIconObject;
			chargingIcon.itemIcon = itemIcon.itemIcon;
			Registries.RegisterHudItemIcon(chargingIcon);
		}

		chargingIcon.ReleasedCharging += ReturnToBase;
	}

	private void OnDestroy()
	{
		if (itemIcon != null)
		{
			itemIcon.DetailedCanActivate -= CanActivate;
			itemIcon.DetailedActivate -= TryTeleport;
		}

		if (chargingIcon != null)
		{
			chargingIcon.ReleasedCharging -= ReturnToBase;
		}
	}

	public void Update()
	{
		if (itemIcon == null || chargingIcon == null)
		{
			return;
		}

		// Keep the shared icon references fresh: the icon manager rebuilds itemIcon's UI objects
		// when the quick slots container is recreated after a scene reload.
		chargingIcon.itemIconObject = itemIcon.itemIconObject;
		chargingIcon.itemIcon = itemIcon.itemIcon;

		if (chargingIcon.charge >= chargeToggleThreshold)
		{
			chargingIcon.UpdateFill();
		}
		else
		{
			itemIcon.UpdateFill();
		}
	}

	public void TryTeleport(List<TechType> techTypes)
	{
		if (justTeleportedToBase)
		{
			justTeleportedToBase = false;
		}
		else if (player != null && !player.isPiloting && GameAccess.PlayerMode(player) == Player.Mode.Normal)
		{
			Teleport(techTypes.Contains(UltimateWarpChip.thisTechType));
		}
	}

	public void Teleport(bool ultimateChipEquipped)
	{
		float num = player.IsInside() ? teleportDistanceInside : teleportDistanceOutside;
		float num2 = num;
		if (Targeting.GetTarget(player.gameObject, num, out GameObject _, out float num3))
		{
			num2 = num3 - teleportWallOffset;
		}

		Transform aimingTransform = player.camRoot.GetAimingTransform();
		player.SetPosition(player.transform.position + aimingTransform.forward * num2);
		CoroutineHost.StartCoroutine(TeleportFX());
		if (itemIcon != null)
		{
			if (!ultimateChipEquipped)
			{
				itemIcon.charge -= Mathf.Lerp(0f, itemIcon.MaxCharge, 100f / (num / num2) / 100f);
			}
			else
			{
				itemIcon.charge -= Mathf.Lerp(0f, itemIcon.MaxCharge, 100f / (num / num2) / 100f) / 2f;
			}
		}
	}

	public static IEnumerator TeleportFX(float delay = 0.25f, bool setCinematicMode = false)
	{
		if (setCinematicMode && Player.main != null)
		{
			Player.main.cinematicModeActive = true;
		}

		Camera camera = MainCamera.camera;
		TeleportScreenFXController fxController = camera != null ? camera.GetComponent<TeleportScreenFXController>() : null;
		if (fxController != null)
		{
			fxController.StartTeleport();
		}

		yield return new WaitForSeconds(delay);

		if (setCinematicMode && Player.main != null)
		{
			Player.main.cinematicModeActive = false;
		}

		if (fxController != null)
		{
			fxController.StopTeleport();
		}
	}

	public static IEnumerator TeleportFXWorld(bool setCinematicMode = false)
	{
		yield return TeleportFX(1f, setCinematicMode);
	}

	public bool CanActivate(List<TechType> techTypes)
	{
		if (!techTypes.Contains(UltimateWarpChip.thisTechType))
		{
			if (itemIcon.charge == itemIcon.MaxCharge && !Cursor.visible && player != null && !player.isPiloting)
			{
				return GameAccess.PlayerMode(player) == Player.Mode.Normal;
			}

			return false;
		}

		if (itemIcon.charge >= itemIcon.MaxCharge / 2f && !Cursor.visible && player != null && !player.isPiloting)
		{
			return GameAccess.PlayerMode(player) == Player.Mode.Normal;
		}

		return false;
	}

	public bool IsChargeIconActive()
	{
		return chargingIcon.charge > chargeToggleThreshold;
	}

	private bool WithinLifepodRange(Transform lifepod)
	{
		int maxDistance = QMod.config.MaxDistanceToTeleportToLifepod;
		if (maxDistance == 0)
		{
			return true;
		}

		return (lifepod.position - player.transform.position).magnitude <= (float)maxDistance;
	}

	public void ReturnToBase()
	{
		TelePingInstance telePing = TelePingInstance.GetTelePing();
		if (telePing != null)
		{
			telePing.Teleport();
			justTeleportedToBase = true;
			CoroutineHost.StartCoroutine(TeleportFXWorld(telePing.ShouldUseCinematicMode));
			return;
		}

		if (player == null)
		{
			return;
		}

		SubRoot currentSub = player.currentSub;
		if (currentSub != null && GameAccess.CheckSubValid(player, currentSub))
		{
			RespawnPoint respawnPoint = currentSub.gameObject.GetComponentInChildren<RespawnPoint>();
			if (respawnPoint != null)
			{
				player.SetPosition(respawnPoint.GetSpawnPosition());
				justTeleportedToBase = true;
				CoroutineHost.StartCoroutine(TeleportFXWorld(setCinematicMode: true));
				return;
			}
		}

		SubRoot lastValidSub = GameAccess.PlayerLastValidSub(player);
		if (lastValidSub != null && GameAccess.CheckSubValid(player, lastValidSub))
		{
			RespawnPoint respawnPoint2 = lastValidSub.gameObject.GetComponentInChildren<RespawnPoint>();
			if (respawnPoint2 != null)
			{
				player.SetPosition(respawnPoint2.GetSpawnPosition());
				player.SetCurrentSub(lastValidSub, false);
				justTeleportedToBase = true;
				CoroutineHost.StartCoroutine(TeleportFXWorld(setCinematicMode: true));
				return;
			}
		}

		if (QMod.config.CanTeleportToLifepod)
		{
			EscapePod lastEscapePod = GameAccess.PlayerLastEscapePod(player);
			if (lastEscapePod != null && WithinLifepodRange(lastEscapePod.transform))
			{
				ErrorMessage.AddMessage(Localization.Translate("Can't find safe base, teleporting to lifepod"));
				lastEscapePod.RespawnPlayer();
				justTeleportedToBase = true;
				CoroutineHost.StartCoroutine(TeleportFXWorld(setCinematicMode: true));
				return;
			}

			if (QMod.config.TeleportToLifepodOnOldSave && EscapePod.main != null && WithinLifepodRange(EscapePod.main.transform))
			{
				ErrorMessage.AddMessage(Localization.Translate("Can't find safe base, teleporting to lifepod"));
				EscapePod.main.RespawnPlayer();
				justTeleportedToBase = true;
				CoroutineHost.StartCoroutine(TeleportFXWorld(setCinematicMode: true));
				return;
			}
		}

		ErrorMessage.AddMessage(Localization.Translate("Teleport failed, no safe location found"));
	}
}
