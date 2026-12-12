using System;
using System.Collections.Generic;
using System.Text;
using Common;
using HarmonyLib;
using Common.Helpers;
using ModdedArmsHelper.API;
using ModdedArmsHelper.API.Interfaces;
using UWE;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper;

internal sealed class SeamothArmManager : MonoBehaviour
{
	private string[] colorParams = new string[5] { "_Color", "_Tint", "_Color", "_Color2", "_Color3" };

	private string[] specParams = new string[5]
	{
		"_SpecColor",
		string.Empty,
		"_SpecColor",
		"_SpecColor2",
		"_SpecColor3"
	};

	private const SeamothArm Left = SeamothArm.Left;

	private const SeamothArm Right = SeamothArm.Right;

	private SeamothArm currentSelectedArm;

	private VFXConstructing vfxConstructing;

	private ISeamothArm leftArm;

	private ISeamothArm rightArm;

	public TechType currentLeftArmType;

	public TechType currentRightArmType;

	private SeaMoth seamoth;

	public bool armsDirty;

	private Transform leftArmAttach;

	private Transform rightArmAttach;

	private GameObject activeTarget;

	private readonly List<GameObject> GeoCache = new List<GameObject>();

	private List<IItemsContainer> containers = new List<IItemsContainer>();

	private Transform light_left;

	private Transform light_right;

	private PureTransform light_left_default;

	private PureTransform light_right_default;

	private PureTransform light_left_UP;

	private PureTransform light_right_DOWN;

	private StringBuilder sb = new StringBuilder();

	private string uiStringPrimary;

	public Transform aimTargetLeft;

	public Transform aimTargetRight;

	private bool isSeamothArmSlotsReady;

	private bool wakeUpCalled;

	private ObjectHelper objectHelper;

	private TargetObjectType _targetObjectType;

	public Event<bool> onDockedChanged = new Event<bool>();

	private bool leftButtonDownProcessed;

	private bool rightButtonDownProcessed;

	public SeamothArmManager Instance
	{
		get
		{
			if (!isSeamothArmSlotsReady)
			{
				return null;
			}
			return this;
		}
	}

	private EnergyMixin EnergySource => ((Component)seamoth).GetComponent<EnergyMixin>();

	public TechType LeftArmType => currentLeftArmType;

	public TechType RightArmType => currentRightArmType;

	public ISeamothArm LeftArm => leftArm;

	public ISeamothArm RightArm => rightArm;

	public int LeftArmSlotID => ((Vehicle)seamoth).GetSlotIndex("SeamothArmLeft");

	public int RightArmSlotID => ((Vehicle)seamoth).GetSlotIndex("SeamothArmRight");

	public bool IsArmSlotSelected => currentSelectedArm != SeamothArm.None;

	public bool IsAnyArmAttached
	{
		get
		{
			if (leftArm == null)
			{
				return rightArm != null;
			}
			return true;
		}
	}

	public TargetObjectType TargetType => _targetObjectType;

