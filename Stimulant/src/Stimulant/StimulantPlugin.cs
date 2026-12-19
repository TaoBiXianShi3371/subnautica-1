using System;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Handlers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace StimulantMod;

[BepInPlugin(PluginGuid, "Stimulant", "1.0.0")]
[BepInDependency("com.snmodding.nautilus")]
public class StimulantPlugin : BaseUnityPlugin
{
	public const string PluginGuid = "com.multitool.subnautica.stimulant";

	public static StimulantPlugin Instance;

	internal static ManualLogSource Log;

	public static ConfigEntry<bool> CfgEnabled;

	public static ConfigEntry<float> CfgFatigueRelief;

	public const float EffectDuration = 20f;

	public const float CooldownDuration = 30f;

	public const float SpeedMultiplier = 1.25f;

	public const float SwitchTimeFactor = 0.8f;

	private const float UnlockCheckInterval = 0.25f;

	private static float _effectLeft;

	private static float _cooldownLeft;

	private static bool _effectActive;

	private static StimulantSaveCache _save;

	private static Sprite _itemIcon;

	private static FieldInfo _fatigueField;

	private static FieldInfo _staminaField;

	private static bool _fatigueLookupDone;

	private static bool _fatigueErrorLogged;

	private GameObject _hudRoot;

	private Image _hudIcon;

	private Image _hudFill;

	private TextMeshProUGUI _hudLabel;

	private TextMeshProUGUI _hudTimer;

	private Sprite _hudBgSprite;

	private Sprite _whiteSprite;

	private bool _hudBuilt;

	private float _unlockCheckAt;

	public static TechType StimulantTech { get; private set; }

	public static bool IsEffectActive => _effectActive;

	private void Awake()
	{
		Instance = this;
		Log = Logger;
		CfgEnabled = Config.Bind("General", "Enabled", true, "Enables the Stimulant item and its effect.");
		CfgFatigueRelief = Config.Bind("Integration", "FatigueRelief", 10f, new ConfigDescription("How much FatigueSystem fatigue is reduced when using the stimulant (0-100 scale). Stamina is fully restored.", new AcceptableValueRange<float>(0f, 100f)));

		Localization.Register();

		try
		{
			OptionsPanelHandler.RegisterModOptions(new StimulantOptions());
		}
		catch (Exception ex)
		{
			Logger.LogWarning("Stimulant: failed to register mod options: " + ex.Message);
		}

		try
		{
			RegisterStimulant();
		}
		catch (Exception ex)
		{
			Logger.LogError("Stimulant: failed to register item: " + ex);
		}

		try
		{
			Harmony.CreateAndPatchAll(typeof(StimulantPlugin).Assembly, PluginGuid);
		}
		catch (Exception ex)
		{
			Logger.LogError("Stimulant: Harmony patching failed: " + ex);
		}

		Logger.LogInfo("Stimulant loaded.");
	}

	private void RegisterStimulant()
	{
		_itemIcon = LoadEmbeddedIcon();
		if (_itemIcon == null)
		{
			_itemIcon = BuildItemIcon();
		}

		PrefabInfo info = PrefabInfo.WithTechType("Stimulant", "Stimulant", "A single-use emergency stimulant. For 20 seconds it increases swim and run speed by 25% and speeds up tool switching. Does not work in a vehicle or Prawn Suit. After the effect ends, a 30 second cooldown follows.", "English", false, null);
		info = info.WithIcon(_itemIcon);
		info = info.WithSizeInInventory(new Vector2int(1, 1));
		StimulantTech = info.TechType;

		CustomPrefab prefab = new CustomPrefab(info);
		prefab.SetGameObject(new CloneTemplate(info, TechType.FirstAidKit));
		prefab.SetRecipe(new RecipeData(new Ingredient(TechType.JellyPlant, 1), new Ingredient(TechType.BloodOil, 1), new Ingredient(TechType.Salt, 1)))
			.WithFabricatorType(CraftTree.Type.Fabricator)
			.WithStepsToFabricatorTab("Personal", "Equipment")
			.WithCraftingTime(2f);
		prefab.SetPdaGroupCategory(TechGroup.Personal, TechCategory.Equipment);
		prefab.SetEquipment(EquipmentType.Hand);
		prefab.Register();

		_save = SaveDataHandler.RegisterSaveDataCache<StimulantSaveCache>();
	}

