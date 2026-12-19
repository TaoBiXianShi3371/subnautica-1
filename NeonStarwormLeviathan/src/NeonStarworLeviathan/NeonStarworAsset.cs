using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ECCLibrary;
using ECCLibrary.Data;
using Nautilus.Assets;
using Nautilus.Handlers;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;

namespace NeonStarworLeviathan;

public class NeonStarworAsset : CreatureAsset
{
	private readonly AssetBundle _bundle;

	public static bool HasCustomRoarSound;

	public static bool HasCustomBiteSound;

	public NeonStarworAsset(AssetBundle bundle)
		: base(PrefabInfo.WithTechType(
			"NeonStarwormLeviathan",
			Localization.GetEnglish("NeonStarwormLeviathan"),
			Localization.GetEnglish("Tooltip_NeonStarwormLeviathan"),
			"English",
			true,
			typeof(Plugin).Assembly))
	{
		_bundle = bundle;
	}

	protected override CreatureTemplate CreateTemplate()
	{
		CreatureTemplate template = new CreatureTemplate(
			_bundle.LoadAsset<GameObject>("NeonStarwor_Prefab"),
			BehaviourType.Leviathan,
			EcoTargetType.Leviathan,
			12000f);
		template.LiveMixinData = CreatureDataUtils.CreateLiveMixinData(7500f, false, true, false);
		template.SizeDistribution = new AnimationCurve(new Keyframe[2]
		{
			new Keyframe(0f, 1f),
			new Keyframe(1f, 1.15f)
		});
		template.EyeFOV = -0.85f;
		template.BehaviourLODData = new BehaviourLODData(80f, 250f, 500f);
		template.LocomotionData = new LocomotionData(16f, 0.6f, 2.5f, 0.5f, false, false, false);
		template.SwimBehaviourData = new SwimBehaviourData(1.2f);
		template.SwimRandomData = new SwimRandomData(0.1f, 13f, new Vector3(80f, 25f, 80f), 12f, 1f, true);
		template.StayAtLeashData = new StayAtLeashData(0.2f, 15f, 110f, 1f, 3f);
		template.AvoidTerrainData = new AvoidTerrainData(0.7f, 15f, 35f, 40f, 0.5f, 10f);
		template.AttackLastTargetData = new AttackLastTargetData(0.9f, 18f, 0.4f, 18f, 5f, 5f, 20f, true);
		template.AggressiveToPilotingVehicleData = new AggressiveToPilotingVehicleData(100f, 2f, 1f);
		template.AttackCyclopsData = new AttackCyclopsData(0.95f, 18f, 130f, 0.45f, 4f, 0.01f, 0.5f);
		template.AddAggressiveWhenSeeTargetData(new AggressiveWhenSeeTargetData(EcoTargetType.Shark, 2.2f, 100f, 3, true, false, 0.2f, 0f));
		template.AddAggressiveWhenSeeTargetData(new AggressiveWhenSeeTargetData(EcoTargetType.MediumFish, 1.8f, 50f, 2, true, false, 0.25f, 0f));
		template.AddAggressiveWhenSeeTargetData(new AggressiveWhenSeeTargetData(EcoTargetType.SmallFish, 1.5f, 45f, 2, true, false, 0.3f, 0f));
		template.AnimateByVelocityData = new AnimateByVelocityData(18f, 25f, 30f, false, 0.5f);
		template.ScannerRoomScannable = true;
		template.Mass = 12000f;
		template.CellLevel = LargeWorldEntity.CellLevel.VeryFar;
		return template;
	}

