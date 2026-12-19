using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace AlterraBinoculars;

public class BinocularsHudOverlay : MonoBehaviour
{
	private static BinocularsHudOverlay _instance;

	private static readonly string[] Cardinals = new string[8] { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };

	private Canvas _canvas;

	private GameObject _root;

	private RawImage _vignetteMask;

	private Image _lowLightTint;

	private Image _nightVisionTint;

	private Text _zoomText;

	private Text _rangeText;

	private Text _targetText;

	private Text _statusText;

	private Text _depthText;

	private Text _compassText;

	private Text _nvgBadgeText;

	private Text _controlsHintText;

	private Image[] _zoomPips;

	private bool _nightVisionOn;

	private static readonly Color AlterraCyan = new Color(0.18f, 0.88f, 1f, 0.92f);

	private static readonly Color AlterraOrange = new Color(0.98f, 0.65f, 0.12f, 0.95f);

	private static readonly Color AlterraHostile = new Color(1f, 0.3f, 0.22f, 0.98f);

	private static readonly Color AlterraScanned = new Color(0.32f, 0.95f, 0.68f, 0.92f);

	private static readonly Color AlterraNvgGreen = new Color(0.38f, 1f, 0.56f, 0.96f);

	private static readonly Color LowLightTintColor = new Color(0.1f, 0.34f, 0.42f, 0.14f);

	private static readonly Color NightVisionTintColor = new Color(0.06f, 0.44f, 0.18f, 0.2f);

	public static BinocularsHudOverlay GetOrCreate()
	{
		if (_instance != null)
		{
			return _instance;
		}
		GameObject hudObject = new GameObject("AlterraBinoculars_HUD");
		Object.DontDestroyOnLoad(hudObject);
		_instance = hudObject.AddComponent<BinocularsHudOverlay>();
		_instance.BuildUi();
		_instance.SetVisible(visible: false);
		return _instance;
	}

	public void SetNightVision(bool enabled)
	{
		_nightVisionOn = enabled;
		ApplyTintVisibility();
		if (_nvgBadgeText != null)
		{
			_nvgBadgeText.text = Localization.Translate(enabled ? "NVG  ACTIVE" : "NVG  OFF");
			_nvgBadgeText.color = enabled ? AlterraNvgGreen : new Color(0.6f, 0.85f, 0.95f, 0.55f);
		}
	}

	public void RefreshConfigVisuals()
	{
		ApplyTintVisibility();
		if (_controlsHintText != null)
		{
			string cycleKey = FormatKeyLabel((Plugin.ModConfig == null) ? KeyCode.Mouse0 : Plugin.ModConfig.ZoomCycleKey.Value);
			string activationKey = FormatKeyLabel((Plugin.ModConfig == null) ? KeyCode.Mouse1 : Plugin.ModConfig.ZoomActivationKey.Value);
			string nightVisionKey = FormatKeyLabel((Plugin.ModConfig == null) ? KeyCode.Z : Plugin.ModConfig.NightVisionKey.Value);
			_controlsHintText.text = "[SCROLL / " + cycleKey + "] " + Localization.Translate("ZOOM") + "   |   [" + nightVisionKey + "] " + Localization.Translate("NIGHT VISION") + "   |   [" + activationKey + "] " + Localization.Translate("EXIT");
		}
	}

	private void ApplyTintVisibility()
	{
		if (_nightVisionTint != null)
		{
			_nightVisionTint.enabled = _nightVisionOn;
		}
		if (_lowLightTint != null)
		{
			bool showTint = Plugin.ModConfig == null || Plugin.ModConfig.LowLightContrastTint.Value;
			_lowLightTint.enabled = showTint && !_nightVisionOn;
		}
	}

	public void SetVisible(bool visible)
	{
		if (_root != null)
		{
			_root.SetActive(visible);
		}
		if (visible)
		{
			RefreshConfigVisuals();
		}
	}

