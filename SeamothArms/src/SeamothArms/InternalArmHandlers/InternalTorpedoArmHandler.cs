using System.Text;
using ModdedArmsHelper.API;
using ModdedArmsHelper.API.ArmHandlers;
using ModdedArmsHelper.API.Interfaces;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.Events;

namespace SeamothArms.InternalArmHandlers;

internal class InternalTorpedoArmHandler : TorpedoArmHandler, ISeamothArm
{
	public override void Awake()
	{
		// Must be base.Awake(), not ((TorpedoArmHandler)this).Awake(): Awake is virtual, so the cast
		// form re-dispatches to this very override and recurses until the stack overflows (native
		// crash with no log). base.Awake() is a non-virtual call to the parent implementation.
		base.Awake();
		((UnityEvent<HandTargetEventData>)(object)handTarget.onHandHover).AddListener((UnityAction<HandTargetEventData>)OnHoverTorpedoStorage);
		((UnityEvent<HandTargetEventData>)(object)handTarget.onHandClick).AddListener((UnityAction<HandTargetEventData>)OnOpenTorpedoStorage);
	}

	public override void Start()
	{
	}

	GameObject ISeamothArm.GetGameObject()
	{
		return ((Component)this).gameObject;
	}

	GameObject ISeamothArm.GetInteractableRoot(GameObject target)
	{
		return null;
	}

