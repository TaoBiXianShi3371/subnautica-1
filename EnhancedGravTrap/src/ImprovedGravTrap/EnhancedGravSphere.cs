using System;
using System.Collections.Generic;
using System.Linq;
using ImprovedGravTrap.Monobehaviours;
using IndigocoderLib;
using Nautilus.Utility;
using UnityEngine;

namespace ImprovedGravTrap;

internal class EnhancedGravSphere : MonoBehaviour
{
	public List<Rigidbody> bufferedAttractables = new List<Rigidbody>();

	private Pickupable pickupable;

	private Gravsphere gravSphere;

	private GameObject model;

	private Animator animator;

	private bool inRangeActivated;

	private bool resetTriggers;

	private bool targetingStorage;

	private bool targetStorageHasSpace;

	private string targetStorageName;

	private GravTrapObjectsType objectsType;

	public StorageContainer storageContainer { get; set; }

	public PingInstance pingInstance { get; set; }

	private void Start()
	{
		pickupable = GetComponent<Pickupable>();
		pingInstance = GetComponent<PingInstance>();
		gravSphere = GetComponent<Gravsphere>();
		animator = GetComponentInChildren<Animator>();
		Transform modelTransform = transform.Find("gravSphere_anim");
		model = modelTransform != null ? modelTransform.gameObject : null;
		pingInstance.SetLabel(Localization.Translate("Enhanced Grav Trap"));
		storageContainer = GetComponentInChildren<StorageContainer>();
		PDA pda = Player.main.pda;
		GameAccess.SetOnCloseCallback(pda, (PDA.OnClose)Delegate.Combine(GameAccess.GetOnCloseCallback(pda), (PDA.OnClose)delegate(PDA closedPda)
		{
			GameAccess.CloseStoragePDA(storageContainer, closedPda);
		}));
		UpdateRange();
	}

	private void Update()
	{
		pingInstance.visible = !pickupable.attached;
		HandleStorageDeposition();
		HandleStorageAdding();
		HandleBufferTransfer();
		HandleHeldEnable();
		HandleStorageOpening();
		HandleModeAdvancing();
		HandleHandText();
		Pickupable toolPickupable = ((PlayerTool)gravSphere).pickupable;
		if (toolPickupable != null && toolPickupable.isValidHandTarget)
		{
			HandleFarDistancePopIn();
		}
	}

	private GravTrapObjectsType GetObjectsType()
	{
		if (objectsType == null)
		{
			objectsType = GetComponent<GravTrapObjectsType>();
		}
		return objectsType;
	}

	private void HandleStorageAdding()
	{
		List<Rigidbody> attractableList = GameAccess.AttractableList(gravSphere);
		for (int i = 0; i < attractableList.Count; i++)
		{
			Rigidbody val = attractableList[i];
			if (!val || Vector3.Distance(val.position, gravSphere.transform.position) > Main_Plugin.GravStoragePickupDistance.Value)
			{
				continue;
			}
			if (val.TryGetComponent(out BreakableResource breakable))
			{
				breakable.BreakIntoResources();
			}
			if (val.TryGetComponent(out Pickupable pickupableTarget) && storageContainer.container.HasRoomFor(pickupableTarget))
			{
				pickupableTarget.Initialize();
				storageContainer.container.AddItem(pickupableTarget);
				int num = bufferedAttractables.Count - 1;
				if (num <= 0)
				{
					break;
				}
				Rigidbody val4 = bufferedAttractables[num];
				if (!val4.isKinematic)
				{
					GameAccess.AddAttractable(gravSphere, val4);
					bufferedAttractables.Remove(val4);
				}
				UWE.Utils.SetIsKinematicAndUpdateInterpolation(val4, false, false);
			}
		}
	}

	private void HandleBufferTransfer()
	{
		for (int num = bufferedAttractables.Count - 1; num >= 0; num--)
		{
			Rigidbody val = bufferedAttractables[num];
			if (!val)
			{
				bufferedAttractables.RemoveAt(num);
			}
			else
			{
				Pickupable component = val.GetComponent<Pickupable>();
				if (component && storageContainer.container.HasRoomFor(component))
				{
					GameAccess.AddAttractable(gravSphere, val);
					bufferedAttractables.RemoveAt(num);
				}
			}
		}
	}

	private void HandleHeldEnable()
	{
		if (!Player.main.IsInside())
		{
			if (!GameInput.GetButtonDown(GameInput.Button.LeftHand))
			{
				return;
			}
			InventoryItem heldItem = Inventory.main.quickSlots.heldItem;
			if ((object)((heldItem != null) ? heldItem.item : null) == (object)gravSphere.pickupable)
			{
				if (!gravSphere.trigger.enabled && !resetTriggers)
				{
					gravSphere.trigger.enabled = true;
					pickupable.attached = false;
					return;
				}
				GameAccess.DeactivatePads(gravSphere);
				gravSphere.trigger.enabled = false;
				resetTriggers = false;
				pickupable.attached = true;
			}
		}
		else if (gravSphere.trigger.enabled && HoldingItem())
		{
			GameAccess.DeactivatePads(gravSphere);
			gravSphere.trigger.enabled = false;
			pickupable.attached = true;
		}
	}