	protected override IEnumerator ModifyPrefab(GameObject prefab, CreatureComponents components)
	{
		Transform model = prefab.transform.Find("Model");
		Transform head = FindDeepChild(prefab.transform, "Head");
		Transform mouth = FindDeepChild(prefab.transform, "Mouth");
		if (mouth == null)
		{
			mouth = head ?? prefab.transform;
		}

		if (model != null && head != null)
		{
			Vector3 headLocal = prefab.transform.InverseTransformPoint(head.position);
			if (Mathf.Abs(headLocal.z) > 2f)
			{
				model.localPosition -= new Vector3(0f, 0f, headLocal.z);
				CapsuleCollider capsule = prefab.GetComponent<CapsuleCollider>();
				if (capsule != null)
				{
					capsule.center -= new Vector3(0f, 0f, headLocal.z);
				}
			}
		}

		int useableLayer = LayerMask.NameToLayer("Useable");
		if (useableLayer <= 0)
		{
			useableLayer = LayerID.Useable;
		}

		GameObject mouthObject = null;
		Collider[] colliders = prefab.GetComponentsInChildren<Collider>(true);
		foreach (Collider collider in colliders)
		{
			string colliderName = collider.gameObject.name;
			if (colliderName.Equals("Mouth", StringComparison.OrdinalIgnoreCase))
			{
				collider.enabled = true;
				collider.isTrigger = true;
				mouthObject = collider.gameObject;
			}
			else if (colliderName.Equals("Head", StringComparison.OrdinalIgnoreCase))
			{
				if (collider is CapsuleCollider)
				{
					collider.enabled = true;
					collider.isTrigger = false;
				}
				else
				{
					collider.enabled = false;
				}
			}
			else if (colliderName.Equals("Spine1", StringComparison.OrdinalIgnoreCase))
			{
				collider.enabled = true;
				collider.isTrigger = false;
			}
			else if (colliderName.Equals("Spine2", StringComparison.OrdinalIgnoreCase))
			{
				if (collider is CapsuleCollider)
				{
					collider.enabled = true;
					collider.isTrigger = false;
				}
				else
				{
					collider.enabled = false;
				}
			}
			else if (colliderName.StartsWith("Spine", StringComparison.OrdinalIgnoreCase))
			{
				if (collider is CapsuleCollider)
				{
					collider.enabled = true;
					collider.isTrigger = true;
					if (useableLayer > 0)
					{
						collider.gameObject.layer = useableLayer;
					}
				}
				else
				{
					collider.enabled = false;
				}
			}
			else
			{
				collider.enabled = false;
			}
		}

		Transform spine2 = FindDeepChild(prefab.transform, "Spine2");
		if (spine2 != null)
		{
			TrailManagerBuilder trailBuilder = new TrailManagerBuilder(components, spine2, 3.5f, -1f);
			List<Transform> trails = new List<Transform>();
			for (int i = 3; i <= 16; i++)
			{
				Transform spine = FindDeepChild(prefab.transform, "Spine" + i);
				if (spine != null)
				{
					trails.Add(spine);
				}
			}
			trailBuilder.Trails = trails.ToArray();
			trailBuilder.AllowDisableOnScreen = false;
			trailBuilder.Apply();
		}

		NeonStarworSpineDynamics spineDynamics = prefab.AddComponent<NeonStarworSpineDynamics>();
		spineDynamics.InitializeBones(prefab.transform);
		NeonStarworAttackBehavior attack = prefab.AddComponent<NeonStarworAttackBehavior>();
		attack.mouthTransform = mouth;
		attack.headTransform = head ?? mouth;
		attack.spineDynamics = spineDynamics;
		if (mouthObject != null)
		{
			mouthObject.AddComponent<NeonMouthTrigger>().attack = attack;
		}
		yield break;
	}

	protected override void ApplyMaterials(GameObject prefab)
	{
		MaterialUtils.ApplySNShaders(prefab, 8f, 1.5f, 3f,
			new DoubleSidedModifier(MaterialUtils.MaterialType.Opaque),
			new GlowStrengthNightModifier(4f, 2f));
	}

	protected override void PostRegister()
	{
		string directoryName = Path.GetDirectoryName(typeof(Plugin).Assembly.Location);
		string assetsDirectory = Path.Combine(directoryName, "Assets");
		Texture2D pdaTexture = null;
		Sprite pdaSprite = null;
		foreach (string candidate in new string[] { "neonstarworm.png", "neonstarworm.jpg", "ency.png", "ency.jpg" })
		{
			string file = Path.Combine(assetsDirectory, candidate);
			if (!File.Exists(file))
			{
				file = Path.Combine(directoryName, candidate);
			}
			if (File.Exists(file))
			{
				pdaTexture = ImageUtils.LoadTextureFromFile(file);
				if (pdaTexture != null)
				{
					pdaSprite = ImageUtils.LoadSpriteFromTexture(pdaTexture);
					break;
				}
			}
		}
		CreatureDataUtils.AddCreaturePDAEncyclopediaEntry(this, "Lifeforms/Fauna/Leviathans", null, null, 5f, pdaTexture, pdaSprite);

		foreach (string candidate in new string[] { "roar.wav", "roar.ogg", "roar.mp3", "scream.wav", "scream.ogg", "scream.mp3" })
		{
			string file = Path.Combine(directoryName, candidate);
			if (File.Exists(file))
			{
				CustomSoundHandler.RegisterCustomSound("neonstarwor_roar", file, AudioUtils.BusPaths.UnderwaterCreatures, AudioUtils.StandardSoundModes_3D);
				HasCustomRoarSound = true;
				break;
			}
		}

		string biteFile = Path.Combine(assetsDirectory, "bite.wav");
		if (!File.Exists(biteFile))
		{
			EnsureBiteWavFile(biteFile);
		}
		if (File.Exists(biteFile))
		{
			CustomSoundHandler.RegisterCustomSound("neonstarwor_bite", biteFile, AudioUtils.BusPaths.UnderwaterCreatures, AudioUtils.StandardSoundModes_3D);
			HasCustomBiteSound = true;
		}

		LanguageHandler.SetTechTypeName(TechType, Localization.GetEnglish("NeonStarwormLeviathan"), "English");
		LanguageHandler.SetTechTypeTooltip(TechType, Localization.GetEnglish("Tooltip_NeonStarwormLeviathan"), "English");
		LanguageHandler.SetLanguageLine("Ency_" + ClassID, Localization.GetEnglish("Ency_NeonStarwormLeviathan"), "English");
		LanguageHandler.SetLanguageLine("EncyDesc_" + ClassID, Localization.GetEnglish("EncyDesc_NeonStarwormLeviathan"), "English");

		if (ModConfig.Instance == null || ModConfig.Instance.SpawnDunes)
		{
			CoordinatedSpawnsHandler.RegisterCoordinatedSpawn(new SpawnInfo(TechType, new Vector3(-1400f, -250f, 500f)));
		}
		if (ModConfig.Instance == null || ModConfig.Instance.SpawnMountains)
		{
			CoordinatedSpawnsHandler.RegisterCoordinatedSpawn(new SpawnInfo(TechType, new Vector3(1050f, -270f, 1100f)));
		}
		if (ModConfig.Instance == null || ModConfig.Instance.SpawnBloodKelp)
		{
			CoordinatedSpawnsHandler.RegisterCoordinatedSpawn(new SpawnInfo(TechType, new Vector3(-964f, -292f, -565f)));
		}
		if (ModConfig.Instance == null || ModConfig.Instance.SpawnVoid)
		{
			CoordinatedSpawnsHandler.RegisterCoordinatedSpawn(new SpawnInfo(TechType, new Vector3(-1600f, -250f, 100f)));
		}
		if (ModConfig.Instance == null || ModConfig.Instance.SpawnLostRiver)
		{
			CoordinatedSpawnsHandler.RegisterCoordinatedSpawn(new SpawnInfo(TechType, new Vector3(-317f, -685f, 255f)));
		}
		if (ModConfig.Instance == null || ModConfig.Instance.SpawnUnderwaterIslands)
		{
			CoordinatedSpawnsHandler.RegisterCoordinatedSpawn(new SpawnInfo(TechType, new Vector3(-126f, -77f, 1092f)));
		}
	}

