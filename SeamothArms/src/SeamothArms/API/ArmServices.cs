using System.Collections.Generic;
using Common;
using Common.Helpers;
using ModdedArmsHelper.API.Interfaces;
using Nautilus.Assets;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.API;

/// <summary>
/// The defining helper class for all new modded arms.
/// </summary>
public sealed class ArmServices
{
	private static readonly ArmServices _main;

	private ObjectHelper _objectHelper;

	internal Dictionary<CraftableModdedArm, IArmModdingRequest> waitForRegistration = new Dictionary<CraftableModdedArm, IArmModdingRequest>();

	/// <summary>
	/// A property that can be used to set custom (modded) Seamoth/Exosuit drill arm damage to LiveMixin.
	/// </summary>
	public float customDrillDamageToLiveMixin { get; set; } = 4f;


	/// <summary>
	/// A property that can be used to access this class.
	/// </summary>
	public static ArmServices main => _main;

	/// <summary>
	/// A property that can be used to access the <see cref="T:Common.Helpers.ObjectHelper" /> helper class.
	/// </summary>
	public ObjectHelper objectHelper
	{
		get
		{
			if (_objectHelper == null)
			{
				_objectHelper = new ObjectHelper();
			}
			return _objectHelper;
		}
	}

	static ArmServices()
	{
		_main = new ArmServices();
		SNLogger.Log("ArmServices created.");
	}

	private ArmServices()
	{
	}

	internal void RegisterArm(CraftableModdedArm armPrefab, IArmModdingRequest armModdingRequest)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		PrefabInfo info = ((CustomPrefab)armPrefab).Info;
		SNLogger.Log($"TechType [{(info).TechType}] applied for registration.");
		if (!waitForRegistration.ContainsKey(armPrefab))
		{
			waitForRegistration.Add(armPrefab, armModdingRequest);
		}
	}

	/// <summary>
	/// This method examines whether there is enough space for the <see cref="T:Pickupable" /> item in the <see cref="T:SeaMoth" /> storage modules.
	/// </summary>
	/// <returns>
	/// <c>true</c> if any of <see cref="T:SeaMoth" /> storage module have an enough space for the <see cref="T:Pickupable" /> item.<br />Otherwise, returns <c>false</c>. 
	/// </returns>
	public bool HasRoomForItem(SeaMoth seamoth, Pickupable pickupable)
	{
		return ((Component)seamoth).GetComponent<SeamothArmManager>().HasRoomForItem(pickupable);
	}

	/// <summary>
	/// This method is examine if any of the <see cref="T:SeaMoth" /> storage module that can fits the <see cref="T:Pickupable" /> item.
	/// </summary>
	/// <returns>
	/// an <see cref="T:ItemsContainer" /> if any of <see cref="T:SeaMoth" /> storage module have an enough space for the <see cref="T:Pickupable" /> item.<br />Otherwise, returns <c>null</c>. 
	/// </returns>
	public ItemsContainer GetRoomForItem(SeaMoth seamoth, Pickupable pickupable)
	{
		return ((Component)seamoth).GetComponent<SeamothArmManager>().GetRoomForItem(pickupable);
	}

	/// <summary>
	/// This method is examine of the the current mounted left arm <see cref="T:TechType" /> of the <see cref="T:SeaMoth" />.
	/// </summary>
	/// <returns>
	/// If any arm mounted in the left arm socket, returns the arm <see cref="T:TechType" />.<br />Otherwise, returns <see cref="F:TechType.None" />. 
	/// </returns>
	public TechType GetLeftArmType(SeaMoth seamoth)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)seamoth).GetComponent<SeamothArmManager>().currentLeftArmType;
	}

	/// <summary>
	/// This method is examine of the current mounted right arm <see cref="T:TechType" /> of the <see cref="T:SeaMoth" />.
	/// </summary>
	/// <returns>
	/// If any arm mounted in the right arm socket, returns the arm <see cref="T:TechType" />.<br />Otherwise, returns <see cref="F:TechType.None" />. 
	/// </returns>
	public TechType GetRightArmType(SeaMoth seamoth)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)seamoth).GetComponent<SeamothArmManager>().currentRightArmType;
	}

	/// <summary>
	/// This method is examine of the <see cref="T:SeaMoth" /> left arm slot.
	/// </summary>
	/// <returns>
	/// If any arm mounted in the left arm slot, returns the arm slot ID.<br />Otherwise, returns <c>-1</c>. 
	/// </returns>
	public int GetLeftArmSlotID(SeaMoth seamoth)
	{
		return ((Vehicle)seamoth).GetSlotIndex("SeamothArmLeft");
	}

	/// <summary>
	/// This method is examine of the <see cref="T:SeaMoth" /> right arm slot.
	/// </summary>
	/// <returns>
	/// If any arm mounted in the right arm slot, returns the arm slot ID.<br />Otherwise, returns <c>-1</c>. 
	/// </returns>
	public int GetRightArmSlotID(SeaMoth seamoth)
	{
		return ((Vehicle)seamoth).GetSlotIndex("SeamothArmRight");
	}

	/// <summary>
	/// This method is examine if any arm selected in the quickslot bar.
	/// </summary>
	/// <returns>
	/// If any arm selected in the quickslot bar, returns <c>true</c>.<br />Otherwise, returns <c>false</c>. 
	/// </returns>
	public bool IsArmSlotSelected(SeaMoth seamoth)
	{
		return ((Component)seamoth).GetComponent<SeamothArmManager>().IsArmSlotSelected;
	}

	/// <summary>
	/// This method is examine if any arm attached to any of the <see cref="T:SeaMoth" /> arm slots.
	/// </summary>
	/// <returns>
	/// If any arm attached to any of the <see cref="T:SeaMoth" /> arm slots, returns <c>true</c>.<br />Otherwise, returns <c>false</c>. 
	/// </returns>
	public bool IsAnyArmAttached(SeaMoth seamoth)
	{
		return ((Component)seamoth).GetComponent<SeamothArmManager>().IsAnyArmAttached;
	}

	/// <summary>
	/// This method is examine for the selected arm <see cref="T:TechType" />.
	/// </summary>
	/// <returns>
	/// If any arm selected in the quickslot bar, returns the arm <see cref="T:TechType" />.<br />Otherwise, returns <see cref="F:TechType.None" />. 
	/// </returns>
	public TechType GetSelectedArmTechType(SeaMoth seamoth)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)seamoth).GetComponent<SeamothArmManager>().GetSelectedArmTechType();
	}

	/// <summary>
	/// This method is examine of the current active target on crosshair.
	/// </summary>
	/// <returns>
	/// If current active target not null, returns the target <see cref="T:UnityEngine.GameObject" />.<br />Otherwise, returns <c>null</c>. 
	/// </returns>
	public GameObject GetActiveTarget(SeaMoth seamoth)
	{
		return ((Component)seamoth).GetComponent<SeamothArmManager>().GetActiveTarget();
	}
}
