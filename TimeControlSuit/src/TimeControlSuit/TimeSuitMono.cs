using System.Collections;
using System.IO;
using System.Reflection;
using EquippableItemIcons.API;
using Nautilus.Utility;
using UWE;
using UnityEngine;

namespace TimeControlSuit;

internal class TimeSuitMono : MonoBehaviour
{
	private const float FieldRadius = 300f;

	private const float FieldTime = 500f;

	public static ActivatedEquippableItem hudItemIcon;

	public static TimeSuitMono Instance { get; private set; }

	public Player player;

	public StasisSphere sphere;

	public void Awake()
	{
		Instance = this;
		player = GetComponent<Player>();
		CoroutineHost.StartCoroutine(SetUpSphere());

		string assetsFolder = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets");
		Sprite icon = ImageUtils.LoadSpriteFromFile(Path.Combine(assetsFolder, "TimeSuitIconRotate.png"), TextureFormat.BC7);

		if (hudItemIcon == null)
		{
			hudItemIcon = new ActivatedEquippableItem("TimeSuitItem", icon, TimeSuitItem.thisTechType);
			hudItemIcon.sprite = icon;
			hudItemIcon.backgroundSprite = icon;
			hudItemIcon.equipmentType = EquipmentType.Body;
			hudItemIcon.DeactivateSound = null;
			hudItemIcon.MaxIconFill = 60f;
			hudItemIcon.MaxCharge = 10f;
			hudItemIcon.ChargeRate = 1f;
			hudItemIcon.Activate += OnActivate;
			hudItemIcon.Deactivate += OnDeactivate;
			hudItemIcon.OnUnEquip += OnDeactivate;
			hudItemIcon.CanActivate += OnCanActivate;
			ApplyConfig();
			Registries.RegisterHudItemIcon(hudItemIcon);
		}
		else
		{
			// The icon is shared across worlds; start every new Player from a clean state
			// instead of registering a duplicate icon into the global registry.
			hudItemIcon.active = false;
			hudItemIcon.charge = 0f;
			ApplyConfig();
		}
	}

	private static void ApplyConfig()
	{
		Config cfg = QMod.config;
		if (hudItemIcon == null || cfg == null)
		{
			return;
		}

		hudItemIcon.activateKey = cfg.TimeSuitKey;
		hudItemIcon.DrainRate = cfg.drainRate;
	}

	private void OnDestroy()
	{
		if (sphere != null)
		{
			SphereAccess.Cancel(sphere);
			sphere = null;
		}

		if (Instance == this)
		{
			Instance = null;
			if (hudItemIcon != null)
			{
				hudItemIcon.active = false;
			}
		}
	}

	private static void OnActivate()
	{
		TimeSuitMono current = Instance;
		if (current != null)
		{
			current.Activate();
		}
	}

	private static void OnDeactivate()
	{
		TimeSuitMono current = Instance;
		if (current != null)
		{
			current.Deactivate();
		}
	}

	private static bool OnCanActivate()
	{
		TimeSuitMono current = Instance;
		return current != null && current.CanActivate();
	}

	public IEnumerator SetUpSphere()
	{
		CoroutineTask<GameObject> task = CraftData.GetPrefabForTechTypeAsync(TechType.StasisRifle, true);
		if (task == null)
		{
			QMod.logger?.LogWarning("Could not request the Stasis Rifle prefab; the Time Suit field is unavailable.");
			yield break;
		}

		yield return task;

		if (this == null)
		{
			yield break;
		}

		GameObject riflePrefab = task.GetResult();
		StasisRifle rifle = riflePrefab != null ? riflePrefab.GetComponent<StasisRifle>() : null;
		GameObject effectSpherePrefab = rifle != null ? rifle.effectSpherePrefab : null;
		if (effectSpherePrefab == null)
		{
			QMod.logger?.LogWarning("Stasis Rifle prefab has no effect sphere prefab; the Time Suit field is unavailable.");
			yield break;
		}

		GameObject sphereObject = Object.Instantiate(effectSpherePrefab);
		sphere = sphereObject != null ? sphereObject.GetComponent<StasisSphere>() : null;
		if (sphere == null)
		{
			if (sphereObject != null)
			{
				Object.Destroy(sphereObject);
			}
			QMod.logger?.LogWarning("Effect sphere prefab has no StasisSphere component; the Time Suit field is unavailable.");
			yield break;
		}

		sphere.gameObject.SetActive(true);
	}

	public void Deactivate()
	{
		if (sphere != null)
		{
			SphereAccess.Cancel(sphere);
		}
	}

	public void Activate()
	{
		if (sphere == null || player == null)
		{
			return;
		}

		sphere.transform.position = player.transform.position;
		SphereAccess.Enable(sphere, FieldRadius, FieldTime);
	}

	public bool CanActivate()
	{
		if (hudItemIcon == null || sphere == null)
		{
			return false;
		}

		if (hudItemIcon.CanActivateDefault())
		{
			return hudItemIcon.charge >= hudItemIcon.MaxCharge;
		}

		return false;
	}
}
