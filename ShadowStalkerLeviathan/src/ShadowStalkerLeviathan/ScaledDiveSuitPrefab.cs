using System;
using System.IO;
using System.Reflection;
using HarmonyLib;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Utility;
using UnityEngine;
using Object = UnityEngine.Object;
using EquipmentModel = Player.EquipmentModel;
using PEquipmentType = Player.EquipmentType;

namespace ShadowStalkerLeviathanMod;

public static class ScaledDiveSuitPrefab
{
	public const string ClassId = "ScaledDiveSuit";

	public const string DisplayName = "Scaled Dive Suit";

	public const string Description = "A reinforced dive suit layered with obsidian volcanic Stalker Scales. Retains full reinforced armor and thermal resistance, regenerates +3 HP every 5 seconds near lava, geothermal spires, or eruptions, and inflicts 20 damage to any predator that bites the wearer.";

	public const float ThermalHealAmount = 3f;

	public const float ThermalHealInterval = 5f;

	public const float ThermalActivationTempC = 34f;

	public const float PredatorBiteThornsDamage = 20f;

	private static Mesh cachedSuitWorldMesh;

	private static Texture2D cachedBodyDiffuse;

	private static Texture2D cachedBodyIllum;

	private static Texture2D cachedBodyNormal;

	private static Texture2D cachedArmsDiffuse;

	private static Texture2D cachedArmsIllum;

	private static Texture2D cachedArmsNormal;

	private static Material cachedWorldBodyMat;

	private static Material cachedWornBodyMat;

	private static Material cachedWornArmsMat;

	private static readonly MethodInfo PlayerEquipmentChangedMethod = AccessTools.Method(typeof(Player), "EquipmentChanged", new Type[2]
	{
		typeof(string),
		typeof(InventoryItem)
	}, (Type[])null);

