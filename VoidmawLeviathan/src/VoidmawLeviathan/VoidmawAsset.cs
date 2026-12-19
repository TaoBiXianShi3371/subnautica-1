using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using ECCLibrary;
using ECCLibrary.Data;
using Nautilus.Assets;
using Nautilus.Handlers;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;

namespace VoidmawLeviathan;

public class VoidmawAsset : CreatureAsset
{
	private const string ClassId = "VoidmawLeviathan";

	private const string DisplayName = "Voidmaw Leviathan";

	private const string DisplayTooltip = "A colossal armored dragon leviathan from the abyssal midnight zones.";

	private const string EncyclopediaText = "CLASSIFICATION: Abyssal Apex Leviathan  |  LENGTH: 65–78 m  |  THREAT LEVEL: CRITICAL\n\nA colossal, heavily armored serpentine leviathan adapted to the crushing hydrostatic pressures and pitch darkness of Planet 4546B's deepest oceanic trenches.\n\n1. Split Hydraulic Mandibles & Light-Trap Gullet:\nUnlike conventional hinged jaws, the lower mandible is divided along the symphysis into two independently actuated lateral arms armed with recurved, bone-ivory fangs. During threat displays and lunges, the jaws flare diagonally outward before clamping shut like hydraulic shears—capable of seizing Seamoth submersibles and PRAWN Exosuits whole. The inner gullet is lined with ultra-matte pigment tissue absorbing over 99% of incident light, rendering the open maw invisible in abyssal darkness until impact.\n\n2. Inter-Rib Bio-Plasma Chambers (Thermal Scan Analysis):\nPositioned between the external thoracic ribs are translucent, magenta-cyan luminescent sacs housing dense colonies of symbiotic electro-phototrophic microbes. Bio-electric waveform readings indicate these chambers function as high-output metabolic capacitors, storing burst energy to power explosive ambush lunges and hydraulic jaw strikes.\n\n3. Mineralized Obsidian-Violet Dermal Plating (Materials Sample 20-8):\nMicro-structural analysis reveals overlapping chitinous dragon scales reinforced with silicate lattices and trace titanium compounds, irrigated by fine cyan bio-capillaries. This composite armor withstands extreme trench pressure while deflecting physical hull impacts and standard defensive ordnance.\n\n4. Electro-Receptive Snout Pores & Acoustic Crest:\nRows of glowing cyan ampullary pores along the rostrum and brow ridges act as hyper-sensitive passive electro-receptors, detecting Cyclops powerplants, submersible thrusters, and bio-electric heartbeats across hundreds of meters of zero-visibility water. Six swept cranial crest horns stabilize the head while thrashing captured prey and focus low-frequency infrasonic roars that disorient nearby fauna.\n\n5. Ventral Sensory Filaments & 24-Segment Locomotion:\nFour ribbon-like ventral whiskers trail beneath the chest to read subtle hydrodynamic wakes and thermal currents. Swept pectoral fins enable silent gliding along cliff drop-offs, while a 24-vertebra articulated spine and multi-lobed caudal fan generate deceptive agility for an organism of this mass.\n\n6. Behavioral Ecology:\nSolitary and fiercely territorial, inhabiting deep canyons, reef drop-offs, and the Crater Edge. Hunts primarily by ambush from below, using faint bioluminescent pulses to lure curious deep-sea predators within jaw reach.\n\nAssessment: Extreme danger — avoid direct engagement. Cut external floodlights, engage Cyclops Silent Running, and deploy creature decoys. If seized inside a Seamoth, discharge the Perimeter Defense System immediately: high-voltage shocks overload the leviathan's rostral electro-receptors and force it to release the hull.";

