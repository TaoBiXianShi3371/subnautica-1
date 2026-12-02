using System;
using System.Diagnostics.CodeAnalysis;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using ModdedArmsHelper;
using ModdedArmsHelper.API;
using ModdedArmsHelper.API.Interfaces;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using NautilusExpander;
using SeamothArms.ArmHandlerRequesters;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SeamothArms.ArmPrefabs;

internal class SeamothDrillArmMK2Prefab : CraftableModdedArm
{
	public static TechType TechTypeID { get; private set; }

	/// <summary>Body tint for the MK2: a saturated purple so it reads clearly apart from the stock drill arm.</summary>
	private static readonly Color Tint = new Color(0.6f, 0.25f, 1f, 1f);

[SetsRequiredMembers]
	internal SeamothDrillArmMK2Prefab(SpawnableArmFragment fragment)
		: base("SeamothDrillArmMK2Module", "Seamoth drill arm MK2", "An upgraded Seamoth drill arm. 100% more damage for 50% less energy.", (ArmType)1, (ArmTemplate)1, TechType.SeamothFragment, fragment)
	{
		TechTypeID = Info.TechType;
	}

	protected override RegisterArmRequest RegisterArm()
	{
		return new RegisterArmRequest((CraftableModdedArm)(object)this, (IArmModdingRequest)(object)new SeamothDrillArmMK2ModdingRequest());
	}

	protected override RecipeData GetRecipe()
	{
		RecipeData val = new RecipeData();
		val.craftAmount = 1;
		val.Ingredients = new List<Ingredient>((IEnumerable<Ingredient>)(object)new Ingredient[6]
		{
			new Ingredient(SeamothDrillArmPrefab.TechTypeID, 2),
			new Ingredient(TechType.PowerCell, 2),
			new Ingredient(TechType.ComputerChip, 2),
			new Ingredient(TechType.TitaniumIngot, 2),
			new Ingredient(TechType.Silver, 2),
			new Ingredient(TechType.Magnetite, 2)
		});
		return val;
	}

	protected override Sprite GetItemSprite()
	{
		Sprite sprite = ImageUtils.LoadSpriteFromFile(Path.Combine(Main.modFolder, "Assets", "seamothdrillarm_mk2.png"));
		if (sprite != null)
		{
			return sprite;
		}

		SeamothArms.SeamothArms_Main.Log.LogWarning("MK2 icon PNG not found, falling back to the stock drill arm sprite.");
		return SpriteManager.Get(TechType.ExosuitDrillArmModule);
	}

	protected override EncyData GetEncyclopediaData()
	{
		return null;
	}

	protected override IEnumerator ModifyGameObjectAsync(IOut<bool> success)
	{
		TintModel(PrefabClone);
		success.Set(true);
		yield break;
	}

	/// <summary>Recolours every material on an arm model to the MK2 purple, including the arm the player mounts.</summary>
	public static void TintModel(GameObject arm)
	{
		if (arm == null)
		{
			return;
		}

		Renderer[] renderers = arm.GetComponentsInChildren<Renderer>(true);
		SeamothArms.SeamothArms_Main.Log.LogInfo($"MK2 TintModel: {renderers.Length} renderers on '{arm.name}'.");
		foreach (Renderer renderer in renderers)
		{
			Material[] shared = renderer.sharedMaterials;
			if (shared.Length > 0 && shared[0] != null)
			{
				SeamothArms.SeamothArms_Main.Log.LogInfo(
					$"MK2 TintModel: renderer '{renderer.name}', material '{shared[0].name}', shader '{shared[0].shader.name}', hasColor={shared[0].HasProperty("_Color")}");
			}

			Material[] tinted = new Material[shared.Length];
			for (int i = 0; i < shared.Length; i++)
			{
				if (shared[i] == null)
				{
					continue;
				}

				Material copy = new Material(shared[i]);
				ApplyTint(copy);
				tinted[i] = copy;
			}

			renderer.materials = tinted;
		}
	}

	/// <summary>
	/// Re-applies the purple tint to an already-mounted arm. Unlike <see cref="TintModel"/> this does not
	/// create new materials, so it is safe to call every frame without leaking.
	/// </summary>
	public static void ReapplyTint(Renderer[] renderers)
	{
		if (renderers == null)
		{
			return;
		}

		foreach (Renderer renderer in renderers)
		{
			if (renderer == null)
			{
				continue;
			}

			Material[] materials = renderer.materials;
			foreach (Material material in materials)
			{
				ApplyTint(material);
			}
		}
	}