	private void Update()
	{
		float deltaTime = Time.deltaTime;
		if (CfgEnabled != null && !CfgEnabled.Value)
		{
			ResetEffect();
			HideHud();
			return;
		}

		if (_effectLeft > 0f)
		{
			_effectLeft -= deltaTime;
			if (_effectLeft <= 0f)
			{
				_effectLeft = 0f;
				_cooldownLeft = CooldownDuration;
			}
		}
		else if (_cooldownLeft > 0f)
		{
			_cooldownLeft -= deltaTime;
			if (_cooldownLeft < 0f)
			{
				_cooldownLeft = 0f;
			}
		}

		_effectActive = _effectLeft > 0f;

		if (Player.main == null)
		{
			ResetEffect();
			HideHud();
			return;
		}

		CheckUnlock();
		UpdateHud();
	}

	private static void ResetEffect()
	{
		_effectLeft = 0f;
		_cooldownLeft = 0f;
		_effectActive = false;
	}

	private void CheckUnlock()
	{
		if (StimulantTech == TechType.None)
		{
			return;
		}

		float unscaledTime = Time.unscaledTime;
		if (unscaledTime < _unlockCheckAt)
		{
			return;
		}

		_unlockCheckAt = unscaledTime + UnlockCheckInterval;

		if (_save != null && !_save.Unlocked && KnownTech.Contains(StimulantTech))
		{
			_save.Unlocked = true;
			_save.CraftedFirstAidKit = true;
			_save.ScannedGelSack = true;
			SaveCache();
		}
		else if (_save == null || !_save.Unlocked)
		{
			bool changed = false;
			if (_save != null && !_save.ScannedGelSack && PDAScanner.ContainsCompleteEntry(TechType.JellyPlant))
			{
				_save.ScannedGelSack = true;
				changed = true;
			}

			if (changed)
			{
				SaveCache();
			}

			if (_save != null && _save.CraftedFirstAidKit && _save.ScannedGelSack)
			{
				_save.Unlocked = true;
				KnownTech.Add(StimulantTech, true);
				SaveCache();
			}
		}
	}

	public static void OnFirstAidCrafted()
	{
		if (_save != null && !_save.CraftedFirstAidKit)
		{
			_save.CraftedFirstAidKit = true;
			SaveCache();
		}
	}

	private static void SaveCache()
	{
		try
		{
			if (_save != null)
			{
				_save.Save();
			}
		}
		catch (Exception ex)
		{
			if (Instance != null)
			{
				Instance.Logger.LogWarning("Stimulant: save cache save failed: " + ex.Message);
			}
		}
	}

	public static bool TryUseStimulant()
	{
		Player main = Player.main;
		if (main == null)
		{
			return false;
		}

		if (CfgEnabled != null && !CfgEnabled.Value)
		{
			ErrorMessage.AddWarning(Localization.Translate("The stimulant is disabled in the mod settings."));
			return false;
		}

		if (main.IsInSubmarine() || main.currentMountedVehicle != null || main.motorMode == Player.MotorMode.Mech || main.motorMode == Player.MotorMode.Vehicle)
		{
			ErrorMessage.AddWarning(Localization.Translate("The stimulant cannot be used in a vehicle or Prawn Suit."));
			return false;
		}

		if (_effectLeft > 0f)
		{
			ErrorMessage.AddWarning(Localization.Translate("A stimulant is already active."));
			return false;
		}

		if (_cooldownLeft > 0f)
		{
			ErrorMessage.AddWarning(string.Format(Localization.Translate("The stimulant is still recharging: {0} s."), Mathf.CeilToInt(_cooldownLeft)));
			return false;
		}

		_effectLeft = EffectDuration;
		_cooldownLeft = 0f;
		_effectActive = true;
		PlayInjectSound(main);
		ApplyFatigueRelief();
		return true;
	}

