using System.IO;
using System.Reflection;
using BepInEx.Logging;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Utility;
using UnityEngine;
using Type = CraftTree.Type;
using Model = Nautilus.Assets.PrefabTemplates.FabricatorTemplate.Model;

namespace ShadowStalkerLeviathanMod;

public static class BioCrafterPrefab
{
	public const string ClassId = "BioCrafter";

	public const string DisplayName = "Bio Crafter";

	public const string Description = "A specialized black-and-yellow bio-industrial fabricator engineered to refine leviathan crystals and scales into advanced tools and deep-sea suits.";

	public const string ToolsTabId = "Tools";

	public const string SuitsTabId = "Suits";

	private static Texture2D cachedDiffuseTex;

	private static Texture2D cachedIllumTex;

	private static Texture2D cachedGlassIllumTex;

	public static PrefabInfo Info { get; private set; }

	public static TechType TechType
	{
		get
		{
			_ = Info;
			PrefabInfo info = Info;
			return (info).TechType;
		}
	}

	public static Type BioCrafterTree { get; private set; }

	public static void Register(string assetsFolder)
	{
		string text = Path.Combine(assetsFolder, "bio_crafter_icon.png");
		Sprite val = (File.Exists(text) ? ImageUtils.LoadSpriteFromFile(text, (TextureFormat)25) : SpriteManager.Get((TechType)1502));
		PrefabInfo val2 = PrefabInfo.WithTechType("BioCrafter", "Bio Crafter", "A specialized black-and-yellow bio-industrial fabricator engineered to refine leviathan crystals and scales into advanced tools and deep-sea suits.", "English", true, (Assembly)null);
		Info = (val2).WithIcon(val);
		CustomPrefab val3 = new CustomPrefab(Info);
		Type val4 = default(Type);
		GadgetExtensions.CreateFabricator((ICustomPrefab)(object)val3, out val4).AddTabNode("Tools", "Tools", SpriteManager.Get((TechType)505), "English", (string)null).AddTabNode("Suits", "Suits", SpriteManager.Get((TechType)522), "English", (string)null);
		BioCrafterTree = val4;
		string text2 = Path.Combine(assetsFolder, "bio_crafter_diffuse.png");
		string text3 = Path.Combine(assetsFolder, "bio_crafter_illum.png");
		string text4 = Path.Combine(assetsFolder, "bio_crafter_glass_illum.png");
		if ((Object)(object)cachedDiffuseTex == (Object)null && File.Exists(text2))
		{
			cachedDiffuseTex = OBJLoader.LoadTexture(text2);
		}
		if ((Object)(object)cachedIllumTex == (Object)null && File.Exists(text3))
		{
			cachedIllumTex = OBJLoader.LoadTexture(text3);
		}
		if ((Object)(object)cachedGlassIllumTex == (Object)null && File.Exists(text4))
		{
			cachedGlassIllumTex = OBJLoader.LoadTexture(text4);
		}
		FabricatorTemplate gameObject = new FabricatorTemplate(Info, val4)
		{
			FabricatorModel = (Model)1,
			ConstructableFlags = (ConstructableFlags)90,
			ModifyPrefab = ApplyBlackAndYellowVisuals
		};
		val3.SetGameObject((PrefabTemplate)(object)gameObject);
		GadgetExtensions.SetRecipe((ICustomPrefab)(object)val3, new RecipeData((Ingredient[])(object)new Ingredient[3]
		{
			new Ingredient((TechType)16, 2),
			new Ingredient((TechType)21, 1),
			new Ingredient((TechType)3501, 1)
		}));
		GadgetExtensions.SetPdaGroupCategory((ICustomPrefab)(object)val3, (TechGroup)12, (TechCategory)23);
		val3.Register();
	}

	private static void ApplyBlackAndYellowVisuals(GameObject prefab)
	{
		if ((Object)(object)prefab == (Object)null)
		{
			return;
		}
		Color val = default(Color);
		val = new Color(1f, 0.82f, 0.1f, 1f);
		Renderer[] componentsInChildren = prefab.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer val2 in componentsInChildren)
		{
			if ((Object)(object)val2 == (Object)null || val2 is ParticleSystemRenderer)
			{
				continue;
			}
			string text = (((Object)(object)((Component)val2).gameObject != (Object)null) ? ((Object)((Component)val2).gameObject).name.ToLowerInvariant() : "");
			if (text.Contains("beam") || text.Contains("spark"))
			{
				continue;
			}
			Material[] materials = val2.materials;
			bool flag = false;
			foreach (Material val3 in materials)
			{
				if ((Object)(object)val3 == (Object)null)
				{
					continue;
				}
				string text2 = ((Object)val3).name.ToLowerInvariant();
				if (text2.Contains("beam") || text2.Contains("ghost"))
				{
					continue;
				}
				if (text2.Contains("glass"))
				{
					if ((Object)(object)cachedGlassIllumTex != (Object)null)
					{
						if (val3.HasProperty("_Illum"))
						{
							val3.SetTexture("_Illum", (Texture)(object)cachedGlassIllumTex);
						}
						if (val3.HasProperty("_EmissionMap"))
						{
							val3.SetTexture("_EmissionMap", (Texture)(object)cachedGlassIllumTex);
						}
					}
					if (val3.HasProperty("_GlowColor"))
					{
						val3.SetColor("_GlowColor", val);
					}
					if (val3.HasProperty("_EmissionColor"))
					{
						val3.SetColor("_EmissionColor", val);
					}
					flag = true;
					continue;
				}
				if ((Object)(object)cachedDiffuseTex != (Object)null)
				{
					val3.mainTexture = (Texture)(object)cachedDiffuseTex;
					if (val3.HasProperty("_MainTex"))
					{
						val3.SetTexture("_MainTex", (Texture)(object)cachedDiffuseTex);
					}
				}
				if ((Object)(object)cachedIllumTex != (Object)null)
				{
					if (val3.HasProperty("_Illum"))
					{
						val3.SetTexture("_Illum", (Texture)(object)cachedIllumTex);
					}
					if (val3.HasProperty("_EmissionMap"))
					{
						val3.SetTexture("_EmissionMap", (Texture)(object)cachedIllumTex);
					}
					val3.EnableKeyword("MARMO_EMISSION");
					val3.EnableKeyword("_EMISSION");
				}
				val3.color = Color.white;
				if (val3.HasProperty("_Color"))
				{
					val3.SetColor("_Color", Color.white);
				}
				if (val3.HasProperty("_GlowColor"))
				{
					val3.SetColor("_GlowColor", val);
				}
				if (val3.HasProperty("_EmissionColor"))
				{
					val3.SetColor("_EmissionColor", val);
				}
				flag = true;
			}
			if (flag)
			{
				val2.materials = materials;
			}
		}
		Light[] componentsInChildren2 = prefab.GetComponentsInChildren<Light>(true);
		for (int k = 0; k < componentsInChildren2.Length; k++)
		{
			if ((Object)(object)componentsInChildren2[k] != (Object)null)
			{
				componentsInChildren2[k].color = val;
			}
		}
	}
}
