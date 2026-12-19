using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using Nautilus.Utility;
using UnityEngine;

namespace MiniatureSuit;

// Per-player controller for the Miniature Suit.
// The upstream DLL delegated its HUD icon to the external "Equippable Item Icons" library
// (EquippableItemIcons.dll), which was not shipped with the mod. The subset that was used
// (a quickslot-adjacent activated icon with vertical fill, toggle key and charge meter) is
// reimplemented inline below so the mod is self-contained.
internal class MiniSuitMono : MonoBehaviour
{
	private const float MaxCharge = 100f;
	private const float ChargeRate = 20f;
	private const float DrainRate = 5f;
	private const float MaxIconFill = 60f;
	private const float MinIconFill = -50f;
	private const float IconSizeScale = 1f;
	private const float IconEdgeOffset = 10f;
	private const float IconStep = 66f;
	private const int PositionUpdateInterval = 5;
	private const string ActivateSoundPath = "event:/sub/cyclops/install_mod";
	private const string IconFileName = "MiniSuitIconRotate.png";

	private static readonly FieldInfo ForegroundField = AccessTools.Field(typeof(uGUI_ItemIcon), "foreground");
	private static readonly FieldInfo BackgroundField = AccessTools.Field(typeof(uGUI_ItemIcon), "background");
	private static readonly FieldInfo QuickSlotsIconsField = AccessTools.Field(typeof(uGUI_QuickSlots), "icons");
	private static readonly FieldInfo QuickSlotsTargetField = AccessTools.Field(typeof(uGUI_QuickSlots), "target");
	private static readonly MethodInfo GetPositionMethod = AccessTools.Method(typeof(uGUI_QuickSlots), "GetPosition", new[] { typeof(int) });

	private Sprite iconSprite;
	private bool spriteLoadAttempted;

	private GameObject container;
	private uGUI_ItemIcon itemIcon;
	private uGUI_Icon foreground;
	private uGUI_Icon background;
	private FMODAsset activateSound;

	private bool active;
	private float charge;
	private float fillValue = float.NaN;
	private int framesSincePositionUpdate;

	public Player player;

	public void Awake()
	{
		player = GetComponent<Player>();
	}

	public void OnDestroy()
	{
		if (active)
		{
			Deactivate();
			active = false;
		}

		if (container != null)
		{
			Destroy(container);
			container = null;
			itemIcon = null;
			foreground = null;
			background = null;
		}
	}

	public void Update()
	{
		if (player == null)
		{
			return;
		}

		bool equipped = IsEquipped();
		if (!equipped)
		{
			if (active)
			{
				HandleDeactivation();
			}

			RefreshIcon(false);
			return;
		}

		KeyCode key = QMod.config != null ? QMod.config.MiniSuitKey : KeyCode.None;
		if (key != KeyCode.None && Input.GetKeyDown(key) && CanActivateDefault())
		{
			if (active)
			{
				HandleDeactivation();
			}
			else
			{
				HandleActivation();
			}
		}

		if (active)
		{
			charge = Mathf.Max(charge - DrainRate * Time.deltaTime, 0f);
			if (charge <= 0f)
			{
				HandleDeactivation();
			}
		}
		else if (charge < MaxCharge)
		{
			charge = Mathf.Min(charge + ChargeRate * Time.deltaTime, MaxCharge);
		}

		RefreshIcon(true);
		UpdateFill();
	}

	public void Deactivate()
	{
		if (player != null)
		{
			player.transform.localScale = Vector3.one;
		}
	}

	public void Activate()
	{
		if (player != null)
		{
			player.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
		}
	}

	private void HandleActivation()
	{
		Activate();
		active = true;
		if (activateSound == null)
		{
			activateSound = ScriptableObject.CreateInstance<FMODAsset>();
			activateSound.path = ActivateSoundPath;
		}

		if (player != null)
		{
			Utils.PlayFMODAsset(activateSound, player.transform);
		}
	}

	private void HandleDeactivation()
	{
		Deactivate();
		active = false;
	}

	private bool IsEquipped()
	{
		Inventory inventory = Inventory.main;
		if (inventory == null || inventory.equipment == null)
		{
			return false;
		}

		return inventory.equipment.GetCount(MiniSuitItem.thisTechType) > 0;
	}

	private static bool CanActivateDefault()
	{
		Player main = Player.main;
		if (main == null || main.isPiloting || main.GetMode() != Player.Mode.Normal)
		{
			return false;
		}

		PDA pda = main.GetPDA();
		if (pda != null && pda.isOpen)
		{
			return false;
		}

		return !Cursor.visible;
	}

