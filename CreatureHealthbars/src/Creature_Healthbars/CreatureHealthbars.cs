using System.Collections.Generic;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ungeziefi.Creature_Healthbars;

[HarmonyPatch]
public class CreatureHealthbars
{
	private const float WorldToUIScale = 10f;

	private const float BaseWidth = 4f;

	private static readonly Dictionary<string, GameObject> healthBars = new Dictionary<string, GameObject>();

	private static readonly Dictionary<string, float> timers = new Dictionary<string, float>();

	private static Sprite roundedSprite;

	private static int spriteWidth;

	private static int spriteHeight;

	private static float spriteRoundness = -1f;

	private static readonly List<string> expiredBars = new List<string>();

	private static readonly List<string> activeBars = new List<string>();

	private static readonly AccessTools.FieldRef<AttachAndSuck, float> TimeDetachedRef =
		AccessTools.FieldRefAccess<AttachAndSuck, float>("timeDetached");

	private static void ShowHealthBar(Creature creature, LiveMixin liveMixin, string id, float healthPercent)
	{
		Bounds bounds = GetCreatureBounds(creature.gameObject);
		GetBarDimensions(bounds, out float width, out float height);

		if (!healthBars.TryGetValue(id, out GameObject bar) || bar == null)
		{
			bar = CreateHealthBarObject(creature.gameObject, width, height);
			healthBars[id] = bar;
		}

		CanvasGroup canvasGroup = bar.GetComponent<CanvasGroup>();
		if (canvasGroup != null)
		{
			canvasGroup.alpha = 1f;
		}

		Transform backgroundTransform = bar.transform.Find("CHB_Background");
		if (backgroundTransform != null)
		{
			Image backgroundImage = backgroundTransform.GetComponent<Image>();
			if (backgroundImage != null)
			{
				backgroundImage.color = Main.Config.BackgroundColor;
			}

			Transform healthTransform = backgroundTransform.Find("CHB_Health");
			if (healthTransform != null)
			{
				RectTransform healthRect = healthTransform.GetComponent<RectTransform>();
				if (healthRect != null)
				{
					healthRect.sizeDelta = new Vector2(width * WorldToUIScale * Mathf.Clamp01(healthPercent), height * WorldToUIScale);
				}

				Image healthImage = healthTransform.GetComponent<Image>();
				if (healthImage != null)
				{
					healthImage.color = Main.Config.HealthColor;
				}
			}
		}

		List<string> parts = new List<string>();
		if (Main.Config.ShowName)
		{
			parts.Add(GetCreatureName(creature));
		}

		if (Main.Config.ShowHealthNumbers)
		{
			parts.Add($"{Mathf.RoundToInt(liveMixin.health)}/{Mathf.RoundToInt(liveMixin.maxHealth)}");
		}

		if (parts.Count > 0)
		{
			UpdateOrCreateTextElement(bar, "CHB_HealthText", string.Join(": ", parts), Mathf.Max(3f, height * 6f), Main.Config.TextColor);
		}
		else
		{
			// Hide the label when both the name and the numbers are turned off instead of leaving stale text.
			Transform existingText = bar.transform.Find("CHB_HealthText");
			if (existingText != null)
			{
				existingText.gameObject.SetActive(false);
			}
		}

		bar.transform.localPosition = CalculateHealthBarPosition(bounds);
	}

	private static GameObject CreateHealthBarObject(GameObject creatureObj, float barWidth, float barHeight)
	{
		GameObject bar = new GameObject("CHB_HealthBar");
		bar.transform.SetParent(creatureObj.transform, false);
		bar.AddComponent<FaceCamera>();
		bar.AddComponent<CanvasGroup>();
		Canvas canvas = bar.AddComponent<Canvas>();
		canvas.renderMode = RenderMode.WorldSpace;
		canvas.transform.localScale = Vector3.one * 0.01f;

		GameObject background = new GameObject("CHB_Background");
		background.transform.SetParent(bar.transform, false);
		RectTransform backgroundRect = background.AddComponent<RectTransform>();
		backgroundRect.sizeDelta = new Vector2(barWidth * WorldToUIScale, barHeight * WorldToUIScale);
		backgroundRect.anchoredPosition = Vector2.zero;
		Image backgroundImage = background.AddComponent<Image>();
		backgroundImage.sprite = roundedSprite;
		backgroundImage.type = Image.Type.Sliced;
		backgroundImage.color = Main.Config.BackgroundColor;
		background.AddComponent<Mask>().showMaskGraphic = true;

		GameObject health = new GameObject("CHB_Health");
		health.transform.SetParent(background.transform, false);
		RectTransform healthRect = health.AddComponent<RectTransform>();
		healthRect.anchorMin = Vector2.zero;
		healthRect.anchorMax = Vector2.up;
		healthRect.pivot = new Vector2(0f, 0.5f);
		healthRect.anchoredPosition = Vector2.zero;
		Image healthImage = health.AddComponent<Image>();
		healthImage.sprite = roundedSprite;
		healthImage.type = Image.Type.Sliced;
		healthImage.color = Main.Config.HealthColor;

		return bar;
	}