	public void UpdateNavigation(bool show, int depthMeters, float headingDegrees)
	{
		if (_depthText != null)
		{
			_depthText.enabled = show;
			if (show)
			{
				_depthText.text = Localization.Translate("DEPTH") + "  " + depthMeters + "m";
			}
		}
		if (_compassText != null)
		{
			_compassText.enabled = show;
			if (show)
			{
				float normalized = (headingDegrees % 360f + 360f) % 360f;
				int cardinalIndex = Mathf.RoundToInt(normalized / 45f) % 8;
				_compassText.text = Localization.Translate("HDG") + "  " + Mathf.RoundToInt(normalized).ToString("000") + "° " + Localization.Translate(Cardinals[cardinalIndex]);
			}
		}
	}

	public void UpdateReadout(float zoomMultiplier, int zoomIndex, int totalLevels, float distanceMeters, string targetName, string statusTag, bool isHostile, bool isUnscanned)
	{
		if (_zoomText != null)
		{
			_zoomText.text = Localization.Translate("OPTICAL ZOOM") + "  " + zoomMultiplier.ToString("0") + "x";
		}
		if (_rangeText != null)
		{
			string rangeLabel = Localization.Translate("RANGE");
			_rangeText.text = (distanceMeters >= 0f) ? (rangeLabel + "  " + Mathf.RoundToInt(distanceMeters) + "m") : (rangeLabel + "  ---");
			_rangeText.color = isHostile ? AlterraHostile : AlterraOrange;
		}
		if (_targetText != null)
		{
			_targetText.text = (!string.IsNullOrEmpty(targetName)) ? ("[ " + targetName + " ]") : string.Empty;
			_targetText.color = isHostile ? AlterraHostile : AlterraCyan;
		}
		if (_statusText != null)
		{
			_statusText.text = (!string.IsNullOrEmpty(statusTag)) ? statusTag : string.Empty;
			if (isHostile)
			{
				_statusText.color = AlterraHostile;
			}
			else if (isUnscanned)
			{
				_statusText.color = AlterraOrange;
			}
			else
			{
				_statusText.color = AlterraScanned;
			}
		}
		if (_zoomPips != null)
		{
			for (int i = 0; i < _zoomPips.Length; i++)
			{
				_zoomPips[i].color = (i <= zoomIndex) ? AlterraOrange : new Color(0.18f, 0.88f, 1f, 0.28f);
			}
		}
	}