	private static readonly MethodInfo PlayerUpdateReinforcedSuitMethod = AccessTools.Method(typeof(Player), "UpdateReinforcedSuit", (Type[])null, (Type[])null);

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
		string text = Path.Combine(assetsFolder, "scaled_dive_suit_icon.png");
		Sprite val = (File.Exists(text) ? ImageUtils.LoadSpriteFromFile(text, (TextureFormat)25) : SpriteManager.Get((TechType)522));
		PrefabInfo val2 = PrefabInfo.WithTechType("ScaledDiveSuit", "Scaled Dive Suit", "A reinforced dive suit layered with obsidian volcanic Stalker Scales. Retains full reinforced armor and thermal resistance, regenerates +3 HP every 5 seconds near lava, geothermal spires, or eruptions, and inflicts 20 damage to any predator that bites the wearer.", "English", true, (Assembly)null);
		val2 = (val2).WithIcon(val);
		Info = (val2).WithSizeInInventory(new Vector2int(2, 2));
		if ((Object)(object)cachedSuitWorldMesh == (Object)null)
		{
			string text2 = Path.Combine(assetsFolder, "scaled_dive_suit.obj");
			if (File.Exists(text2))
			{
				cachedSuitWorldMesh = OBJLoader.LoadOBJ(text2, weldNormals: false);
			}
		}
		LoadTextures(assetsFolder);
		CustomPrefab val3 = new CustomPrefab(Info);
		CloneTemplate gameObject = new CloneTemplate(Info, (TechType)522)
		{
			ModifyPrefab = ApplyWorldSuitVisuals
		};
		val3.SetGameObject((PrefabTemplate)(object)gameObject);
		GadgetExtensions.SetEquipment((ICustomPrefab)(object)val3, (EquipmentType)3);
		GadgetExtensions.SetRecipe((ICustomPrefab)(object)val3, new RecipeData((Ingredient[])(object)new Ingredient[3]
		{
			new Ingredient((TechType)522, 1),
			new Ingredient(StalkerScalePrefab.TechType, 1),
			new Ingredient((TechType)3, 2)
		})).WithFabricatorType(BioCrafterPrefab.BioCrafterTree).WithStepsToFabricatorTab(new string[1] { "Suits" })
			.WithCraftingTime(5f);
		GadgetExtensions.SetPdaGroupCategory((ICustomPrefab)(object)val3, (TechGroup)2, (TechCategory)6);
		val3.Register();
	}

	private static void LoadTextures(string assetsFolder)
	{
		if ((Object)(object)cachedBodyDiffuse == (Object)null)
		{
			string text = Path.Combine(assetsFolder, "scaled_suit_body_diffuse.png");
			if (File.Exists(text))
			{
				cachedBodyDiffuse = OBJLoader.LoadTexture(text);
			}
		}
		if ((Object)(object)cachedBodyIllum == (Object)null)
		{
			string text2 = Path.Combine(assetsFolder, "scaled_suit_body_illum.png");
			if (File.Exists(text2))
			{
				cachedBodyIllum = OBJLoader.LoadTexture(text2);
			}
		}
		if ((Object)(object)cachedBodyNormal == (Object)null)
		{
			string text3 = Path.Combine(assetsFolder, "scaled_suit_body_normal.png");
			if (File.Exists(text3))
			{
				cachedBodyNormal = OBJLoader.LoadTexture(text3);
			}
		}
		if ((Object)(object)cachedArmsDiffuse == (Object)null)
		{
			string text4 = Path.Combine(assetsFolder, "scaled_suit_arms_diffuse.png");
			if (File.Exists(text4))
			{
				cachedArmsDiffuse = OBJLoader.LoadTexture(text4);
			}
		}
		if ((Object)(object)cachedArmsIllum == (Object)null)
		{
			string text5 = Path.Combine(assetsFolder, "scaled_suit_arms_illum.png");
			if (File.Exists(text5))
			{
				cachedArmsIllum = OBJLoader.LoadTexture(text5);
			}
		}
		if ((Object)(object)cachedArmsNormal == (Object)null)
		{
			string text6 = Path.Combine(assetsFolder, "scaled_suit_arms_normal.png");
			if (File.Exists(text6))
			{
				cachedArmsNormal = OBJLoader.LoadTexture(text6);
			}
		}
	}

	public static bool IsWearingScaledDiveSuit(Player player)
	{
		if ((Object)(object)player == (Object)null || (int)TechType == 0)
		{
			return false;
		}
		if ((Object)(object)Inventory.main == (Object)null || Inventory.main.equipment == null)
		{
			return false;
		}
		return Inventory.main.equipment.GetTechTypeInSlot("Body") == TechType;
	}

	private static Material CreateScaledSuitMaterial(Material baseMat, Texture2D diffuseTex, Texture2D illumTex, Texture2D normalTex, string matName)
	{
		Material val = ((!((Object)(object)baseMat != (Object)null)) ? new Material(Shader.Find("MarmosetUBER") ?? Shader.Find("Standard") ?? Shader.Find("Diffuse")) : new Material(baseMat));
		((Object)val).name = matName;
		val.color = Color.white;
		if (val.HasProperty("_Color"))
		{
			val.SetColor("_Color", Color.white);
		}
		if ((Object)(object)diffuseTex != (Object)null)
		{
			val.mainTexture = (Texture)(object)diffuseTex;
			if (val.HasProperty("_MainTex"))
			{
				val.SetTexture("_MainTex", (Texture)(object)diffuseTex);
			}
		}
		if ((Object)(object)normalTex != (Object)null && val.HasProperty("_BumpMap"))
		{
			val.SetTexture("_BumpMap", (Texture)(object)normalTex);
			val.EnableKeyword("MARMO_NORMALMAP");
			val.EnableKeyword("_NORMALMAP");
		}
		if ((Object)(object)illumTex != (Object)null)
		{
			if (val.HasProperty("_Illum"))
			{
				val.SetTexture("_Illum", (Texture)(object)illumTex);
			}
			if (val.HasProperty("_EmissionMap"))
			{
				val.SetTexture("_EmissionMap", (Texture)(object)illumTex);
			}
			val.EnableKeyword("MARMO_EMISSION");
			val.EnableKeyword("_EMISSION");
			if (val.HasProperty("_GlowColor"))
			{
				val.SetColor("_GlowColor", new Color(1f, 0.78f, 0.45f, 1f));
			}
			if (val.HasProperty("_EmissionColor"))
			{
				val.SetColor("_EmissionColor", new Color(1f, 0.78f, 0.45f, 1f));
			}
			if (val.HasProperty("_GlowStrength"))
			{
				val.SetFloat("_GlowStrength", 0.95f);
			}
			if (val.HasProperty("_GlowStrengthNight"))
			{
				val.SetFloat("_GlowStrengthNight", 1.35f);
			}
		}
		if (val.HasProperty("_SpecInt"))
		{
			val.SetFloat("_SpecInt", 1.15f);
		}
		if (val.HasProperty("_Shininess"))
		{
			val.SetFloat("_Shininess", 6.8f);
		}
		if (val.HasProperty("_SpecColor"))
		{
			val.SetColor("_SpecColor", new Color(0.85f, 0.88f, 0.96f, 1f));
		}
		return val;
	}

	private static void ApplyWorldSuitVisuals(GameObject prefab)
	{
		if ((Object)(object)prefab == (Object)null)
		{
			return;
		}
		int num = 0;
		MeshFilter[] componentsInChildren = prefab.GetComponentsInChildren<MeshFilter>(true);
		foreach (MeshFilter val in componentsInChildren)
		{
			if ((Object)(object)val == (Object)null)
			{
				continue;
			}
			MeshRenderer component = ((Component)val).GetComponent<MeshRenderer>();
			if ((Object)(object)cachedWorldBodyMat == (Object)null)
			{
				cachedWorldBodyMat = CreateScaledSuitMaterial(((Object)(object)component != (Object)null) ? ((Renderer)component).sharedMaterial : null, cachedBodyDiffuse, cachedBodyIllum, cachedBodyNormal, "ScaledDiveSuit_WorldMat");
			}
			if ((Object)(object)cachedSuitWorldMesh != (Object)null)
			{
				val.sharedMesh = cachedSuitWorldMesh;
				num++;
			}
			if ((Object)(object)component != (Object)null && (Object)(object)cachedWorldBodyMat != (Object)null)
			{
				Material[] array = (Material[])(object)new Material[Mathf.Max(1, (((Renderer)component).sharedMaterials == null) ? 1 : ((Renderer)component).sharedMaterials.Length)];
				for (int j = 0; j < array.Length; j++)
				{
					array[j] = cachedWorldBodyMat;
				}
				((Renderer)component).sharedMaterials = array;
			}
		}
		SkyApplier component2 = prefab.GetComponent<SkyApplier>();
		if ((Object)(object)component2 != (Object)null)
		{
			component2.renderers = prefab.GetComponentsInChildren<Renderer>(true);
		}
	}

	public static void RegisterWornSuitModelOnPlayer(Player player)
	{
		if ((Object)(object)player == (Object)null || player.equipmentModels == null || (int)TechType == 0)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < player.equipmentModels.Length; i++)
		{
			PEquipmentType val = player.equipmentModels[i];
			if (val.equipment == null)
			{
				continue;
			}
			bool flag = false;
			bool flag2 = false;
			EquipmentModel val2 = default(EquipmentModel);
			for (int j = 0; j < val.equipment.Length; j++)
			{
				EquipmentModel val3 = val.equipment[j];
				if (val3.techType == TechType)
				{
					flag = true;
					break;
				}
				if ((int)val3.techType == 522 && (Object)(object)val3.model != (Object)null)
				{
					val2 = val3;
					flag2 = true;
				}
			}
			if (flag || !flag2 || (Object)(object)val2.model == (Object)null)
			{
				continue;
			}
			GameObject model = val2.model;
			GameObject val4 = Object.Instantiate<GameObject>(model, model.transform.parent, false);
			((Object)val4).name = ((Object)model).name + "_ScaledDiveSuit";
			val4.transform.localPosition = model.transform.localPosition;
			val4.transform.localRotation = model.transform.localRotation;
			val4.transform.localScale = model.transform.localScale;
			val4.SetActive(false);
			SkinnedMeshRenderer[] componentsInChildren = model.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			SkinnedMeshRenderer[] componentsInChildren2 = val4.GetComponentsInChildren<SkinnedMeshRenderer>(true);
			int num2 = Mathf.Min(componentsInChildren.Length, componentsInChildren2.Length);
			for (int k = 0; k < num2; k++)
			{
				if ((Object)(object)componentsInChildren[k] != (Object)null && (Object)(object)componentsInChildren2[k] != (Object)null)
				{
					componentsInChildren2[k].rootBone = componentsInChildren[k].rootBone;
					componentsInChildren2[k].bones = componentsInChildren[k].bones;
				}
			}
			Renderer[] componentsInChildren3 = val4.GetComponentsInChildren<Renderer>(true);
			foreach (Renderer val5 in componentsInChildren3)
			{
				if ((Object)(object)val5 == (Object)null)
				{
					continue;
				}
				Material[] sharedMaterials = val5.sharedMaterials;
				if (sharedMaterials == null || sharedMaterials.Length == 0)
				{
					continue;
				}
				string text = (((Object)(object)((Component)val5).gameObject != (Object)null) ? ((Object)((Component)val5).gameObject).name.ToLowerInvariant() : "");
				Material[] array = (Material[])(object)new Material[sharedMaterials.Length];
				for (int m = 0; m < sharedMaterials.Length; m++)
				{
					Material val6 = sharedMaterials[m];
					string text2 = (((Object)(object)val6 != (Object)null) ? ((Object)val6).name.ToLowerInvariant() : "");
					if (text2.Contains("arm") || text2.Contains("hand") || text2.Contains("glove") || text.Contains("arm") || text.Contains("hand") || text.Contains("glove"))
					{
						if ((Object)(object)cachedWornArmsMat == (Object)null)
						{
							cachedWornArmsMat = CreateScaledSuitMaterial(val6, ((Object)(object)cachedArmsDiffuse != (Object)null) ? cachedArmsDiffuse : cachedBodyDiffuse, ((Object)(object)cachedArmsIllum != (Object)null) ? cachedArmsIllum : cachedBodyIllum, ((Object)(object)cachedArmsNormal != (Object)null) ? cachedArmsNormal : cachedBodyNormal, "ScaledDiveSuit_WornArmsMat");
						}
						array[m] = cachedWornArmsMat;
					}
					else
					{
						if ((Object)(object)cachedWornBodyMat == (Object)null)
						{
							cachedWornBodyMat = CreateScaledSuitMaterial(val6, cachedBodyDiffuse, cachedBodyIllum, cachedBodyNormal, "ScaledDiveSuit_WornBodyMat");
						}
						array[m] = cachedWornBodyMat;
					}
				}
				val5.sharedMaterials = array;
			}
			EquipmentModel[] array2 = (EquipmentModel[])(object)new EquipmentModel[val.equipment.Length + 1];
			Array.Copy(val.equipment, array2, val.equipment.Length);
			array2[val.equipment.Length] = new EquipmentModel
			{
				techType = TechType,
				model = val4
			};
			val.equipment = array2;
			player.equipmentModels[i] = val;
			num++;
		}
		if (num > 0 && IsWearingScaledDiveSuit(player))
		{
			InventoryItem val7 = (((Object)(object)Inventory.main != (Object)null && Inventory.main.equipment != null) ? Inventory.main.equipment.GetItemInSlot("Body") : null);
			if (PlayerEquipmentChangedMethod != null)
			{
				PlayerEquipmentChangedMethod.Invoke(player, new object[2] { "Body", val7 });
			}
			if (PlayerUpdateReinforcedSuitMethod != null)
			{
				PlayerUpdateReinforcedSuitMethod.Invoke(player, null);
			}
		}
	}
}
