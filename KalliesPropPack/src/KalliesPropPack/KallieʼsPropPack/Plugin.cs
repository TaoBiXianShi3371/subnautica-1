using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using KallieʼsPropPack.PrefabLoading;
using KallieʼsPropPack.Prefabs;
using KallieʼsPropPack.Prefabs.Corpses;
using KallieʼsPropPack.Prefabs.Grasses;
using KallieʼsPropPack.Prefabs.Ice;
using KallieʼsPropPack.Prefabs.Kelp;
using KallieʼsPropPack.Prefabs.Lab;
using KallieʼsPropPack.Prefabs.Precursor;
using KallieʼsPropPack.Prefabs.SingleCellLandscape;
using KallieʼsPropPack.Prefabs.Trees;
using KallieʼsPropPack.Prefabs.VFX;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Handlers;
using Nautilus.Utility;
using Newtonsoft.Json;
using UnityEngine;

using CellLevel = LargeWorldEntity.CellLevel;
using WaitScreenTask = Nautilus.Handlers.WaitScreenHandler.WaitScreenTask;

using Object = UnityEngine.Object;

namespace KallieʼsPropPack;

[BepInPlugin("com.lee23.kalliesproppack", "Kallie's Prop Pack", "1.3.18")]
[BepInDependency("com.snmodding.nautilus", "1.0.0.53")]
public class Plugin : BaseUnityPlugin
{
	private bool _initializedPrefabs;

	public static ManualLogSource Logger { get; private set; }

	private static Assembly Assembly { get; } = Assembly.GetExecutingAssembly();


	internal static AssetBundle Bundle { get; private set; }

	private void Awake()
	{
		Logger = base.Logger;
		Localization.Register();
		WaitScreenHandler.RegisterEarlyLoadTask("Kallie's Prop Pack", (Action<WaitScreenTask>)InitializePrefabs, (string)null);
		try
		{
			Harmony.CreateAndPatchAll(Assembly, "com.lee23.kalliesproppack");
		}
		catch (Exception ex)
		{
			Logger.LogError("Harmony patching failed: " + ex);
		}
		Logger.LogInfo((object)"Plugin com.lee23.kalliesproppack is loaded!");
	}

