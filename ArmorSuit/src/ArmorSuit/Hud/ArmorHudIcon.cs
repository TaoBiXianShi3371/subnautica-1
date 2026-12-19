using System;
using System.Collections.Generic;
using Nautilus.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace ArmorSuit.Hud;

/// <summary>
/// Minimal embedded replacement for the subset of Equippable Item Icons (1.4.1) used by ArmorSuit:
/// a single quick-slot-adjacent activated icon with OnceOff key activation, two sprites and tint.
/// The upstream mod depended on the external EquippableItemIcons.dll and assumed publicized game
/// assemblies; this implementation reads the few non-public members through GameAccess instead.
/// </summary>
internal sealed class ArmorHudIcon
{
    private const float IconSizeScale = 1f;
    private const float IconEdgeOffset = 10f;
    private const float IconSpacing = 80f;
    private const float IconY = 50f;
    private const int PositionUpdateInterval = 5;
    private const string ActivateSoundPath = "event:/sub/cyclops/install_mod";

    public readonly string name;
    public readonly TechType techType;
    public EquipmentType equipmentType = EquipmentType.Body;
    public readonly Dictionary<TechType, EquipmentType> itemTechTypes = new Dictionary<TechType, EquipmentType>();
    public List<TechType> equippedTechTypes = new List<TechType>();
    public bool equipped;
    public bool iconActive;
    public KeyCode activateKey;

    public event Action<List<TechType>> DetailedActivate;
    public event Action OnEquipChange;
    public event Action OnUnEquip;

    private Sprite currentSprite;
    private Color currentColor = Color.white;
    private GameObject container;
    private GameObject itemIconObject;
    private uGUI_ItemIcon itemIcon;
    private FMODAsset activateSound;
    private int framesSincePositionUpdate;

    public ArmorHudIcon(string name, Sprite sprite, TechType itemTechType)
    {
        this.name = name;
        currentSprite = sprite;
        techType = itemTechType;
    }

    public void RefreshEquipped()
    {
        List<TechType> types = GetEquippedTypes();
        if (equippedTechTypes.Count != types.Count)
        {
            equippedTechTypes = types;
            OnEquipChange?.Invoke();
        }

        bool nowEquipped = equippedTechTypes.Count > 0;
        if (nowEquipped != equipped)
        {
            if (!nowEquipped)
            {
                OnUnEquip?.Invoke();
            }

            equipped = nowEquipped;
        }

        iconActive = equipped;
    }

    public void SetSprites(Sprite sprite)
    {
        currentSprite = sprite;
        if (itemIcon == null)
        {
            return;
        }

        itemIcon.SetBackgroundSprite(sprite);
        itemIcon.SetForegroundSprite(sprite);
    }

    public void SetColors(Color color)
    {
        currentColor = color;
        if (itemIcon != null)
        {
            itemIcon.SetColors(color, color, color);
        }
    }

    public void Tick()
    {
        EnsureIcon();
        if (container == null)
        {
            return;
        }

        if (!equipped)
        {
            if (container.activeSelf)
            {
                container.SetActive(false);
            }

            return;
        }

        KeyCode key = activateKey;
        if (key != KeyCode.None && Input.GetKeyDown(key) && CanActivateDefault())
        {
            DetailedActivate?.Invoke(equippedTechTypes);
            PlayActivateSound();
        }

        framesSincePositionUpdate++;
        if (framesSincePositionUpdate >= PositionUpdateInterval)
        {
            framesSincePositionUpdate = 0;
            UpdatePosition();
        }
    }

    public void Destroy()
    {
        if (container != null)
        {
            UnityEngine.Object.Destroy(container);
            container = null;
            itemIconObject = null;
            itemIcon = null;
        }
    }

    private List<TechType> GetEquippedTypes()
    {
        List<TechType> types = new List<TechType>();
        Inventory inventory = Inventory.main;
        Equipment equipment = inventory != null ? inventory.equipment : null;
        if (equipment == null)
        {
            return types;
        }

        if (techType != TechType.None && EquipmentHasItem(equipment, techType, equipmentType))
        {
            types.Add(techType);
        }

        foreach (KeyValuePair<TechType, EquipmentType> pair in itemTechTypes)
        {
            if (EquipmentHasItem(equipment, pair.Key, pair.Value))
            {
                types.Add(pair.Key);
            }
        }

        return types;
    }

    private static bool EquipmentHasItem(Equipment equipment, TechType techType, EquipmentType equipmentType)
    {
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

    private void EnsureIcon()
    {
        if (container != null)
        {
            return;
        }

        uGUI gui = GameAccess.MainUI;
        if (gui == null || gui.quickSlots == null)
        {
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
        itemIcon.SetForegroundSprite(currentSprite);
        itemIcon.SetForegroundBlending(Blending.AlphaBlend);
        GameAccess.CreateBackground(itemIcon);
        itemIcon.SetBackgroundSprite(currentSprite);
        itemIcon.SetColors(currentColor, currentColor, currentColor);
        itemIcon.SetProgress(1f, FillMethod.Vertical);

        container.transform.eulerAngles = new Vector3(0f, 180f, 180f);
        container.transform.localScale = new Vector3(IconSizeScale, IconSizeScale, IconSizeScale);
        container.SetActive(false);
        framesSincePositionUpdate = 0;
    }

    private void UpdatePosition()
    {
        if (container == null)
        {
            return;
        }

        uGUI gui = GameAccess.MainUI;
        if (gui == null || gui.quickSlots == null)
        {
            container.SetActive(false);
            return;
        }

        uGUI_QuickSlots quickSlots = gui.quickSlots;
        uGUI_ItemIcon[] icons = GameAccess.GetQuickSlotIcons(quickSlots);
        IQuickSlots target = GameAccess.GetQuickSlotTarget(quickSlots);

        bool visible = iconActive && icons != null && icons.Length > 0 && target != null
            && (target.GetType() == typeof(QuickSlots) || target.GetType().IsSubclassOf(typeof(QuickSlots)));

        if (container.activeSelf != visible)
        {
            container.SetActive(visible);
        }

        if (!visible)
        {
            return;
        }

        Vector2 rightPosition = GameAccess.GetQuickSlotPosition(quickSlots, icons.Length);
        container.transform.localScale = new Vector3(IconSizeScale, IconSizeScale, IconSizeScale);
        container.transform.localPosition = new Vector3(rightPosition.x + IconEdgeOffset, IconY, 0f);
    }

    private void PlayActivateSound()
    {
        Player player = Player.main;
        if (player == null)
        {
            return;
        }

        if (activateSound == null)
        {
            activateSound = ScriptableObject.CreateInstance<FMODAsset>();
            activateSound.path = ActivateSoundPath;
        }

        Utils.PlayFMODAsset(activateSound, player.transform, 20f);
    }

    private static bool CanActivateDefault()
    {
        Player player = Player.main;
        if (player == null || player.isPiloting || player.GetMode() != Player.Mode.Normal)
        {
            return false;
        }

        PDA pda = player.GetPDA();
        if (pda != null && pda.isOpen)
        {
            return false;
        }

        return !Cursor.visible;
    }
}