	private static void EnsureBiteWavFile(string filePath)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(filePath);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			int sampleCount = 25578;
			short[] samples = new short[sampleCount];
			System.Random random = new System.Random(4546);
			float noiseFast = 0f;
			float noiseSlow = 0f;
			float phaseLow = 0f;
			float phaseHigh = 0f;
			for (int i = 0; i < sampleCount; i++)
			{
				float t = (float)i / 44100f;
				float lowEnv = (t < 0.008f) ? (t / 0.008f) : Mathf.Exp((0f - (t - 0.008f)) * 18f);
				float lowFreq = 38f + 107f * Mathf.Exp((0f - t) * 24f);
				phaseLow += (float)Math.PI * 2f * lowFreq / 44100f;
				float lowTone = Mathf.Sin(phaseLow) * lowEnv * 0.75f;
				float highEnv = (t >= 0.015f) ? ((t < 0.022f) ? ((t - 0.015f) / 0.007f) : Mathf.Exp((0f - (t - 0.022f)) * 32f)) : 0f;
				float highFreq = 130f + 290f * Mathf.Exp((0f - Mathf.Max(0f, t - 0.015f)) * 35f);
				phaseHigh += (float)Math.PI * 2f * highFreq / 44100f;
				float highTone = Mathf.Sin(phaseHigh) * highEnv * 0.55f;
				float white = (float)(random.NextDouble() * 2.0 - 1.0);
				noiseFast += 0.22f * (white - noiseFast);
				noiseSlow += 0.06f * (white - noiseSlow);
				float crunch = noiseFast - noiseSlow;
				float burst1 = Mathf.Exp(0f - Mathf.Pow((t - 0.03f) / 0.025f, 2f));
				float burst2 = Mathf.Exp(0f - Mathf.Pow((t - 0.09f) / 0.035f, 2f)) * 0.85f;
				float burst3 = Mathf.Exp(0f - Mathf.Pow((t - 0.16f) / 0.045f, 2f)) * 0.6f;
				float tail = Mathf.Exp((0f - t) * 7.5f) * 0.25f;
				float noisy = crunch * (burst1 + burst2 + burst3) * 1.15f + noiseSlow * tail;
				float sample = Mathf.Clamp(lowTone + highTone + noisy, -0.98f, 0.98f);
				samples[i] = (short)(sample * 32000f);
			}
			using FileStream output = new FileStream(filePath, FileMode.Create, FileAccess.Write);
			using BinaryWriter writer = new BinaryWriter(output);
			int dataSize = sampleCount * 2;
			writer.Write(Encoding.ASCII.GetBytes("RIFF"));
			writer.Write(36 + dataSize);
			writer.Write(Encoding.ASCII.GetBytes("WAVE"));
			writer.Write(Encoding.ASCII.GetBytes("fmt "));
			writer.Write(16);
			writer.Write((short)1);
			writer.Write((short)1);
			writer.Write(44100);
			writer.Write(88200);
			writer.Write((short)2);
			writer.Write((short)16);
			writer.Write(Encoding.ASCII.GetBytes("data"));
			writer.Write(dataSize);
			for (int i = 0; i < sampleCount; i++)
			{
				writer.Write(samples[i]);
			}
		}
		catch
		{
		}
	}

	public static Transform FindDeepChild(Transform parent, string name)
	{
		if (parent.name.Equals(name, StringComparison.OrdinalIgnoreCase))
		{
			return parent;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform child = FindDeepChild(parent.GetChild(i), name);
			if (child != null)
			{
				return child;
			}
		}
		return null;
	}
}