	private void InitializePrefabs(WaitScreenTask task)
	{
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected O, but got Unknown
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Expected O, but got Unknown
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Expected O, but got Unknown
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Expected O, but got Unknown
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Expected O, but got Unknown
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Expected O, but got Unknown
		//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0668: Unknown result type (might be due to invalid IL or missing references)
		//IL_067c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0728: Unknown result type (might be due to invalid IL or missing references)
		//IL_073c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0768: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0800: Unknown result type (might be due to invalid IL or missing references)
		//IL_082c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_0884: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0908: Unknown result type (might be due to invalid IL or missing references)
		//IL_0934: Unknown result type (might be due to invalid IL or missing references)
		//IL_0960: Unknown result type (might be due to invalid IL or missing references)
		//IL_098c: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a10: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef9: Expected O, but got Unknown
		//IL_0f01: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0d: Expected O, but got Unknown
		//IL_0f0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f24: Expected O, but got Unknown
		//IL_0f5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fce: Expected O, but got Unknown
		//IL_0fd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe2: Expected O, but got Unknown
		//IL_0fe4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff9: Expected O, but got Unknown
		if (!_initializedPrefabs)
		{
			_initializedPrefabs = true;
			Bundle = AssetBundleLoadingUtils.LoadFromAssetsFolder(Assembly, "kalliesproppack");
			PropPackAudio.RegisterAudio();
			PurplePineTree.Register();
			(string, string)[] array = new(string, string)[13]
			{
				("Kallies_KelpRoot_Small_01", "4bfe1877-1b83-4d5d-9470-3bb2d5f389cc"),
				("Kallies_KelpRoot_Large_03_Light", "5beba896-bccf-4993-8bcb-1cdabb68e706"),
				("Kallies_KelpRoot_Small_02", "a0c5b949-22a4-4899-9c51-64ccce6956bc"),
				("Kallies_KelpRoot_Small_03", "a0cbac2e-f86d-4ab0-a090-8115f5196f7c"),
				("Kallies_KelpRoot_Large_01", "abe572e9-126b-43eb-bf5c-4edf9ec365c1"),
				("Kallies_KelpRoot_Large_02_Light", "b0cae640-b155-4bac-9ed5-29ba64a1ee9f"),
				("Kallies_KelpRoot_Small_05", "cd004d89-f798-40d0-bf65-ee4c1c48700c"),
				("Kallies_KelpRoot_Small_04", "d8efe522-5355-48b8-b4fb-4d077bbc621d"),
				("Kallies_KelpRoot_Large_01_Light", "da7341c3-e6a3-4cd3-ad57-49a4dc732ac9"),
				("Kallies_KelpRoot_Large_04_Light", "db79ee0b-65e9-4ea1-8b8b-948bbae128f7"),
				("Kallies_KelpRoot_Large_03", "e3fd373d-6ecc-497a-b396-816f3cb5f9b6"),
				("Kallies_KelpRoot_Large_04", "e40daa31-8eb8-463a-b91a-d3aedb631744"),
				("Kallies_KelpRoot_Large_02", "f0a54d9a-7717-473f-8450-5ff24824ed7e")
			};
			(string, string)[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				(string, string) tuple = array2[i];
				KelpRoot kelpRoot = new KelpRoot(tuple.Item1, tuple.Item2);
				kelpRoot.Register();
			}
			HangingCreepvineSeedCluster.Register();
			KelpLights.Register();
			WaterscapeVolume.Settings val = BiomeUtils.CreateBiomeSettings(new Vector3(17f, 14f, 8f), 0.4f, new Color(1f, 1f, 1f, 1f), 1.3f, new Color(0.3f, 0.4f, 0.3f), 0.3f, 25f, 0f, 1f, 27f);
			BiomeHandler.RegisterBiome("lushcave", val, new BiomeHandler.SkyReference("SkyMushroomForestCave"));
			CustomPrefab val2 = new CustomPrefab(PrefabInfo.WithTechType("LushCaveVolume", false, (Assembly)null));
			AtmosphereVolumeTemplate gameObject = new AtmosphereVolumeTemplate(val2.Info, (AtmosphereVolumeTemplate.VolumeShape)0, "lushcave", 25, (CellLevel)2);
			BiomeHandler.AddBiomeAmbience("lushcave", AudioUtils.GetFmodAsset("LushCaveAmbience", (string)null), (FMODGameParams.InteriorState)1);
			val2.SetGameObject((PrefabTemplate)(object)gameObject);
			val2.Register();
			WaterscapeVolume.Settings val3 = BiomeUtils.CreateBiomeSettings(new Vector3(17f, 14f, 8f), 2f, new Color(1f, 1f, 1f, 1f), 3f, new Color(0.3f, 0.6f, 0.6f), 1f, 2f, 0f, 2f, 24f);
			BiomeHandler.RegisterBiome("lushcave_brine", val3, new BiomeHandler.SkyReference("SkyMushroomForestCave"));
			new LushCaveBrine("LushCaveBrine", "d931cce0-b6b3-4f70-aa08-e1ed5ef12b29", "KallieʼsPropPack/Kelp").Register();
			HangingSeaweedFix.Register();
			PrefabInfo val4 = PrefabInfo.WithTechType("Kallies_Sandpile", false, (Assembly)null);
			CustomPrefab val5 = new CustomPrefab((val4).WithFileName("KallieʼsPropPack/Cave/Sandpile"));
			val5.SetGameObject((PrefabTemplate)new CloneTemplate(val5.Info, "9130679a-3a85-4003-b779-92233fbbeed4")
			{
				ModifyPrefab = delegate(GameObject obj)
				{
					Object.DestroyImmediate((Object)(object)obj.GetComponentInChildren<PrecursorAquariumSand>(true));
					Object.DestroyImmediate((Object)(object)obj.GetComponentInChildren<VFXController>(true));
				}
			});
			val5.Register();
			ColoredGrass[] array3 = new ColoredGrass[49]
			{
				new ColoredGrass("Kallie_Grass_CoralGrass_BloodOrange", "aa1abbb9-716c-44b8-a2b8-cb4d9d0f22bb").WithColor(new Color(0.816f, 0f, 0f), new Color(0.86f, 1f, 0.476f)),
				new ColoredGrass("Kallie_Grass_CoralGrass_Red", "aa1abbb9-716c-44b8-a2b8-cb4d9d0f22bb").WithColor(new Color(0.816f, 0f, 0.33f), new Color(0.857f, 0.1f, 0.38f)),
				new ColoredGrass("Kallie_Grass_CoralGrass_Green", "aa1abbb9-716c-44b8-a2b8-cb4d9d0f22bb").WithColor(new Color(0.2f, 0.52f, 0.62f), new Color(0.2f, 0.67f, 0.38f)),
				new ColoredGrass("Kallie_Grass_CoralGrass_Lime", "aa1abbb9-716c-44b8-a2b8-cb4d9d0f22bb").WithColor(new Color(0.34f, 0.57f, 0.57f), new Color(0.63f, 1f, 0.38f)),
				new ColoredGrass("Kallie_Grass_CoralGrass_Orange", "aa1abbb9-716c-44b8-a2b8-cb4d9d0f22bb").WithColor(new Color(1.5f, 0.57f, 0.57f), new Color(0.96f, 0.19f, 0.38f)),
				new ColoredGrass("Kallie_Grass_CoralGrass_Purple", "aa1abbb9-716c-44b8-a2b8-cb4d9d0f22bb").WithColor(new Color(0.71f, 0f, 1.8f), new Color(0.95f, 0f, 1f)),
				new ColoredGrass("Kallie_Grass_Kelp_01_Faded", "880b59b7-8fd6-412f-bbcb-a4260b263124").WithColor(new Color(1.3f, 0.71f, 1f), new Color(1.2f, 0.71f, 1f)),
				new ColoredGrass("Kallie_Grass_Kelp_01_Amber", "880b59b7-8fd6-412f-bbcb-a4260b263124").WithColor(new Color(1.8f, 0.71f, 1f), new Color(2f, 0.7f, 1f)),
				new ColoredGrass("Kallie_Grass_Kelp_01_Red", "880b59b7-8fd6-412f-bbcb-a4260b263124").WithColor(new Color(2f, 0.2f, 1f), new Color(1.5f, 0.2f, 1f)),
				new ColoredGrass("Kallie_Grass_Kelp_01_Withered", "880b59b7-8fd6-412f-bbcb-a4260b263124").WithColor(new Color(0.95f, 0.285f, 1f), new Color(1f, 1.3f, 1f)),
				new ColoredGrass("Kallie_Grass_Kelp_01_Yellow", "880b59b7-8fd6-412f-bbcb-a4260b263124").WithColor(new Color(3f, 1f, 1f), new Color(3f, 1f, 1f)),
				new ColoredGrass("Kallie_Grass_Kelp_02_Faded", "bac42c90-8995-439f-be2f-29a6d164c82a").WithColor(new Color(1.3f, 0.71f, 1f), new Color(1.2f, 0.71f, 1f)),
				new ColoredGrass("Kallie_Grass_Kelp_02_Amber", "bac42c90-8995-439f-be2f-29a6d164c82a").WithColor(new Color(1.8f, 0.71f, 1f), new Color(2f, 0.7f, 1f)),
				new ColoredGrass("Kallie_Grass_Kelp_02_Red", "bac42c90-8995-439f-be2f-29a6d164c82a").WithColor(new Color(2f, 0.2f, 1f), new Color(1.5f, 0.2f, 1f)),
				new ColoredGrass("Kallie_Grass_Kelp_02_Withered", "bac42c90-8995-439f-be2f-29a6d164c82a").WithColor(new Color(0.95f, 0.285f, 1f), new Color(1f, 1.3f, 1f)),
				new ColoredGrass("Kallie_Grass_Kelp_02_Yellow", "bac42c90-8995-439f-be2f-29a6d164c82a").WithColor(new Color(3f, 1f, 1f), new Color(3f, 1f, 1f)),
				new ColoredGrass("Kallie_Grass_Anemone_Red", "72e64ce2-eb55-4e09-955e-684c809f9038").WithColor(new Color(0.45f, 0.05f, 0.25f)),
				new ColoredGrass("Kallie_Grass_Anemone_DarkBlue", "72e64ce2-eb55-4e09-955e-684c809f9038").WithColor(new Color(0f, 0.1f, 1f)),
				new ColoredGrass("Kallie_Grass_Anemone_Purple", "72e64ce2-eb55-4e09-955e-684c809f9038").WithColor(new Color(0.2f, 0.05f, 1f)),
				new ColoredGrass("Kallie_Grass_Anemone_Pink", "72e64ce2-eb55-4e09-955e-684c809f9038").WithColor(new Color(0.5f, 0.05f, 0.5f)),
				new ColoredGrass("Kallie_Grass_Anemone_Salmon", "72e64ce2-eb55-4e09-955e-684c809f9038").WithColor(new Color(0.5f, 0.17f, 0.5f)),
				new ColoredGrass("Kallie_Grass_Anemone_Orange", "72e64ce2-eb55-4e09-955e-684c809f9038").WithColor(new Color(0.5f, 0.31f, 0.5f)),
				new ColoredGrass("Kallie_Grass_Anemone_Realistic", "72e64ce2-eb55-4e09-955e-684c809f9038").WithColor(new Color(0.23f, 0.28f, 0.05f)),
				new ColoredGrass("Kallie_Grass_Anemone_Turquoise", "72e64ce2-eb55-4e09-955e-684c809f9038").WithColor(new Color(0f, 0.5f, 1f)),
				new ColoredGrass("Kallie_Grass_Anemone_LightBlue", "72e64ce2-eb55-4e09-955e-684c809f9038").WithColor(new Color(0f, 0.4f, 1.5f)),
				new ColoredGrass("Kallie_Grass_Anemone_Green", "72e64ce2-eb55-4e09-955e-684c809f9038").WithColor(new Color(0.12f, 0.4f, 0.5f)),
				new ColoredGrass("Kallie_Grass_Anemone_White", "72e64ce2-eb55-4e09-955e-684c809f9038").WithColor(new Color(0.38f, 0.4f, 1.25f)),
				new ColoredGrass("Kallie_Grass_Anemone_Gray", "72e64ce2-eb55-4e09-955e-684c809f9038").WithColor(new Color(0.19f, 0.19f, 0.5f)),
				new ColoredGrass("Kallie_Grass_Bush1_Pink", "b41f71d6-d9d5-411d-8726-e8433b181480").WithColor(new Color(1f, 1f, 1f)),
				new ColoredGrass("Kallie_Grass_Bush1_Lime", "b41f71d6-d9d5-411d-8726-e8433b181480").WithColor(new Color(1f, 2f, 1f)),
				new ColoredGrass("Kallie_Grass_Bush1_Purple", "b41f71d6-d9d5-411d-8726-e8433b181480").WithColor(new Color(1f, 1f, 2f)),
				new ColoredGrass("Kallie_Grass_Bush1_RoyalPurple", "b41f71d6-d9d5-411d-8726-e8433b181480").WithColor(new Color(0.42f, 0.29f, 0.71f)),
				new ColoredGrass("Kallie_Grass_Bush1_Red", "b41f71d6-d9d5-411d-8726-e8433b181480").WithColor(new Color(1f, 0.2f, 0.2f)),
				new ColoredGrass("Kallie_Grass_Bush1_Orange", "b41f71d6-d9d5-411d-8726-e8433b181480").WithColor(new Color(1f, 0.277f, 0.2f)),
				new ColoredGrass("Kallie_Grass_Bush1_Blue", "b41f71d6-d9d5-411d-8726-e8433b181480").WithColor(new Color(0.14f, 0.57f, 1.4f)),
				new ColoredGrass("Kallie_Grass_Bush1_Green", "b41f71d6-d9d5-411d-8726-e8433b181480").WithColor(new Color(0.48f, 1.5f, 0.86f)),
				new ColoredGrass("Kallie_Grass_Bush1_Seafoam", "b41f71d6-d9d5-411d-8726-e8433b181480").WithColor(new Color(0.48f, 1f, 0.86f)),
				new ColoredGrass("Kallie_Grass_Bush2_Red", "eb5ea858-930d-4272-91b5-e9ebe2286ca8").WithColor(new Color(1f, 1f, 1f)),
				new ColoredGrass("Kallie_Grass_Bush2_DarkGreen", "eb5ea858-930d-4272-91b5-e9ebe2286ca8").WithColor(new Color(0.29f, 1f, 0.5f)),
				new ColoredGrass("Kallie_Grass_Bush2_Green", "eb5ea858-930d-4272-91b5-e9ebe2286ca8").WithColor(new Color(0.33f, 1f, 0.24f)),
				new ColoredGrass("Kallie_Grass_Bush2_LushGreen", "eb5ea858-930d-4272-91b5-e9ebe2286ca8").WithColor(new Color(0.3f, 2f, 0.3f)),
				new ColoredGrass("Kallie_Grass_Bush2_Yellow", "eb5ea858-930d-4272-91b5-e9ebe2286ca8").WithColor(new Color(1f, 2f, 0.3f)),
				new ColoredGrass("Kallie_Grass_Bush2_Orange", "eb5ea858-930d-4272-91b5-e9ebe2286ca8").WithColor(new Color(0.95f, 1f, 0.24f)),
				new ColoredGrass("Kallie_Grass_Bush2_DarkRed", "eb5ea858-930d-4272-91b5-e9ebe2286ca8").WithColor(new Color(0.8f, 0.05f, 0.24f)),
				new ColoredGrass("Kallie_Grass_Bush2_Purple", "eb5ea858-930d-4272-91b5-e9ebe2286ca8").WithColor(new Color(0.76f, 0.04f, 1f)),
				new ColoredGrass("Kallie_Grass_Bush2_Gray", "eb5ea858-930d-4272-91b5-e9ebe2286ca8").WithColor(new Color(0.48f, 0.86f, 1f)),
				new ColoredGrass("Kallie_Grass_Bush2_Amber", "eb5ea858-930d-4272-91b5-e9ebe2286ca8").WithColor(new Color(0.62f, 1f, 0f)),
				new ColoredGrass("Kallie_Grass_Bush2_Blue", "eb5ea858-930d-4272-91b5-e9ebe2286ca8").WithColor(new Color(0.19f, 0.8f, 3f)),
				new ColoredGrass("Kallie_Grass_Bush2_GrandReefBlue", "eb5ea858-930d-4272-91b5-e9ebe2286ca8").WithColor(new Color(0.19f, 0.8f, 1.4f))
			};
			ColoredGrass[] array4 = array3;
			foreach (ColoredGrass coloredGrass in array4)
			{
				coloredGrass.Register();
			}
			new SingleCellGround("Kallies_SingleCellGround", (CellLevel)1, baseIsRock: false).Register();
			new SingleCellGround("Kallies_SingleCellGround_LoadFar", (CellLevel)2, baseIsRock: false).Register();
			new SingleCellGround("Kallies_SingleCellGround_Rock", (CellLevel)1, baseIsRock: true).Register();
			new SingleCellGround("Kallies_SingleCellGround_Rock_LoadFar", (CellLevel)2, baseIsRock: true).Register();
			new SingleCellRib("Kallies_SingleCellRib_01", "4404f4f2-3d65-4338-adb3-a1a2e1f8fac5").Register();
			new SingleCellRib("Kallies_SingleCellRib_02", "6e37459e-d880-4da8-8dad-0cc10ff07f00").Register();
			new SingleCellRib("Kallies_SingleCellRib_03", "ee1807bf-6744-4fee-a66f-c71edc9e7fb6").Register();
			new SingleCellRib("Kallies_SingleCellRib_04", "33c31a89-9d3b-4717-ad26-4cc8106a1f24").Register();
			new SingleCellBlob("Kallies_SingleCell_Blob_Round", "SCL_Blob_Round").Register();
			new SingleCellBlob("Kallies_SingleCell_Blob_Flat", "SLC_Blob_Flat").Register();
			new SingleCellBlob("Kallies_SingleCell_Blob_Oblong", "SLC_Blob_Oblong").Register();
			new SingleCellBlob("Kallies_SingleCell_Blob_Tetrahedron", "SLC_Blob_Tetrahedron").Register();
			new SingleCellTentacle("Kallies_SingleCell_Tentacle_1", "SCL_Tentacle_Prefab_1").Register();
			new SingleCellTentacle("Kallies_SingleCell_Tentacle_2", "SCL_Tentacle_Prefab_2").Register();
			WaterscapeVolume.Settings val6 = BiomeUtils.CreateBiomeSettings(new Vector3(2.4f, 2.1f, 1.2f), 1f, new Color(0.5f, 1f, 1f, 1f), 1.5f, new Color(0.9f, 0.9f, 0.9f), 0.015f, 30f, 2f, 2f, 16f);
			BiomeHandler.RegisterBiome("singlecell", val6, new BiomeHandler.SkyReference("SkyMountains"));
			CustomPrefab val7 = new CustomPrefab(PrefabInfo.WithTechType("SCLVolume", false, (Assembly)null));
			AtmosphereVolumeTemplate gameObject2 = new AtmosphereVolumeTemplate(val7.Info, (AtmosphereVolumeTemplate.VolumeShape)1, "singlecell", 10, (CellLevel)2);
			BiomeHandler.AddBiomeAmbience("singlecell", AudioUtils.GetFmodAsset("SCL_Ambience", (string)null), (FMODGameParams.InteriorState)0);
			val7.SetGameObject((PrefabTemplate)(object)gameObject2);
			val7.Register();
			WaterscapeVolume.Settings val8 = BiomeUtils.CreateBiomeSettings(new Vector3(2.4f, 2.1f, 1f), 0.9f, new Color(0.4f, 0.7f, 1f, 1f), 1f, new Color(0.9f, 0.9f, 0.9f), 0.005f, 30f, 2f, 2f, -15f);
			BiomeHandler.RegisterBiome("frozensinglecell", val8, new BiomeHandler.SkyReference("SkyMountains"));
			CustomPrefab val9 = new CustomPrefab(PrefabInfo.WithTechType("FrozenSCLVolume", false, (Assembly)null));
			AtmosphereVolumeTemplate gameObject3 = new AtmosphereVolumeTemplate(val9.Info, (AtmosphereVolumeTemplate.VolumeShape)1, "frozensinglecell", 10, (CellLevel)2);
			BiomeHandler.AddBiomeAmbience("frozensinglecell", AudioUtils.GetFmodAsset("FrozenSCL_Ambience", (string)null), (FMODGameParams.InteriorState)0);
			val9.SetGameObject((PrefabTemplate)(object)gameObject3);
			val9.Register();
			string cloneClassId = "258d971e-48b1-4cef-955c-a0222586d0c5";
			string cloneClassId2 = "1607277c-65f8-4c82-b739-2c6fd937e0ee";
			string cloneClassId3 = "a84f22af-9802-49c2-92ff-5c58335593a1";
			string cloneClassId4 = "a19a9a9c-25db-4e90-aed4-643d62aa0a5b";
			string cloneClassId5 = "5ed66f98-b6fa-4c30-bd99-88638bad9442";
			StrippedPrecursorProp strippedPrecursorProp = new StrippedPrecursorProp("PrecursorGirder", cloneClassId, "Precursor_LostRiverBase_Warperlab/Precursor_LostRiverBase_Warperlab_ceiling_02 (2)/ProductionLineScan", StrippedPrecursorProp.CollisionsMode.None, zUp: false, (CellLevel)0)
			{
				ModifyPrefab = delegate(GameObject obj)
				{
					Transform child = obj.transform.GetChild(0);
					child.localPosition += new Vector3(8.5f, -2f, 0f);
				}
			};
			strippedPrecursorProp.Register();
			new StrippedPrecursorProp("PrecursorCeilingMolding1", cloneClassId, "Precursor_LostRiverBase_Warperlab/Precursor_LostRiverBase_Warperlab_ceiling_02 (7)/Precursor_LostRiverBase_Warperlab_ceiling_02_LOD1", StrippedPrecursorProp.CollisionsMode.None, zUp: true, (CellLevel)0).Register();
			new StrippedPrecursorProp("PrecursorCeilingTile1", cloneClassId, "Precursor_LostRiverBase_Warperlab/Precursor_LostRiverBase_Warperlab_ceiling_03 (3)/Precursor_LostRiverBase_Warperlab_ceiling_03_LOD1", StrippedPrecursorProp.CollisionsMode.BoundingBox, zUp: true, (CellLevel)0).Register();
			new StrippedPrecursorProp("PrecursorLongCeilingTile1", cloneClassId, "Precursor_LostRiverBase_Warperlab/Precursor_LostRiverBase_Warperlab_ceiling_03 (3)/Precursor_LostRiverBase_Warperlab_ceiling_05_LOD1", StrippedPrecursorProp.CollisionsMode.BoundingBox, zUp: true, (CellLevel)0).Register();
			new StrippedPrecursorProp("PrecursorCeilingTile2", cloneClassId2, "Precursor_LostRiverBase_ObservationRoom_instances/Precursor_LostRiverBase_ObservationRoom/Precursor_LostRiverBase_ObservationRoom_ceiling_08", StrippedPrecursorProp.CollisionsMode.None, zUp: true, (CellLevel)0).Register();
			new StrippedPrecursorProp("PrecursorWallMod1", cloneClassId2, "Precursor_LostRiverBase_ObservationRoom_instances/Precursor_LostRiverBase_ObservationRoom/Precursor_LostRiverBase_ObservationRoom_wall_02/Precursor_LostRiverBase_ObservationRoom_wall_02", StrippedPrecursorProp.CollisionsMode.BoundingBox, zUp: true, (CellLevel)0).Register();
			new StrippedPrecursorProp("PrecursorWallMod1_Far", cloneClassId2, "Precursor_LostRiverBase_ObservationRoom_instances/Precursor_LostRiverBase_ObservationRoom/Precursor_LostRiverBase_ObservationRoom_wall_02/Precursor_LostRiverBase_ObservationRoom_wall_02", StrippedPrecursorProp.CollisionsMode.BoundingBox, zUp: true, (CellLevel)2).Register();
			new StrippedPrecursorProp("PrecursorWallMod2", cloneClassId2, "Precursor_LostRiverBase_ObservationRoom_instances/Precursor_LostRiverBase_ObservationRoom/Precursor_LostRiverBase_ObservationRoom_wall_02/Precursor_LostRiverBase_ObservationRoom_wall_06", StrippedPrecursorProp.CollisionsMode.BoundingBox, zUp: true, (CellLevel)0).Register();
			new StrippedPrecursorProp("PrecursorCeilingMolding2", cloneClassId3, "Precursor_LavaBase_Hallway_instances/Precursor_LavaBase_Hallway/Precursor_LavaBase_Hallway_wall_pattern_01 (2)/Precursor_LavaBase_Hallway_ceiling_pattern_02_LOD1", StrippedPrecursorProp.CollisionsMode.BoundingBox, zUp: true, (CellLevel)0).Register();
			new StrippedPrecursorProp("PrecursorCeilingTile3", cloneClassId3, "Precursor_LavaBase_Hallway_instances/Precursor_LavaBase_Hallway/Precursor_LavaBase_Hallway_ceiling_05 (4)/Precursor_LavaBase_Hallway_ceiling_05_LOD1", StrippedPrecursorProp.CollisionsMode.BoundingBox, zUp: true, (CellLevel)0).Register();
			new StrippedPrecursorProp("PrecursorFloorTile1", cloneClassId4, "Precursor_LavaBase_Hallway_instances/Precursor_LavaBase_Hallway_Ramps_Instances/Precursor_LavaBase_Hallway_floor_03/Precursor_LavaBase_Hallway_floor_03", StrippedPrecursorProp.CollisionsMode.BoundingBox, zUp: true, (CellLevel)0).Register();
			new StrippedPrecursorProp("PrecursorWarperFactoryBase", cloneClassId5, "mesh/Precursor_Lab_Warper_base", StrippedPrecursorProp.CollisionsMode.BoundingBox, zUp: true, (CellLevel)0).Register();
			new StrippedPrecursorProp("PrecursorWarperFactoryTop", cloneClassId5, "mesh/Precursor_Lab_Warper_top", StrippedPrecursorProp.CollisionsMode.BoundingBox, zUp: true, (CellLevel)0).Register();
			new StrippedPrecursorProp("PrecursorWarperFactorySupport", cloneClassId5, "mesh/Precursor_Lab_Warper_Support", StrippedPrecursorProp.CollisionsMode.None, zUp: true, (CellLevel)0).Register();
			CollisionLessPrecursorProps.RegisterAll();
			new StrippedPrecursorProp("TeleporterDecoration", "fecb50b0-eb8a-4ca1-b95b-356fc0f4ac32", "GameObject (2)", StrippedPrecursorProp.CollisionsMode.None, zUp: false, (CellLevel)0).Register();
			AnimatedLightObelisk.Register();
			new CreatureCorpse("Reaper", (TechType)2540, (CellLevel)1).Register();
			new CreatureCorpse("GhostLeviathan", (TechType)2562, (CellLevel)2).Register();
			new CreatureCorpse("SeaDragon", (TechType)2553, (CellLevel)2).Register();
			new CreatureCorpse("Crabsquid", (TechType)2550, (CellLevel)1).Register();
			new CreatureCorpse("Reefback", (TechType)2518, (CellLevel)2).Register();
			new CreatureCorpse("Stalker", (TechType)2512, (CellLevel)1).Register();
			new CreatureCorpse("Gasopod", (TechType)2523, (CellLevel)1).Register();
			new CreatureCorpse("Boneshark", (TechType)2534, (CellLevel)1).Register();
			new CreatureCorpse("Sandshark", (TechType)2524, (CellLevel)1).Register();
			new CreatureCorpse("AlienRobot", (TechType)2561, (CellLevel)0).Register();
			new CreatureCorpse("Warper", (TechType)2549, (CellLevel)1).Register();
			new CreatureCorpse("RiverProwler", (TechType)2552, (CellLevel)1).Register();
			new CreatureCorpse("Ampeel", (TechType)2545, (CellLevel)1).Register();
			new CreatureCorpse("SeaTreader", (TechType)2536, (CellLevel)2).Register();
			BaseLeakVFX.Register();
			EpicPrefabLoader epicPrefabLoader = new EpicPrefabLoader(new Assembly[1] { Assembly }, Bundle);
			epicPrefabLoader.LoadPrefabs(JsonConvert.DeserializeObject<LoadedPrefabRegistrationData>(Bundle.LoadAsset<TextAsset>("LabPrefabs").text));
			FireExtinguisherHolderDeco.Register();
			epicPrefabLoader.LoadPrefabs(JsonConvert.DeserializeObject<LoadedPrefabRegistrationData>(Bundle.LoadAsset<TextAsset>("CoralPrefabs").text));
			epicPrefabLoader.LoadPrefabs(JsonConvert.DeserializeObject<LoadedPrefabRegistrationData>(Bundle.LoadAsset<TextAsset>("IcePrefabs").text));
			new ShatterableIce("ShatterableGlacialRock", "ShatterableGlacialRock").Register();
			epicPrefabLoader.LoadPrefabs(JsonConvert.DeserializeObject<LoadedPrefabRegistrationData>(Bundle.LoadAsset<TextAsset>("ShatteredArchitectPrefabs").text));
			epicPrefabLoader.LoadPrefabs(JsonConvert.DeserializeObject<LoadedPrefabRegistrationData>(Bundle.LoadAsset<TextAsset>("CavePrefabs").text));
			epicPrefabLoader.LoadPrefabs(JsonConvert.DeserializeObject<LoadedPrefabRegistrationData>(Bundle.LoadAsset<TextAsset>("WiringKitPrefabs").text));
			new LightPrefab("EarthenCoralPointLight", "KallieʼsPropPack/Lights", new Color(1f, 0.655f, 0.655f), 4f, 0.2f).Register();
		}
	}
}