	private void HandleStorageOpening()
	{
		if (!targetingStorage && PlayerInRange() && GameInput.GetButtonDown(GameInput.Button.AltTool) && !Player.main.pda.isOpen)
		{
			storageContainer.Open();
		}
	}

	private void HandleModeAdvancing()
	{
		if (HoldingItem() || PlayerInRange())
		{
			GravTrapObjectsType component = GetObjectsType();
			if (component == null)
			{
				return;
			}
			int num = GameInput.GetButtonDown(GameInput.Button.Deconstruct) ? 1 : 0;
			component.techTypeListIndex = component.techTypeListIndex + num;
		}
	}

	private void HandleHandText()
	{
		if (HoldingItem() && storageContainer != null)
		{
			GravTrapObjectsType component = GetObjectsType();
			if (component == null)
			{
				return;
			}
			string textUse = Language.main.GetFormat<string, string>("HandReticleAddButtonFormat", Localization.Translate("Deploy gravtrap"), GameInput.FormatButton(GameInput.Button.RightHand, false)) ?? "";
			string text = (StorageHelperExtensions.IsFull(storageContainer.container) ? Localization.Translate("Cannot activate; storage is full") : ((!gravSphere.trigger.enabled && !resetTriggers) ? Localization.Translate("Activate gravtrap") : Localization.Translate("Deactivate gravtrap")));
			string text2 = Localization.Translate("Open storage");
			if (targetingStorage)
			{
				text2 = (targetStorageHasSpace ? Localization.Format("Deposit storage ({0})", targetStorageName) : Localization.Translate("Target storage full"));
			}
			string textUseSubscript = Language.main.GetFormat<string, string>("HandReticleAddButtonFormat", text, GameInput.FormatButton(GameInput.Button.LeftHand, false)) + "\n" + Language.main.GetFormat<string, string>("HandReticleAddButtonFormat", text2, GameInput.FormatButton(GameInput.Button.AltTool, false)) + " | " + Language.main.GetFormat<string, string>("HandReticleAddButtonFormat", Localization.Format("Advance mode ({0})", component.GetCurrentListName()), GameInput.FormatButton(GameInput.Button.Deconstruct, false));
			if (!storageContainer.GetOpen() && !IngameMenu.main.selected)
			{
				HandReticle.main.SetTextRaw(HandReticle.TextType.Use, textUse);
				HandReticle.main.SetTextRaw(HandReticle.TextType.UseSubscript, textUseSubscript);
			}
		}
	}

	private void HandleFarDistancePopIn()
	{
		Vector3 val = transform.position - Player.main.transform.position;
		if (val.sqrMagnitude > 10000f && gameObject.activeSelf)
		{
			inRangeActivated = false;
			gravSphere.enabled = false;
			if (model != null)
			{
				model.SetActive(false);
			}
		}
		else if (!inRangeActivated)
		{
			inRangeActivated = true;
			gravSphere.enabled = true;
			gravSphere.trigger.enabled = true;
			((PlayerTool)gravSphere).pickupable.attached = false;
			if (model != null)
			{
				model.SetActive(true);
			}
			if (animator != null)
			{
				animator.SetBool("deployed", true);
			}
		}
	}