	private void UpdateFill()
	{
		if (itemIcon == null)
		{
			return;
		}

		if (foreground == null && background == null)
		{
			foreground = ForegroundField != null ? ForegroundField.GetValue(itemIcon) as uGUI_Icon : null;
			background = BackgroundField != null ? BackgroundField.GetValue(itemIcon) as uGUI_Icon : null;
			if (foreground == null && background == null)
			{
				return;
			}
		}

		itemIcon.SetProgress(0f, FillMethod.Vertical);
		float chargePercent = MaxCharge > 0f ? Mathf.Clamp01(charge / MaxCharge) : 0f;
		float newFill = Mathf.Lerp(MinIconFill, MaxIconFill, chargePercent);
		if (!float.IsNaN(fillValue) && Mathf.Approximately(newFill, fillValue))
		{
			return;
		}

		fillValue = newFill;
		if (foreground != null && foreground.material != null)
		{
			foreground.material.SetFloat(ShaderPropertyID._FillValue, newFill);
		}

		if (background != null && background.material != null)
		{
			background.material.SetFloat(ShaderPropertyID._FillValue, newFill);
		}
	}

	private void RefreshIcon(bool equipped)
	{
		bool created = false;
		if (container == null)
		{
			if (!equipped || !EnsureIcon())
			{
				return;
			}

			created = true;
		}

		framesSincePositionUpdate++;
		if (created || framesSincePositionUpdate >= PositionUpdateInterval)
		{
			framesSincePositionUpdate = 0;
			UpdatePosition(equipped);
		}
	}

	private bool EnsureIcon()
	{
		if (uGUI.main == null || uGUI.main.quickSlots == null)
		{
			return false;
		}

		Sprite sprite = GetIconSprite();
		if (sprite == null)
		{
			return false;
		}

		uGUI_QuickSlots quickSlots = uGUI.main.quickSlots;
		GameObject containerObject = new GameObject("MiniSuitItemContainer");
		containerObject.transform.SetParent(quickSlots.transform, false);
		containerObject.layer = quickSlots.gameObject.layer;

		GameObject iconObject = new GameObject("MiniSuitItem");
		iconObject.transform.SetParent(containerObject.transform, false);
		iconObject.layer = quickSlots.gameObject.layer;

		uGUI_ItemIcon icon = iconObject.AddComponent<uGUI_ItemIcon>();
		if (icon == null)
		{
			Destroy(containerObject);
			return false;
		}

		icon.Init(null, containerObject.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
		icon.SetForegroundSprite(sprite);
		icon.SetForegroundBlending(Blending.AlphaBlend);
		icon.SetBackgroundSprite(sprite);
		icon.SetProgress(1f, FillMethod.Vertical);

		containerObject.transform.eulerAngles = new Vector3(0f, 180f, 180f);
		container = containerObject;
		itemIcon = icon;
		foreground = ForegroundField != null ? ForegroundField.GetValue(icon) as uGUI_Icon : null;
		background = BackgroundField != null ? BackgroundField.GetValue(icon) as uGUI_Icon : null;
		fillValue = float.NaN;
		container.SetActive(false);
		return true;
	}

	private Sprite GetIconSprite()
	{
		if (!spriteLoadAttempted)
		{
			spriteLoadAttempted = true;
			try
			{
				iconSprite = ImageUtils.LoadSpriteFromFile(Path.Combine(MiniSuitItem.AssetsFolder, IconFileName), TextureFormat.BC7);
			}
			catch (Exception)
			{
				iconSprite = null;
			}
		}

		return iconSprite;
	}

	private void UpdatePosition(bool equipped)
	{
		if (container == null)
		{
			return;
		}

		if (uGUI.main == null || uGUI.main.quickSlots == null)
		{
			container.SetActive(false);
			return;
		}

		uGUI_QuickSlots quickSlots = uGUI.main.quickSlots;
		uGUI_ItemIcon[] icons = QuickSlotsIconsField != null ? QuickSlotsIconsField.GetValue(quickSlots) as uGUI_ItemIcon[] : null;
		object target = QuickSlotsTargetField != null ? QuickSlotsTargetField.GetValue(quickSlots) : null;
		if (icons == null || icons.Length == 0 || target == null)
		{
			container.SetActive(false);
			return;
		}

		container.transform.localScale = new Vector3(IconSizeScale, IconSizeScale, IconSizeScale);
		container.transform.eulerAngles = new Vector3(0f, 180f, 180f);
		Type targetType = target.GetType();
		Type expectedType = typeof(QuickSlots);
		bool show = equipped && (targetType == expectedType || targetType.IsSubclassOf(expectedType));
		container.SetActive(show);
		if (!show)
		{
			return;
		}

		// The first active icon sits to the right of the quickslots (Equippable Item Icons layout).
		Vector2 rightPosition = GetQuickSlotsPosition(quickSlots, icons.Length, icons.Length);
		container.transform.localPosition = new Vector3(rightPosition.x + IconEdgeOffset, rightPosition.y, 0f);
	}

	private static Vector2 GetQuickSlotsPosition(uGUI_QuickSlots quickSlots, int slotCount, int slotIndex)
	{
		if (GetPositionMethod != null)
		{
			try
			{
				return (Vector2)GetPositionMethod.Invoke(quickSlots, new object[] { slotIndex });
			}
			catch (Exception)
			{
				// Fall through to the spacing formula.
			}
		}

		return new Vector2((slotIndex - 0.5f * (slotCount - 1)) * IconStep, 0f);
	}
}
