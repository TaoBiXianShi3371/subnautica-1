using System;
using UnityEngine;

namespace ShoulderFlashlightMod;

internal sealed class ShoulderFlashlightController : MonoBehaviour
{
	private const float CheckInterval = 0.25f;

	private bool lightToggleEnabled;

	private bool loggedMissingParent;

	private float nextCheckTime;

	private Light shoulderLight;

	private Equipment subscribedEquipment;

	private void Update()
	{
		HandleToggleInput();
		if (Time.time < nextCheckTime)
		{
			return;
		}
		nextCheckTime = Time.time + CheckInterval;
		TrySubscribeToEquipmentEvents();
		SetLightEnabled(IsShoulderFlashlightEquipped() && lightToggleEnabled);
	}

	private void OnDestroy()
	{
		UnsubscribeFromEquipmentEvents();
		if (shoulderLight != null)
		{
			Destroy(shoulderLight.gameObject);
		}
	}

	private static bool IsShoulderFlashlightEquipped()
	{
		if (Inventory.main == null || Inventory.main.equipment == null)
		{
			return false;
		}
		return Inventory.main.equipment.GetCount(Plugin.ShoulderFlashlightTechType) > 0;
	}

	private void TrySubscribeToEquipmentEvents()
	{
		Equipment equipment = (Inventory.main != null) ? Inventory.main.equipment : null;
		if (equipment == subscribedEquipment)
		{
			return;
		}
		UnsubscribeFromEquipmentEvents();
		if (equipment == null)
		{
			return;
		}
		subscribedEquipment = equipment;
		subscribedEquipment.onEquip += OnEquip;
		subscribedEquipment.onUnequip += OnUnequip;
	}

	private void UnsubscribeFromEquipmentEvents()
	{
		if (subscribedEquipment == null)
		{
			return;
		}
		subscribedEquipment.onEquip -= OnEquip;
		subscribedEquipment.onUnequip -= OnUnequip;
		subscribedEquipment = null;
	}

	private void OnEquip(string slot, InventoryItem item)
	{
		if (IsShoulderFlashlight(item))
		{
			SetLightEnabled(lightToggleEnabled);
		}
	}

	private void OnUnequip(string slot, InventoryItem item)
	{
		if (IsShoulderFlashlight(item))
		{
			SetLightEnabled(enabled: false);
		}
	}

	private static bool IsShoulderFlashlight(InventoryItem item)
	{
		if (item == null || item.item == null)
		{
			return false;
		}
		return item.item.GetTechType() == Plugin.ShoulderFlashlightTechType;
	}

	private void HandleToggleInput()
	{
		if (!IsTogglePressed())
		{
			return;
		}
		if (!IsShoulderFlashlightEquipped())
		{
			SetLightEnabled(enabled: false);
			return;
		}
		lightToggleEnabled = !lightToggleEnabled;
		SetLightEnabled(lightToggleEnabled);
	}

	private static bool IsTogglePressed()
	{
		if (!GameInput.IsInitialized)
		{
			return false;
		}
		try
		{
			return GameInput.GetButtonDown(Plugin.ToggleButton);
		}
		catch (NullReferenceException)
		{
			return false;
		}
	}

	private void SetLightEnabled(bool enabled)
	{
		if (enabled)
		{
			EnsureLightExists();
		}
		if (shoulderLight != null)
		{
			shoulderLight.enabled = enabled;
		}
	}

	private void EnsureLightExists()
	{
		if (shoulderLight != null)
		{
			return;
		}
		Transform parent = null;
		if (Player.main != null && Player.main.viewModelCamera != null)
		{
			parent = Player.main.viewModelCamera.transform;
		}
		else if (Camera.main != null)
		{
			parent = Camera.main.transform;
		}
		if (parent == null)
		{
			if (!loggedMissingParent)
			{
				loggedMissingParent = true;
				Plugin.Log.LogWarning("Could not create shoulder flashlight light yet: no player camera found.");
			}
			return;
		}
		loggedMissingParent = false;
		GameObject lightObject = new GameObject("ShoulderFlashlight_Light");
		lightObject.transform.SetParent(parent, false);
		lightObject.transform.localPosition = new Vector3(0.18f, -0.12f, 0.35f);
		lightObject.transform.localRotation = Quaternion.identity;
		shoulderLight = lightObject.AddComponent<Light>();
		shoulderLight.type = LightType.Spot;
		shoulderLight.color = new Color(0.9f, 0.96f, 1f);
		shoulderLight.intensity = 1.35f;
		shoulderLight.range = 65f;
		shoulderLight.spotAngle = 54f;
		shoulderLight.shadows = LightShadows.None;
	}
}