	private void HandleStorageDeposition()
	{
		targetingStorage = false;
		targetStorageHasSpace = false;
		if (!HoldingItem())
		{
			return;
		}
		Transform transformCamera = MainCamera.camera.transform;
		Vector3 forward = transformCamera.forward;
		if (!Physics.Raycast(transformCamera.position + forward * 0.15f, forward, out RaycastHit hit, 100f) || hit.collider == null)
		{
			return;
		}
		GameObject hitObject = hit.collider.gameObject;
		GameObject entityRoot = UWE.Utils.GetEntityRoot(hitObject) ?? hitObject;
		TechType rootTechType = CraftData.GetTechType(entityRoot);
		if (rootTechType == TechType.Player)
		{
			return;
		}
		string nameWithCloneRemoved = Utilities.GetNameWithCloneRemoved(entityRoot.name);
		targetStorageName = (rootTechType == TechType.None ? nameWithCloneRemoved : TechTypeExtensions.Get(Language.main, rootTechType));
		StorageContainer[] childContainers = entityRoot.GetComponentsInChildren<StorageContainer>(true);
		List<StorageContainer> list = new List<StorageContainer>();
		if (childContainers.Length > 0 && storageContainer != null)
		{
			List<TechType> storedTypes = new List<TechType>();
			foreach (TechType type in storageContainer.container.GetItemTypes())
			{
				IList<InventoryItem> items = storageContainer.container.GetItems(type);
				if (items == null || items.Count == 0)
				{
					continue;
				}
				InventoryItem first = items[0];
				if (first != null)
				{
					storedTypes.Add(first.item.overrideTechUsed ? first.item.overrideTechType : first.item.GetTechType());
				}
			}
			for (int i = 0; i < childContainers.Length; i++)
			{
				StorageContainer container = childContainers[i];
				for (int j = 0; j < storedTypes.Count; j++)
				{
					if (IsTechTypeAllowed(container.container, storedTypes[j]))
					{
						list.Add(container);
						break;
					}
				}
			}
		}
		ItemsContainer targetContainer = null;
		for (int i = 0; i < list.Count; i++)
		{
			if (!StorageHelperExtensions.IsFull(list[i].container))
			{
				targetContainer = list[i].container;
				break;
			}
		}
		if (list.Count > 0)
		{
			targetingStorage = true;
			if (targetContainer != null && !StorageHelperExtensions.IsFull(targetContainer))
			{
				targetStorageHasSpace = true;
			}
		}
		else if (entityRoot.TryGetComponent(out Vehicle vehicle))
		{
			Exosuit exosuit = vehicle as Exosuit;
			if (exosuit == null)
			{
				SeaMoth seamoth = vehicle as SeaMoth;
				if (seamoth != null)
				{
					for (int i = 0; i < 12; i++)
					{
						try
						{
							ItemsContainer storageInSlot = seamoth.GetStorageInSlot(i, TechType.VehicleStorageModule);
							if (storageInSlot != null)
							{
								targetingStorage = true;
								if (!StorageHelperExtensions.IsFull(storageInSlot))
								{
									targetStorageHasSpace = true;
									targetContainer = storageInSlot;
								}
							}
						}
						catch
						{
						}
					}
				}
			}
			else
			{
				ItemsContainer exosuitContainer = exosuit.storageContainer.container;
				targetingStorage = true;
				if (!StorageHelperExtensions.IsFull(exosuitContainer))
				{
					targetStorageHasSpace = true;
					targetContainer = exosuitContainer;
				}
			}
		}
		else
		{
			EscapePod escapePod = hitObject.GetComponentInParent<EscapePod>();
			GenericHandTarget handTarget = hitObject.GetComponent<GenericHandTarget>();
			if (escapePod != null && handTarget != null)
			{
				ItemsContainer podContainer = escapePod.storageContainer.container;
				targetingStorage = true;
				if (!StorageHelperExtensions.IsFull(podContainer))
				{
					targetStorageHasSpace = true;
					targetContainer = podContainer;
				}
			}
		}
		if (targetContainer == null || !GameInput.GetButtonDown(GameInput.Button.AltTool))
		{
			return;
		}
		foreach (TechType type in storageContainer.container.GetItemTypes())
		{
			IList<InventoryItem> items = storageContainer.container.GetItems(type);
			if (items == null)
			{
				continue;
			}
			foreach (InventoryItem inventoryItem in new List<InventoryItem>(items))
			{
				TechType techType = (inventoryItem.item.overrideTechUsed ? inventoryItem.item.overrideTechType : inventoryItem.item.GetTechType());
				if (IsTechTypeAllowed(targetContainer, techType) && ((IItemsContainer)targetContainer).AddItem(inventoryItem))
				{
					ErrorMessage.AddMessage(Localization.Format("Moved {0} to {1}", inventoryItem.item.GetTechName(), targetStorageName));
				}
				else
				{
					if (list.Count <= 0)
					{
						continue;
					}
					ItemsContainer altContainer = null;
					for (int i = 0; i < list.Count; i++)
					{
						ItemsContainer candidate = list[i].container;
						if (StorageHelperExtensions.IsFull(candidate))
						{
							continue;
						}
						if (!IsTechTypeAllowed(candidate, techType))
						{
							continue;
						}
						if (((IItemsContainer)candidate).AddItem(inventoryItem))
						{
							altContainer = candidate;
							break;
						}
					}
					if (altContainer != null)
					{
						targetContainer = altContainer;
					}
				}
			}
		}
	}

	private static bool IsTechTypeAllowed(ItemsContainer container, TechType techType)
	{
		HashSet<TechType> allowed = StorageHelperExtensions.GetAllowedTechTypes(container);
		return allowed == null || allowed.Count == 0 || allowed.Contains(techType);
	}

	private void UpdateRange()
	{
		SphereCollider val = gameObject.GetComponents<SphereCollider>()?.FirstOrDefault((SphereCollider s) => s.radius >= 10f);
		if (val != null)
		{
			val.radius = Main_Plugin.EnhancedRange.Value;
		}
	}

	private bool HoldingItem()
	{
		InventoryItem heldItem = Inventory.main.quickSlots.heldItem;
		if (heldItem == null)
		{
			return false;
		}
		if (!heldItem.techType.IsEnhancedGravTrap())
		{
			return false;
		}
		if (heldItem.item != ((PlayerTool)gravSphere).pickupable)
		{
			return false;
		}
		return true;
	}

	private bool PlayerInRange()
	{
		return Vector3.Distance(gravSphere.transform.position, Player.main.transform.position) <= Main_Plugin.GravStorageOpenDistance.Value;
	}
}
