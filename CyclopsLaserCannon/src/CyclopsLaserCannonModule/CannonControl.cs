using System.Collections;
using System.Collections.Generic;
using Common;
using Common.Helpers;
using FMOD.Studio;
using Nautilus.Utility;
using TMPro;
using UWE;
using UnityEngine;
using UnityEngine.UI;

namespace CyclopsLaserCannonModule;

public class CannonControl : MonoBehaviour
{
	public SubRoot subroot;

	public SubControl subcontrol;

	public CannonCamera camera_instance;

	private readonly TechType laserCannon = CannonPrefab.TechTypeID;

	private readonly float fireRate = 0.8f;

	private float nextFire;

	private const float maxLaserDistance = 100f;

	private float targetDist;

	private Vector3[] right_right_beamPositions = (Vector3[])(object)new Vector3[2];

	private Vector3[] right_left_beamPositions = (Vector3[])(object)new Vector3[2];

	private Vector3[] left_right_beamPositions = (Vector3[])(object)new Vector3[2];

	private Vector3[] left_left_beamPositions = (Vector3[])(object)new Vector3[2];

	private GameObject targetGameobject;

	private Vector3 targetPosition;

	private FMODAsset turret_fire;

	private FMOD_CustomEmitter turretLeftSound;

	private FMOD_CustomEmitter turretRightSound;

	public bool asyncOperationsComplete;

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

	public GameObject This_Cyclops_Root;

	public GameObject CamPosition_Keel;

	public GameObject CannonCamPosition;

	public GameObject PowerText;

	public GameObject DepthText;

	public GameObject Button_Cannon;

	public GameObject Cannon_Camera;

	private GameObject cannon_base_right;

	private GameObject cannon_right_tube_right;

	private GameObject cannon_right_tube_left;

	private GameObject cannon_right_rotation_point;

	private GameObject cannon_base_left;

	private GameObject cannon_left_tube_right;

	private GameObject cannon_left_tube_left;

	private GameObject cannon_left_rotation_point;

	private LineRenderer right_right;

	private LineRenderer right_left;

	private LineRenderer left_right;

	private LineRenderer left_left;

	private Color beamcolor = Color.green;

	private bool isOnlyHostile;

	private string lowPower_title;

	private string lowPower_message;

	private float laserDamage;

	private float powerConsumption;

	private bool isActive = true;

	private bool isShoot;

	private bool isModuleInserted;

	public bool isPiloting;

	public bool isLowPower;

	public CannonControl Instance { get; private set; }

	public PowerRelay powerRelay
	{
		get
		{
			if (GameModeUtils.RequiresPower())
			{
				return This_Cyclops_Root.GetComponent<PowerRelay>();
			}
			return null;
		}
	}

