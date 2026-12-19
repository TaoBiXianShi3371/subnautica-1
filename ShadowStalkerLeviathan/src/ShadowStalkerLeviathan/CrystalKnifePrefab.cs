using System.IO;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Utility;
using UnityEngine;

namespace ShadowStalkerLeviathanMod;

public static class CrystalKnifePrefab
{
	public const string ClassId = "CrystalKnife";

	public const string DisplayName = "Crystal Knife";

	public const string Description = "A survival blade forged from a Survival Knife and a glowing Shadow Stalker crystal. Deals 50 strike damage and sears any creature with a 5-second molten yellow burn wound inflicting 100 passive burn damage (30s cooldown per creature).";

	public const float DirectStrikeDamage = 50f;

	public const float BurnWoundDuration = 5f;

	public const float BurnTotalPassiveDamage = 100f;

	public const float BurnPassiveCooldown = 30f;

	private static Mesh cachedKnifeMesh;

	private static Texture2D cachedDiffuseTex;

	private static Texture2D cachedIllumTex;

	private static Material cachedMaterial;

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

	public static Texture2D BurnWoundTex { get; private set; }

	public static void Register(string assetsFolder)
	{
		string text = Path.Combine(assetsFolder, "crystal_knife_icon.png");
		Sprite val = (File.Exists(text) ? ImageUtils.LoadSpriteFromFile(text, (TextureFormat)25) : SpriteManager.Get((TechType)505));
		PrefabInfo val2 = PrefabInfo.WithTechType("CrystalKnife", "Crystal Knife", "A survival blade forged from a Survival Knife and a glowing Shadow Stalker crystal. Deals 50 strike damage and sears any creature with a 5-second molten yellow burn wound inflicting 100 passive burn damage (30s cooldown per creature).", "English", true, (Assembly)null);
		val2 = (val2).WithIcon(val);
		Info = (val2).WithSizeInInventory(new Vector2int(1, 1));
		CustomPrefab val3 = new CustomPrefab(Info);
		if ((Object)(object)cachedKnifeMesh == (Object)null)
		{
			string text2 = Path.Combine(assetsFolder, "crystal_knife.obj");
			if (File.Exists(text2))
			{
				cachedKnifeMesh = OBJLoader.LoadOBJ(text2);
			}
		}
		string text3 = Path.Combine(assetsFolder, "crystal_knife_diffuse.png");
		string text4 = Path.Combine(assetsFolder, "crystal_knife_illum.png");
		string text5 = Path.Combine(assetsFolder, "crystal_burn_wound.png");
		if ((Object)(object)cachedDiffuseTex == (Object)null && File.Exists(text3))
		{
			cachedDiffuseTex = OBJLoader.LoadTexture(text3);
		}
		if ((Object)(object)cachedIllumTex == (Object)null && File.Exists(text4))
		{
			cachedIllumTex = OBJLoader.LoadTexture(text4);
		}
		if ((Object)(object)BurnWoundTex == (Object)null && File.Exists(text5))
		{
			BurnWoundTex = OBJLoader.LoadTexture(text5);
			if ((Object)(object)BurnWoundTex != (Object)null)
			{
				((Texture)BurnWoundTex).wrapMode = (TextureWrapMode)1;
			}
		}
		CloneTemplate gameObject = new CloneTemplate(Info, (TechType)505)
		{
			ModifyPrefab = ApplyCrystalKnifeModel
		};
		val3.SetGameObject((PrefabTemplate)(object)gameObject);
		GadgetExtensions.SetEquipment((ICustomPrefab)(object)val3, (EquipmentType)1).WithQuickSlotType((QuickSlotType)3);
		GadgetExtensions.SetRecipe((ICustomPrefab)(object)val3, new RecipeData((Ingredient[])(object)new Ingredient[2]
		{
			new Ingredient((TechType)505, 1),
			new Ingredient(StalkerCrystalPrefab.TechType, 1)
		})).WithFabricatorType(BioCrafterPrefab.BioCrafterTree).WithStepsToFabricatorTab(new string[1] { "Tools" })
			.WithCraftingTime(3f);
		GadgetExtensions.SetPdaGroupCategory((ICustomPrefab)(object)val3, (TechGroup)2, (TechCategory)7);
		val3.Register();
	}

