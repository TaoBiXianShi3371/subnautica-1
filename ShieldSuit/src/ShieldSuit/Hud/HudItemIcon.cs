using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace ShieldSuit.Hud;

/// <summary>
/// Minimal embedded port of <c>HudItemIcon</c> from Equippable Item Icons (by EldritchCarMaker, 1.4.1),
/// limited to what the Shield Suit uses. The upstream class assumes publicized game assemblies;
/// this port reads the few non-public members through cached reflection accessors instead.
/// </summary>
internal class HudItemIcon
{
	public const float IconSizeScale = 1f;
	public const float IconSpacing = 80f;

	public string name;
	public Sprite sprite;
	public Sprite backgroundSprite;
	public TechType techType;
	public EquipmentType equipmentType = EquipmentType.Body;
	public bool AutomaticSetup = true;
	public bool AutoIconFade = true;
	public bool equipped;
	public bool iconActive;
	public bool InvertIcon = true;
	public bool fadeBackground = true;
	public float MaxIconFill = 60f;
	public float MinIconFill = -50f;

	public GameObject container;
	public GameObject itemIconObject;
	public uGUI_ItemIcon itemIcon;

	private static readonly AccessTools.FieldRef<uGUI_ItemIcon, uGUI_Icon> ForegroundRef =
		AccessTools.FieldRefAccess<uGUI_ItemIcon, uGUI_Icon>("foreground");

	private static readonly AccessTools.FieldRef<uGUI_ItemIcon, uGUI_Icon> BackgroundRef =
		AccessTools.FieldRefAccess<uGUI_ItemIcon, uGUI_Icon>("background");

	public HudItemIcon(string name, Sprite sprite, TechType techType)
	{
		this.name = name;
		this.sprite = sprite;
		this.techType = techType;
	}

	protected static uGUI_Icon GetForeground(uGUI_ItemIcon icon)
	{
		return icon != null ? ForegroundRef(icon) : null;
	}

	protected static uGUI_Icon GetBackground(uGUI_ItemIcon icon)
	{
		return icon != null ? BackgroundRef(icon) : null;
	}

	public void MakeIcon()
	{
		if (uGUI.main == null || uGUI.main.quickSlots == null)
		{
			return;
		}

		uGUI_QuickSlots quickSlots = uGUI.main.quickSlots;

		container = new GameObject(name + "Container");
		container.transform.SetParent(quickSlots.transform, false);
		container.layer = quickSlots.gameObject.layer;

		itemIconObject = new GameObject(name);
		itemIconObject.transform.SetParent(container.transform, false);
		itemIconObject.layer = quickSlots.gameObject.layer;

		itemIcon = itemIconObject.AddComponent<uGUI_ItemIcon>();
		itemIcon.Init(null, container.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
		itemIcon.SetForegroundSprite(sprite);
		itemIcon.SetForegroundBlending(Blending.AlphaBlend);
		itemIcon.SetBackgroundSprite(backgroundSprite);

		if (InvertIcon)
		{
			container.transform.eulerAngles = new Vector3(0f, 180f, 180f);
		}

		itemIcon.SetProgress(1f, FillMethod.Vertical);

		equipped = EquipmentHasItem(techType, equipmentType);
		iconActive = equipped;
		container.SetActive(iconActive);
	}

	public void UpdateEquipped()
	{
		if (!AutomaticSetup)
		{
			return;
		}

		equipped = EquipmentHasItem(techType, equipmentType);

		if (InvertIcon && container != null && container.transform != null)
		{
			container.transform.eulerAngles = new Vector3(0f, 180f, 180f);
		}
	}

	public virtual void Update()
	{
		iconActive = equipped;
	}

	public static bool EquipmentHasItem(TechType techType, EquipmentType equipmentType)
	{
		Equipment equipment = Inventory.main != null ? Inventory.main.equipment : null;
		if (equipment == null)
		{
			return false;
		}

		List<string> slots = new List<string>();
		equipment.GetSlots(equipmentType, slots);
		foreach (string slot in slots)
		{
			if (equipment.GetTechTypeInSlot(slot) == techType)
			{
				return true;
			}
		}

		return false;
	}
}