	public void Awake()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		Instance = this;
		This_Cyclops_Root = ((Component)this).gameObject;
		subroot = This_Cyclops_Root.GetComponent<SubRoot>();
		subcontrol = This_Cyclops_Root.GetComponent<SubControl>();
		subroot.upgradeConsole.modules.onEquip += new Equipment.OnEquip(OnEquip);
		subroot.upgradeConsole.modules.onUnequip += new Equipment.OnUnequip(OnUnequip);
		Main.onConfigurationChanged.AddHandler((Object)(object)this, (Event<string>.HandleFunction)OnConfigurationChanged);
		CreateCannonCamera();
		CreateCannonButton();
		CreateUpgradeConsoleIcon();
		((MonoBehaviour)this).StartCoroutine(AwakeAsync());
	}

	public IEnumerator AwakeAsync()
	{
		TaskResult<bool> val = new TaskResult<bool>();
		CoroutineTask<bool> assetRequest = new CoroutineTask<bool>(LoadAssetsAsync((IOut<bool>)(object)val), val);
		yield return assetRequest;
		if (!assetRequest.GetResult())
		{
			SNLogger.Error("LoadAssetsAsync failed!");
			yield break;
		}
		TaskResult<bool> val2 = new TaskResult<bool>();
		CoroutineTask<bool> cannonRightRequest = new CoroutineTask<bool>(CreateCannonRightAsync((IOut<bool>)(object)val2), val2);
		yield return cannonRightRequest;
		if (!cannonRightRequest.GetResult())
		{
			SNLogger.Error("CreateCannonRightAsync failed!");
			yield break;
		}
		TaskResult<bool> val3 = new TaskResult<bool>();
		CoroutineTask<bool> cannonLeftRequest = new CoroutineTask<bool>(CreateCannonLeftAsync((IOut<bool>)(object)val3), val3);
		yield return cannonLeftRequest;
		if (!cannonLeftRequest.GetResult())
		{
			SNLogger.Error("CreateCannonLeftAsync failed!");
			yield break;
		}
		turret_fire = ScriptableObject.CreateInstance<FMODAsset>();
		((Object)turret_fire).name = "turret_fire";
		turret_fire.path = "event:/sub/seamoth/torpedo_fire";
		turretLeftSound = cannon_left_rotation_point.AddComponent<FMOD_CustomEmitter>();
		turretLeftSound.asset = turret_fire;
		turretRightSound = cannon_right_rotation_point.AddComponent<FMOD_CustomEmitter>();
		turretRightSound.asset = turret_fire;
		SetOnlyHostile();
		SetLaserStrength();
		SetLaserSFXVolume();
		SetWarningMessage();
		asyncOperationsComplete = true;
		((MonoBehaviour)this).StartCoroutine(LaserCannonSetActiveAsync(value: false));
	}

	public IEnumerator LoadAssetsAsync(IOut<bool> success)
	{
		Texture2D val = ImageUtils.LoadTextureFromFile(Main.modFolder + "/Assets/cannon_Button.png", (TextureFormat)25);
		Main.buttonSprite = Sprite.Create(val, new Rect(0f, 0f, (float)((Texture)val).width, (float)((Texture)val).height), new Vector2((float)((Texture)val).width * 0.5f, (float)((Texture)val).height * 0.5f));
		TaskResult<Material> materialResult = new TaskResult<Material>();
		CoroutineTask<Material> materialRequest = new CoroutineTask<Material>(GraphicsHelper.GetResourceMaterialAsync("WorldEntities/Doodads/Precursor/PrecursorTeleporter.prefab", "precursor_interior_teleporter_02_01", 0, (IOut<Material>)(object)materialResult), materialResult);
		yield return materialRequest;
		if ((Object)(object)materialRequest.GetResult() == (Object)null)
		{
			SNLogger.Error("GetResourceMaterialAsync failed!");
			success.Set(false);
			yield break;
		}
		Main.cannon_material = materialResult.Get();
		((Object)Main.cannon_material).name = "cannon_material";
		Main.isAssetsLoaded = true;
		success.Set(true);
	}

	public void Start()
	{
		Player.main.playerModeChanged.AddHandler((Object)(object)this, (Event<Player.Mode>.HandleFunction)OnPlayerModeChanged);
		Player.main.currentSubChangedEvent.AddHandler((Object)(object)this, (Event<SubRoot>.HandleFunction)OnSubRootChanged);
	}

	public void OnDestroy()
	{
		if (Player.main != null)
		{
			Player.main.playerModeChanged.RemoveHandler((Object)(object)this, (Event<Player.Mode>.HandleFunction)OnPlayerModeChanged);
			Player.main.currentSubChangedEvent.RemoveHandler((Object)(object)this, (Event<SubRoot>.HandleFunction)OnSubRootChanged);
		}

		// Restore the player camera before the camera object is destroyed, otherwise the view stays
		// locked to the turret with MainCameraControl disabled.
		if (camera_instance != null)
		{
			camera_instance.ExitCamera();
		}

		Object.Destroy(cannon_base_right);
		Object.Destroy(cannon_base_left);
		Object.Destroy(Button_Cannon);
		Object.Destroy(Cannon_Camera);
		Object.Destroy(CannonCamPosition);
		Object.Destroy(Instance);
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

	private void AddForceToTarget(Transform source, GameObject targetObject)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Rigidbody component = targetObject.GetComponent<Rigidbody>();
		Vector3 forward = source.forward;
		if ((Object)(object)component != (Object)null)
		{
			component.AddForce(forward * 20f, (ForceMode)1);
			return;
		}
		component = targetObject.GetComponentInChildren<Rigidbody>();
		if ((Object)(object)component != (Object)null)
		{
			component.AddForce(forward * 20f, (ForceMode)1);
		}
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
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		Transform aimingTransform = Player.main.camRoot.GetAimingTransform();
		targetPosition = aimingTransform.position + targetDistance * aimingTransform.forward;
		left_right_beamPositions[0] = cannon_left_tube_right.transform.position;
		left_right_beamPositions[1] = targetPosition;
		left_left_beamPositions[0] = cannon_left_tube_left.transform.position;
		left_left_beamPositions[1] = targetPosition;
		right_right_beamPositions[0] = cannon_right_tube_right.transform.position;
		right_right_beamPositions[1] = targetPosition;
		right_left_beamPositions[0] = cannon_right_tube_left.transform.position;
		right_left_beamPositions[1] = targetPosition;
	}

	private void SetBeamTarget()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (Targeting.GetTarget(This_Cyclops_Root, 100f, out targetGameobject, out targetDist))
		{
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
				AddDamageToTarget(targetGameobject);
				AddForceToTarget(Player.main.camRoot.GetAimingTransform(), targetGameobject);
				return;
			}
		}
		CalculateBeamVectors(100f);
	}

	public void Update()
	{
		// Safety net for any path that changes isPiloting without firing the event (or fires it
		// after the UI already moved on): never leave the cannon camera on while not piloting.
		if (!isPiloting && camera_instance != null && camera_instance.usingCamera)
		{
			camera_instance.ExitCamera();
		}

		if (!asyncOperationsComplete)
		{
			return;
		}
		if ((Object)(object)powerRelay != (Object)null)
		{
			if (powerRelay.GetPower() < powerRelay.GetMaxPower() * 0.2f)
			{
				isLowPower = true;
				isShoot = false;
			}
			else
			{
				isLowPower = false;
			}
		}
		if (!isModuleInserted || !isActive || isLowPower || !isPiloting || !camera_instance.usingCamera)
		{
			return;
		}
		if (GameInput.GetButtonDown((GameInput.Button)4) && Time.time > nextFire)
		{
			turretLeftSound.Play();
			turretRightSound.Play();
			nextFire = Time.time + fireRate;
			isShoot = true;
			if ((Object)(object)powerRelay != (Object)null)
			{
				float num = default(float);
				PowerSystem.ConsumeEnergy((IPowerInterface)(object)powerRelay, powerConsumption, out num);
			}
		}
		if (Time.time > nextFire)
		{
			turretLeftSound.Stop((STOP_MODE)0);
			turretRightSound.Stop((STOP_MODE)0);
			isShoot = false;
		}
	}

	private void SetLaserState(bool value)
	{
		cannon_right_tube_right.SetActive(value);
		cannon_right_tube_left.SetActive(value);
		cannon_left_tube_right.SetActive(value);
		cannon_left_tube_left.SetActive(value);
	}

	public void LateUpdate()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (isActive && isModuleInserted && isPiloting && camera_instance.usingCamera)
		{
			Quaternion localRotation = CannonCamPosition.transform.localRotation;
			Vector3 eulerAngles = (localRotation).eulerAngles;
			cannon_right_rotation_point.transform.localRotation = Quaternion.Euler(eulerAngles.x, 0f - eulerAngles.y, eulerAngles.z);
			cannon_left_rotation_point.transform.localRotation = Quaternion.Euler(eulerAngles.x, 0f - eulerAngles.y, eulerAngles.z);
			if (isShoot)
			{
				SetBeamTarget();
				right_right.SetPositions(right_right_beamPositions);
				right_left.SetPositions(right_left_beamPositions);
				left_right.SetPositions(left_right_beamPositions);
				left_left.SetPositions(left_left_beamPositions);
				SetLaserState(value: true);
			}
			else
			{
				SetLaserState(value: false);
			}
		}
	}

	private void CreateCannonButton()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		GameObject gameObject = ((Component)This_Cyclops_Root.transform.Find("HelmHUD/HelmHUDVisuals/Canvas_RightHUD/Abilities")).gameObject;
		GameObject val = Radical.FindChild(gameObject, "Button_Camera");
		Button_Cannon = Object.Instantiate<GameObject>(val, gameObject.transform, false);
		Object.Destroy((Object)(object)Button_Cannon.GetComponent<CyclopsExternalCamsButton>());
		((Object)Button_Cannon).name = "Button_Cannon";
		Button_Cannon.transform.localPosition = new Vector3(-300f, 432f, 0f);
		Radical.EnsureComponent<CannonButton>(Button_Cannon).control_instance = this;
	}

	private void CreateUpgradeConsoleIcon()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Transform val = This_Cyclops_Root.transform.Find("UpgradeConsoleHUD/UpgradeConsole_Canvas_Main/Icons");
		GameObject obj = Object.Instantiate<GameObject>(((Component)val.Find("ShieldIcon")).gameObject, val, false);
		obj.GetComponent<CyclopsUpgradeConsoleIcon>().upgradeType = CannonPrefab.TechTypeID;
		Sprite sprite = ImageUtils.LoadSpriteFromFile(Main.modFolder + "/Assets/UpgradeConsoleHUDIcon.png", (TextureFormat)25);
		obj.GetComponent<Image>().sprite = sprite;
	}

	private void CreateCannonCamera()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		CamPosition_Keel = ((Component)This_Cyclops_Root.transform.Find("ExternalCams/CamPosition_Keel")).gameObject;
		CannonCamPosition = new GameObject("CannonCamPosition");
		CannonCamPosition.transform.SetParent(((Component)this).transform, false);
		CannonCamPosition.transform.localPosition = CamPosition_Keel.transform.localPosition;
		CannonCamPosition.transform.localRotation = Quaternion.Euler(25f, 180f, 0f);
		GameObject val = Radical.FindChild(((Component)uGUI_CameraCyclops.main).gameObject, "Content");
		GameObject val2 = Radical.FindChild(val, "CameraCyclops");
		Cannon_Camera = Object.Instantiate<GameObject>(val2, val.transform, false);
		Object.Destroy((Object)(object)Radical.FindChild(Cannon_Camera, "FrameLeft"));
		Object.Destroy((Object)(object)Radical.FindChild(Cannon_Camera, "FrameRight"));
		Object.Destroy((Object)(object)Radical.FindChild(Cannon_Camera, "Fader"));
		((Object)Cannon_Camera).name = "Cannon_Camera";
		GameObject gameObject = ((Component)This_Cyclops_Root.transform.Find("HelmHUD/HelmHUDVisuals/Canvas_CenterHUD")).gameObject;
		GameObject val3 = Radical.FindChild(gameObject, "PowerStatus");
		GameObject obj = Radical.FindChild(val3, "PowerIcon");
		PowerText = Radical.FindChild(val3, "PowerText");
		DepthText = Radical.FindChild(Radical.FindChild(gameObject, "DepthStatus"), "DepthText");
		GameObject obj2 = Object.Instantiate<GameObject>(obj, Cannon_Camera.transform, false);
		GameObject val4 = Object.Instantiate<GameObject>(PowerText, Cannon_Camera.transform, false);
		GameObject val5 = Object.Instantiate<GameObject>(DepthText, Cannon_Camera.transform, false);
		GameObject val6 = Object.Instantiate<GameObject>(DepthText, Cannon_Camera.transform, false);
		obj2.transform.localPosition = new Vector3(60f, 400f, 0f);
		obj2.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
		val4.transform.localPosition = new Vector3(122f, 400f, 0f);
		val4.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
		val5.transform.localPosition = new Vector3(-40f, 400f, 0f);
		val5.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
		val6.transform.localPosition = new Vector3(2f, 220f, 0f);
		val6.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
		((Object)val6).name = "LowPowerText";
		camera_instance = Radical.EnsureComponent<CannonCamera>(Cannon_Camera);
		camera_instance.control_instance = this;
		camera_instance.PowerText = val4.GetComponent<TextMeshProUGUI>();
		camera_instance.DepthText = val5.GetComponent<TextMeshProUGUI>();
		camera_instance.LowPowerText = val6.GetComponent<TextMeshProUGUI>();
	}

	private IEnumerator CreateCannonRightAsync(IOut<bool> success)
	{
		cannon_base_right = new GameObject("cannon_base_right");
		cannon_base_right.transform.SetParent(((Component)this).gameObject.transform, false);
		cannon_base_right.transform.localPosition = new Vector3(-3.55f, -7.19f, 0.81f);
		cannon_base_right.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		CoroutineTask<GameObject> circuitBoxRequest = CraftData.GetPrefabForTechTypeAsync((TechType)1801, true);
		yield return circuitBoxRequest;
		GameObject result = circuitBoxRequest.GetResult();
		if ((Object)(object)result == (Object)null)
		{
			SNLogger.Error($"Cannot get {(object)(TechType)1801} prefab from CraftData!");
			success.Set(false);
			yield break;
		}
		GameObject obj = Object.Instantiate<GameObject>(result, cannon_base_right.transform, false);
		obj.CleanObject();
		((Object)obj).name = "cannon_right_circuit_box";
		obj.transform.localPosition = new Vector3(-0.56f, 0.43f, -0.66f);
		obj.transform.localScale = new Vector3(0.72f, -0.72f, 0.72f);
		obj.transform.localRotation = Quaternion.Euler(78f, 270f, 180f);
		CoroutineTask<GameObject> powerTransmitterRequest = CraftData.GetPrefabForTechTypeAsync((TechType)1519, true);
		yield return powerTransmitterRequest;
		GameObject result2 = powerTransmitterRequest.GetResult();
		if ((Object)(object)result2 == (Object)null)
		{
			SNLogger.Error($"Cannot get {(object)(TechType)1519} prefab from CraftData!");
			success.Set(false);
			yield break;
		}
		GameObject val = Object.Instantiate<GameObject>(result2, cannon_base_right.transform, false);
		Utils.ZeroTransform(val.transform);
		GameObject laserBeam = Object.Instantiate<GameObject>(val.GetComponent<PowerFX>().vfxPrefab, (Transform)null, false);
		laserBeam.SetActive(false);
		LineRenderer component = laserBeam.GetComponent<LineRenderer>();
		component.startWidth = 0.2f;
		component.endWidth = 0.2f;
		component.positionCount = 2;
		((Renderer)component).material.color = beamcolor;
		Object.Destroy((Object)(object)Radical.FindChild(val, "powerFX_AttachPoint"));
		Object.Destroy((Object)(object)Radical.FindChild(val, "builder trigger"));
		val.CleanObject();
		((Object)val).name = "cannon_pylon_right";
		val.transform.localPosition = new Vector3(0f, 0.44f, 0f);
		val.transform.localRotation = Quaternion.Euler(0f, 180f, 180f);
		cannon_right_rotation_point = new GameObject("cannon_right_rotation_point");
		cannon_right_rotation_point.transform.SetParent(val.transform, false);
		cannon_right_rotation_point.transform.localPosition = new Vector3(0f, 0.98f, 0f);
		cannon_right_rotation_point.transform.localRotation = Quaternion.Euler(25f, 180f, 0f);
		CoroutineTask<GameObject> torpedoArmRequest = CraftData.GetPrefabForTechTypeAsync((TechType)2122, true);
		yield return torpedoArmRequest;
		GameObject result3 = torpedoArmRequest.GetResult();
		if ((Object)(object)result3 == (Object)null)
		{
			SNLogger.Error($"Cannot get {(object)(TechType)2122} prefab from CraftData!");
			success.Set(false);
			yield break;
		}
		GameObject val2 = Object.Instantiate<GameObject>(result3, cannon_right_rotation_point.transform, false);
		Object.Destroy((Object)(object)Radical.FindChild(val2, "GameObject"));
		((Object)val2.transform.Find("model/exosuit_rig_armLeft:exosuit_torpedoLauncher_geo")).name = "cannon_model";
		val2.CleanObject();
		((Object)val2).name = "cannon_right";
		val2.transform.localPosition = new Vector3(0f, 0.14f, -0.66f);
		val2.transform.localRotation = Quaternion.Euler(0f, 270f, 180f);
		GraphicsHelper.SetMeshMaterial(((Component)val2.transform.Find("model/cannon_model")).gameObject, Main.cannon_material, 1);
		cannon_right_tube_right = Object.Instantiate<GameObject>(laserBeam, val2.transform, Vector3.zero, Quaternion.identity, false);
		((Object)cannon_right_tube_right).name = "cannon_right_tube_right";
		cannon_right_tube_right.transform.localPosition = new Vector3(0.68f, 0f, -0.17f);
		cannon_right_tube_right.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
		right_right = cannon_right_tube_right.GetComponent<LineRenderer>();
		cannon_right_tube_left = Object.Instantiate<GameObject>(laserBeam, val2.transform, Vector3.zero, Quaternion.identity, false);
		((Object)cannon_right_tube_left).name = "cannon_right_tube_left";
		cannon_right_tube_left.transform.localPosition = new Vector3(0.68f, 0f, 0.17f);
		cannon_right_tube_left.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
		right_left = cannon_right_tube_left.GetComponent<LineRenderer>();
		Object.Destroy(laserBeam);
		success.Set(true);
	}

	private IEnumerator CreateCannonLeftAsync(IOut<bool> success)
	{
		cannon_base_left = new GameObject("cannon_base_left");
		cannon_base_left.transform.SetParent(((Component)this).gameObject.transform);
		cannon_base_left.transform.localPosition = new Vector3(3.55f, -7.19f, 0.81f);
		cannon_base_left.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		CoroutineTask<GameObject> circuitBoxRequest = CraftData.GetPrefabForTechTypeAsync((TechType)1801, true);
		yield return circuitBoxRequest;
		GameObject result = circuitBoxRequest.GetResult();
		if ((Object)(object)result == (Object)null)
		{
			SNLogger.Error($"Cannot get {(object)(TechType)1801} prefab from CraftData!");
			success.Set(false);
			yield break;
		}
		GameObject obj = Object.Instantiate<GameObject>(result, cannon_base_left.transform, false);
		obj.CleanObject();
		((Object)obj).name = "cannon_left_circuit_box";
		obj.transform.localPosition = new Vector3(0.56f, 0.48f, -0.66f);
		obj.transform.localScale = new Vector3(0.72f, 0.72f, 0.72f);
		obj.transform.localRotation = Quaternion.Euler(72f, 90f, 0f);
		CoroutineTask<GameObject> powerTransmitterRequest = CraftData.GetPrefabForTechTypeAsync((TechType)1519, true);
		yield return powerTransmitterRequest;
		GameObject result2 = powerTransmitterRequest.GetResult();
		if ((Object)(object)result2 == (Object)null)
		{
			SNLogger.Error($"Cannot get {(object)(TechType)1519} prefab from CraftData!");
			success.Set(false);
			yield break;
		}
		GameObject val = Object.Instantiate<GameObject>(result2, cannon_base_left.transform, false);
		Utils.ZeroTransform(val.transform);
		GameObject laserBeam = Object.Instantiate<GameObject>(val.GetComponent<PowerFX>().vfxPrefab, cannon_base_left.transform, false);
		laserBeam.SetActive(false);
		LineRenderer component = laserBeam.GetComponent<LineRenderer>();
		component.startWidth = 0.2f;
		component.endWidth = 0.2f;
		component.positionCount = 2;
		((Renderer)component).material.color = beamcolor;
		Object.Destroy((Object)(object)Radical.FindChild(val, "powerFX_AttachPoint"));
		Object.Destroy((Object)(object)Radical.FindChild(val, "builder trigger"));
		val.CleanObject();
		((Object)val).name = "cannon_pylon_left";
		val.transform.localPosition = new Vector3(0f, 0.44f, 0f);
		val.transform.localRotation = Quaternion.Euler(0f, 180f, 180f);
		cannon_left_rotation_point = new GameObject("cannon_left_rotation_point");
		cannon_left_rotation_point.transform.SetParent(val.transform, false);
		cannon_left_rotation_point.transform.localPosition = new Vector3(0f, 0.98f, 0f);
		cannon_left_rotation_point.transform.localRotation = Quaternion.Euler(25f, 180f, 0f);
		CoroutineTask<GameObject> torpedoArmRequest = CraftData.GetPrefabForTechTypeAsync((TechType)2122, true);
		yield return torpedoArmRequest;
		GameObject result3 = torpedoArmRequest.GetResult();
		if ((Object)(object)result3 == (Object)null)
		{
			SNLogger.Error($"Cannot get {(object)(TechType)2122} prefab from CraftData!");
			success.Set(false);
			yield break;
		}
		GameObject val2 = Object.Instantiate<GameObject>(result3, cannon_left_rotation_point.transform, false);
		Object.Destroy((Object)(object)Radical.FindChild(val2, "GameObject"));
		((Object)val2.transform.Find("model/exosuit_rig_armLeft:exosuit_torpedoLauncher_geo")).name = "cannon_model";
		val2.CleanObject();
		((Object)val2).name = "cannon_left";
		val2.transform.localPosition = new Vector3(0f, 0.14f, -0.66f);
		val2.transform.localRotation = Quaternion.Euler(0f, 270f, 180f);
		GraphicsHelper.SetMeshMaterial(((Component)val2.transform.Find("model/cannon_model")).gameObject, Main.cannon_material, 1);
		cannon_left_tube_right = Object.Instantiate<GameObject>(laserBeam, val2.transform, Vector3.zero, Quaternion.identity, false);
		((Object)cannon_left_tube_right).name = "cannon_left_tube_right";
		cannon_left_tube_right.transform.localPosition = new Vector3(0.68f, 0f, -0.17f);
		cannon_left_tube_right.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
		left_right = cannon_left_tube_right.GetComponent<LineRenderer>();
		cannon_left_tube_left = Object.Instantiate<GameObject>(laserBeam, val2.transform, Vector3.zero, Quaternion.identity, false);
		((Object)cannon_left_tube_left).name = "cannon_left_tube_left";
		cannon_left_tube_left.transform.localPosition = new Vector3(0.68f, 0f, 0.17f);
		cannon_left_tube_left.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
		left_left = cannon_left_tube_left.GetComponent<LineRenderer>();
		Object.Destroy(laserBeam);
		success.Set(true);
	}

	private void SetOnlyHostile()
	{
		isOnlyHostile = Settings.OnlyHostile.Value;
	}

	private void SetLaserStrength()
	{
		laserDamage = Mathf.Clamp(Settings.Damage.Value, 1f, 100f);
		powerConsumption = 1f + laserDamage * 0.05f;
	}

	private void SetWarningMessage()
	{
		lowPower_title = Localization.Translate(Localization.LowPowerTitle);
		lowPower_message = Localization.Translate(Localization.LowPowerMessage);
	}

	private void SetLaserSFXVolume()
	{
		// Upstream parsed this value and never used it; the option is kept, still without effect.
		_ = Mathf.Clamp01(Settings.SfxVolume.Value / 10f);
	}

	private IEnumerator LaserCannonSetActiveAsync(bool value)
	{
		while (!asyncOperationsComplete)
		{
			yield return null;
		}
		cannon_base_right.SetActive(value);
		cannon_base_left.SetActive(value);
		Button_Cannon.SetActive(value);
	}

	private void OnConfigurationChanged(string configToChange)
	{
		switch (configToChange)
		{
		case "Damage":
			SetLaserStrength();
			break;
		case "OnlyHostile":
			SetOnlyHostile();
			break;
		case "SFX_Volume":
			SetLaserSFXVolume();
			break;
		}
	}

	private void OnPlayerModeChanged(Player.Mode newMode)
	{
		isPiloting = newMode == Player.Mode.Piloting;
		if (isPiloting)
		{
			return;
		}

		// Leaving the helm while looking through the cannon used to leave the player stuck in the
		// turret view: MainCameraControl stayed disabled and SNCameraRoot stayed parented to the
		// cannon, so the only way out was pressing the cannon's own exit key first.
		if (camera_instance != null && camera_instance.usingCamera)
		{
			camera_instance.ExitCamera();
		}
	}

	internal void OnSubRootChanged(SubRoot newSubRoot)
	{
		isActive = (Object)(object)newSubRoot == (Object)(object)subroot;
		if (isActive)
		{
			return;
		}

		// Same for leaving the sub entirely (docking, dying, teleporting out).
		if (camera_instance != null && camera_instance.usingCamera)
		{
			camera_instance.ExitCamera();
		}
	}

	private void OnUnequip(string slot, InventoryItem item)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (item.techType == CannonPrefab.TechTypeID)
		{
			isModuleInserted = false;
			((MonoBehaviour)this).StartCoroutine(LaserCannonSetActiveAsync(isModuleInserted));
		}
	}

	private void OnEquip(string slot, InventoryItem item)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (item.techType == CannonPrefab.TechTypeID)
		{
			isModuleInserted = true;
			((MonoBehaviour)this).StartCoroutine(LaserCannonSetActiveAsync(isModuleInserted));
		}
	}

	public void CyclopsUpgradeModuleChange(TechType techType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (techType == CannonPrefab.TechTypeID)
		{
			isModuleInserted = true;
			((MonoBehaviour)this).StartCoroutine(LaserCannonSetActiveAsync(isModuleInserted));
		}
	}
}
