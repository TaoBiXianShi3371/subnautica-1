using System;
using System.IO;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;
using Object = UnityEngine.Object;
using CellLevel = LargeWorldEntity.CellLevel;

namespace ShadowStalkerLeviathanMod;

public static class ShadowStalkerPrefab
{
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

	public static Mesh SkinnedLeviathanMesh { get; private set; }

	public static Texture2D StandardDiffuseTex { get; private set; }

	public static Texture2D StandardNormalTex { get; private set; }

	public static Texture2D StandardIllumTex { get; private set; }

	public static Texture2D StandardGreenEyesTex { get; private set; }

	public static Texture2D VoidTitanDiffuseTex { get; private set; }

	public static Texture2D VoidTitanIllumTex { get; private set; }

	public static Texture2D VoidTitanPurpleEyesTex { get; private set; }

	public static void Register(string assetsFolder)
	{
		string text = Path.Combine(assetsFolder, "shadow_stalker_icon.png");
		Sprite val = (File.Exists(text) ? ImageUtils.LoadSpriteFromFile(text, (TextureFormat)25) : SpriteManager.Get((TechType)2540));
		PrefabInfo val2 = PrefabInfo.WithTechType("ShadowStalkerLeviathan", "Shadow Stalker Leviathan", "A terrifying 120-meter apex predator encased in volcanic obsidian armor with gaping fanged jaws, chin tusks, swept-back cranial horns, a glowing fiery dorsal spine crest, and a massive crescent tail. Naturally inhabits Grand Reef, Lava Zones, and Koosh Zone, while a colossal 240-meter blue-black Void Titan stalks the Dead Zone.", "English", true, (Assembly)null);
		Info = (val2).WithIcon(val);
		CustomPrefab val3 = new CustomPrefab(Info);
		val3.SetGameObject((Func<GameObject>)(() => CreatePrefabGameObject(assetsFolder)));
		val3.Register();
		TechType techType = TechType;
	}

	public static LiveMixinData CreateLeviathanLiveMixinData(float maxHp)
	{
		LiveMixinData obj = ScriptableObject.CreateInstance<LiveMixinData>();
		obj.maxHealth = maxHp;
		obj.weldable = false;
		obj.knifeable = true;
		obj.destroyOnDeath = false;
		obj.broadcastKillOnDeath = true;
		obj.passDamageDataOnDeath = true;
		obj.invincibleInCreative = false;
		obj.canResurrect = false;
		obj.minDamageForSound = 10f;
		return obj;
	}

