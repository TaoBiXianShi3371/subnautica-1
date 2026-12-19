using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UtilityStuffs;

namespace EquippableItemIcons.API;

public class HudItemIcon
{
	public delegate void ToggleEvent();

	public delegate bool AllowedEvent();

	public bool ShouldMakeIcon = true;

	public string name;

	public Sprite sprite;

	public TechType techType;

	public GameObject container;

	public GameObject itemIconObject;

	public uGUI_ItemIcon itemIcon;

	public bool AutomaticSetup = true;

	public bool AutoIconFade = true;

	public bool equipped;

	public List<TechType> equippedTechTypes = new List<TechType>();

	public EquipmentType equipmentType = EquipmentType.Chip;

	public bool iconActive;

	public bool InvertIcon = true;

	public bool fadeBackground = true;

	public ToggleEvent OnEquip;

	public ToggleEvent OnUnEquip;

	public ToggleEvent OnEquipChange;

	public AllowedEvent IsIconActive;

	public AllowedEvent IsEquipped;

	public Sprite backgroundSprite;

	public Type targetQuickslotType = typeof(QuickSlots);

	[Obsolete("Doesn't allow for secondary equipment type, use itemTechTypes instead")]
	public List<TechType> SecondaryTechTypes = new List<TechType>();

	public Dictionary<TechType, EquipmentType> itemTechTypes = new Dictionary<TechType, EquipmentType>();

	public HudItemIcon(string name, Sprite sprite, TechType itemTechType)
	{
		this.name = name;
		this.sprite = sprite;
		techType = itemTechType;
	}

	internal void makeIcon()
	{
		if (!ShouldMakeIcon)
		{
			iconActive = false;
			return;
		}
		uGUI gui = GameAccess.MainUI;
		if (gui == null || gui.quickSlots == null)
		{
			// UI not spawned yet; Registries retries once quick slots are available.
			return;
		}
		uGUI_QuickSlots quickSlots = gui.quickSlots;
		container = new GameObject(name + "Container");
		container.transform.SetParent(quickSlots.transform, false);
		container.layer = quickSlots.gameObject.layer;
		itemIconObject = new GameObject(name);
		itemIconObject.transform.SetParent(container.transform, false);
		itemIconObject.layer = quickSlots.gameObject.layer;
		itemIcon = itemIconObject.AddComponent<uGUI_ItemIcon>();
		itemIcon.Init(null, container.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
		itemIcon.SetForegroundSprite(sprite);
		itemIcon.SetForegroundBlending((Blending)0);
		GameAccess.CreateBackground(itemIcon);
		itemIcon.SetBackgroundSprite(backgroundSprite);
		if (InvertIcon)
		{
			container.transform.eulerAngles = new Vector3(0f, 180f, 180f);
		}
		if (!AutomaticSetup)
		{
			iconActive = equipped;
			container.SetActive(iconActive);
			return;
		}
		itemIcon.SetProgress(1f, FillMethod.Vertical);
		equipped = Utility.EquipmentHasItem(techType, equipmentType);
		iconActive = equipped;
		container.SetActive(iconActive);
	}

	internal virtual void UpdateEquipped()
	{
		if (!AutomaticSetup)
		{
			return;
		}
		int count = equippedTechTypes.Count;
		equippedTechTypes = GetEquippedTypes();
		if (count != equippedTechTypes.Count)
		{
			OnEquipChange?.Invoke();
		}
		bool flag = equippedTechTypes.Count > 0;
		if (flag != equipped)
		{
			if (flag && OnEquip != null)
			{
				OnEquip();
			}
			else if (!flag && OnUnEquip != null)
			{
				OnUnEquip();
			}
		}
		equipped = flag;
		if (InvertIcon && container != null && container.transform != null)
		{
			container.transform.eulerAngles = new Vector3(0f, 180f, 180f);
		}
		if (IsEquipped != null)
		{
			equipped = IsEquipped();
		}
	}

	internal virtual void Update()
	{
		iconActive = IsIconActive != null ? IsIconActive() : equipped;
	}

	public List<TechType> GetEquippedTypes()
	{
		List<TechType> list = new List<TechType>();
		if (Utility.EquipmentHasItem(techType, equipmentType))
		{
			list.Add(techType);
		}
		if (SecondaryTechTypes != null)
		{
			foreach (TechType secondaryTechType in SecondaryTechTypes)
			{
				if (Utility.EquipmentHasItem(secondaryTechType, equipmentType))
				{
					list.Add(secondaryTechType);
				}
			}
		}
		if (itemTechTypes != null)
		{
			foreach (KeyValuePair<TechType, EquipmentType> itemTechType in itemTechTypes)
			{
				if (Utility.EquipmentHasItem(itemTechType.Key, itemTechType.Value))
				{
					list.Add(itemTechType.Key);
				}
			}
		}
		return list;
	}
}
