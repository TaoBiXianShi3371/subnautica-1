using System;
using System.IO;
using System.Reflection;
using EquippableItemIcons.API;
using Nautilus.Utility;
using UnityEngine;

namespace StasisSuit;

internal class StasisSuitMono : MonoBehaviour
{
	public static ActivatedEquippableItem hudItemIcon;

	public static StasisSuitMono Instance { get; private set; }

	public Player player;

	private static Sprite cachedIconSprite;

	private bool statsFrozen;

	public void Awake()
	{
		Instance = this;
		player = GetComponent<Player>();

		Sprite sprite = LoadIconSprite();
		if (hudItemIcon == null)
		{
			if (sprite == null)
			{
				QMod.Log?.LogWarning("Could not load stasissuiticonrotate.png; the HUD icon will be missing.");
				return;
			}

			hudItemIcon = new ActivatedEquippableItem(StasisSuitItem.ClassId, sprite, StasisSuitItem.thisTechType);
			hudItemIcon.sprite = sprite;
			hudItemIcon.backgroundSprite = sprite;
			hudItemIcon.equipmentType = EquipmentType.Body;
			hudItemIcon.DeactivateSound = null;
			hudItemIcon.MaxIconFill = 60f;
			hudItemIcon.ChargeRate = 5f;
			ApplyConfig();

			hudItemIcon.Activate += OnActivate;
			hudItemIcon.Deactivate += OnDeactivate;
			hudItemIcon.OnUnEquip += OnDeactivate;
			hudItemIcon.CanActivate += OnCanActivate;

			Registries.RegisterHudItemIcon(hudItemIcon);

			if (hudItemIcon.container != null)
			{
				hudItemIcon.container.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
			}
		}
		else
		{
			// The icon lives in the static registry; start every new Player from a clean state
			// instead of registering a duplicate icon.
			hudItemIcon.active = false;
			hudItemIcon.charge = 0f;
			ApplyConfig();
		}
	}

	public void OnDestroy()
	{
		if (statsFrozen)
		{
			Deactivate();
		}

		if (Instance == this)
		{
			Instance = null;
		}
	}

	public void Update()
	{
		if (hudItemIcon != null)
		{
			// Pick up keybind changes without reloading the save.
			ApplyConfig();
		}
	}

	private static void ApplyConfig()
	{
		Config cfg = QMod.config;
		if (hudItemIcon != null && cfg != null)
		{
			hudItemIcon.activateKey = cfg.StasisSuitKey;
		}
	}

	private static Sprite LoadIconSprite()
	{
		if (cachedIconSprite != null)
		{
			return cachedIconSprite;
		}

		try
		{
			string folder = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty, "Assets");
			cachedIconSprite = ImageUtils.LoadSpriteFromFile(Path.Combine(folder, "stasissuiticonrotate.png"), TextureFormat.BC7);
		}
		catch (Exception ex)
		{
			QMod.Log?.LogWarning("Could not load Stasis Suit HUD icon: " + ex.Message);
		}

		return cachedIconSprite;
	}

	private static void OnActivate()
	{
		Instance?.Activate();
	}

	private static void OnDeactivate()
	{
		Instance?.Deactivate();
	}

	private static bool OnCanActivate()
	{
		return Instance != null && Instance.CanActivate();
	}

	public bool CanActivate()
	{
		return hudItemIcon != null && hudItemIcon.charge >= hudItemIcon.MaxCharge && hudItemIcon.CanActivateDefault();
	}

	public void Activate()
	{
		if (player == null)
		{
			player = GetComponent<Player>();
		}

		if (player == null || statsFrozen)
		{
			return;
		}

		player.FreezeStats();
		statsFrozen = true;
	}

	public void Deactivate()
	{
		if (!statsFrozen)
		{
			return;
		}

		statsFrozen = false;
		if (player != null)
		{
			player.UnfreezeStats();
		}
	}
}