	private void BuildUi()
	{
		_canvas = gameObject.AddComponent<Canvas>();
		_canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		_canvas.sortingOrder = 50;
		CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(1920f, 1080f);
		scaler.matchWidthOrHeight = 0.5f;
		_root = new GameObject("BinocularsOverlayRoot");
		_root.transform.SetParent(transform, false);
		StretchFull(_root.AddComponent<RectTransform>());
		GameObject lowLightObject = new GameObject("LowLightTint");
		lowLightObject.transform.SetParent(_root.transform, false);
		_lowLightTint = lowLightObject.AddComponent<Image>();
		_lowLightTint.color = LowLightTintColor;
		_lowLightTint.raycastTarget = false;
		StretchFull(_lowLightTint.rectTransform);
		GameObject nightVisionObject = new GameObject("NightVisionTint");
		nightVisionObject.transform.SetParent(_root.transform, false);
		_nightVisionTint = nightVisionObject.AddComponent<Image>();
		_nightVisionTint.color = NightVisionTintColor;
		_nightVisionTint.raycastTarget = false;
		_nightVisionTint.enabled = false;
		StretchFull(_nightVisionTint.rectTransform);
		GameObject vignetteObject = new GameObject("TwinLensMask");
		vignetteObject.transform.SetParent(_root.transform, false);
		_vignetteMask = vignetteObject.AddComponent<RawImage>();
		_vignetteMask.texture = GenerateBinocularMaskTexture(512, 288);
		_vignetteMask.color = Color.white;
		_vignetteMask.raycastTarget = false;
		StretchFull(_vignetteMask.rectTransform);
		BuildReticle(_root.transform);
		Font font = Resources.GetBuiltinResource<Font>("Arial.ttf");
		CreateLabel(_root.transform, "HeaderLabel", Localization.Translate("ALTERRA OPTICS // MK-II RECON"), font, 18, AlterraCyan, TextAnchor.MiddleCenter, new Vector2(0f, 360f), new Vector2(500f, 32f));
		_nvgBadgeText = CreateLabel(_root.transform, "NvgBadge", Localization.Translate("NVG  OFF"), font, 16, new Color(0.6f, 0.85f, 0.95f, 0.55f), TextAnchor.MiddleCenter, new Vector2(0f, 332f), new Vector2(220f, 26f));
		_depthText = CreateLabel(_root.transform, "DepthLabel", Localization.Translate("DEPTH") + "  0m", font, 20, AlterraCyan, TextAnchor.MiddleRight, new Vector2(-340f, 240f), new Vector2(260f, 32f));
		_compassText = CreateLabel(_root.transform, "CompassLabel", Localization.Translate("HDG") + "  000° N", font, 20, AlterraCyan, TextAnchor.MiddleLeft, new Vector2(340f, 240f), new Vector2(260f, 32f));
		_zoomText = CreateLabel(_root.transform, "ZoomLabel", Localization.Translate("OPTICAL ZOOM") + "  2x", font, 24, AlterraCyan, TextAnchor.MiddleRight, new Vector2(-340f, -240f), new Vector2(300f, 36f));
		_zoomPips = new Image[3];
		for (int i = 0; i < 3; i++)
		{
			_zoomPips[i] = CreateBar(_root.transform, "ZoomPip_" + i, new Vector2(-280f + i * 44f, -275f), new Vector2(36f, 8f), AlterraCyan);
		}
		_rangeText = CreateLabel(_root.transform, "RangeLabel", Localization.Translate("RANGE") + "  ---", font, 24, AlterraOrange, TextAnchor.MiddleLeft, new Vector2(340f, -240f), new Vector2(300f, 36f));
		_targetText = CreateLabel(_root.transform, "TargetLabel", string.Empty, font, 19, AlterraCyan, TextAnchor.MiddleCenter, new Vector2(0f, -110f), new Vector2(520f, 30f));
		_statusText = CreateLabel(_root.transform, "StatusLabel", string.Empty, font, 16, AlterraScanned, TextAnchor.MiddleCenter, new Vector2(0f, -138f), new Vector2(460f, 26f));
		_controlsHintText = CreateLabel(_root.transform, "ControlsHint", string.Empty, font, 16, new Color(0.75f, 0.94f, 1f, 0.72f), TextAnchor.MiddleCenter, new Vector2(0f, -380f), new Vector2(820f, 28f));
		RefreshConfigVisuals();
	}

	private void BuildReticle(Transform parent)
	{
		CreateBar(parent, "CenterDot", Vector2.zero, new Vector2(4f, 4f), AlterraOrange);
		CreateBar(parent, "CrossLeft", new Vector2(-58f, 0f), new Vector2(76f, 2f), AlterraCyan);
		CreateBar(parent, "CrossRight", new Vector2(58f, 0f), new Vector2(76f, 2f), AlterraCyan);
		CreateBar(parent, "CrossTop", new Vector2(0f, 48f), new Vector2(2f, 56f), AlterraCyan);
		CreateBar(parent, "CrossBottom", new Vector2(0f, -48f), new Vector2(2f, 56f), AlterraCyan);
		for (int i = -3; i <= 3; i++)
		{
			if (i != 0)
			{
				float x = i * 45f;
				float height = ((i % 2 == 0) ? 14f : 8f);
				CreateBar(parent, "TickH_" + i, new Vector2(x, 0f), new Vector2(2f, height), new Color(0.18f, 0.88f, 1f, 0.75f));
			}
		}
		float bracketX = 240f;
		float bracketY = 140f;
		CreateBracket(parent, "BracketTL", new Vector2(0f - bracketX, bracketY), 1f, -1f);
		CreateBracket(parent, "BracketTR", new Vector2(bracketX, bracketY), -1f, -1f);
		CreateBracket(parent, "BracketBL", new Vector2(0f - bracketX, 0f - bracketY), 1f, 1f);
		CreateBracket(parent, "BracketBR", new Vector2(bracketX, 0f - bracketY), -1f, 1f);
	}

