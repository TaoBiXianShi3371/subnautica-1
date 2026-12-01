using System.Collections;
using System.Collections.Generic;
using Common;
using Common.Helpers;
using FMOD.Studio;
using UWE;
using UnityEngine;

namespace LaserCannon;

public class LaserCannonControl : MonoBehaviour
{
	private FMODAsset shootSound;

	private FMOD_CustomLoopingEmitter loopingEmitter;

	private GameObject laserRight;

	private GameObject laserLeft;

	private LineRenderer rightBeam;

	private LineRenderer leftBeam;

	private Vector3[] right_beamPositions = (Vector3[])(object)new Vector3[2];

	private Vector3[] left_beamPositions = (Vector3[])(object)new Vector3[2];

	private float powerConsumption = 1f;

	private float laserDamage = 1f;

	/// <summary>Tier of the module in the slots; null until a slot is scanned.</summary>
	private LaserVariant installedVariant;

	private const float maxLaserDistance = 70f;

	private float idleTimer = 3f;

	private float targetDist;

	private Vector3 targetPosition;

	private GameObject targetGameobject;

	private bool isToggle;

	private bool isShoot;

	private float nextShotTime;

	private float beamEndTime;

	/// <summary>Seconds between two shots while the fire button is held.</summary>
	private const float ShotInterval = 0.8f;

	/// <summary>Seconds a single shot stays visible, so a tap shows one full beam.</summary>
	private const float BeamDuration = 0.6f;

	private bool isActive;

	private bool isPlayerInThisVehicle;

	private bool isOnlyHostile;

	private string lowPower_title;

	private string lowPower_message;

	private ObjectHelper objectHelper;

	private static readonly List<TechType> validTargets = new List<TechType>
	{
		(TechType)2509,
		(TechType)2512,
		(TechType)2524,
		(TechType)2534,
		(TechType)2535,
		(TechType)2539,
		(TechType)2549,
		(TechType)2543,
		(TechType)2545,
		(TechType)2548,
		(TechType)2550,
		(TechType)2551,
		(TechType)2552,
		(TechType)2511,
		(TechType)2526,
		(TechType)2527,
		(TechType)2541,
		(TechType)2561,
		(TechType)2540,
		(TechType)2553,
		(TechType)2565,
		(TechType)2562,
		(TechType)4,
		(TechType)31,
		(TechType)37,
		(TechType)38,
		(TechType)4004
	};

	public LaserCannonControl Instance { get; private set; }

	public int moduleSlotID { get; set; } = -1;

	private SeaMoth thisSeamoth { get; set; }

	private EnergyMixin energyMixin { get; set; }

	private Player playerMain { get; set; }

	private PDA PdaMain { get; set; }

