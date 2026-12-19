using System;
using System.Collections.Generic;
using System.Reflection;
using UWE;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AlterraBinoculars;

public class AlterraBinocularsTool : PlayerTool
{
	private static readonly float[] ZoomLevels = new float[3] { 2f, 8f, 16f };

	private static readonly float[] SensitivityScales = new float[3] { 0.6f, 0.25f, 0.12f };

	private const string SoundZoomToggleOn = "event:/tools/flashlight/turn_on";

	private const string SoundZoomToggleOff = "event:/tools/flashlight/turn_off";

	private const string SoundZoomStep = "event:/interface/select";

	private static readonly Dictionary<string, FMODAsset> CachedSounds = new Dictionary<string, FMODAsset>(3);

	public GameObject BinocularsViewVisual;

	private bool _isEquipped;

	private bool _isZoomed;

	private bool _nightVisionEnabled;

	private bool _hidVanillaCrosshair;

	private int _zoomIndex;

	private int _lastToggleFrame = -1;

	private float _currentFov;

	private float _cachedBaseFov = 60f;

	private float _lastRaycastTime;

	private float _cachedDistance = -1f;

	private string _cachedTargetName = string.Empty;

	private string _cachedStatusTag = string.Empty;

	private bool _cachedTargetHostile;

	private bool _cachedTargetUnscanned;

	private BinocularsHudOverlay _hud;

	private Light _nightVisionLight;

	private readonly List<Renderer> _hiddenMaskRenderers = new List<Renderer>(4);

	public static AlterraBinocularsTool ActiveInstance { get; private set; }

	public static bool IsAnyBinocularsZoomed
	{
		get
		{
			if (ActiveInstance != null)
			{
				return ActiveInstance._isZoomed;
			}
			return false;
		}
	}

	public static float ActiveSensitivityMultiplier { get; private set; } = 1f;

	public override string animToolName => "flashlight";

	private void Start()
	{
		_cachedBaseFov = GetBaseFov();
		_currentFov = _cachedBaseFov;
	}

	public override void OnDraw(Player p)
	{
		base.OnDraw(p);
		_isEquipped = true;
		ActiveInstance = this;
		_cachedBaseFov = GetBaseFov();
		_currentFov = _cachedBaseFov;
		EnsureHud();
	}

	public override void OnHolster()
	{
		ForceExitZoom(playAudio: false);
		_isEquipped = false;
		if (ActiveInstance == this)
		{
			ActiveInstance = null;
		}
		base.OnHolster();
	}

	public override bool OnRightHandDown()
	{
		if (_isEquipped)
		{
			return GetZoomActivationKey() == KeyCode.Mouse1;
		}
		return false;
	}

	public override bool OnRightHandUp()
	{
		if (_isEquipped)
		{
			return GetZoomActivationKey() == KeyCode.Mouse1;
		}
		return false;
	}

	public override bool OnAltDown()
	{
		return false;
	}

	public override bool OnAltUp()
	{
		return false;
	}

	private void Update()
	{
		if (!_isEquipped)
		{
			if (_isZoomed)
			{
				ForceExitZoom(playAudio: false);
			}
			return;
		}
		bool forceExit = ShouldForceExitZoom();
		if (_isZoomed && forceExit)
		{
			ForceExitZoom(playAudio: false);
			return;
		}
		if (!forceExit && !Cursor.visible)
		{
			KeyCode zoomActivationKey = GetZoomActivationKey();
			if (Input.GetKeyDown(zoomActivationKey))
			{
				HandleZoomActivationDown();
			}
			else if (Input.GetKeyUp(zoomActivationKey))
			{
				HandleZoomActivationUp();
			}
		}
		if (_isZoomed && !Cursor.visible)
		{
			if (Input.GetKeyDown(GetZoomCycleKey()))
			{
				CycleZoomLevel(1, wrap: true);
			}
			if (Input.GetKeyDown(GetNightVisionKey()))
			{
				ToggleNightVision();
			}
			float scroll = Input.mouseScrollDelta.y;
			if (scroll > 0.05f)
			{
				CycleZoomLevel(1, wrap: false);
			}
			else if (scroll < -0.05f)
			{
				CycleZoomLevel(-1, wrap: false);
			}
			if (Input.GetKeyDown(KeyCode.Escape))
			{
				ExitZoom(playAudio: true);
				return;
			}
			UpdateRangefinder();
			UpdateNavigationTelemetry();
			UpdateNightVisionLightState();
		}
		UpdateCameraAndSensitivity();
	}

