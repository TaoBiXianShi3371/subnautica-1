using System.Collections;
using System.IO;
using System.Reflection;
using Nautilus.Utility;
using ShieldSuit.Hud;
using UWE;
using UnityEngine;

namespace ShieldSuit;

internal class ShieldSuitMono : MonoBehaviour
{
	public static ActivatedEquippableItem hudItemIcon;

	public Player player;

	private static Sprite cachedIconSprite;

	private MeshRenderer shieldFX;
	private float shieldIntensity;
	private float shieldImpactIntensity;
	private float shieldGoToIntensity;

	private FMODAsset shield_on_loop;
	private FMOD_CustomEmitter sfx;

	public void Awake()
	{
		player = GetComponent<Player>();
		SetUpShield();

		Sprite sprite = LoadIconSprite();
		if (hudItemIcon == null)
		{
			hudItemIcon = new ActivatedEquippableItem(ShieldSuitItem.ClassId, sprite, ShieldSuitItem.thisTechType);
			hudItemIcon.sprite = sprite;
			hudItemIcon.backgroundSprite = sprite;
			hudItemIcon.equipmentType = EquipmentType.Body;
			hudItemIcon.activateKey = QMod.config.ShieldSuitKey;
			hudItemIcon.MaxIconFill = 60f;
			Registries.RegisterHudItemIcon(hudItemIcon);
		}

		hudItemIcon.Activate -= Activate;
		hudItemIcon.Activate += Activate;
		hudItemIcon.Deactivate -= Deactivate;
		hudItemIcon.Deactivate += Deactivate;
	}

	private void OnDestroy()
	{
		if (hudItemIcon != null)
		{
			hudItemIcon.Activate -= Activate;
			hudItemIcon.Deactivate -= Deactivate;
		}
	}

	public void Update()
	{
		if (hudItemIcon != null)
		{
			// Pick up keybind changes from the options menu without reloading the save.
			hudItemIcon.activateKey = QMod.config.ShieldSuitKey;
		}

		if (shieldFX == null)
		{
			return;
		}

		if (shieldGoToIntensity == 0f && Mathf.Approximately(shieldIntensity, 0f))
		{
			if (shieldFX.gameObject.activeSelf)
			{
				shieldFX.gameObject.SetActive(false);
			}

			return;
		}

		Material material = shieldFX.material;
		if (material == null || shieldFX.gameObject == null)
		{
			return;
		}

		shieldIntensity = Mathf.MoveTowards(shieldIntensity, shieldGoToIntensity, Time.deltaTime / 2f);
		material.SetFloat(ShaderPropertyID._Intensity, shieldIntensity);
		material.SetFloat(ShaderPropertyID._ImpactIntensity, shieldImpactIntensity);
		if (Mathf.Approximately(shieldIntensity, 0f) && shieldGoToIntensity == 0f)
		{
			shieldFX.gameObject.SetActive(false);
		}
	}

	public void SetUpShield()
	{
		shield_on_loop = ScriptableObject.CreateInstance<FMODAsset>();
		shield_on_loop.name = "shield_on_loop";
		shield_on_loop.path = "event:/sub/cyclops/shield_on_loop";
		sfx = gameObject.AddComponent<FMOD_CustomEmitter>();
		sfx.asset = shield_on_loop;
		sfx.followParent = true;
		CoroutineHost.StartCoroutine(WaitForLMP());
	}

	public IEnumerator WaitForLMP()
	{
		yield return new WaitUntil(() => LightmappedPrefabs.main != null);
		LightmappedPrefabs.main.RequestScenePrefab("Cyclops", new LightmappedPrefabs.OnPrefabLoaded(OnSubPrefabLoaded));
	}

	public void OnSubPrefabLoaded(GameObject prefab)
	{
		if (prefab == null)
		{
			return;
		}

		SubRoot sub = prefab.GetComponent<SubRoot>();
		if (sub == null || sub.shieldFX == null)
		{
			return;
		}

		shieldFX = Instantiate(sub.shieldFX, transform);
		if (shieldFX == null)
		{
			return;
		}

		shieldFX.gameObject.SetActive(false);

		Utils.ZeroTransform(shieldFX.transform);
		Transform cameraTransform = MainCamera.camera != null ? MainCamera.camera.transform : null;
		if (cameraTransform == null)
		{
			Destroy(shieldFX.gameObject);
			shieldFX = null;
			return;
		}

		shieldFX.gameObject.transform.parent = cameraTransform;
		shieldFX.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
		shieldFX.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
		shieldFX.gameObject.SetActive(shieldGoToIntensity > 0f);
	}

	public void Deactivate()
	{
		if (sfx != null)
		{
			sfx.Stop();
		}

		shieldGoToIntensity = 0f;
		if (player != null && player.liveMixin != null)
		{
			player.liveMixin.shielded = false;
		}
	}

	public void Activate()
	{
		if (sfx != null)
		{
			sfx.Play();
		}

		if (shieldFX != null)
		{
			shieldFX.gameObject.SetActive(true);
		}

		if (player != null && player.liveMixin != null)
		{
			player.liveMixin.shielded = true;
		}

		shieldGoToIntensity = 1f;
	}

	private static Sprite LoadIconSprite()
	{
		if (cachedIconSprite != null)
		{
			return cachedIconSprite;
		}

		string folder = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty, "Assets");
		cachedIconSprite = ImageUtils.LoadSpriteFromFile(Path.Combine(folder, "ShieldSuitIconRotate.png"));
		return cachedIconSprite;
	}
}