	private void Awake()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected O, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		seamoth = ((Component)this).GetComponent<SeaMoth>();
		objectHelper = ArmServices.main.objectHelper;
		vfxConstructing = ((Component)this).GetComponent<VFXConstructing>();
		light_left = objectHelper.FindDeepChild(((Component)this).gameObject, "light_left").transform;
		light_left_default = new PureTransform(light_left.localPosition, light_left.localRotation, light_left.localScale);
		light_left_UP = new PureTransform(new Vector3(0f, 0.68f, 1f), Quaternion.Euler(0f, 0f, 0f), light_left.localScale);
		light_right = objectHelper.FindDeepChild(((Component)this).gameObject, "light_right").transform;
		light_right_default = new PureTransform(light_right.localPosition, light_right.localRotation, light_right.localScale);
		light_right_DOWN = new PureTransform(new Vector3(0f, -1.21f, 1.04f), Quaternion.Euler(35f, 0f, 0f), light_left.localScale);
		GameObject val = objectHelper.CreateGameObject("leftArmAttachPoint", seamoth.torpedoTubeLeft, new Vector3(-0.93f, 0f, -0.74f), new Vector3(346f, 23f, 0f));
		leftArmAttach = val.transform;
		GameObject val2 = objectHelper.CreateGameObject("rightArmAttachPoint", seamoth.torpedoTubeRight, new Vector3(0.93f, 0f, -0.74f), new Vector3(346f, 337f, 360f));
		rightArmAttach = val2.transform;
		GameObject val3 = objectHelper.CreateGameObject("leftAimForward", ((Component)seamoth).transform);
		aimTargetLeft = val3.transform;
		GameObject val4 = objectHelper.CreateGameObject("rightAimForward", ((Component)seamoth).transform);
		aimTargetRight = val4.transform;
	}

	public void WakeUp()
	{
		if (wakeUpCalled)
		{
			CheckArmSlots();
			return;
		}
		wakeUpCalled = true;
		SNLogger.Log("Received SlotExtender 'WakeUp' message.");
		isSeamothArmSlotsReady = true;
		((Vehicle)seamoth).onToggle += new QuickSlots.OnToggle(OnToggleSlot);
		((Vehicle)seamoth).modules.onEquip += new Equipment.OnEquip(OnEquip);
		((Vehicle)seamoth).modules.onUnequip += new Equipment.OnUnequip(OnUnequip);
		Player.main.playerMotorModeChanged.AddHandler((Object)(object)this, (Event<Player.MotorMode>.HandleFunction)OnPlayerMotorModeChanged);
		onDockedChanged.AddHandler((Object)(object)this, (Event<bool>.HandleFunction)OnDockedChanged);
		CheckArmSlots();
	}

	private void Start()
	{
		// This repository's SlotExtender patches get_slotIDs, so the arm slots exist immediately and it
		// never sends the "WakeUp" message the original SlotExtender used to notify arm mods. Self-init
		// here instead (Start runs after Awake and module deserialize); WakeUp stays for compatibility.
		WakeUp();
	}

	private void OnEquip(string slot, InventoryItem item)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (IsSeamothArm(item.techType, out var result))
		{
			int slotIndex = ((Vehicle)seamoth).GetSlotIndex(slot);
			if (slotIndex == LeftArmSlotID)
			{
				AddArm(SeamothArm.Left, result);
			}
			else if (slotIndex == RightArmSlotID)
			{
				AddArm(SeamothArm.Right, result);
			}
		}
	}

	private void OnUnequip(string slot, InventoryItem item)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (IsSeamothArm(item.item.GetTechType(), out var _))
		{
			int slotIndex = ((Vehicle)seamoth).GetSlotIndex(slot);
			if (slotIndex == LeftArmSlotID)
			{
				RemoveArm(SeamothArm.Left);
			}
			else if (slotIndex == RightArmSlotID)
			{
				RemoveArm(SeamothArm.Right);
			}
		}
	}

	private void OnToggleSlot(int slotID, bool state)
	{
		if (state)
		{
			if (slotID == LeftArmSlotID)
			{
				currentSelectedArm = SeamothArm.Left;
				leftArm?.OnArmSlotToggled(SeamothArm.Left, state: true);
			}
			else if (slotID == RightArmSlotID)
			{
				currentSelectedArm = SeamothArm.Right;
				rightArm?.OnArmSlotToggled(SeamothArm.Right, state: true);
			}
		}
		else
		{
			currentSelectedArm = SeamothArm.None;
			leftArm?.OnArmSlotToggled(SeamothArm.Left, state: false);
			rightArm?.OnArmSlotToggled(SeamothArm.Right, state: false);
			ResetArms();
		}
	}

	private void OnPlayerMotorModeChanged(Player.MotorMode newMotorMode)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)newMotorMode != 3)
		{
			ResetArms();
		}
	}

	private void Update()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		if (!isSeamothArmSlotsReady || armsDirty)
		{
			return;
		}
		bool pilotingMode = ((Vehicle)seamoth).GetPilotingMode();
		bool flag = pilotingMode && !((Vehicle)seamoth).docked;
		if (!pilotingMode)
		{
			return;
		}
		if (AvatarInputHandler.main.IsEnabled())
		{
			Vector3 eulerAngles = ((Component)seamoth).transform.eulerAngles;
			eulerAngles.x = ((Component)MainCamera.camera).transform.eulerAngles.x;
			Quaternion aimDirection = Quaternion.Euler(eulerAngles.x, eulerAngles.y, eulerAngles.z);
			Quaternion aimDirection2 = aimDirection;
			if (flag)
			{
				((Component)aimTargetLeft).transform.position = ((Component)MainCamera.camera).transform.position + aimDirection * Vector3.forward * 100f;
				((Component)aimTargetRight).transform.position = ((Component)MainCamera.camera).transform.position + aimDirection2 * Vector3.forward * 100f;
			}
			if (currentSelectedArm == SeamothArm.Left && leftArm != null)
			{
				leftArm.Update(ref aimDirection);
			}
			else if (currentSelectedArm == SeamothArm.Right && rightArm != null)
			{
				rightArm.Update(ref aimDirection2);
			}
			if (GameInput.GetButtonDown((GameInput.Button)13))
			{
				if (currentSelectedArm == SeamothArm.Left && leftArm != null)
				{
					leftArm.OnAltDown();
				}
				else if (currentSelectedArm == SeamothArm.Right && rightArm != null)
				{
					rightArm.OnAltDown();
				}
			}
		}
		UpdateActiveTarget();
		UpdateUIText();
	}

	private void UpdateActiveTarget()
	{
		if (currentSelectedArm == SeamothArm.None)
		{
			return;
		}
		GameObject val = default(GameObject);
		float num = default(float);
		Targeting.GetTarget(((Component)seamoth).gameObject, 4.8f, out val, out num);
		if (val != null)
		{
			GameObject entityRoot = ApiShims.GetEntityRoot(val);
			entityRoot = ((!((Object)(object)entityRoot != (Object)null)) ? val : entityRoot);
			Pickupable val2 = default(Pickupable);
			if (entityRoot.TryGetComponent<Pickupable>(out val2))
			{
				val = entityRoot;
				_targetObjectType = (val2.isPickupable ? TargetObjectType.Pickupable : TargetObjectType.None);
			}
			else if (entityRoot.GetComponent<BreakableResource>())
			{
				val = entityRoot;
				_targetObjectType = TargetObjectType.Breakable;
			}
			else if (entityRoot.GetComponent<Drillable>())
			{
				val = entityRoot;
				_targetObjectType = TargetObjectType.Drillable;
			}
			else
			{
				val = null;
			}
		}
		if ((Object)(object)val == (Object)null)
		{
			_targetObjectType = TargetObjectType.None;
		}
		activeTarget = val;
	}

	private void UpdateUIText()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		sb.Length = 0;
		sb.AppendLine(LanguageCache.GetButtonFormat("PressToExit", (GameInput.Button)3));
		HandReticle.TextType textType = (HandReticle.TextType)2;
		HandReticle.IconType iconType = (HandReticle.IconType)1;
		bool skipSetIcon = false;
		if (currentSelectedArm != 0)
		{
			if (currentSelectedArm == SeamothArm.Left && leftArm != null)
			{
				leftArm.GetCustomUseText(activeTarget, TargetType, ref sb, ref textType, ref iconType, ref skipSetIcon);
			}
			else if (currentSelectedArm == SeamothArm.Right && rightArm != null)
			{
				rightArm.GetCustomUseText(activeTarget, TargetType, ref sb, ref textType, ref iconType, ref skipSetIcon);
			}
		}
		uiStringPrimary = sb.ToString();
		HandReticle.main.SetTextRaw(textType, uiStringPrimary);
		HandReticle.main.SetTextRaw((HandReticle.TextType)3, string.Empty);
		if (!skipSetIcon)
		{
			HandReticle.main.SetIcon(iconType, 1f);
		}
	}

	private void OnDockedChanged(bool isDocked)
	{
		UpdateColliders();
		if (leftArm != null)
		{
			leftArm.SetRotation(SeamothArm.Left, isDocked);
		}
		if (rightArm != null)
		{
			rightArm.SetRotation(SeamothArm.Right, isDocked);
		}
	}

	/// <summary>
	/// Turns every solid (non-trigger) collider on a mounted Seamoth arm into a trigger. The arms are
	/// cloned from the Exosuit arm prefabs, so they carry solid colliders meant for the Exosuit's own
	/// collision model. On the Seamoth those solid colliders scrape against terrain while driving and,
	/// because the Seamoth's DealDamageOnImpact mirrors 50% of any impact onto itself, that drains its
	/// hull durability. Trigger colliders never raise OnCollisionEnter, which is how the vanilla Exosuit
	/// keeps its arm interaction colliders from hurting the vehicle.
	/// The grappling arm's hook is deliberately left alone: it grabs via OnCollisionEnter, so a trigger
	/// would break it, and it detaches from the arm while flying anyway.
	/// </summary>
	private static void DisableArmPhysicsColliders(ISeamothArm arm)
	{
		Collider[] componentsInChildren = arm.GetGameObject().GetComponentsInChildren<Collider>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].GetComponentInParent<SeamothGrapplingHook>() != null)
			{
				continue;
			}
			componentsInChildren[i].isTrigger = true;
		}
	}

	private void UpdateColliders()
	{
		if (leftArm != null)
		{
			Collider[] componentsInChildren = leftArm.GetGameObject().GetComponentsInChildren<Collider>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (!componentsInChildren[i].isTrigger)
				{
					componentsInChildren[i].enabled = !((Vehicle)seamoth).docked;
				}
			}
		}
		if (rightArm != null)
		{
			Collider[] componentsInChildren2 = rightArm.GetGameObject().GetComponentsInChildren<Collider>(true);
			for (int j = 0; j < componentsInChildren2.Length; j++)
			{
				if (!componentsInChildren2[j].isTrigger)
				{
					componentsInChildren2[j].enabled = !((Vehicle)seamoth).docked;
				}
			}
		}
	}

	private void SetLightsPosition()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (IsAnyArmAttached)
		{
			((Component)light_left).transform.localPosition = light_left_UP.pos;
			((Component)light_left).transform.localRotation = light_left_UP.rot;
			((Component)light_right).transform.localPosition = light_right_DOWN.pos;
			((Component)light_right).transform.localRotation = light_right_DOWN.rot;
		}
		else
		{
			((Component)light_left).transform.localPosition = light_left_default.pos;
			((Component)light_left).transform.localRotation = light_left_default.rot;
			((Component)light_right).transform.localPosition = light_right_default.pos;
			((Component)light_right).transform.localRotation = light_right_default.rot;
		}
	}

	private void GetArmModels()
	{
		GeoCache.Clear();
		if (leftArm != null)
		{
			GameObject item = objectHelper.FindDeepChild(leftArm.GetGameObject(), "ArmModel");
			GeoCache.Add(item);
		}
		if (rightArm != null)
		{
			GameObject item2 = objectHelper.FindDeepChild(rightArm.GetGameObject(), "ArmModel");
			GeoCache.Add(item2);
		}
	}

	private void UpdateArmRenderers()
	{
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		GetArmModels();
		SubName component = ((Component)seamoth).GetComponent<SubName>();
		List<Renderer> list = new List<Renderer>();
		foreach (GameObject item in GeoCache)
		{
			Renderer[] components = item.GetComponents<Renderer>();
			for (int i = 0; i < components.Length; i++)
			{
				list.Add(components[i]);
			}
		}
		int num = 0;
		for (int j = 0; j < list.Count; j++)
		{
			num += list[j].materials.Length;
		}
		for (int k = 0; k < component.rendererInfo.Length; k++)
		{
			SubName.ColorData val = component.rendererInfo[k];
			if (k != 0 && (uint)(k - 3) > 1u)
			{
				continue;
			}
			int num2 = val.renderers.Length;
			Array.Resize(ref val.renderers, num2 + num);
			int num3 = num2;
			for (int l = 0; l < list.Count; l++)
			{
				for (int m = 0; m < list[l].materials.Length; m++)
				{
					val.renderers[num3] = default(SubName.RenderData);
					val.renderers[num3].renderer = list[l];
					val.renderers[num3].materialIndex = m;
					val.renderers[num3].colorProperties = (SubName.PropertyData[])(object)new SubName.PropertyData[2]
					{
						new SubName.PropertyData(false, colorParams[k]),
						new SubName.PropertyData(true, specParams[k])
					};
					num3++;
				}
			}
		}
		Vector3[] array = (Vector3[])(object)new Vector3[component.rendererInfo.Length];
		for (int n = 0; n < component.rendererInfo.Length; n++)
		{
			array[n] = component.rendererInfo[n].HSB;
		}
		component.DeserializeColors(array);
	}

	private void CheckArmSlots()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (IsSeamothArm(((Vehicle)seamoth).modules.GetTechTypeInSlot("SeamothArmLeft"), out var result))
		{
			AddArm(SeamothArm.Left, result);
		}
		if (IsSeamothArm(((Vehicle)seamoth).modules.GetTechTypeInSlot("SeamothArmRight"), out var result2))
		{
			AddArm(SeamothArm.Right, result2);
		}
	}

	private bool IsSeamothArm(TechType techType, out TechType result)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected I4, but got Unknown
		if (Main.armsGraphics.ModdedArmPrefabs.TryGetValue(techType, out var value) && value.GetComponent<ArmTag>().armType == ArmType.SeamothArm)
		{
			result = (TechType)(int)techType;
			return true;
		}
		result = (TechType)0;
		return false;
	}

	public TechType GetSelectedArmTechType()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (currentSelectedArm == SeamothArm.Left)
		{
			return LeftArmType;
		}
		if (currentSelectedArm == SeamothArm.Right)
		{
			return RightArmType;
		}
		return (TechType)0;
	}

	public ISeamothArm GetSelectedArm()
	{
		if (currentSelectedArm == SeamothArm.Left)
		{
			return leftArm;
		}
		if (currentSelectedArm == SeamothArm.Right)
		{
			return rightArm;
		}
		return null;
	}

	public GameObject GetActiveTarget()
	{
		return activeTarget;
	}

	internal bool HasClaw()
	{
		bool flag = false;
		bool flag2 = false;
		if (leftArm != null)
		{
			flag = leftArm.HasClaw();
		}
		if (rightArm != null)
		{
			flag2 = rightArm.HasClaw();
		}
		return flag || flag2;
	}

	internal bool HasDrill()
	{
		bool flag = false;
		bool flag2 = false;
		if (leftArm != null)
		{
			flag = leftArm.HasDrill();
		}
		if (rightArm != null)
		{
			flag2 = rightArm.HasDrill();
		}
		return flag || flag2;
	}

	public bool HasRoomForItem(Pickupable pickupable)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		containers.Clear();
		((Vehicle)seamoth).GetAllStorages(containers);
		foreach (ItemsContainer container in containers)
		{
			if (container.HasRoomFor(pickupable))
			{
				return true;
			}
		}
		return false;
	}

	public ItemsContainer GetRoomForItem(Pickupable pickupable)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		containers.Clear();
		((Vehicle)seamoth).GetAllStorages(containers);
		foreach (ItemsContainer container in containers)
		{
			ItemsContainer val = container;
			if (val.HasRoomFor(pickupable))
			{
				return val;
			}
		}
		return null;
	}

	internal void RemoveArm(SeamothArm arm)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		armsDirty = true;
		if (arm == SeamothArm.Left)
		{
			Object.Destroy((Object)(object)leftArm.GetGameObject());
			leftArm = null;
			currentLeftArmType = (TechType)0;
		}
		else
		{
			Object.Destroy((Object)(object)rightArm.GetGameObject());
			rightArm = null;
			currentRightArmType = (TechType)0;
		}
		SetLightsPosition();
		armsDirty = false;
	}

	internal void AddArm(SeamothArm arm, TechType techType)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		armsDirty = true;
		if (arm == SeamothArm.Left)
		{
			if (leftArm != null)
			{
				Object.Destroy((Object)(object)leftArm.GetGameObject());
				leftArm = null;
			}
			leftArm = Main.armsGraphics.SpawnArm(techType, leftArmAttach);
			DisableArmPhysicsColliders(leftArm);
			leftArm.SetSide(SeamothArm.Left);
			leftArm.SetRotation(SeamothArm.Left, ((Vehicle)seamoth).docked);
			currentLeftArmType = techType;
		}
		else
		{
			if (rightArm != null)
			{
				Object.Destroy((Object)(object)rightArm.GetGameObject());
				rightArm = null;
			}
			rightArm = Main.armsGraphics.SpawnArm(techType, rightArmAttach);
			DisableArmPhysicsColliders(rightArm);
			rightArm.SetSide(SeamothArm.Right);
			rightArm.SetRotation(SeamothArm.Right, ((Vehicle)seamoth).docked);
			currentRightArmType = techType;
		}
		SetLightsPosition();
		vfxConstructing.Regenerate();
		armsDirty = false;
		UpdateColliders();
		UpdateArmRenderers();
	}

	internal void ResetArms()
	{
		leftArm?.ResetArm();
		rightArm?.ResetArm();
	}

	public void SlotArmDown()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Invalid comparison between Unknown and I4
		if (!Player.main.inSeamoth || !AvatarInputHandler.main.IsEnabled() || !((Vehicle)seamoth).IsPowered())
		{
			return;
		}
		if (currentSelectedArm == SeamothArm.Left)
		{
			leftButtonDownProcessed = true;
			if (((Vehicle)seamoth).GetSlotProgress(LeftArmSlotID) == 1f && (int)TechData.GetSlotType(currentLeftArmType) == 3 && leftArm.OnUseDown(out var cooldownDuration))
			{
				if (EnergySource != null)
				{
					EnergySource.ConsumeEnergy(leftArm.GetEnergyCost());
				}
				AccessTools.FieldRefAccess<Vehicle, float[]>("quickSlotTimeUsed")((Vehicle)seamoth)[LeftArmSlotID] = Time.time;
				AccessTools.FieldRefAccess<Vehicle, float[]>("quickSlotCooldown")((Vehicle)seamoth)[LeftArmSlotID] = cooldownDuration;
			}
		}
		else
		{
			if (currentSelectedArm != SeamothArm.Right)
			{
				return;
			}
			rightButtonDownProcessed = true;
			if (((Vehicle)seamoth).GetSlotProgress(RightArmSlotID) == 1f && (int)TechData.GetSlotType(currentRightArmType) == 3 && rightArm.OnUseDown(out var cooldownDuration2))
			{
				if (EnergySource != null)
				{
					EnergySource.ConsumeEnergy(rightArm.GetEnergyCost());
				}
				AccessTools.FieldRefAccess<Vehicle, float[]>("quickSlotTimeUsed")((Vehicle)seamoth)[RightArmSlotID] = Time.time;
				AccessTools.FieldRefAccess<Vehicle, float[]>("quickSlotCooldown")((Vehicle)seamoth)[RightArmSlotID] = cooldownDuration2;
			}
		}
	}

	public void SlotArmHeld()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Invalid comparison between Unknown and I4
		if (!Player.main.inSeamoth || !AvatarInputHandler.main.IsEnabled() || !((Vehicle)seamoth).IsPowered())
		{
			return;
		}
		float cooldownDuration2;
		if (currentSelectedArm == SeamothArm.Left)
		{
			if (leftButtonDownProcessed && ((Vehicle)seamoth).GetSlotProgress(LeftArmSlotID) == 1f && (int)TechData.GetSlotType(currentLeftArmType) == 3 && leftArm.OnUseHeld(out var cooldownDuration))
			{
				AccessTools.FieldRefAccess<Vehicle, float[]>("quickSlotTimeUsed")((Vehicle)seamoth)[LeftArmSlotID] = Time.time;
				AccessTools.FieldRefAccess<Vehicle, float[]>("quickSlotCooldown")((Vehicle)seamoth)[LeftArmSlotID] = cooldownDuration;
			}
		}
		else if (currentSelectedArm == SeamothArm.Right && rightButtonDownProcessed && ((Vehicle)seamoth).GetSlotProgress(RightArmSlotID) == 1f && (int)TechData.GetSlotType(currentRightArmType) == 3 && rightArm.OnUseHeld(out cooldownDuration2))
		{
			AccessTools.FieldRefAccess<Vehicle, float[]>("quickSlotTimeUsed")((Vehicle)seamoth)[RightArmSlotID] = Time.time;
			AccessTools.FieldRefAccess<Vehicle, float[]>("quickSlotCooldown")((Vehicle)seamoth)[RightArmSlotID] = cooldownDuration2;
		}
	}

	public void SlotArmUp()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Invalid comparison between Unknown and I4
		if (!Player.main.inSeamoth || !AvatarInputHandler.main.IsEnabled())
		{
			return;
		}
		if (currentSelectedArm == SeamothArm.Left)
		{
			leftButtonDownProcessed = false;
			QuickSlotType slotType = TechData.GetSlotType(currentLeftArmType);
			if ((int)slotType == 3)
			{
				leftArm.OnUseUp(out var _);
			}
			else if ((int)slotType == 4 && ((Vehicle)seamoth).IsPowered() && ((Vehicle)seamoth).GetSlotProgress(LeftArmSlotID) == 1f)
			{
				if (leftArm.OnUseUp(out var cooldownDuration2))
				{
					AccessTools.FieldRefAccess<Vehicle, float[]>("quickSlotTimeUsed")((Vehicle)seamoth)[LeftArmSlotID] = Time.time;
					AccessTools.FieldRefAccess<Vehicle, float[]>("quickSlotCooldown")((Vehicle)seamoth)[LeftArmSlotID] = cooldownDuration2;
				}
				AccessTools.FieldRefAccess<Vehicle, float[]>("quickSlotCharge")((Vehicle)seamoth)[LeftArmSlotID] = 0f;
			}
		}
		else
		{
			if (currentSelectedArm != SeamothArm.Right)
			{
				return;
			}
			rightButtonDownProcessed = false;
			QuickSlotType slotType2 = TechData.GetSlotType(currentRightArmType);
			if ((int)slotType2 == 3)
			{
				rightArm.OnUseUp(out var _);
			}
			else if ((int)slotType2 == 4 && ((Vehicle)seamoth).IsPowered() && ((Vehicle)seamoth).GetSlotProgress(RightArmSlotID) == 1f)
			{
				if (rightArm.OnUseUp(out var cooldownDuration4))
				{
					AccessTools.FieldRefAccess<Vehicle, float[]>("quickSlotTimeUsed")((Vehicle)seamoth)[RightArmSlotID] = Time.time;
					AccessTools.FieldRefAccess<Vehicle, float[]>("quickSlotCooldown")((Vehicle)seamoth)[RightArmSlotID] = cooldownDuration4;
				}
				AccessTools.FieldRefAccess<Vehicle, float[]>("quickSlotCharge")((Vehicle)seamoth)[RightArmSlotID] = 0f;
			}
		}
	}
}
