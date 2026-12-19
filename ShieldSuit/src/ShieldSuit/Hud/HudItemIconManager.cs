using System.Collections;
using UnityEngine;
using UWE;

namespace ShieldSuit.Hud;

/// <summary>
/// Embedded replacement for Equippable Item Icons' <c>HudItemIconManager</c>: ticks the registered
/// icons, refreshes their layout and keeps the equipment state in sync with the player's equipment.
/// </summary>
internal sealed class HudItemIconManager : MonoBehaviour
{
	private const int PositionUpdateInterval = 5;

	private static HudItemIconManager main;

	private float framesSinceCheck;
	private Equipment hookedEquipment;
	private bool subscribed;
	private bool waitingForEquipment;

	private void Awake()
	{
		if (main != null && main != this)
		{
			Destroy(this);
			return;
		}

		main = this;
	}

	private void OnDestroy()
	{
		if (main == this)
		{
			main = null;
		}

		UnhookEquipment();
	}

	public void OnEquipmentChanged(string slot, InventoryItem item)
	{
		Registries.UpdateEquippedAll();
	}

	private void Update()
	{
		foreach (HudItemIcon icon in Registries.Icons)
		{
			if (icon != null && icon.AutomaticSetup)
			{
				icon.Update();
			}
		}

		if (framesSinceCheck >= PositionUpdateInterval)
		{
			Registries.UpdatePositions();
			framesSinceCheck = 0f;
		}

		framesSinceCheck += 1f;
	}

	public void HookEquipment()
	{
		if (subscribed)
		{
			return;
		}

		Equipment equipment = Inventory.main != null ? Inventory.main.equipment : null;
		if (equipment == null)
		{
			if (!waitingForEquipment)
			{
				waitingForEquipment = true;
				CoroutineHost.StartCoroutine(WaitForEquipment());
			}

			return;
		}

		hookedEquipment = equipment;
		hookedEquipment.onEquip += OnEquipmentChanged;
		hookedEquipment.onUnequip += OnEquipmentChanged;
		subscribed = true;
		Registries.UpdateEquippedAll();
	}

	private IEnumerator WaitForEquipment()
	{
		yield return new WaitUntil(() => Inventory.main != null && Inventory.main.equipment != null && this != null);
		waitingForEquipment = false;
		HookEquipment();
	}

	private void UnhookEquipment()
	{
		if (!subscribed || hookedEquipment == null)
		{
			return;
		}

		hookedEquipment.onEquip -= OnEquipmentChanged;
		hookedEquipment.onUnequip -= OnEquipmentChanged;
		hookedEquipment = null;
		subscribed = false;
	}
}