	[HarmonyPatch(typeof(LiveMixin), "TakeDamage")]
	[HarmonyPrefix]
	public static void LiveMixin_TakeDamage_Prefix(LiveMixin __instance, out bool __state)
	{
		__state = __instance.health > 0f;
	}

	[HarmonyPatch(typeof(LiveMixin), "TakeDamage")]
	[HarmonyPostfix]
	public static void LiveMixin_TakeDamage_Postfix(LiveMixin __instance, float originalDamage, GameObject dealer, bool __state)
	{
		if (!Main.Config.EnableFeature || originalDamage <= 0f || !__state)
		{
			return;
		}

		if (!__instance.TryGetComponent(out Creature creature))
		{
			return;
		}

		if (__instance.TryGetComponent(out AttachAndSuck attachAndSuck) &&
			(attachAndSuck.attached || TimeDetachedRef(attachAndSuck) + 4f < Time.time))
		{
			return;
		}

		if (Main.Config.OnlyShowForPlayerDamage && dealer != null)
		{
			return;
		}

		bool isPredator = creature.GetComponent<AggressiveWhenSeeTarget>() != null;
		if ((Main.Config.CreatureFilter == CreatureFilterOption.OnlyPredators && !isPredator) ||
			(Main.Config.CreatureFilter == CreatureFilterOption.OnlyNonPredators && isPredator))
		{
			return;
		}

		string creatureId = GetCreatureId(creature.gameObject);
		if (string.IsNullOrEmpty(creatureId))
		{
			return;
		}

		EnsureSprite();
		timers[creatureId] = Main.Config.DisplayDuration;
		ShowHealthBar(creature, __instance, creatureId, __instance.GetHealthFraction());
	}

	[HarmonyPatch(typeof(Player), "Update")]
	[HarmonyPostfix]
	public static void Player_Update()
	{
		if (!Main.Config.EnableFeature || timers.Count == 0)
		{
			return;
		}

		expiredBars.Clear();
		activeBars.Clear();
		activeBars.AddRange(timers.Keys);
		for (int i = 0; i < activeBars.Count; i++)
		{
			string id = activeBars[i];
			float remaining = timers[id] - Time.deltaTime;
			timers[id] = remaining;
			if (remaining <= 0f)
			{
				expiredBars.Add(id);
			}
			else if (remaining < 1f && healthBars.TryGetValue(id, out GameObject bar) && bar != null)
			{
				CanvasGroup canvasGroup = bar.GetComponent<CanvasGroup>();
				if (canvasGroup != null)
				{
					canvasGroup.alpha = remaining;
				}
			}
		}

		for (int i = 0; i < expiredBars.Count; i++)
		{
			string id = expiredBars[i];
			if (healthBars.TryGetValue(id, out GameObject bar) && bar != null)
			{
				Object.Destroy(bar);
			}

			timers.Remove(id);
			healthBars.Remove(id);
		}
	}

	private static Bounds GetCreatureBounds(GameObject creature)
	{
		if (creature.TryGetComponent(out Collider collider))
		{
			Bounds bounds = collider.bounds;
			bounds.center = creature.transform.InverseTransformPoint(bounds.center);
			return bounds;
		}

		Main.Logger?.LogDebug("Creature '" + creature.name + "' (ID: " + GetCreatureId(creature) + ") has no collider! Using fallback bounds.");
		return new Bounds(Vector3.zero, Vector3.one);
	}

	private static string GetCreatureId(GameObject creature)
	{
		UniqueIdentifier uniqueIdentifier = creature.GetComponent<UniqueIdentifier>();
		if (uniqueIdentifier == null)
		{
			return creature.GetInstanceID().ToString();
		}

		string id = uniqueIdentifier.Id;
		return string.IsNullOrEmpty(id) ? creature.GetInstanceID().ToString() : id;
	}