	private void LateUpdate()
	{
		if (_isEquipped && (_isZoomed || Mathf.Abs(_currentFov - GetBaseFov()) > 0.05f))
		{
			ApplyFov(_currentFov);
		}
		if (_isZoomed)
		{
			KeepDivingMaskHidden();
		}
	}

	private void OnDisable()
	{
		ForceExitZoom(playAudio: false);
		if (ActiveInstance == this)
		{
			ActiveInstance = null;
		}
	}

	protected override void OnDestroy()
	{
		ForceExitZoom(playAudio: false);
		if (_nightVisionLight != null)
		{
			Object.Destroy(_nightVisionLight.gameObject);
			_nightVisionLight = null;
		}
		if (ActiveInstance == this)
		{
			ActiveInstance = null;
		}
		base.OnDestroy();
	}

	private void HandleZoomActivationDown()
	{
		if (_lastToggleFrame == Time.frameCount)
		{
			return;
		}
		_lastToggleFrame = Time.frameCount;
		if (Plugin.ModConfig == null || Plugin.ModConfig.ToggleZoomMode.Value)
		{
			if (_isZoomed)
			{
				ExitZoom(playAudio: true);
			}
			else
			{
				EnterZoom();
			}
		}
		else if (!_isZoomed)
		{
			EnterZoom();
		}
	}

	private void HandleZoomActivationUp()
	{
		if (Plugin.ModConfig != null && !Plugin.ModConfig.ToggleZoomMode.Value && _isZoomed)
		{
			ExitZoom(playAudio: true);
		}
	}

	private void ToggleNightVision()
	{
		_nightVisionEnabled = !_nightVisionEnabled;
		UpdateNightVisionLightState();
		_hud?.SetNightVision(_nightVisionEnabled);
		PlayVanillaSound(SoundZoomStep);
	}

	private void UpdateNightVisionLightState()
	{
		if (!_isZoomed || !_nightVisionEnabled)
		{
			if (_nightVisionLight != null)
			{
				_nightVisionLight.enabled = false;
			}
			return;
		}
		Camera camera = MainCamera.camera;
		if (camera == null)
		{
			return;
		}
		if (_nightVisionLight == null)
		{
			GameObject lightObject = new GameObject("AlterraBinoculars_NightVisionLight");
			lightObject.transform.SetParent(camera.transform, false);
			lightObject.transform.localPosition = Vector3.zero;
			lightObject.transform.localRotation = Quaternion.identity;
			_nightVisionLight = lightObject.AddComponent<Light>();
			_nightVisionLight.type = LightType.Spot;
			_nightVisionLight.spotAngle = 115f;
			_nightVisionLight.range = 240f;
			_nightVisionLight.color = new Color(0.45f, 1f, 0.72f, 1f);
			_nightVisionLight.shadows = LightShadows.None;
		}
		else if (_nightVisionLight.transform.parent != camera.transform)
		{
			_nightVisionLight.transform.SetParent(camera.transform, false);
			_nightVisionLight.transform.localPosition = Vector3.zero;
			_nightVisionLight.transform.localRotation = Quaternion.identity;
		}
		float intensity = (Plugin.ModConfig != null) ? Plugin.ModConfig.NightVisionIntensity.Value : 1.6f;
		_nightVisionLight.intensity = intensity;
		_nightVisionLight.enabled = true;
	}