	/// <summary>Recolours a drill arm material to the purple MK2 tint, keeping its original brightness.</summary>
	private static void ApplyTint(Material material)
	{
		if (material == null)
		{
			return;
		}

		if (material.HasProperty("_Color"))
		{
			Color baseColor = material.GetColor("_Color");
			float brightness = Mathf.Max(baseColor.r, Mathf.Max(baseColor.g, baseColor.b));
			if (brightness < 0.05f)
			{
				brightness = 1f;
			}

			material.SetColor("_Color", Tint * brightness);
		}

		if (material.HasProperty("_GlowColor"))
		{
			material.SetColor("_GlowColor", Tint);
			if (material.HasProperty("_GlowStrength"))
			{
				material.SetFloat("_GlowStrength", 1.5f);
			}
		}

		if (material.HasProperty("_EmissionColor"))
		{
			material.EnableKeyword("_EMISSION");
			material.SetColor("_EmissionColor", Tint * 0.5f);
		}

		if (material.HasProperty("_SpecColor"))
		{
			material.SetColor("_SpecColor", Tint);
		}
	}

	protected override void SetCustomLanguageText()
	{
		LanguageHandler.RegisterLocalization("German", new Dictionary<string, string>
		{
			{ "SeamothDrillArmMK2Module", "Seemotten-Bohrerarm MK2" },
			{ "Tooltip_SeamothDrillArmMK2Module", "Ein verbesserter Seemotten-Bohrerarm. 100 % mehr Schaden bei 50 % weniger Energie." }
		});
		LanguageHandler.RegisterLocalization("French", new Dictionary<string, string>
		{
			{ "SeamothDrillArmMK2Module", "Bras de forage MK2 pour Seamoth" },
			{ "Tooltip_SeamothDrillArmMK2Module", "Un bras de forage amélioré. 100 % de dégâts en plus pour 50 % d'énergie en moins." }
		});
		LanguageHandler.RegisterLocalization("Hungarian", new Dictionary<string, string>
		{
			{ "SeamothDrillArmMK2Module", "Csikóhal fúrókarja MK2" },
			{ "Tooltip_SeamothDrillArmMK2Module", "Továbbfejlesztett fúrókar. 100%-kal több sebzés, 50%-kal kevesebb energia." }
		});
	}

	/// <summary>
	/// Returns the sprite's position inside its texture. For packed SpriteAtlas sprites <see cref="Sprite.rect"/>
	/// still reports the original, pre-packing rectangle (which is why it can be 0,0), so the atlas-aware
	/// <see cref="Sprite.textureRect"/> must be used instead. Falls back to <see cref="Sprite.rect"/> for the
	/// tightly-packed sprites where textureRect throws.
	/// </summary>
	private static Rect GetTextureRect(Sprite sprite)
	{
		try
		{
			Rect rect = sprite.textureRect;
			if (rect.width > 0f && rect.height > 0f)
			{
				return rect;
			}
		}
		catch (Exception)
		{
		}

		return sprite.rect;
	}

	/// <summary>
	/// Returns a purple copy of the stock drill arm sprite with a small "MK2" label stamped into the
	/// lower-left corner. The game icon is blue/white, so a straight multiplicative tint cannot shift it
	/// far enough; the hue is replaced while the original brightness and alpha are kept. Item sprites come
	/// from a compressed SpriteAtlas whose texture may not be CPU-readable, so a RenderTexture blit is used
	/// as a fallback when GetPixels would throw. Falls back to the source sprite on failure.
	/// </summary>
	private static Sprite TintSprite(Sprite source, Color tint)
	{
		try
		{
			Rect rect = GetTextureRect(source);
			int x = Mathf.RoundToInt(rect.x);
			int y = Mathf.RoundToInt(rect.y);
			int w = Mathf.RoundToInt(rect.width);
			int h = Mathf.RoundToInt(rect.height);
			if (w <= 0 || h <= 0)
			{
				return source;
			}

			Texture2D readable = GetReadableCopy(source.texture);
			if (readable == null)
			{
				return source;
			}

			SeamothArms.SeamothArms_Main.Log.LogInfo(
				$"MK2 icon tint: isReadable={source.texture.isReadable}, atlas={source.texture.width}x{source.texture.height}, usedRect=({x},{y},{w}x{h}), sprite.rect={source.rect}, textureRect={source.textureRect}");

			Color[] pixels = readable.GetPixels(x, y, w, h);
			int opaque = 0;
			for (int i = 0; i < pixels.Length; i++)
			{
				if (pixels[i].a > 0.01f)
				{
					opaque++;
				}
			}
			SeamothArms.SeamothArms_Main.Log.LogInfo($"MK2 icon tint: opaque pixels = {opaque}/{pixels.Length}");

			for (int i = 0; i < pixels.Length; i++)
			{
				float brightness = Mathf.Max(pixels[i].r, Mathf.Max(pixels[i].g, pixels[i].b));
				pixels[i] = new Color(tint.r * brightness, tint.g * brightness, tint.b * brightness, pixels[i].a);
			}

			Texture2D dst = new Texture2D(w, h, TextureFormat.RGBA32, false);
			dst.SetPixels(pixels);
			StampBadge(dst, "MK2", tint);
			dst.Apply();

			if (!ReferenceEquals(readable, source.texture))
			{
				Object.Destroy(readable);
			}

			return Sprite.Create(dst, new Rect(0f, 0f, w, h), source.pivot, source.pixelsPerUnit);
		}
		catch (Exception ex)
		{
			SeamothArms.SeamothArms_Main.Log.LogWarning("Could not tint the MK2 drill arm sprite: " + ex.Message);
			return source;
		}
	}

