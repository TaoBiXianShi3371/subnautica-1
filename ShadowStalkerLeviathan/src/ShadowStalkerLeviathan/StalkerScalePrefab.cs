using System.IO;
using System.Reflection;
using BepInEx.Logging;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Utility;
using UnityEngine;

namespace ShadowStalkerLeviathanMod;

public static class StalkerScalePrefab
{
	public const string ClassId = "StalkerScale";

	public const string DisplayName = "Stalker Scale";

	public const string Description = "A dense, obsidian-hard volcanic armor scale recovered from Lifepod 18. Its layered thermal-resistant plating shows immense structural resilience and can be forged in the Bio Crafter to upgrade a Reinforced Dive Suit into the Scaled Dive Suit.";

	private static Material cachedScaleMat;

	private static Texture2D cachedScaleTex;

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

	public static void Register(string assetsFolder)
	{
		string text = Path.Combine(assetsFolder, "stalker_scale_icon.png");
		Sprite val = (File.Exists(text) ? ImageUtils.LoadSpriteFromFile(text, (TextureFormat)25) : SpriteManager.Get((TechType)36));
		if ((Object)(object)cachedScaleTex == (Object)null)
		{
			string text2 = Path.Combine(assetsFolder, "shadow_stalker_diffuse.png");
			if (File.Exists(text2))
			{
				cachedScaleTex = OBJLoader.LoadTexture(text2);
			}
		}
		PrefabInfo val2 = PrefabInfo.WithTechType("StalkerScale", "Stalker Scale", "A dense, obsidian-hard volcanic armor scale recovered from Lifepod 18. Its layered thermal-resistant plating shows immense structural resilience and can be forged in the Bio Crafter to upgrade a Reinforced Dive Suit into the Scaled Dive Suit.", "English", true, (Assembly)null);
		val2 = (val2).WithIcon(val);
		Info = (val2).WithSizeInInventory(new Vector2int(1, 1));
		CustomPrefab val3 = new CustomPrefab(Info);
		CloneTemplate gameObject = new CloneTemplate(Info, (TechType)36)
		{
			ModifyPrefab = ApplyScaleVisuals
		};
		val3.SetGameObject((PrefabTemplate)(object)gameObject);
		val3.Register();
	}

	private static Material GetOrCreateScaleMaterial(Material baseMat)
	{
		if ((Object)(object)cachedScaleMat != (Object)null)
		{
			return cachedScaleMat;
		}
		Material val = ((!((Object)(object)baseMat != (Object)null)) ? new Material(Shader.Find("MarmosetUBER") ?? Shader.Find("Standard") ?? Shader.Find("Diffuse")) : new Material(baseMat));
		((Object)val).name = "StalkerScale_ObsidianMat";
		Color val2 = default(Color);
		val2 = new Color(0.14f, 0.14f, 0.16f, 1f);
		val.color = val2;
		if (val.HasProperty("_Color"))
		{
			val.SetColor("_Color", val2);
		}
		if ((Object)(object)cachedScaleTex != (Object)null)
		{
			val.mainTexture = (Texture)(object)cachedScaleTex;
			if (val.HasProperty("_MainTex"))
			{
				val.SetTexture("_MainTex", (Texture)(object)cachedScaleTex);
			}
		}
		val.EnableKeyword("MARMO_EMISSION");
		val.EnableKeyword("_EMISSION");
		Color val3 = default(Color);
		val3 = new Color(0.85f, 0.34f, 0.06f, 1f);
		if (val.HasProperty("_GlowColor"))
		{
			val.SetColor("_GlowColor", val3);
		}
		if (val.HasProperty("_EmissionColor"))
		{
			val.SetColor("_EmissionColor", val3 * 0.45f);
		}
		if (val.HasProperty("_GlowStrength"))
		{
			val.SetFloat("_GlowStrength", 0.42f);
		}
		if (val.HasProperty("_GlowStrengthNight"))
		{
			val.SetFloat("_GlowStrengthNight", 0.65f);
		}
		if (val.HasProperty("_SpecInt"))
		{
			val.SetFloat("_SpecInt", 1.15f);
		}
		if (val.HasProperty("_Shininess"))
		{
			val.SetFloat("_Shininess", 7.2f);
		}
		if (val.HasProperty("_SpecColor"))
		{
			val.SetColor("_SpecColor", new Color(1f, 0.52f, 0.22f, 1f));
		}
		cachedScaleMat = val;
		return cachedScaleMat;
	}

	private static void ApplyScaleVisuals(GameObject prefab)
	{
		if ((Object)(object)prefab == (Object)null)
		{
			return;
		}
		Renderer[] componentsInChildren = prefab.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer val in componentsInChildren)
		{
			if (!((Object)(object)val == (Object)null))
			{
				val.sharedMaterial = GetOrCreateScaleMaterial(val.sharedMaterial);
				if ((Object)(object)((Component)val).transform != (Object)(object)prefab.transform)
				{
					((Component)val).transform.localScale = new Vector3(1.85f, 0.42f, 2.35f);
				}
			}
		}
		SphereCollider componentInChildren = prefab.GetComponentInChildren<SphereCollider>(true);
		if ((Object)(object)componentInChildren != (Object)null)
		{
			componentInChildren.radius = Mathf.Max(componentInChildren.radius, 0.28f);
		}
		if ((Object)(object)prefab.transform.Find("ScaleEmberGlint") == (Object)null)
		{
			GameObject val2 = new GameObject("ScaleEmberGlint");
			val2.transform.SetParent(prefab.transform, false);
			val2.transform.localPosition = new Vector3(0f, 0.14f, 0f);
			Light obj = val2.AddComponent<Light>();
			obj.type = (LightType)2;
			obj.color = new Color(1f, 0.48f, 0.12f);
			obj.intensity = 0.85f;
			obj.range = 1.6f;
			obj.shadows = (LightShadows)0;
		}
	}
}