	private void EnterZoom()
	{
		_cachedBaseFov = GetBaseFov();
		_isZoomed = true;
		_zoomIndex = Mathf.Clamp(_zoomIndex, 0, ZoomLevels.Length - 1);
		EnsureHud();
		_hud?.RefreshConfigVisuals();
		_hud?.SetNightVision(_nightVisionEnabled);
		_hud?.SetVisible(visible: true);
		_hud?.UpdateReadout(ZoomLevels[_zoomIndex], _zoomIndex, ZoomLevels.Length, _cachedDistance, _cachedTargetName, _cachedStatusTag, _cachedTargetHostile, _cachedTargetUnscanned);
		UpdateNavigationTelemetry();
		UpdateNightVisionLightState();
		SetFirstPersonVisualVisible(visible: false);
		SetVanillaCrosshairHidden(hidden: true);
		SetDivingMaskHidden(hidden: true);
		PlayVanillaSound(SoundZoomToggleOn);
	}

	private void ExitZoom(bool playAudio)
	{
		if (_isZoomed)
		{
			_isZoomed = false;
			ActiveSensitivityMultiplier = 1f;
			ResetTargetCache();
			if (_nightVisionLight != null)
			{
				_nightVisionLight.enabled = false;
			}
			_hud?.SetVisible(visible: false);
			SetFirstPersonVisualVisible(visible: true);
			SetVanillaCrosshairHidden(hidden: false);
			SetDivingMaskHidden(hidden: false);
			_currentFov = GetBaseFov();
			ApplyFov(_currentFov);
			if (playAudio)
			{
				PlayVanillaSound(SoundZoomToggleOff);
			}
		}
	}

	public void ForceExitZoom(bool playAudio)
	{
		bool wasZoomed = _isZoomed;
		_isZoomed = false;
		ActiveSensitivityMultiplier = 1f;
		ResetTargetCache();
		if (_nightVisionLight != null)
		{
			_nightVisionLight.enabled = false;
		}
		_hud?.SetVisible(visible: false);
		SetFirstPersonVisualVisible(visible: true);
		SetVanillaCrosshairHidden(hidden: false);
		SetDivingMaskHidden(hidden: false);
		if (wasZoomed)
		{
			_currentFov = GetBaseFov();
			ApplyFov(_currentFov);
			if (playAudio)
			{
				PlayVanillaSound(SoundZoomToggleOff);
			}
		}
	}

	private void ResetTargetCache()
	{
		_cachedDistance = -1f;
		_cachedTargetName = string.Empty;
		_cachedStatusTag = string.Empty;
		_cachedTargetHostile = false;
		_cachedTargetUnscanned = false;
	}

	private void CycleZoomLevel(int delta, bool wrap)
	{
		int previous = _zoomIndex;
		if (wrap)
		{
			_zoomIndex = (_zoomIndex + delta + ZoomLevels.Length) % ZoomLevels.Length;
		}
		else
		{
			_zoomIndex = Mathf.Clamp(_zoomIndex + delta, 0, ZoomLevels.Length - 1);
		}
		if (_zoomIndex != previous)
		{
			PlayVanillaSound(SoundZoomStep);
			_hud?.UpdateReadout(ZoomLevels[_zoomIndex], _zoomIndex, ZoomLevels.Length, _cachedDistance, _cachedTargetName, _cachedStatusTag, _cachedTargetHostile, _cachedTargetUnscanned);
		}
	}