	private static bool TryHookFatigueSystem()
	{
		if (_fatigueField != null && _staminaField != null)
		{
			return true;
		}

		if (_fatigueLookupDone)
		{
			return false;
		}

		try
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			Type type = null;
			for (int i = 0; i < assemblies.Length; i++)
			{
				try
				{
					Type candidate = assemblies[i].GetType("FatigueSystem.FatiguePlugin", false);
					if (candidate != null)
					{
						type = candidate;
						break;
					}
				}
				catch (Exception)
				{
				}
			}

			if (type == null)
			{
				_fatigueLookupDone = true;
				return false;
			}

			FieldInfo fatigue = type.GetField("Fatigue", BindingFlags.Static | BindingFlags.Public);
			FieldInfo stamina = type.GetField("Stamina", BindingFlags.Static | BindingFlags.Public);
			if (fatigue == null || stamina == null || fatigue.FieldType != typeof(float) || stamina.FieldType != typeof(float))
			{
				_fatigueLookupDone = true;
				return false;
			}

			_fatigueField = fatigue;
			_staminaField = stamina;
			_fatigueLookupDone = true;
			return true;
		}
		catch (Exception ex)
		{
			LogFatigueError("Stimulant: FatigueSystem integration lookup failed: " + ex.Message);
			return false;
		}
	}

	private static void ApplyFatigueRelief()
	{
		try
		{
			if (!TryHookFatigueSystem())
			{
				return;
			}

			float relief = CfgFatigueRelief != null ? Mathf.Clamp(CfgFatigueRelief.Value, 0f, 100f) : 10f;
			float fatigue = (float)_fatigueField.GetValue(null);
			float newFatigue = Mathf.Clamp(fatigue - relief, 0f, 100f);
			_staminaField.SetValue(null, 100f);
			_fatigueField.SetValue(null, newFatigue);
		}
		catch (Exception ex)
		{
			LogFatigueError("Stimulant: FatigueSystem integration failed: " + ex.Message);
			_fatigueField = null;
			_staminaField = null;
			_fatigueLookupDone = false;
		}
	}

	private static void LogFatigueError(string message)
	{
		if (_fatigueErrorLogged)
		{
			return;
		}

		_fatigueErrorLogged = true;
		if (Instance != null)
		{
			Instance.Logger.LogWarning(message);
		}
	}

	private static void PlayInjectSound(Player p)
	{
		try
		{
			FMODUWE.PlayOneShot(TechData.GetSoundUse(TechType.FirstAidKit), p.transform.position, 1f);
		}
		catch (Exception ex)
		{
			if (Instance != null)
			{
				Instance.Logger.LogWarning("Stimulant: inject sound failed: " + ex.Message);
			}
		}
	}

	private static Sprite LoadEmbeddedIcon()
	{
		try
		{
			using (Stream stream = typeof(StimulantPlugin).Assembly.GetManifestResourceStream("StimulantMod.stimulant-icon.png"))
			{
				if (stream == null)
				{
					return null;
				}

				byte[] data = new byte[stream.Length];
				int offset = 0;
				while (offset < data.Length)
				{
					int read = stream.Read(data, offset, data.Length - offset);
					if (read <= 0)
					{
						break;
					}
					offset += read;
				}

				Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
				texture.name = "StimulantIcon";
				texture.wrapMode = TextureWrapMode.Clamp;
				texture.filterMode = FilterMode.Bilinear;
				if (!ImageConversion.LoadImage(texture, data, false))
				{
					return null;
				}
				return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
			}
		}
		catch (Exception ex)
		{
			if (Instance != null)
			{
				Instance.Logger.LogWarning("Stimulant: embedded icon load failed, using procedural icon: " + ex.Message);
			}
			return null;
		}
	}

	private void UpdateHud()
	{
		bool active = _effectLeft > 0f;
		bool cooling = !active && _cooldownLeft > 0f;
		if (!active && !cooling)
		{
			HideHud();
			return;
		}

		EnsureHud();
		if (_hudRoot == null)
		{
			return;
		}

		if (!_hudRoot.activeSelf)
		{
			_hudRoot.SetActive(true);
		}

		int seconds = Mathf.CeilToInt(active ? _effectLeft : _cooldownLeft);
		_hudLabel.text = Localization.Translate(active ? "STIMULANT" : "COOLDOWN");
		_hudTimer.text = string.Format(Localization.Translate("{0} s"), seconds);
		Color accent = active ? new Color(0.55f, 0.95f, 1f, 1f) : new Color(1f, 0.65f, 0.25f, 1f);
		_hudLabel.color = new Color(accent.r, accent.g, accent.b, 0.9f);
		_hudTimer.color = active ? Color.white : new Color(1f, 0.8f, 0.5f, 1f);
		_hudIcon.color = active ? Color.white : new Color(0.55f, 0.65f, 0.72f, 0.55f);
		if (_hudFill != null)
		{
			float amount = active ? (_effectLeft / EffectDuration) : (_cooldownLeft / CooldownDuration);
			_hudFill.fillAmount = Mathf.Clamp01(amount);
			_hudFill.color = accent;
		}
	}

	private void HideHud()
	{
		if (_hudRoot != null && _hudRoot.activeSelf)
		{
			_hudRoot.SetActive(false);
		}
	}

	private void EnsureHud()
	{
		if (_hudBuilt)
		{
			return;
		}
		_hudBuilt = true;

		try
		{
			_hudBgSprite = BuildRoundedRectSprite(64, 14);
			_whiteSprite = BuildWhiteSprite();
			_hudRoot = new GameObject("StimulantHUD");
			Object.DontDestroyOnLoad(_hudRoot);
			Canvas canvas = _hudRoot.AddComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			canvas.sortingOrder = 32000;
			CanvasScaler scaler = _hudRoot.AddComponent<CanvasScaler>();
			scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			scaler.referenceResolution = new Vector2(1920f, 1080f);
			scaler.matchWidthOrHeight = 0.5f;

			GameObject panel = new GameObject("Panel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
			panel.transform.SetParent(_hudRoot.transform, false);
			RectTransform panelRect = (RectTransform)panel.transform;
			panelRect.anchorMin = new Vector2(1f, 1f);
			panelRect.anchorMax = new Vector2(1f, 1f);
			panelRect.pivot = new Vector2(1f, 1f);
			panelRect.anchoredPosition = new Vector2(-32f, -32f);
			panelRect.sizeDelta = new Vector2(260f, 72f);
			Image panelImage = panel.GetComponent<Image>();
			panelImage.sprite = _hudBgSprite;
			panelImage.type = Image.Type.Simple;
			panelImage.color = new Color(0.02f, 0.07f, 0.12f, 0.78f);
			panelImage.raycastTarget = false;

			GameObject icon = new GameObject("Icon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
			icon.transform.SetParent(panel.transform, false);
			RectTransform iconRect = (RectTransform)icon.transform;
			iconRect.anchorMin = new Vector2(0f, 0.5f);
			iconRect.anchorMax = new Vector2(0f, 0.5f);
			iconRect.pivot = new Vector2(0f, 0.5f);
			iconRect.anchoredPosition = new Vector2(12f, 1f);
			iconRect.sizeDelta = new Vector2(50f, 50f);
			_hudIcon = icon.GetComponent<Image>();
			_hudIcon.sprite = _itemIcon;
			_hudIcon.color = Color.white;
			_hudIcon.raycastTarget = false;
			_hudIcon.preserveAspect = true;

			TMP_FontAsset font = null;
			try
			{
				font = TMP_Settings.defaultFontAsset;
			}
			catch (Exception)
			{
			}
			if (font == null)
			{
				TextMeshProUGUI existing = Object.FindObjectOfType<TextMeshProUGUI>();
				if (existing != null)
				{
					font = existing.font;
				}
			}

			GameObject label = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
			label.transform.SetParent(panel.transform, false);
			RectTransform labelRect = (RectTransform)label.transform;
			labelRect.anchorMin = new Vector2(0f, 1f);
			labelRect.anchorMax = new Vector2(0f, 1f);
			labelRect.pivot = new Vector2(0f, 1f);
			labelRect.anchoredPosition = new Vector2(68f, -8f);
			labelRect.sizeDelta = new Vector2(180f, 22f);
			_hudLabel = label.GetComponent<TextMeshProUGUI>();
			if (font != null)
			{
				_hudLabel.font = font;
			}
			_hudLabel.fontSize = 14f;
			_hudLabel.alignment = TextAlignmentOptions.Left;
			_hudLabel.enableWordWrapping = false;
			_hudLabel.overflowMode = TextOverflowModes.Overflow;
			_hudLabel.raycastTarget = false;
			_hudLabel.text = "";

			GameObject timer = new GameObject("Timer", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
			timer.transform.SetParent(panel.transform, false);
			RectTransform timerRect = (RectTransform)timer.transform;
			timerRect.anchorMin = new Vector2(0f, 1f);
			timerRect.anchorMax = new Vector2(0f, 1f);
			timerRect.pivot = new Vector2(0f, 1f);
			timerRect.anchoredPosition = new Vector2(68f, -27f);
			timerRect.sizeDelta = new Vector2(180f, 38f);
			_hudTimer = timer.GetComponent<TextMeshProUGUI>();
			if (font != null)
			{
				_hudTimer.font = font;
			}
			_hudTimer.fontSize = 28f;
			_hudTimer.fontStyle = FontStyles.Bold;
			_hudTimer.alignment = TextAlignmentOptions.Left;
			_hudTimer.enableWordWrapping = false;
			_hudTimer.overflowMode = TextOverflowModes.Overflow;
			_hudTimer.raycastTarget = false;
			_hudTimer.text = "";

			GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
			fill.transform.SetParent(panel.transform, false);
			RectTransform fillRect = (RectTransform)fill.transform;
			fillRect.anchorMin = new Vector2(0f, 0f);
			fillRect.anchorMax = new Vector2(1f, 0f);
			fillRect.pivot = new Vector2(0.5f, 0.5f);
			fillRect.anchoredPosition = new Vector2(0f, 7f);
			fillRect.sizeDelta = new Vector2(-28f, 3f);
			_hudFill = fill.GetComponent<Image>();
			_hudFill.sprite = _whiteSprite;
			_hudFill.type = Image.Type.Filled;
			_hudFill.fillMethod = Image.FillMethod.Horizontal;
			_hudFill.fillOrigin = 0;
			_hudFill.fillAmount = 1f;
			_hudFill.raycastTarget = false;
			_hudRoot.SetActive(false);
		}
		catch (Exception ex)
		{
			Logger.LogWarning("Stimulant HUD build failed: " + ex.Message);
			_hudRoot = null;
		}
	}

	private static Sprite BuildWhiteSprite()
	{
		Texture2D texture = new Texture2D(4, 4, TextureFormat.RGBA32, false);
		Color32[] pixels = new Color32[16];
		for (int i = 0; i < pixels.Length; i++)
		{
			pixels[i] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}
		texture.SetPixels32(pixels);
		texture.Apply(false, false);
		return Sprite.Create(texture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 100f);
	}

	private static Sprite BuildRoundedRectSprite(int n, int radius)
	{
		Texture2D texture = new Texture2D(n, n, TextureFormat.RGBA32, false);
		texture.name = "StimulantHudBg";
		texture.wrapMode = TextureWrapMode.Clamp;
		texture.filterMode = FilterMode.Bilinear;
		Color32[] pixels = new Color32[n * n];
		float half = n * 0.5f;
		for (int y = 0; y < n; y++)
		{
			for (int x = 0; x < n; x++)
			{
				float coverage = 0f;
				for (int sy = 0; sy < 2; sy++)
				{
					for (int sx = 0; sx < 2; sx++)
					{
						float px = x + 0.25f + sx * 0.5f - half;
						float py = y + 0.25f + sy * 0.5f - half;
						if (InRoundedBox(px, py, half, half, radius))
						{
							coverage += 0.25f;
						}
					}
				}
				byte alpha = (byte)Mathf.Clamp(Mathf.RoundToInt(coverage * 255f), 0, 255);
				pixels[y * n + x] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, alpha);
			}
		}
		texture.SetPixels32(pixels);
		texture.Apply(false, false);
		return Sprite.Create(texture, new Rect(0f, 0f, n, n), new Vector2(0.5f, 0.5f), 100f);
	}

	private static bool InRoundedBox(float u, float v, float halfLen, float halfWid, float radius)
	{
		float dx = Mathf.Abs(u) - (halfLen - radius);
		float dy = Mathf.Abs(v) - (halfWid - radius);
		float ox = Mathf.Max(dx, 0f);
		float oy = Mathf.Max(dy, 0f);
		return Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(dx, dy), 0f) - radius <= 0f;
	}

	private static Color SampleIcon(float x, float y)
	{
		float diag = 0.7071068f;
		float u = x * diag + y * diag;
		float v = (0f - x) * diag + y * diag;
		if (u >= -0.9f && u <= -0.56f)
		{
			float t = (u + 0.9f) / 0.34f;
			float halfWidth = 0.014f + 0.034f * t;
			if (Mathf.Abs(v) <= halfWidth)
			{
				return new Color(0.9f, 0.97f, 1f, 1f);
			}
		}
		if (InRoundedBox(u + 0.53f, v, 0.045f, 0.06f, 0.025f))
		{
			return new Color(0.8f, 0.9f, 0.95f, 1f);
		}
		if (InRoundedBox(u + 0.12f, v, 0.38f, 0.115f, 0.06f))
		{
			if (u >= -0.38f && u <= 0.02f && Mathf.Abs(v) <= 0.05f)
			{
				return new Color(0.2f, 0.72f, 0.96f, 1f);
			}
			if (u >= 0.06f && u <= 0.16f)
			{
				return new Color(1f, 0.6f, 0.16f, 1f);
			}
			return new Color(0.86f, 0.98f, 1f, 1f);
		}
		if (InRoundedBox(u - 0.25f, v, 0.07f, 0.085f, 0.03f))
		{
			return new Color(0.74f, 0.86f, 0.92f, 1f);
		}
		if (u >= 0.3f && u <= 0.43f && Mathf.Abs(v) <= 0.035f)
		{
			return new Color(0.95f, 0.99f, 1f, 1f);
		}
		if (InRoundedBox(u - 0.46f, v, 0.045f, 0.16f, 0.035f))
		{
			return new Color(1f, 0.6f, 0.16f, 1f);
		}
		return Color.clear;
	}

	private static Sprite BuildItemIcon()
	{
		int size = 128;
		Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
		texture.name = "StimulantIcon";
		texture.wrapMode = TextureWrapMode.Clamp;
		texture.filterMode = FilterMode.Bilinear;
		Color32[] pixels = new Color32[size * size];
		for (int y = 0; y < size; y++)
		{
			for (int x = 0; x < size; x++)
			{
				float sumR = 0f;
				float sumG = 0f;
				float sumB = 0f;
				float sumA = 0f;
				for (int sy = 0; sy < 2; sy++)
				{
					for (int sx = 0; sx < 2; sx++)
					{
						float px = ((float)x + 0.25f + (float)sx * 0.5f) / (float)size * 2f - 1f;
						float py = ((float)y + 0.25f + (float)sy * 0.5f) / (float)size * 2f - 1f;
						Color sample = SampleIcon(px, py);
						sumR += sample.r * sample.a;
						sumG += sample.g * sample.a;
						sumB += sample.b * sample.a;
						sumA += sample.a;
					}
				}
				Color32 pixel = new Color32(0, 0, 0, 0);
				if (sumA > 0f)
				{
					pixel.r = (byte)Mathf.Clamp(Mathf.RoundToInt(sumR / sumA * 255f), 0, 255);
					pixel.g = (byte)Mathf.Clamp(Mathf.RoundToInt(sumG / sumA * 255f), 0, 255);
					pixel.b = (byte)Mathf.Clamp(Mathf.RoundToInt(sumB / sumA * 255f), 0, 255);
					pixel.a = (byte)Mathf.Clamp(Mathf.RoundToInt(sumA * 0.25f * 255f), 0, 255);
				}
				pixels[y * size + x] = pixel;
			}
		}
		texture.SetPixels32(pixels);
		texture.Apply(false, false);
		return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
	}
}