	private void CreateBracket(Transform parent, string name, Vector2 corner, float dx, float dy)
	{
		CreateBar(parent, name + "_H", new Vector2(corner.x + dx * 14f, corner.y), new Vector2(28f, 3f), AlterraCyan);
		CreateBar(parent, name + "_V", new Vector2(corner.x, corner.y + dy * 14f), new Vector2(3f, 28f), AlterraCyan);
	}

	private static Image CreateBar(Transform parent, string name, Vector2 anchoredPos, Vector2 size, Color color)
	{
		GameObject barObject = new GameObject(name);
		barObject.transform.SetParent(parent, false);
		Image image = barObject.AddComponent<Image>();
		image.color = color;
		image.raycastTarget = false;
		RectTransform rect = image.rectTransform;
		rect.anchorMin = new Vector2(0.5f, 0.5f);
		rect.anchorMax = new Vector2(0.5f, 0.5f);
		rect.pivot = new Vector2(0.5f, 0.5f);
		rect.anchoredPosition = anchoredPos;
		rect.sizeDelta = size;
		return image;
	}

	private static Text CreateLabel(Transform parent, string name, string text, Font font, int fontSize, Color color, TextAnchor align, Vector2 anchoredPos, Vector2 size)
	{
		GameObject labelObject = new GameObject(name);
		labelObject.transform.SetParent(parent, false);
		Text label = labelObject.AddComponent<Text>();
		label.text = text;
		label.font = font;
		label.fontSize = fontSize;
		label.color = color;
		label.alignment = align;
		label.raycastTarget = false;
		Shadow shadow = labelObject.AddComponent<Shadow>();
		shadow.effectColor = new Color(0f, 0f, 0f, 0.75f);
		shadow.effectDistance = new Vector2(1.5f, -1.5f);
		RectTransform rect = label.rectTransform;
		rect.anchorMin = new Vector2(0.5f, 0.5f);
		rect.anchorMax = new Vector2(0.5f, 0.5f);
		rect.pivot = new Vector2(0.5f, 0.5f);
		rect.anchoredPosition = anchoredPos;
		rect.sizeDelta = size;
		return label;
	}

	private static string FormatKeyLabel(KeyCode key)
	{
		if (key == KeyCode.Mouse0)
		{
			return "LMB";
		}
		if (key == KeyCode.Mouse1)
		{
			return "RMB";
		}
		if (key == KeyCode.Mouse2)
		{
			return "MMB";
		}
		return key.ToString().ToUpperInvariant();
	}

	private static void StretchFull(RectTransform rect)
	{
		rect.anchorMin = Vector2.zero;
		rect.anchorMax = Vector2.one;
		rect.offsetMin = Vector2.zero;
		rect.offsetMax = Vector2.zero;
	}

	private static Texture2D GenerateBinocularMaskTexture(int width, int height)
	{
		Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
		{
			wrapMode = TextureWrapMode.Clamp,
			filterMode = FilterMode.Bilinear
		};
		Color32[] pixels = new Color32[width * height];
		float aspect = (float)width / (float)height;
		float leftCenter = -0.34f;
		float rightCenter = 0.34f;
		float outerRadius = 0.78f;
		float feather = 0.08f;
		for (int y = 0; y < height; y++)
		{
			float ny = (float)y / (float)(height - 1) * 2f - 1f;
			for (int x = 0; x < width; x++)
			{
				float nx = ((float)x / (float)(width - 1) * 2f - 1f) * aspect;
				float distLeft = Mathf.Sqrt((nx - leftCenter) * (nx - leftCenter) + ny * ny);
				float distRight = Mathf.Sqrt((nx - rightCenter) * (nx - rightCenter) + ny * ny);
				float dist = Mathf.Min(distLeft, distRight);
				float alpha;
				if (dist <= outerRadius - feather)
				{
					alpha = 0f;
				}
				else if (dist >= outerRadius)
				{
					alpha = 0.96f;
				}
				else
				{
					float t = (dist - (outerRadius - feather)) / feather;
					alpha = Mathf.SmoothStep(0f, 0.96f, t);
				}
				byte a = (byte)Mathf.RoundToInt(alpha * 255f);
				pixels[y * width + x] = new Color32((byte)4, (byte)10, (byte)16, a);
			}
		}
		texture.SetPixels32(pixels);
		texture.Apply(false, true);
		return texture;
	}
}