	private void UpdateCameraAndSensitivity()
	{
		float baseFov = GetBaseFov();
		float targetFov = _isZoomed ? Mathf.Max(4f, baseFov / ZoomLevels[_zoomIndex]) : baseFov;
		float lerpSpeed = (Plugin.ModConfig != null) ? Plugin.ModConfig.ZoomLerpSpeed.Value : 10f;
		_currentFov = Mathf.Lerp(_currentFov, targetFov, Time.unscaledDeltaTime * lerpSpeed);
		if (!_isZoomed && Mathf.Abs(_currentFov - baseFov) < 0.05f)
		{
			_currentFov = baseFov;
		}
		float targetSensitivity = _isZoomed ? SensitivityScales[_zoomIndex] : 1f;
		ActiveSensitivityMultiplier = Mathf.Lerp(ActiveSensitivityMultiplier, targetSensitivity, Time.unscaledDeltaTime * lerpSpeed);
	}

	private void UpdateNavigationTelemetry()
	{
		if (_hud == null)
		{
			return;
		}
		if (Plugin.ModConfig != null && !Plugin.ModConfig.ShowDepthAndCompass.Value)
		{
			_hud.UpdateNavigation(show: false, 0, 0f);
			return;
		}
		int depthMeters = (Player.main != null) ? Mathf.Max(0, Mathf.RoundToInt(0f - Player.main.transform.position.y)) : 0;
		float headingDegrees = (MainCamera.camera != null) ? MainCamera.camera.transform.eulerAngles.y : 0f;
		_hud.UpdateNavigation(show: true, depthMeters, headingDegrees);
	}