	private static string GetCreatureName(Creature creature)
	{
		TechType techType = CraftData.GetTechType(creature.gameObject);
		if ((int)techType == 0)
		{
			return Localization.Translate("Unknown");
		}

		string key = TechTypeExtensions.AsString(techType, false);
		return Language.main != null ? Language.main.Get(key) : key;
	}

	private static Vector3 CalculateHealthBarPosition(Bounds creatureBounds)
	{
		float height = creatureBounds.size.y;
		return new Vector3(0f, height + height * Main.Config.HeightPadding, 0f);
	}

	private static void GetBarDimensions(Bounds creatureBounds, out float width, out float height)
	{
		float size = Mathf.Max(Main.Config.MinimumSize,
			(creatureBounds.size.y + creatureBounds.size.x + creatureBounds.size.z) * Main.Config.SizeMultiplier);
		width = BaseWidth * size;
		height = width / Mathf.Max(0.01f, Main.Config.BarRatio);
	}

	private static void UpdateOrCreateTextElement(GameObject parent, string name, string text, float fontSize, Color color)
	{
		Transform existing = parent.transform.Find(name);
		TextMeshProUGUI label = existing != null ? existing.GetComponent<TextMeshProUGUI>() : null;
		if (label != null)
		{
			label.gameObject.SetActive(true);
			label.text = text;
			label.fontSize = fontSize;
			label.color = color;
			return;
		}

		GameObject textObject = new GameObject(name);
		textObject.transform.SetParent(parent.transform, false);
		textObject.transform.localPosition = Vector3.zero;
		TextMeshProUGUI component = textObject.AddComponent<TextMeshProUGUI>();
		component.alignment = TextAlignmentOptions.Center;
		component.enableWordWrapping = false;
		component.fontSize = fontSize;
		component.color = color;
		component.text = text;
	}

	private static void EnsureSprite()
	{
		if (roundedSprite != null &&
			spriteWidth == Main.Config.SpriteWidth &&
			spriteHeight == Main.Config.SpriteHeight &&
			Mathf.Approximately(spriteRoundness, Main.Config.CornerRoundness))
		{
			return;
		}

		Sprite oldSprite = roundedSprite;
		CreateSprite();
		if (oldSprite != null)
		{
			// Existing bars keep rendering with the regenerated sprite, then the old one can be released.
			foreach (GameObject bar in healthBars.Values)
			{
				if (bar == null)
				{
					continue;
				}

				Transform background = bar.transform.Find("CHB_Background");
				if (background == null)
				{
					continue;
				}

				Image backgroundImage = background.GetComponent<Image>();
				if (backgroundImage != null)
				{
					backgroundImage.sprite = roundedSprite;
				}

				Transform health = background.Find("CHB_Health");
				if (health != null)
				{
					Image healthImage = health.GetComponent<Image>();
					if (healthImage != null)
					{
						healthImage.sprite = roundedSprite;
					}
				}
			}

			Object.Destroy(oldSprite.texture);
			Object.Destroy(oldSprite);
		}
	}

	private static void CreateSprite()
	{
		int width = Mathf.Max(1, Main.Config.SpriteWidth);
		int height = Mathf.Max(1, Main.Config.SpriteHeight);
		Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, true);
		Color[] pixels = new Color[width * height];
		float roundness = Main.Config.CornerRoundness;
		float radius = Mathf.Clamp(Mathf.Min(height, width) * roundness, 0f, Mathf.Min(height, width) / 2f);
		for (int y = 0; y < height; y++)
		{
			for (int x = 0; x < width; x++)
			{
				float dx = Mathf.Max(new float[3]
				{
					radius - x,
					0f,
					x - ((width - 1) - radius)
				});
				float dy = Mathf.Max(new float[3]
				{
					radius - y,
					0f,
					y - ((height - 1) - radius)
				});
				float distance = Mathf.Sqrt(dx * dx + dy * dy);
				if (distance <= radius)
				{
					float alpha = Mathf.Clamp01(radius - distance + 0.5f);
					pixels[y * width + x] = new Color(1f, 1f, 1f, alpha);
				}
				else
				{
					pixels[y * width + x] = Color.clear;
				}
			}
		}

		texture.SetPixels(pixels);
		texture.Apply();
		texture.wrapMode = TextureWrapMode.Clamp;
		roundedSprite = Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f);
		spriteWidth = width;
		spriteHeight = height;
		spriteRoundness = roundness;
	}
}