	public static bool IsCrystalKnife(PlayerTool tool)
	{
		if ((Object)(object)tool == (Object)null || (int)TechType == 0)
		{
			return false;
		}
		Pickupable val = (((Object)(object)tool.pickupable != (Object)null) ? tool.pickupable : ((Component)tool).GetComponent<Pickupable>());
		if ((Object)(object)val != (Object)null)
		{
			return val.GetTechType() == TechType;
		}
		return false;
	}

	private static Material CreateCrystalKnifeMaterial(Material baseVanillaMat)
	{
		Material val = ((!((Object)(object)baseVanillaMat != (Object)null)) ? new Material(Shader.Find("MarmosetUBER") ?? Shader.Find("Standard") ?? Shader.Find("Diffuse")) : new Material(baseVanillaMat));
		((Object)val).name = "CrystalKnife_Material";
		val.color = Color.white;
		if ((Object)(object)cachedDiffuseTex != (Object)null)
		{
			val.mainTexture = (Texture)(object)cachedDiffuseTex;
			if (val.HasProperty("_MainTex"))
			{
				val.SetTexture("_MainTex", (Texture)(object)cachedDiffuseTex);
			}
			if (val.HasProperty("_Color"))
			{
				val.SetColor("_Color", Color.white);
			}
		}
		if (val.HasProperty("_BumpMap"))
		{
			val.SetTexture("_BumpMap", (Texture)null);
		}
		if (val.HasProperty("_SpecTex"))
		{
			val.SetTexture("_SpecTex", (Texture)null);
		}
		val.DisableKeyword("MARMO_NORMALMAP");
		val.DisableKeyword("_NORMALMAP");
		val.DisableKeyword("MARMO_SPECMAP");
		if ((Object)(object)cachedIllumTex != (Object)null)
		{
			if (val.HasProperty("_Illum"))
			{
				val.SetTexture("_Illum", (Texture)(object)cachedIllumTex);
			}
			if (val.HasProperty("_EmissionMap"))
			{
				val.SetTexture("_EmissionMap", (Texture)(object)cachedIllumTex);
			}
			val.EnableKeyword("MARMO_EMISSION");
			val.EnableKeyword("_EMISSION");
			if (val.HasProperty("_GlowColor"))
			{
				val.SetColor("_GlowColor", Color.white);
			}
			if (val.HasProperty("_EmissionColor"))
			{
				val.SetColor("_EmissionColor", Color.white);
			}
			if (val.HasProperty("_GlowStrength"))
			{
				val.SetFloat("_GlowStrength", 1.75f);
			}
			if (val.HasProperty("_GlowStrengthNight"))
			{
				val.SetFloat("_GlowStrengthNight", 2.25f);
			}
		}
		if (val.HasProperty("_SpecInt"))
		{
			val.SetFloat("_SpecInt", 1.05f);
		}
		if (val.HasProperty("_Shininess"))
		{
			val.SetFloat("_Shininess", 6.8f);
		}
		if (val.HasProperty("_SpecColor"))
		{
			val.SetColor("_SpecColor", new Color(1f, 0.85f, 0.65f, 1f));
		}
		return val;
	}

	private static void ApplyCrystalKnifeModel(GameObject prefab)
	{
		if ((Object)(object)prefab == (Object)null)
		{
			return;
		}
		int num = 0;
		MeshFilter[] componentsInChildren = prefab.GetComponentsInChildren<MeshFilter>(true);
		foreach (MeshFilter val in componentsInChildren)
		{
			if (!((Object)(object)val == (Object)null))
			{
				MeshRenderer component = ((Component)val).GetComponent<MeshRenderer>();
				if ((Object)(object)cachedMaterial == (Object)null)
				{
					cachedMaterial = CreateCrystalKnifeMaterial(((Object)(object)component != (Object)null) ? ((Renderer)component).sharedMaterial : null);
				}
				if ((Object)(object)cachedKnifeMesh != (Object)null)
				{
					val.sharedMesh = cachedKnifeMesh;
					num++;
				}
				if ((Object)(object)component != (Object)null && (Object)(object)cachedMaterial != (Object)null)
				{
					((Renderer)component).sharedMaterial = cachedMaterial;
				}
			}
		}
		Knife component2 = prefab.GetComponent<Knife>();
		if ((Object)(object)component2 != (Object)null)
		{
			component2.damage = 50f;
			component2.attackDist = 2.15f;
			((PlayerTool)component2).hasAnimations = true;
		}
		SkyApplier component3 = prefab.GetComponent<SkyApplier>();
		if ((Object)(object)component3 != (Object)null)
		{
			component3.renderers = prefab.GetComponentsInChildren<Renderer>(true);
		}
	}
}