	/// <summary>
	/// Returns a CPU-readable copy of the atlas texture. Readable textures are returned as-is; compressed
	/// atlas textures are blitted through a RenderTexture so their pixels can be read back. The blit comes
	/// back vertically flipped on Direct3D, so the copy is flipped upright before it is returned.
	/// </summary>
	private static Texture2D GetReadableCopy(Texture2D texture)
	{
		if (texture == null)
		{
			return null;
		}

		if (texture.isReadable)
		{
			return texture;
		}

		int w = texture.width;
		int h = texture.height;
		RenderTexture rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
		RenderTexture previous = RenderTexture.active;
		RenderTexture.active = rt;
		GL.Clear(true, true, Color.clear);
		Graphics.Blit(texture, rt);
		Texture2D readable = new Texture2D(w, h, TextureFormat.RGBA32, false);
		readable.ReadPixels(new Rect(0f, 0f, w, h), 0, 0);
		readable.Apply();
		RenderTexture.active = previous;
		RenderTexture.ReleaseTemporary(rt);

		// Graphics.Blit + ReadPixels is vertically flipped on Direct3D, so the sprite rect (which uses a
		// bottom-left origin) would otherwise sample the wrong region of the atlas. Flip the rows back.
		Color32[] srcPixels = readable.GetPixels32();
		Color32[] flipped = new Color32[srcPixels.Length];
		for (int row = 0; row < h; row++)
		{
			Array.Copy(srcPixels, row * w, flipped, (h - 1 - row) * w, w);
		}

		Object.Destroy(readable);
		Texture2D corrected = new Texture2D(w, h, TextureFormat.RGBA32, false);
		corrected.SetPixels32(flipped);
		corrected.Apply();
		return corrected;
	}

	/// <summary>
	/// Stamps a small "MK2" label onto a dark pill in the lower-left corner so the upgrade is unmistakable
	/// at a glance. Uses a hand-drawn 5x7 bitmap font so there is no runtime font dependency.
	/// </summary>
	private static void StampBadge(Texture2D tex, string text, Color tint)
	{
		int w = tex.width;
		int h = tex.height;
		int scale = Mathf.Max(1, Mathf.RoundToInt(h * 0.0225f));
		int margin = scale * 2;
		int glyphHeight = 7 * scale;
		int advance = 6 * scale;
		int textWidth = text.Length * advance - scale;
		int x0 = margin;
		int y0 = h - margin - glyphHeight;

		Color plate = new Color(0.06f, 0.09f, 0.13f, 0.88f);
		Color glyphColor = new Color(
			Mathf.Min(1f, tint.r * 1.15f),
			Mathf.Min(1f, tint.g * 1.5f),
			Mathf.Min(1f, tint.b * 1.05f),
			1f);

		for (int py = y0 - margin; py < y0 + glyphHeight + margin; py++)
		{
			for (int px = x0 - margin; px < x0 + textWidth + margin; px++)
			{
				if (px >= 0 && px < w && py >= 0 && py < h)
				{
					tex.SetPixel(px, py, plate);
				}
			}
		}

		int cursor = x0;
		for (int i = 0; i < text.Length; i++)
		{
			string[] glyph = GlyphFor(text[i]);
			if (glyph == null)
			{
				cursor += advance;
				continue;
			}

			for (int gy = 0; gy < 7; gy++)
			{
				for (int gx = 0; gx < 5; gx++)
				{
					if (glyph[gy][gx] != '1')
					{
						continue;
					}

					for (int dy = 0; dy < scale; dy++)
					{
						for (int dx = 0; dx < scale; dx++)
						{
							int px = cursor + gx * scale + dx;
							int py = y0 + gy * scale + dy;
							if (px >= 0 && px < w && py >= 0 && py < h)
							{
								tex.SetPixel(px, py, glyphColor);
							}
						}
					}
				}
			}

			cursor += advance;
		}
	}

	private static string[] GlyphFor(char c)
	{
		switch (c)
		{
			case 'M':
				return MkFont.M;
			case 'K':
				return MkFont.K;
			case '2':
				return MkFont.Two;
			default:
				return null;
		}
	}

	private static class MkFont
	{
		public static readonly string[] M = { "10001", "11011", "10101", "10001", "10001", "10001", "10001" };
		public static readonly string[] K = { "10001", "10010", "10100", "11000", "10100", "10010", "10001" };
		public static readonly string[] Two = { "01110", "10001", "00001", "00010", "00100", "01000", "11111" };
	}
}