	private const string EncyclopediaTextPolish = "KLASYFIKACJA: Abysalny Lewiatan Szczytowy  |  DŁUGOŚĆ: 65–78 m  |  ZAGROŻENIE: KRYTYCZNE\n\nKolosalny, ciężko opancerzony smoczy lewiatan przystosowany do miażdżącego ciśnienia hydrostatycznego oraz absolutnego mroku najgłębszych rowów oceanicznych planety 4546B.\n\n1. Rozszczepione Szczęki Hydrauliczne i Czarna Gardziel:\nW przeciwieństwie do typowych szczęk zawiasowych, żuchwa Voidmawa jest rozdzielona na dwie niezależne, hydraulicznie napędzane połowy uzbrojone w zakrzywione kły o barwie kości słoniowej. Podczas ryku i ataku szczęki rozwierają się szeroko po skosie, po czym zatrzaskują jak przemysłowe nożyce — bez trudu chwytając i potrząsając całym Seamothem lub kombinezonem PRAWN. Wnętrze gardzieli wyściela ultramatowa tkanka pochłaniająca ponad 99% światła, dzięki czemu otwarta paszcza pozostaje w ciemności całkowicie niewidoczna aż do chwili uderzenia.\n\n2. Komory Bio-Plazmowe Między Żebrami (Analiza Skanu Termicznego):\nPomiędzy zewnętrznymi łukami żebrowymi tułowia znajdują się półprzezroczyste worki błoniaste jarzące się neonową magentą i błękitem. Wykresy bioelektryczne wskazują, że są to naturalne kondensatory metaboliczne wypełnione symbiotycznymi mikroorganizmami elektroluminescencyjnymi — gromadzą one ładunek energetyczny uwalniany gwałtownie podczas błyskawicznych zrywów pościgowych i zacisku szczęk.\n\n3. Zmineralizowany Obsydianowo-Fioletowy Pancerz (Próbka Materiałowa 20-8):\nBadanie mikrostruktury wykazało zachodzące na siebie smocze łuski z chityny wzmocnionej siatką krzemianową oraz związkami tytanu, poprzecinane gęstą siecią cyjanowych mikro-kapilar. Pancerz ten znosi ekstremalne ciśnienie głębinowe i skutecznie rykoszetuje uderzenia mechaniczne.\n\n4. Pory Elektrorecepcyjne Pysku i Grzebień Akustyczny:\nRzędy świecących na cyjanowo porów ampułkowych wzdłuż pyska i łuków brwiowych działają jak ultraczułe elektroreceptory, wykrywające pracę reaktorów Cyklopa, silników Seamotha oraz impulsy nerwowe ofiar z odległości setek metrów przy zerowej widoczności. Sześć wysokich rogów grzebieniowych stabilizuje głowę podczas szarpania zdobyczy i skupia infradźwiękowy ryk ogłuszający mniejszą faunę.\n\n5. Wąsy Czuciowe i 24-Segmentowa Lokomocja:\nCztery długie, wstęgowate wąsy podbrzuszne odczytują najdrobniejsze zawirowania wody oraz ślady termiczne śrub napędowych. Skrzydlate płetwy piersiowe umożliwiają bezgłośne szybowanie wzdłuż pionowych ścian kanionów, a elastyczny, 24-kręgowy kręgosłup zakończony wielopłatowym ogonem zapewnia zdumiewającą zwrotność.\n\n6. Ekologia i Terytorializm:\nSamotniczy, skrajnie terytorialny drapieżnik zasiedlający głębokie kaniony, uskoki rafowe oraz Krawędź Krateru (Void). Poluje z zasadzki z głębi toni, używając pulsującej bioluminescencji jako przynęty wabiącej mniejsze drapieżniki prosto w zasięg szczęk.\n\nOcena zagrożenia: Ekstremalne niebezpieczeństwo — unikać konfrontacji. Wyłączyć reflektory zewnętrzne, włączyć Bieg Cichy (Silent Running) na Cyklopie i używać wabików akustycznych. W razie pochwycenia Seamotha natychmiast użyć Systemu Obrony Obwodowej (Perimeter Defense) — wyładowanie elektryczne przeciąża czułe elektroreceptory na pysku lewiatana, zmuszając go do puszczenia pojazdu.";

	private readonly AssetBundle _bundle;

	public static bool HasCustomRoarSound;

	public VoidmawAsset(AssetBundle bundle)
		: base(PrefabInfo.WithTechType(ClassId, DisplayName, DisplayTooltip, "English", true, null))
	{
		_bundle = bundle;
	}