	void ISeamothArm.SetSide(SeamothArm arm)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		if (base.container != null)
		{
			base.container.onAddItem -= new OnAddItem(OnAddItem);
			base.container.onRemoveItem -= new OnRemoveItem(OnRemoveItem);
		}
		if ((int)arm == 2)
		{
			((Component)this).transform.localScale = new Vector3(-0.8f, 0.8f, 0.8f);
			base.container = ((Vehicle)((ArmHandler)this).seamoth).GetStorageInSlot(((Vehicle)((ArmHandler)this).seamoth).GetSlotIndex("SeamothArmRight"), ((ArmHandler)this).armTag.techType);
		}
		else
		{
			((Component)this).transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
			base.container = ((Vehicle)((ArmHandler)this).seamoth).GetStorageInSlot(((Vehicle)((ArmHandler)this).seamoth).GetSlotIndex("SeamothArmLeft"), ((ArmHandler)this).armTag.techType);
		}
		if (base.container != null)
		{
			base.container.onAddItem += new OnAddItem(OnAddItem);
			base.container.onRemoveItem += new OnRemoveItem(OnRemoveItem);
		}
		UpdateVisuals();
	}

	bool ISeamothArm.OnUseDown(out float cooldownDuration)
	{
		return TryShoot(out cooldownDuration, verbose: true);
	}

	bool ISeamothArm.OnUseHeld(out float cooldownDuration)
	{
		return TryShoot(out cooldownDuration, verbose: false);
	}

	bool ISeamothArm.OnUseUp(out float cooldownDuration)
	{
		((ArmHandler)this).animator.SetBool("use_tool", false);
		cooldownDuration = 0f;
		return true;
	}

	bool ISeamothArm.OnAltDown()
	{
		return false;
	}

	void ISeamothArm.Update(ref Quaternion aimDirection)
	{
	}

	void ISeamothArm.ResetArm()
	{
		((ArmHandler)this).animator.SetBool("use_tool", false);
	}

	private bool TryShoot(out float cooldownDuration, bool verbose)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		TorpedoType[] torpedoTypes = ((ArmHandler)this).vehicle.torpedoTypes;
		TorpedoType torpedoType = null;
		for (int i = 0; i < torpedoTypes.Length; i++)
		{
			if (base.container.Contains(torpedoTypes[i].techType))
			{
				torpedoType = torpedoTypes[i];
				break;
			}
		}
		float num = Mathf.Clamp(Time.time - base.timeFirstShot, 0f, 5f);
		float num2 = Mathf.Clamp(Time.time - base.timeSecondShot, 0f, 5f);
		float num3 = 5f - num;
		float num4 = 5f - num2;
		if (Mathf.Min(num, num2) < 1f)
		{
			cooldownDuration = 0f;
			return false;
		}
		if (num >= 5f)
		{
			if (Shoot(torpedoType, ((TorpedoArmHandler)this).siloFirst, verbose))
			{
				base.timeFirstShot = Time.time;
				cooldownDuration = Mathf.Max(1f, num4);
				return true;
			}
		}
		else
		{
			if (num2 < 5f)
			{
				cooldownDuration = 0f;
				return false;
			}
			if (Shoot(torpedoType, ((TorpedoArmHandler)this).siloSecond, verbose))
			{
				base.timeSecondShot = Time.time;
				cooldownDuration = Mathf.Max(1f, num3);
				return true;
			}
		}
		((ArmHandler)this).animator.SetBool("use_tool", false);
		cooldownDuration = 0f;
		return false;
	}

	private bool Shoot(TorpedoType torpedoType, Transform siloTransform, bool verbose)
	{
		if (Vehicle.TorpedoShot(base.container, torpedoType, siloTransform))
		{
			Utils.PlayFMODAsset(((TorpedoArmHandler)this).fireSound, siloTransform, 20f);
			((ArmHandler)this).animator.SetBool("use_tool", true);
			if (base.container.count == 0)
			{
				Utils.PlayFMODAsset(((TorpedoArmHandler)this).torpedoDisarmed, ((Component)this).transform, 1f);
			}
			return true;
		}
		if (verbose)
		{
			ErrorMessage.AddError(Language.main.Get("VehicleTorpedoNoAmmo"));
		}
		return false;
	}

	private void OnAddItem(InventoryItem item)
	{
		UpdateVisuals();
	}

	private void OnRemoveItem(InventoryItem item)
	{
		UpdateVisuals();
	}

	private void UpdateVisuals()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		TorpedoType[] torpedoTypes = ((ArmHandler)this).vehicle.torpedoTypes;
		for (int i = 0; i < torpedoTypes.Length; i++)
		{
			num += base.container.GetCount(torpedoTypes[i].techType);
		}
		((TorpedoArmHandler)this).visualTorpedoReload.SetActive(num >= 3);
		((TorpedoArmHandler)this).visualTorpedoSecond.SetActive(num >= 2);
		((TorpedoArmHandler)this).visualTorpedoFirst.SetActive(num >= 1);
	}

	public void OnHoverTorpedoStorage(HandTargetEventData eventData)
	{
		if (base.container != null)
		{
			HandReticle.main.SetText((HandReticle.TextType)0, "SeamothTorpedoStorage", true, (GameInput.Button)4);
			HandReticle.main.SetText((HandReticle.TextType)1, string.Empty, false, (GameInput.Button)44);
			HandReticle.main.SetIcon((HandReticle.IconType)2, 1f);
		}
	}

	public void OnOpenTorpedoStorage(HandTargetEventData eventData)
	{
		OpenTorpedoStorageExternal(eventData.transform);
	}

	public void OpenTorpedoStorageExternal(Transform useTransform)
	{
		if (base.container != null)
		{
			Inventory.main.SetUsedStorage((IItemsContainer)(object)base.container, false);
			Player.main.GetPDA().Open((PDATab)1, useTransform, (PDA.OnClose)null);
		}
	}

	private void OnDestroy()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		if (base.container != null)
		{
			base.container.onAddItem -= new OnAddItem(OnAddItem);
			base.container.onRemoveItem -= new OnRemoveItem(OnRemoveItem);
		}
		((UnityEvent<HandTargetEventData>)(object)((TorpedoArmHandler)this).handTarget.onHandHover).RemoveListener((UnityAction<HandTargetEventData>)OnHoverTorpedoStorage);
		((UnityEvent<HandTargetEventData>)(object)((TorpedoArmHandler)this).handTarget.onHandClick).RemoveListener((UnityAction<HandTargetEventData>)OnOpenTorpedoStorage);
	}

	bool ISeamothArm.HasClaw()
	{
		return false;
	}

	bool ISeamothArm.HasDrill()
	{
		return false;
	}

	bool ISeamothArm.HasPropCannon()
	{
		return false;
	}

	float ISeamothArm.GetEnergyCost()
	{
		return 0f;
	}

	void ISeamothArm.SetRotation(SeamothArm arm, bool isDocked)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)((ArmHandler)this).seamoth == (Object)null)
		{
			return;
		}
		if (isDocked)
		{
			if (((Component)((ArmHandler)this).seamoth).GetComponentInParent<SubRoot>().isCyclops)
			{
				if ((int)arm == 2)
				{
					((Component)this).transform.localRotation = Quaternion.Euler(32f, 336f, 310f);
				}
				else
				{
					((Component)this).transform.localRotation = Quaternion.Euler(32f, 24f, 50f);
				}
			}
			else
			{
				((Component)this).transform.localRotation = Quaternion.Euler(346f, 0f, 0f);
			}
		}
		else
		{
			((Component)this).transform.localRotation = Quaternion.Euler(346f, 0f, 0f);
		}
	}

	void ISeamothArm.GetCustomUseText(GameObject activeTarget, TargetObjectType targetObjectType, ref StringBuilder sb, ref HandReticle.TextType textType, ref HandReticle.IconType iconType, ref bool skipSetIcon)
	{
	}

	void ISeamothArm.OnArmSlotToggled(SeamothArm arm, bool state)
	{
	}
}