	private void Awake()
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected O, but got Unknown
		objectHelper = Main.objectHelper;
		Instance = ((Component)this).gameObject.GetComponent<LaserCannonControl>();
		thisSeamoth = ((Component)Instance).GetComponent<SeaMoth>();
		energyMixin = ((Component)thisSeamoth).GetComponent<EnergyMixin>();
		playerMain = Player.main;
		PdaMain = playerMain.GetPDA();
		isPlayerInThisVehicle = (((Object)(object)playerMain.GetVehicle() == (Object)(object)thisSeamoth) ? true : false);
		shootSound = ScriptableObject.CreateInstance<FMODAsset>();
		((Object)shootSound).name = "laser_fire";
		shootSound.path = "event:/tools/gravcannon/fire";
		loopingEmitter = ((Component)this).gameObject.AddComponent<FMOD_CustomLoopingEmitter>();
		((FMOD_CustomEmitter)loopingEmitter).asset = shootSound;
		CoroutineHost.StartCoroutine(InitializeCannonAsync());
		((Vehicle)thisSeamoth).onToggle += new QuickSlots.OnToggle(OnToggle);
		((Vehicle)thisSeamoth).modules.onAddItem += new OnAddItem(OnAddItem);
		((Vehicle)thisSeamoth).modules.onRemoveItem += new OnRemoveItem(OnRemoveItem);
		playerMain.playerModeChanged.AddHandler((Object)(object)this, (Event<Player.Mode>.HandleFunction)OnPlayerModeChanged);
		Main.OnConfigChanged.AddHandler((Object)(object)this, (Event<bool>.HandleFunction)OnConfigChanged);
	}

	private IEnumerator InitializeCannonAsync()
	{
		CoroutineTask<GameObject> powerTransmitterRequest = CraftData.GetPrefabForTechTypeAsync((TechType)1519, true);
		yield return powerTransmitterRequest;
		GameObject result = powerTransmitterRequest.GetResult();
		if ((Object)(object)result == (Object)null)
		{
			SNLogger.Error($"Cannot get {(object)(TechType)1519} prefab from CraftData!");
			yield break;
		}
		GameObject gameObjectClone = objectHelper.GetGameObjectClone(result.GetComponent<PowerFX>().vfxPrefab, null, setActive: false);
		LineRenderer component = gameObjectClone.GetComponent<LineRenderer>();
		component.startWidth = 0.2f;
		component.endWidth = 0.2f;
		component.positionCount = 2;
		((Renderer)component).receiveShadows = false;
		component.loop = false;
		laserRight = objectHelper.GetGameObjectClone(gameObjectClone, thisSeamoth.torpedoTubeRight, setActive: false);
		((Object)laserRight).name = "laserRight";
		laserRight.transform.localPosition = Vector3.zero;
		laserRight.transform.localRotation = Quaternion.identity;
		rightBeam = laserRight.GetComponent<LineRenderer>();
		laserLeft = objectHelper.GetGameObjectClone(gameObjectClone, thisSeamoth.torpedoTubeLeft, setActive: false);
		((Object)laserLeft).name = "laserLeft";
		laserLeft.transform.localPosition = Vector3.zero;
		laserLeft.transform.localRotation = Quaternion.identity;
		leftBeam = laserLeft.GetComponent<LineRenderer>();
		Object.DestroyImmediate(gameObjectClone);
		OnConfigChanged(parms: true);
	}

	private void OnConfigChanged(bool parms)
	{
		ApplyTuning();
	}

	/// <summary>
	/// Pushes the numbers of the installed tier into the fields Fire() uses. Runs when the options change
	/// and whenever the module in the slots changes, so swapping tiers takes effect immediately.
	/// </summary>
	private void ApplyTuning()
	{
		LaserVariant variant = installedVariant ?? LaserVariant.Base;
		Color color = LaserCannonConfig.BeamColor;

		// InitializeCannonAsync may not have finished yet; the beams are created there.
		if (rightBeam != null)
		{
			((Renderer)rightBeam).material.color = color;
		}

		if (leftBeam != null)
		{
			((Renderer)leftBeam).material.color = color;
		}

		isOnlyHostile = LaserCannonConfig.OnlyHostile;
		laserDamage = variant.Damage;
		powerConsumption = variant.EnergyCost;
		lowPower_title = LaserCannonConfig.LowPowerTitle;
		lowPower_message = LaserCannonConfig.LowPowerMessage;
	}

	private void OnRemoveItem(InventoryItem item)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (LaserVariant.FromTechType(item.item.GetTechType()) != null)
		{
			moduleSlotID = -1;
			installedVariant = null;
			OnDisable();
			((Behaviour)Instance).enabled = false;
		}
	}

	private void OnAddItem(InventoryItem item)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (LaserVariant.FromTechType(item.item.GetTechType()) != null)
		{
			moduleSlotID = ((Vehicle)thisSeamoth).GetSlotByItem(item);
			OnEnable();
			((Behaviour)Instance).enabled = true;
		}
	}

	public void OnDestroy()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (thisSeamoth != null)
		{
			((Vehicle)thisSeamoth).onToggle -= new QuickSlots.OnToggle(OnToggle);
			((Vehicle)thisSeamoth).modules.onAddItem -= new OnAddItem(OnAddItem);
			((Vehicle)thisSeamoth).modules.onRemoveItem -= new OnRemoveItem(OnRemoveItem);
		}

		if (playerMain != null)
		{
			playerMain.playerModeChanged.RemoveHandler((Object)(object)this, (Event<Player.Mode>.HandleFunction)OnPlayerModeChanged);
		}

		Main.OnConfigChanged.RemoveHandler((Object)(object)this, (Event<bool>.HandleFunction)OnConfigChanged);
		GameHelper.SetInteractColor(Color.white);
		Object.Destroy(Instance);
	}

	private void OnPlayerModeChanged(Player.Mode newMode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if ((int)newMode == 2)
		{
			((MonoBehaviour)this).StartCoroutine(WaitForPlayerModeChangeFinished(newMode));
		}
		else
		{
			isActive = false;
		}
	}

	private IEnumerator WaitForPlayerModeChangeFinished(Player.Mode newMode)
	{
		while ((Object)(object)Player.main.currentMountedVehicle == (Object)null)
		{
			yield return null;
		}
		if ((Object)(object)Player.main.currentMountedVehicle == (Object)(object)thisSeamoth)
		{
			isPlayerInThisVehicle = true;
			OnEnable();
		}
		else
		{
			isPlayerInThisVehicle = false;
			OnDisable();
		}
	}

	private void OnToggle(int slotID, bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (LaserVariant.FromTechType(((Vehicle)thisSeamoth).GetSlotBinding(slotID)) != null)
		{
			isToggle = state;
			if (state)
			{
				OnEnable();
			}
			else
			{
				OnDisable();
			}
		}
	}

	private void SetLaserState(bool value)
	{
		laserRight.SetActive(value);
		laserLeft.SetActive(value);
	}

	public void OnEnable()
	{
		// The component is created from the SeaMoth.OnUpgradeModuleChange postfix or from a save load; in
		// both cases the module is already in the slots, so derive the tier and the slot ourselves instead
		// of assuming the patch fired with the right value.
		RescanModuleSlot();
		ApplyTuning();
		isActive = isPlayerInThisVehicle && playerMain != null && playerMain.isPiloting && isToggle && moduleSlotID > -1;
	}

	/// <summary>
	/// Finds the installed module and its tier. If several tiers sit in different slots the strongest one
	/// wins, because the SeaMoth carries a single cannon component.
	/// </summary>
	private void RescanModuleSlot()
	{
		moduleSlotID = -1;
		installedVariant = null;
		if (thisSeamoth == null)
		{
			return;
		}

		int count = ((Vehicle)thisSeamoth).GetSlotCount();
		for (int i = 0; i < count; i++)
		{
			LaserVariant variant = LaserVariant.FromTechType(((Vehicle)thisSeamoth).GetSlotBinding(i));
			if (variant != null && (installedVariant == null || variant.DamageScale > installedVariant.DamageScale))
			{
				installedVariant = variant;
				moduleSlotID = i;
			}
		}
	}

	public void OnDisable()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		SetLaserState(value: false);
		((FMOD_CustomEmitter)loopingEmitter).Stop((STOP_MODE)0);
		isActive = false;
		isShoot = false;
		beamEndTime = 0f;
		GameHelper.SetInteractColor(Color.white);
	}

	private void AddDamageToTarget(GameObject gameObject)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = gameObject.transform.position;
		if (!((Object)(object)gameObject != (Object)null))
		{
			return;
		}
		LiveMixin val = gameObject.GetComponent<LiveMixin>();
		if (val == null)
		{
			val = Utils.FindEnabledAncestorWithComponent<LiveMixin>(gameObject);
		}
		if (val != null)
		{
			if (val.IsAlive())
			{
				val.TakeDamage(laserDamage, position, (DamageType)0, (GameObject)null);
			}
		}
		else if ((Object)(object)gameObject.GetComponent<BreakableResource>() != (Object)null)
		{
			gameObject.SendMessage("BreakIntoResources", (object)null, (SendMessageOptions)1);
		}
	}

	private void AddForceToTarget()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Rigidbody component = targetGameobject.GetComponent<Rigidbody>();
		if ((Object)(object)component != (Object)null)
		{
			component.AddForce((targetPosition).normalized * 20f, (ForceMode)1);
			return;
		}
		component = targetGameobject.GetComponentInChildren<Rigidbody>();
		if ((Object)(object)component != (Object)null)
		{
			component.AddForce((targetPosition).normalized * 20f, (ForceMode)1);
		}
	}

	private void SetBeamTarget(bool applyDamage)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (Targeting.GetTarget(((Component)thisSeamoth).gameObject, 70f, out targetGameobject, out targetDist))
		{
			if (targetGameobject == null)
			{
				CalculateBeamVectors(70f);
				return;
			}

			lock (targetGameobject)
			{
				if (isOnlyHostile)
				{
					TechType item = default(TechType);
					GameObject val = default(GameObject);
					Targeting.GetRoot(targetGameobject, out item, out val);
					if (!validTargets.Contains(item))
					{
						CalculateBeamVectors(targetDist);
						return;
					}
				}
				CalculateBeamVectors(targetDist);
				if (applyDamage)
				{
					AddDamageToTarget(targetGameobject);
					AddForceToTarget();
				}

				return;
			}
		}
		CalculateBeamVectors(70f);
	}

	private void CalculateBeamVectors(float targetDistance)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		Transform aimingTransform = Player.main.camRoot.GetAimingTransform();
		targetPosition = aimingTransform.position + targetDistance * aimingTransform.forward;
		right_beamPositions[0] = laserRight.transform.position;
		right_beamPositions[1] = targetPosition;
		left_beamPositions[0] = laserLeft.transform.position;
		left_beamPositions[1] = targetPosition;
	}

	public void Update()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (!isActive)
		{
			return;
		}
		if (((Behaviour)IngameMenu.main).isActiveAndEnabled || (PdaMain != null && (int)PdaMain.state == 2))
		{
			((Vehicle)thisSeamoth).SlotKeyDown(moduleSlotID);
		}
		if (energyMixin.charge < energyMixin.capacity * 0.1f)
		{
			if (idleTimer > 0f)
			{
				isToggle = false;
				isShoot = false;
				idleTimer = Mathf.Max(0f, idleTimer - Time.deltaTime);
				GameHelper.SetInteractColor(Color.red);
				HandReticle.main.SetText((HandReticle.TextType)0, lowPower_title, false, (GameInput.Button)44);
				HandReticle.main.SetText((HandReticle.TextType)1, lowPower_message, false, (GameInput.Button)44);
			}
			else
			{
				idleTimer = 3f;
				((Vehicle)thisSeamoth).SlotKeyDown(moduleSlotID);
			}
		}
		if (isToggle)
		{
			if (GameInput.GetButtonDown((GameInput.Button)4))
			{
				isShoot = true;
			}

			if (GameInput.GetButtonUp((GameInput.Button)4))
			{
				isShoot = false;
			}

			if (isShoot)
			{
				Fire();
			}
		}
	}

	public void LateUpdate()
	{
		if (!isActive)
		{
			return;
		}

		// Beam objects come from an async load that can fail; never touch them before they exist.
		if (rightBeam == null || leftBeam == null)
		{
			return;
		}

		if (Time.time < beamEndTime)
		{
			SetBeamTarget(applyDamage: false);
			rightBeam.SetPositions(right_beamPositions);
			leftBeam.SetPositions(left_beamPositions);
			SetLaserState(value: true);
		}
		else if (laserRight != null && laserRight.activeSelf)
		{
			SetLaserState(value: false);
			((FMOD_CustomEmitter)loopingEmitter).Stop((STOP_MODE)0);
		}
	}

	/// <summary>
	/// One shot: aim, hit once, show both beams for BeamDuration and play the shot sound. Holding the
	/// button repeats this every ShotInterval; a tap is exactly one shot.
	/// </summary>
	private void Fire()
	{
		if (Time.time < nextShotTime)
		{
			return;
		}

		nextShotTime = Time.time + ShotInterval;
		beamEndTime = Time.time + BeamDuration;
		SetBeamTarget(applyDamage: true);
		rightBeam.SetPositions(right_beamPositions);
		leftBeam.SetPositions(left_beamPositions);
		SetLaserState(value: true);
		((FMOD_CustomEmitter)loopingEmitter).Play();
		energyMixin.ConsumeEnergy(powerConsumption);
	}
}
