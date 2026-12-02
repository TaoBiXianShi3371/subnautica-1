using Common.Helpers;
using FMOD.Studio;
using UWE;
using UnityEngine;

namespace RepairModule;

/// <summary>
/// Repairs the vehicle it is mounted in while the player pilots it. The module is an active (toggleable)
/// upgrade: once toggled on it repairs at 10% of max health per second for 5 energy per second, and shuts
/// itself off when the hull is whole or the battery drops below 10%.
/// </summary>
public class RepairModuleControl : MonoBehaviour
{
	private const float PowerConsumption = 5f;

	private const float RepairFractionPerSecond = 0.1f;

	private const float LowPowerThreshold = 0.1f;

	private const float LowPowerWarningTime = 3f;

	private Vehicle thisVehicle;
	private EnergyMixin energyMixin;
	private int moduleSlotID;
	private FMOD_CustomLoopingEmitter weldSound;
	private float repairPerSec;
	private bool isToggle;
	private bool isActive;
	private bool isPlayerInThisVehicle;
	private float idleTimer = LowPowerWarningTime;

	/// <summary>
	/// Fetched on demand: caching HandReticle.main in a field during Awake can capture a null instance
	/// depending on which order the vehicles spawn in.
	/// </summary>
	private static HandReticle Reticle => HandReticle.main;

	public void Awake()
	{
		thisVehicle = GetComponent<Vehicle>();
		energyMixin = thisVehicle.GetComponent<EnergyMixin>();

		var weldLoop = ScriptableObject.CreateInstance<FMODAsset>();
		weldLoop.name = "weld_loop";
		weldLoop.path = "event:/tools/welder/weld_loop";

		weldSound = gameObject.AddComponent<FMOD_CustomLoopingEmitter>();
		weldSound.asset = weldLoop;

		repairPerSec = thisVehicle.liveMixin.maxHealth * RepairFractionPerSecond;

		thisVehicle.onToggle += OnToggle;
		thisVehicle.modules.onAddItem += OnAddItem;
		thisVehicle.modules.onRemoveItem += OnRemoveItem;

		Player.main.playerMotorModeChanged.AddHandler(this, new Event<Player.MotorMode>.HandleFunction(OnPlayerMotorModeChanged));

		moduleSlotID = GameHelper.GetSlotIndex(thisVehicle, RepairModulePrefab.TechTypeID);
	}

	public void OnDestroy()
	{
		thisVehicle.onToggle -= OnToggle;
		thisVehicle.modules.onAddItem -= OnAddItem;
		thisVehicle.modules.onRemoveItem -= OnRemoveItem;
		Player.main.playerMotorModeChanged.RemoveHandler(this, OnPlayerMotorModeChanged);
		GameHelper.SetInteractColor(Color.white);
	}

	private void OnPlayerMotorModeChanged(Player.MotorMode newMotorMode)
	{
		if (newMotorMode == Player.MotorMode.Vehicle && Player.main.currentMountedVehicle == thisVehicle)
		{
			isPlayerInThisVehicle = true;
			RefreshActiveState();
			return;
		}

		isPlayerInThisVehicle = false;
		Deactivate();
	}

	private void OnRemoveItem(InventoryItem item)
	{
		if (item.item.GetTechType() == RepairModulePrefab.TechTypeID)
		{
			moduleSlotID = -1;
		}
	}

	private void OnAddItem(InventoryItem item)
	{
		if (item.item.GetTechType() != RepairModulePrefab.TechTypeID)
		{
			return;
		}

		// The PRAWN exposes two extra arm slots in front of the upgrade slots.
		moduleSlotID = thisVehicle is Exosuit
			? thisVehicle.GetSlotByItem(item) - 2
			: thisVehicle.GetSlotByItem(item);
	}

	private void OnToggle(int slotID, bool state)
	{
		if (thisVehicle.GetSlotBinding(slotID) != RepairModulePrefab.TechTypeID)
		{
			return;
		}

		isToggle = state;

		if (state)
		{
			RefreshActiveState();
		}
		else
		{
			Deactivate();
		}
	}

	private void RefreshActiveState()
	{
		isActive = isPlayerInThisVehicle && Player.main.isPiloting && isToggle && moduleSlotID > -1;
	}

	private void Deactivate()
	{
		weldSound.Stop((STOP_MODE)0);
		isActive = false;
		GameHelper.SetInteractColor(Color.white);
		GameHelper.SetProgressColor(Color.white);
	}

	public void Update()
	{
		if (!isActive)
		{
			return;
		}

		LiveMixin hull = thisVehicle.liveMixin;
		float lowPowerCharge = energyMixin.capacity * LowPowerThreshold;

		if (hull.health < hull.maxHealth && energyMixin.charge > lowPowerCharge)
		{
			Repair(hull);
			return;
		}

		if (energyMixin.charge <= lowPowerCharge)
		{
			WarnLowPower();
			return;
		}

		// Nothing left to repair.
		thisVehicle.SlotKeyDown(moduleSlotID);
	}

	private void Repair(LiveMixin hull)
	{
		weldSound.Play();
		energyMixin.ConsumeEnergy(PowerConsumption * Time.deltaTime);

		Reticle.SetIcon(HandReticle.IconType.Progress, 1.5f);
		hull.health += Time.deltaTime * repairPerSec;
		Reticle.SetText(HandReticle.TextType.Hand, "Repairing...", true, GameInput.Button.None);

		float healthFraction = hull.health / hull.maxHealth;
		Color color = healthFraction < 0.5f
			? Color.red
			: healthFraction < 0.75f
				? Color.yellow
				: Color.green;
		GameHelper.SetProgressColor(color);
		GameHelper.SetInteractColor(color);
		Reticle.SetProgress(healthFraction);

		if (hull.health >= hull.maxHealth)
		{
			hull.health = hull.maxHealth;
			thisVehicle.SlotKeyDown(moduleSlotID);
		}
	}

	private void WarnLowPower()
	{
		if (idleTimer <= 0f)
		{
			idleTimer = LowPowerWarningTime;
			thisVehicle.SlotKeyDown(moduleSlotID);
			return;
		}

		weldSound.Stop((STOP_MODE)0);
		idleTimer = Mathf.Max(0f, idleTimer - Time.deltaTime);
		GameHelper.SetInteractColor(Color.red);
		Reticle.SetText(HandReticle.TextType.Hand, "Warning!\nLow Power!", true, GameInput.Button.None);
		Reticle.SetText(HandReticle.TextType.HandSubscript, "Repair Module Disabled!", true, GameInput.Button.None);
	}
}