	protected override CreatureTemplate CreateTemplate()
	{
		CreatureTemplate template = new CreatureTemplate(_bundle.LoadAsset<GameObject>("Voidmaw_Prefab"), BehaviourType.Leviathan, EcoTargetType.Leviathan, 15000f);
		template.LiveMixinData = CreatureDataUtils.CreateLiveMixinData(8500f, false, true, false);
		template.SizeDistribution = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1.2f));
		template.EyeFOV = -0.85f;
		template.BehaviourLODData = new BehaviourLODData(90f, 280f, 550f);
		template.LocomotionData = new LocomotionData(18f, 0.65f, 2.2f, 0.5f, false, false, false);
		template.SwimBehaviourData = new SwimBehaviourData(1.2f);
		template.SwimRandomData = new SwimRandomData(0.1f, 14f, new Vector3(50f, 12f, 50f), 5f, 1f, true);
		template.StayAtLeashData = new StayAtLeashData(0.2f, 15f, 120f, 1f, 3f);
		template.AvoidTerrainData = new AvoidTerrainData(0.72f, 15f, 30f, 36f, 0.5f, 10f);
		template.AttackLastTargetData = new AttackLastTargetData(0.88f, 17.5f, 0.4f, 12f, 6f, 4f, 16f, true);
		template.AggressiveToPilotingVehicleData = new AggressiveToPilotingVehicleData(95f, 2f, 1f);
		template.AttackCyclopsData = new AttackCyclopsData(0.95f, 20f, 140f, 0.5f, 4f, 0.01f, 0.5f);
		template.AddAggressiveWhenSeeTargetData(new AggressiveWhenSeeTargetData(EcoTargetType.Shark, 2.5f, 90f, 2, true, false, 0f, 0f));
		template.AddAggressiveWhenSeeTargetData(new AggressiveWhenSeeTargetData(EcoTargetType.MediumFish, 1.5f, 40f, 1, true, false, 0.35f, 0f));
		template.AddAggressiveWhenSeeTargetData(new AggressiveWhenSeeTargetData(EcoTargetType.SmallFish, 1.2f, 30f, 1, true, false, 0.5f, 0f));
		template.AnimateByVelocityData = new AnimateByVelocityData(20f, 25f, 30f, false, 0.5f);
		template.ScannerRoomScannable = true;
		template.Mass = 15000f;
		template.CellLevel = LargeWorldEntity.CellLevel.VeryFar;
		return template;
	}

	protected override IEnumerator ModifyPrefab(GameObject prefab, CreatureComponents components)
	{
		Transform model = prefab.transform.Find("Model");
		Transform head = FindDeepChild(prefab.transform, "Head");
		Transform snout = FindDeepChild(prefab.transform, "Snout") ?? head ?? prefab.transform;
		if (model != null && head != null)
		{
			Vector3 headLocal = prefab.transform.InverseTransformPoint(head.position);
			if (Mathf.Abs(headLocal.z) > 2f)
			{
				model.localPosition -= new Vector3(0f, 0f, headLocal.z);
			}
		}
		CapsuleCollider capsule = prefab.GetComponent<CapsuleCollider>();
		if (capsule == null)
		{
			capsule = prefab.AddComponent<CapsuleCollider>();
		}
		capsule.direction = 2;
		capsule.radius = 3f;
		capsule.height = 10f;
		capsule.center = new Vector3(0f, 0f, -1f);
		string[] jawNames = new string[4] { "Jaw_Base.L", "Jaw_Base.R", "Jaw_1.L", "Jaw_1.R" };
		foreach (string jawName in jawNames)
		{
			Transform jaw = FindDeepChild(prefab.transform, jawName);
			if (jaw != null)
			{
				Collider jawCollider = jaw.GetComponent<Collider>();
				if (jawCollider != null && !jawCollider.isTrigger)
				{
					jawCollider.enabled = false;
				}
			}
		}
		GameObject mouthTriggerObject = null;
		Transform mouthTrigger = FindDeepChild(prefab.transform, "MouthTrigger");
		if (mouthTrigger != null)
		{
			mouthTriggerObject = mouthTrigger.gameObject;
			SphereCollider sphere = mouthTriggerObject.GetComponent<SphereCollider>();
			if (sphere != null)
			{
				float scale = Mathf.Max(0.01f, mouthTrigger.lossyScale.x);
				sphere.radius = 4.2f / scale;
			}
		}
		VoidmawStaticObstacleAvoidance avoidance = prefab.AddComponent<VoidmawStaticObstacleAvoidance>();
		avoidance.evaluatePriority = 0.68f;
		Transform spine1 = FindDeepChild(prefab.transform, "Spine1");
		if (spine1 != null)
		{
			TrailManagerBuilder trailBuilder = new TrailManagerBuilder(components, spine1, 7f, 2.8f);
			List<Transform> trails = new List<Transform>();
			for (int i = 2; i <= 24; i++)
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
		VoidmawSpineDynamics spineDynamics = prefab.AddComponent<VoidmawSpineDynamics>();
		spineDynamics.InitializeBones(prefab.transform);
		VoidmawAttackBehavior attack = prefab.AddComponent<VoidmawAttackBehavior>();
		attack.mouthTransform = snout;
		attack.headTransform = head ?? snout;
		attack.spineDynamics = spineDynamics;
		if (mouthTriggerObject != null)
		{
			VoidmawMouthTrigger trigger = mouthTriggerObject.AddComponent<VoidmawMouthTrigger>();
			trigger.attack = attack;
		}
		yield break;
	}

	protected override void ApplyMaterials(GameObject prefab)
	{
		Texture specGlossMap = null;
		Texture bumpMap = null;
		Texture emissionMap = null;
		Renderer[] renderers = prefab.GetComponentsInChildren<Renderer>(true);
		for (int i = 0; i < renderers.Length; i++)
		{
			Material[] sharedMaterials = renderers[i].sharedMaterials;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				Material material = sharedMaterials[j];
				if (material == null)
				{
					continue;
				}
				if (specGlossMap == null && material.HasProperty("_SpecGlossMap"))
				{
					specGlossMap = material.GetTexture("_SpecGlossMap");
				}
				if (bumpMap == null && material.HasProperty("_BumpMap"))
				{
					bumpMap = material.GetTexture("_BumpMap");
				}
				if (emissionMap == null && material.HasProperty("_EmissionMap"))
				{
					emissionMap = material.GetTexture("_EmissionMap");
				}
			}
		}
		MaterialUtils.ApplySNShaders(prefab, 6.8f, 1.15f, 0.88f,
			new DoubleSidedModifier(MaterialUtils.MaterialType.Opaque),
			new GlowStrengthNightModifier(1.05f, 0.8f));
		renderers = prefab.GetComponentsInChildren<Renderer>(true);
		for (int k = 0; k < renderers.Length; k++)
		{
			Material[] sharedMaterials2 = renderers[k].sharedMaterials;
			for (int l = 0; l < sharedMaterials2.Length; l++)
			{
				Material material2 = sharedMaterials2[l];
				if (material2 == null)
				{
					continue;
				}
				if (specGlossMap != null && material2.HasProperty("_SpecTex"))
				{
					material2.SetTexture("_SpecTex", specGlossMap);
					material2.EnableKeyword("MARMO_SPECMAP");
				}
				if (bumpMap != null && material2.HasProperty("_BumpMap"))
				{
					material2.SetTexture("_BumpMap", bumpMap);
					material2.EnableKeyword("MARMO_NORMALMAP");
				}
				if (emissionMap != null && material2.HasProperty("_Illum"))
				{
					material2.SetTexture("_Illum", emissionMap);
					material2.EnableKeyword("MARMO_EMISSION");
				}
				if (material2.HasProperty("_Fresnel"))
				{
					material2.SetFloat("_Fresnel", 0.34f);
				}
				if (material2.HasProperty("_SpecInt"))
				{
					material2.SetFloat("_SpecInt", 1.15f);
				}
				if (material2.HasProperty("_Shininess"))
				{
					material2.SetFloat("_Shininess", 6.8f);
				}
			}
		}
	}

	protected override void PostRegister()
	{
		string directory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		string assetsPath = Path.Combine(directory, "Assets");
		string[] imageNames = new string[4] { "voidmaw.pda.png", "voidmaw_ency.png", "voidmaw.png", "ency.png" };
		Texture2D pdaTexture = null;
		Sprite pdaSprite = null;
		foreach (string imageName in imageNames)
		{
			string imagePath = Path.Combine(assetsPath, imageName);
			if (!File.Exists(imagePath))
			{
				imagePath = Path.Combine(directory, imageName);
			}
			if (File.Exists(imagePath))
			{
				pdaTexture = ImageUtils.LoadTextureFromFile(imagePath, TextureFormat.BC7);
				if (pdaTexture != null)
				{
					pdaSprite = ImageUtils.LoadSpriteFromTexture(pdaTexture);
					break;
				}
			}
		}
		CreatureDataUtils.AddCreaturePDAEncyclopediaEntry(this, "Lifeforms/Fauna/Leviathans", DisplayName, EncyclopediaText, 5f, pdaTexture, pdaSprite);
		string[] soundNames = new string[4] { "roar.wav", "mixkit-zombie-monster-growl-1973.wav", "roar.mp3", "roar.ogg" };
		foreach (string soundName in soundNames)
		{
			string soundPath = Path.Combine(assetsPath, soundName);
			if (!File.Exists(soundPath))
			{
				soundPath = Path.Combine(directory, soundName);
			}
			if (File.Exists(soundPath))
			{
				CustomSoundHandler.RegisterCustomSound("voidmaw_roar", soundPath, AudioUtils.BusPaths.UnderwaterCreatures, AudioUtils.StandardSoundModes_3D);
				HasCustomRoarSound = true;
				break;
			}
		}
		LanguageHandler.SetTechTypeName(TechType, DisplayName, "English");
		LanguageHandler.SetTechTypeTooltip(TechType, DisplayTooltip, "English");
		LanguageHandler.SetLanguageLine("Ency_" + ClassID, DisplayName, "English");
		LanguageHandler.SetLanguageLine("EncyDesc_" + ClassID, EncyclopediaText, "English");
		LanguageHandler.SetTechTypeName(TechType, "Lewiatan Voidmaw", "Polish");
		LanguageHandler.SetTechTypeTooltip(TechType, "Kolosalny, opancerzony smoczy lewiatan z najgłębszych otchłani morskich.", "Polish");
		LanguageHandler.SetLanguageLine("Ency_" + ClassID, "Lewiatan Voidmaw", "Polish");
		LanguageHandler.SetLanguageLine("EncyDesc_" + ClassID, EncyclopediaTextPolish, "Polish");
		if (ModConfig.Instance == null || ModConfig.Instance.SpawnNorthernBloodKelp)
		{
			CoordinatedSpawnsHandler.RegisterCoordinatedSpawn(new SpawnInfo(TechType, new Vector3(-580f, -380f, 1380f)));
		}
		if (ModConfig.Instance == null || ModConfig.Instance.SpawnDeepGrandReef)
		{
			CoordinatedSpawnsHandler.RegisterCoordinatedSpawn(new SpawnInfo(TechType, new Vector3(-780f, -300f, -1380f)));
		}
		if (ModConfig.Instance == null || ModConfig.Instance.SpawnBulbZone)
		{
			CoordinatedSpawnsHandler.RegisterCoordinatedSpawn(new SpawnInfo(TechType, new Vector3(1320f, -160f, 580f)));
		}
		if (ModConfig.Instance == null || ModConfig.Instance.SpawnCrashZoneTrench)
		{
			CoordinatedSpawnsHandler.RegisterCoordinatedSpawn(new SpawnInfo(TechType, new Vector3(1280f, -210f, -950f)));
		}
		if (ModConfig.Instance == null || ModConfig.Instance.SpawnCraterEdgeVoid)
		{
			CoordinatedSpawnsHandler.RegisterCoordinatedSpawn(new SpawnInfo(TechType, new Vector3(150f, -320f, -1850f)));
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