	private void UpdateRangefinder()
	{
		if (Time.unscaledTime - _lastRaycastTime < 0.08f)
		{
			return;
		}
		_lastRaycastTime = Time.unscaledTime;
		Camera camera = MainCamera.camera;
		if (camera == null)
		{
			return;
		}
		float maxDistance = (Plugin.ModConfig != null) ? Plugin.ModConfig.MaxRangefinderDistance.Value : 500f;
		Ray ray = new Ray(camera.transform.position + camera.transform.forward * 0.4f, camera.transform.forward);
		int layerMask = ~((1 << LayerMask.NameToLayer("Player")) | (1 << LayerMask.NameToLayer("Ignore Raycast")));
		if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, layerMask, QueryTriggerInteraction.Collide))
		{
			_cachedDistance = hit.distance;
			AnalyzeTarget(hit.collider, out _cachedTargetName, out _cachedStatusTag, out _cachedTargetHostile, out _cachedTargetUnscanned);
		}
		else
		{
			ResetTargetCache();
		}
		_hud?.UpdateReadout(ZoomLevels[_zoomIndex], _zoomIndex, ZoomLevels.Length, _cachedDistance, _cachedTargetName, _cachedStatusTag, _cachedTargetHostile, _cachedTargetUnscanned);
	}

	private static void AnalyzeTarget(Collider col, out string targetName, out string statusTag, out bool isHostile, out bool isUnscanned)
	{
		targetName = string.Empty;
		statusTag = string.Empty;
		isHostile = false;
		isUnscanned = false;
		if (col == null)
		{
			return;
		}
		bool showName = Plugin.ModConfig == null || Plugin.ModConfig.ShowTargetName.Value;
		bool showStatus = Plugin.ModConfig == null || Plugin.ModConfig.ShowScanAndThreatStatus.Value;
		TechType techType = TechType.None;
		TechTag techTag = col.GetComponentInParent<TechTag>();
		if (techTag != null && techTag.type != TechType.None)
		{
			techType = techTag.type;
			if (showName)
			{
				string name = (Language.main != null) ? Language.main.GetOrFallback(TechTypeExtensions.AsString(techType, false), TechTypeExtensions.AsString(techType, false)) : TechTypeExtensions.AsString(techType, false);
				if (!string.IsNullOrEmpty(name))
				{
					targetName = name.ToUpperInvariant();
				}
			}
		}
		if (!showStatus)
		{
			return;
		}
		Creature creature = col.GetComponentInParent<Creature>();
		if (creature != null)
		{
			LiveMixin liveMixin = creature.GetComponent<LiveMixin>();
			if ((liveMixin == null || liveMixin.IsAlive()) && (creature.GetComponent<AggressiveWhenSeePlayer>() != null || creature.GetComponent<AttackLastTarget>() != null || creature.GetComponentInChildren<MeleeAttack>(true) != null))
			{
				isHostile = true;
			}
		}
		string scanStatus = string.Empty;
		if (techType != TechType.None && PDAScanner.GetEntryData(techType) != null)
		{
			if (PDAScanner.ContainsCompleteEntry(techType))
			{
				scanStatus = Localization.Translate("SCANNED");
			}
			else
			{
				scanStatus = Localization.Translate("UNSCANNED");
				isUnscanned = true;
			}
		}
		if (isHostile && !string.IsNullOrEmpty(scanStatus))
		{
			statusTag = Localization.Translate("HOSTILE") + " // " + scanStatus;
		}
		else if (isHostile)
		{
			statusTag = Localization.Translate("HOSTILE");
		}
		else if (!string.IsNullOrEmpty(scanStatus))
		{
			statusTag = scanStatus;
		}
	}

	private bool ShouldForceExitZoom()
	{
		Player main = Player.main;
		if (main == null)
		{
			return true;
		}
		if (FreezeTime.HasFreezers())
		{
			return true;
		}
		if (WaitScreen.IsWaiting)
		{
			return true;
		}
		if (IngameMenu.main != null && IngameMenu.main.isActiveAndEnabled)
		{
			return true;
		}
		if (main.GetPDA() != null && main.GetPDA().isOpen)
		{
			return true;
		}
		if (main.inSeamoth || main.inExosuit || main.IsPiloting())
		{
			return true;
		}
		if (main.GetMode() != Player.Mode.Normal)
		{
			return true;
		}
		if (uGUI_MainMenu.main != null && uGUI_MainMenu.main.isActiveAndEnabled)
		{
			return true;
		}
		return false;
	}

	private void SetFirstPersonVisualVisible(bool visible)
	{
		if (BinocularsViewVisual != null)
		{
			BinocularsViewVisual.SetActive(visible);
			return;
		}
		FPModel fpModel = GetComponent<FPModel>();
		if (fpModel != null && fpModel.viewModel != null)
		{
			fpModel.viewModel.SetActive(visible);
		}
	}

	private void SetVanillaCrosshairHidden(bool hidden)
	{
		if (hidden)
		{
			if ((Plugin.ModConfig == null || Plugin.ModConfig.HideVanillaCrosshair.Value) && !_hidVanillaCrosshair && HandReticle.main != null && HandReticle.main.gameObject.activeSelf)
			{
				HandReticle.main.gameObject.SetActive(false);
				_hidVanillaCrosshair = true;
			}
		}
		else if (_hidVanillaCrosshair)
		{
			_hidVanillaCrosshair = false;
			if (HandReticle.main != null)
			{
				HandReticle.main.gameObject.SetActive(true);
			}
		}
	}

	private void SetDivingMaskHidden(bool hidden)
	{
		if (hidden)
		{
			CollectAndHideMaskRenderers();
			return;
		}
		for (int i = 0; i < _hiddenMaskRenderers.Count; i++)
		{
			Renderer renderer = _hiddenMaskRenderers[i];
			if (renderer != null)
			{
				renderer.enabled = true;
			}
		}
		_hiddenMaskRenderers.Clear();
	}

	private void KeepDivingMaskHidden()
	{
		for (int i = 0; i < _hiddenMaskRenderers.Count; i++)
		{
			Renderer renderer = _hiddenMaskRenderers[i];
			if (renderer != null && renderer.enabled)
			{
				renderer.enabled = false;
			}
		}
	}

	private void CollectAndHideMaskRenderers()
	{
		if (Player.main != null)
		{
			FieldInfo[] fields = typeof(Player).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			for (int i = 0; i < fields.Length; i++)
			{
				if (fields[i].FieldType != typeof(GameObject) || fields[i].Name.IndexOf("mask", StringComparison.OrdinalIgnoreCase) < 0)
				{
					continue;
				}
				object value = fields[i].GetValue(Player.main);
				if (value is GameObject maskObject && maskObject != null)
				{
					HideRenderersOn(maskObject.transform);
				}
			}
		}
		Transform cameraRoot = (SNCameraRoot.main != null) ? SNCameraRoot.main.transform : ((MainCamera.camera != null) ? MainCamera.camera.transform : null);
		if (cameraRoot == null)
		{
			return;
		}
		Renderer[] renderers = cameraRoot.GetComponentsInChildren<Renderer>(true);
		for (int i = 0; i < renderers.Length; i++)
		{
			Renderer renderer = renderers[i];
			if (renderer != null && renderer.enabled && IsMaskNamedObject(renderer.transform))
			{
				renderer.enabled = false;
				if (!_hiddenMaskRenderers.Contains(renderer))
				{
					_hiddenMaskRenderers.Add(renderer);
				}
			}
		}
	}

	private void HideRenderersOn(Transform root)
	{
		Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
		for (int i = 0; i < renderers.Length; i++)
		{
			Renderer renderer = renderers[i];
			if (renderer != null && renderer.enabled)
			{
				renderer.enabled = false;
				if (!_hiddenMaskRenderers.Contains(renderer))
				{
					_hiddenMaskRenderers.Add(renderer);
				}
			}
		}
	}

	private static bool IsMaskNamedObject(Transform t)
	{
		Transform current = t;
		int depth = 0;
		while (current != null && depth < 4)
		{
			string name = current.name;
			if ((name.IndexOf("mask", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("goggle", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("visor", StringComparison.OrdinalIgnoreCase) >= 0) && name.IndexOf("Binoculars", StringComparison.OrdinalIgnoreCase) < 0)
			{
				return true;
			}
			current = current.parent;
			depth++;
		}
		return false;
	}

	private void EnsureHud()
	{
		if (_hud == null)
		{
			_hud = BinocularsHudOverlay.GetOrCreate();
		}
	}

	private static KeyCode GetZoomActivationKey()
	{
		if (Plugin.ModConfig == null)
		{
			return KeyCode.Mouse1;
		}
		return Plugin.ModConfig.ZoomActivationKey.Value;
	}

	private static KeyCode GetZoomCycleKey()
	{
		if (Plugin.ModConfig == null)
		{
			return KeyCode.Mouse0;
		}
		return Plugin.ModConfig.ZoomCycleKey.Value;
	}

	private static KeyCode GetNightVisionKey()
	{
		if (Plugin.ModConfig == null)
		{
			return KeyCode.Z;
		}
		return Plugin.ModConfig.NightVisionKey.Value;
	}

	private static float GetBaseFov()
	{
		float fieldOfView = MiscSettings.fieldOfView;
		if (!(fieldOfView > 20f))
		{
			return 60f;
		}
		return fieldOfView;
	}

	private static void ApplyFov(float fov)
	{
		if (SNCameraRoot.main != null)
		{
			SNCameraRoot.main.SetFov(fov);
		}
		if (MainCamera.camera != null)
		{
			MainCamera.camera.fieldOfView = fov;
		}
	}

	private static void PlayVanillaSound(string eventPath)
	{
		try
		{
			if (!CachedSounds.TryGetValue(eventPath, out FMODAsset asset) || asset == null)
			{
				asset = ScriptableObject.CreateInstance<FMODAsset>();
				asset.path = eventPath;
				CachedSounds[eventPath] = asset;
			}
			Vector3 position = (MainCamera.camera != null) ? MainCamera.camera.transform.position : Vector3.zero;
			FMODUWE.PlayOneShot(asset, position, 0.7f);
		}
		catch (Exception)
		{
			// Optional vanilla sound; never let audio playback break the tool.
		}
	}
}