	private static GameObject CreatePrefabGameObject(string assetsFolder)
	{
		GameObject val = new GameObject("ShadowStalkerLeviathan");
		val.SetActive(false);
		PrefabUtils.AddBasicComponents(val, "ShadowStalkerLeviathan", TechType, (CellLevel)100);
		val.AddComponent<EcoTarget>().type = (EcoTargetType)2045;
		val.AddComponent<TechTag>().type = TechType;
		val.AddComponent<VFXSurface>().surfaceType = (VFXSurfaceTypes)6;
		Rigidbody obj = val.AddComponent<Rigidbody>();
		obj.mass = 45000f;
		obj.drag = 1.6f;
		obj.angularDrag = 2.2f;
		obj.useGravity = false;
		obj.isKinematic = true;
		obj.interpolation = (RigidbodyInterpolation)0;
		LiveMixin val2 = val.GetComponent<LiveMixin>();
		if ((Object)(object)val2 == (Object)null)
		{
			val2 = val.AddComponent<LiveMixin>();
		}
		val2.data = CreateLeviathanLiveMixinData(CreatureConfig.MaxHealth);
		val2.health = CreatureConfig.MaxHealth;
		GameObject val3 = new GameObject("Model");
		val3.transform.SetParent(val.transform, false);
		GameObject val4 = new GameObject("RigRoot");
		val4.transform.SetParent(val.transform, false);
		val4.transform.localPosition = Vector3.zero;
		val4.transform.localRotation = Quaternion.identity;
		val4.transform.localScale = Vector3.one;
		Transform[] bones = SpineUndulationController.CreateRigBoneHierarchy(val4.transform);
		SkinnedMeshRenderer val5 = val3.AddComponent<SkinnedMeshRenderer>();
		if ((Object)(object)SkinnedLeviathanMesh == (Object)null)
		{
			Mesh val6 = OBJLoader.LoadOBJ(Path.Combine(assetsFolder, "shadow_stalker.obj"));
			if ((Object)(object)val6 != (Object)null)
			{
				SpineUndulationController.ConfigureSkinnedLeviathanMesh(val6);
				SkinnedLeviathanMesh = val6;
			}
		}
		if ((Object)(object)SkinnedLeviathanMesh != (Object)null)
		{
			val5.sharedMesh = SkinnedLeviathanMesh;
		}
		val5.rootBone = val4.transform;
		val5.bones = bones;
		val5.localBounds = new Bounds(new Vector3(0f, 0f, -46f), new Vector3(120f, 90f, 170f));
		val5.quality = (SkinQuality)4;
		val5.updateWhenOffscreen = false;
		val5.skinnedMotionVectors = false;
		Material val7 = new Material(Shader.Find("MarmosetUBER") ?? Shader.Find("Marmoset/Specular IBL") ?? Shader.Find("Standard") ?? Shader.Find("Diffuse"));
		((Object)val7).name = "ShadowStalker_Smooth_Material";
		val7.renderQueue = 2000;
		val7.color = Color.white;
		if (val7.HasProperty("_Mode"))
		{
			val7.SetFloat("_Mode", 0f);
		}
		if (val7.HasProperty("_Cull"))
		{
			val7.SetInt("_Cull", 2);
		}
		if (val7.HasProperty("_SrcBlend"))
		{
			val7.SetInt("_SrcBlend", 1);
		}
		if (val7.HasProperty("_DstBlend"))
		{
			val7.SetInt("_DstBlend", 0);
		}
		if (val7.HasProperty("_ZWrite"))
		{
			val7.SetInt("_ZWrite", 1);
		}
		val7.DisableKeyword("_ALPHATEST_ON");
		val7.DisableKeyword("_ALPHABLEND_ON");
		val7.DisableKeyword("_ALPHAPREMULTIPLY_ON");
		string filePath = Path.Combine(assetsFolder, "shadow_stalker_diffuse.png");
		string filePath2 = Path.Combine(assetsFolder, "shadow_stalker_normal.png");
		string filePath3 = Path.Combine(assetsFolder, "shadow_stalker_illum.png");
		string text = Path.Combine(assetsFolder, "shadow_stalker_eyes_green_illum.png");
		Texture2D val9 = StandardDiffuseTex ?? (StandardDiffuseTex = OBJLoader.LoadTexture(filePath));
		Texture2D val11 = StandardNormalTex ?? (StandardNormalTex = OBJLoader.LoadTexture(filePath2));
		Texture2D val13 = StandardIllumTex ?? (StandardIllumTex = OBJLoader.LoadTexture(filePath3));
		Texture2D greenEyesIllum = StandardGreenEyesTex ?? (StandardGreenEyesTex = (File.Exists(text) ? OBJLoader.LoadTexture(text) : val13));
		string text2 = Path.Combine(assetsFolder, "void_titan_diffuse.png");
		string text3 = Path.Combine(assetsFolder, "void_titan_illum.png");
		string text4 = Path.Combine(assetsFolder, "void_titan_eyes_purple_illum.png");
		if ((Object)(object)VoidTitanDiffuseTex == (Object)null && File.Exists(text2))
		{
			VoidTitanDiffuseTex = OBJLoader.LoadTexture(text2);
		}
		if ((Object)(object)VoidTitanIllumTex == (Object)null && File.Exists(text3))
		{
			VoidTitanIllumTex = OBJLoader.LoadTexture(text3);
		}
		if ((Object)(object)VoidTitanPurpleEyesTex == (Object)null && File.Exists(text4))
		{
			VoidTitanPurpleEyesTex = OBJLoader.LoadTexture(text4);
		}
		if ((Object)(object)val9 != (Object)null)
		{
			val7.mainTexture = (Texture)(object)val9;
			if (val7.HasProperty("_Color"))
			{
				val7.SetColor("_Color", Color.white);
			}
		}
		if ((Object)(object)val11 != (Object)null && val7.HasProperty("_BumpMap"))
		{
			val7.SetTexture("_BumpMap", (Texture)(object)val11);
			val7.EnableKeyword("_NORMALMAP");
			val7.EnableKeyword("MARMO_NORMALMAP");
		}
		if ((Object)(object)val13 != (Object)null)
		{
			if (val7.HasProperty("_Illum"))
			{
				val7.SetTexture("_Illum", (Texture)(object)val13);
			}
			if (val7.HasProperty("_EmissionMap"))
			{
				val7.SetTexture("_EmissionMap", (Texture)(object)val13);
				val7.EnableKeyword("_EMISSION");
			}
			val7.EnableKeyword("MARMO_EMISSION");
			if (val7.HasProperty("_GlowColor"))
			{
				val7.SetColor("_GlowColor", new Color(1f, 0.45f, 0.1f, 1f));
			}
			if (val7.HasProperty("_EmissionColor"))
			{
				val7.SetColor("_EmissionColor", new Color(1f, 0.45f, 0.1f, 1f));
			}
			if (val7.HasProperty("_GlowStrength"))
			{
				val7.SetFloat("_GlowStrength", 1.8f);
			}
			if (val7.HasProperty("_GlowStrengthNight"))
			{
				val7.SetFloat("_GlowStrengthNight", 2f);
			}
		}
		((Renderer)val5).sharedMaterial = val7;
		MaterialUtils.ApplySNShaders(val, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
		val.AddComponent<ShadowStalkerAudioController>();
		val.AddComponent<ShadowStalkerVehicleGrabber>();
		ShadowStalkerMeleeAttack shadowStalkerMeleeAttack = val.AddComponent<ShadowStalkerMeleeAttack>();
		shadowStalkerMeleeAttack.liveMixin = val2;
		shadowStalkerMeleeAttack.mouth = val;
		SpineUndulationController spineUndulationController = val.AddComponent<SpineUndulationController>();
		spineUndulationController.SetupVisualMaterialsAndNightEyes((Renderer)(object)val5, val9, val13, greenEyesIllum);
		SetupCollidersAndTriggers(val, spineUndulationController, shadowStalkerMeleeAttack);
		((Creature)val.AddComponent<ShadowStalkerAI>()).liveMixin = val2;
		val.AddComponent<SkyApplier>().renderers = (Renderer[])(object)new Renderer[1] { (Renderer)val5 };
		val.AddComponent<ShadowStalkerScannerTracker>();
		return val;
	}

	private static GameObject CreateCapsuleBone(GameObject root, SpineUndulationController undulationCtrl, string name, Vector3 center, float radius, float height)
	{
		GameObject val = new GameObject(name);
		val.layer = root.layer;
		val.transform.SetParent(root.transform, false);
		val.transform.localPosition = center;
		val.transform.localRotation = Quaternion.identity;
		val.AddComponent<VFXSurface>().surfaceType = (VFXSurfaceTypes)6;
		CapsuleCollider obj = val.AddComponent<CapsuleCollider>();
		obj.center = Vector3.zero;
		obj.radius = radius;
		obj.height = height;
		obj.direction = 2;
		if ((Object)(object)undulationCtrl != (Object)null)
		{
			undulationCtrl.RegisterColliderBone(val.transform, center, Quaternion.identity);
		}
		return val;
	}

	private static GameObject CreateBoxBone(GameObject root, SpineUndulationController undulationCtrl, string name, Vector3 center, Vector3 size)
	{
		GameObject val = new GameObject(name);
		val.layer = root.layer;
		val.transform.SetParent(root.transform, false);
		val.transform.localPosition = center;
		val.transform.localRotation = Quaternion.identity;
		val.AddComponent<VFXSurface>().surfaceType = (VFXSurfaceTypes)6;
		BoxCollider obj = val.AddComponent<BoxCollider>();
		obj.center = Vector3.zero;
		obj.size = size;
		if ((Object)(object)undulationCtrl != (Object)null)
		{
			undulationCtrl.RegisterColliderBone(val.transform, center, Quaternion.identity);
		}
		return val;
	}

	private static void SetupCollidersAndTriggers(GameObject root, SpineUndulationController undulationCtrl, ShadowStalkerMeleeAttack meleeAttack)
	{
		GameObject val = new GameObject("JawsBiteTrigger")
		{
			layer = 2
		};
		val.transform.SetParent(root.transform, false);
		val.transform.localPosition = new Vector3(0f, 0.2f, 10.5f);
		BoxCollider obj = val.AddComponent<BoxCollider>();
		((Collider)obj).isTrigger = true;
		obj.center = Vector3.zero;
		obj.size = new Vector3(13f, 11.5f, 11f);
		val.AddComponent<ShadowStalkerJawsTriggerRelay>().attackController = meleeAttack;
		CreateBoxBone(root, undulationCtrl, "SpineHitbox_Skull", new Vector3(0f, 0.5f, 8.5f), new Vector3(11f, 9.5f, 12f));
		CreateBoxBone(root, undulationCtrl, "SpineHitbox_Throat", new Vector3(0f, -1.5f, 1.5f), new Vector3(11.5f, 8.5f, 10f));
		CreateCapsuleBone(root, undulationCtrl, "SpineHitbox_Chest", new Vector3(0f, 0f, -12f), 9.2f, 24f);
		CreateCapsuleBone(root, undulationCtrl, "SpineHitbox_AntTorso", new Vector3(0f, 0f, -32f), 8.2f, 24f);
		CreateCapsuleBone(root, undulationCtrl, "SpineHitbox_MidBody", new Vector3(0f, 0f, -54f), 7f, 26f);
		CreateCapsuleBone(root, undulationCtrl, "SpineHitbox_PostTorso", new Vector3(0f, 0f, -76f), 5.6f, 24f);
		CreateCapsuleBone(root, undulationCtrl, "SpineHitbox_RearTail", new Vector3(0f, 0f, -94f), 4.4f, 20f);
		CreateBoxBone(root, undulationCtrl, "SpineHitbox_TailFluke", new Vector3(0f, 0f, -104f), new Vector3(5f, 26f, 18f));
		CreateBoxBone(root, undulationCtrl, "SpineHitbox_LeftFin", new Vector3(15f, -2.5f, -22f), new Vector3(18f, 3.8f, 14f));
		CreateBoxBone(root, undulationCtrl, "SpineHitbox_RightFin", new Vector3(-15f, -2.5f, -22f), new Vector3(18f, 3.8f, 14f));
	}
}
