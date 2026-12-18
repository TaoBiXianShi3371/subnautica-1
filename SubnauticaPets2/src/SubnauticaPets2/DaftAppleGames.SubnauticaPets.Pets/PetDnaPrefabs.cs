using System;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Handlers;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using Story;
using UnityEngine;
using BiomeData = LootDistributionData.BiomeData;
using CellLevel = LargeWorldEntity.CellLevel;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.Pets;

internal class PetDnaPrefabs
{
	internal static class AlienRobotDnaPrefab
	{
		internal static PrefabInfo Info;

		private const string TextureAssetName = "AlienRobotDnaStrandTexture.png";

		private const string ClassId = "AlienRobotPetDna";

		private const int FindCount = 1;

		private const float FindProbability = 0.05f;

		internal static void Register(GameObject dnaModelGameObject)
		{
			Info = RegisterDnaPrefab("AlienRobotPetDna", null, null, "AlienRobotDnaStrandTexture.png", Color.grey, (BiomeData[])(object)new BiomeData[21]
			{
				new BiomeData
				{
					biome = (BiomeType)834,
					count = 1,
					probability = 0.05f
				},
				new BiomeData
				{
					biome = (BiomeType)810,
					count = 1,
					probability = 0.05f
				},
				new BiomeData
				{
					biome = (BiomeType)835,
					count = 1,
					probability = 0.05f
				},
				new BiomeData
				{
					biome = (BiomeType)1503,
					count = 1,
					probability = 0.05f
				},
				new BiomeData
				{
					biome = (BiomeType)1520,
					count = 1,
					probability = 0.05f
				},
				new BiomeData
				{
					biome = (BiomeType)1707,
					count = 1,
					probability = 0.05f
				},
				new BiomeData
				{
					biome = (BiomeType)1710,
					count = 1,
					probability = 0.05f
				},
				new BiomeData
				{
					biome = (BiomeType)1314,
					count = 1,
					probability = 0.05f
				},
				new BiomeData
				{
					biome = (BiomeType)1316,
					count = 1,
					probability = 0.05f
				},
				new BiomeData
				{
					biome = (BiomeType)320,
					count = 1,
					probability = 0.05f
				},
				new BiomeData
				{
					biome = (BiomeType)324,
					count = 1,
					probability = 0.05f
				},
				new BiomeData
				{
					biome = (BiomeType)211,
					count = 1,
					probability = 0.05f
				},
				new BiomeData
				{
					biome = (BiomeType)218,
					count = 1,
					probability = 0.05f
				},
				new BiomeData
				{
					biome = (BiomeType)508,
					count = 1,
					probability = 0.05f
				},
				new BiomeData
				{
					biome = (BiomeType)518,
					count = 1,
					probability = 0.05f
				},
				new BiomeData
				{
					biome = (BiomeType)2904,
					count = 1,
					probability = 0.05f
				},
				new BiomeData
				{
					biome = (BiomeType)2204,
					count = 1,
					probability = 0.05f
				},
				new BiomeData
				{
					biome = (BiomeType)1617,
					count = 1,
					probability = 0.05f
				},
				new BiomeData
				{
					biome = (BiomeType)127,
					count = 1,
					probability = 0.05f
				},
				new BiomeData
				{
					biome = (BiomeType)1017,
					count = 1,
					probability = 0.05f
				},
				new BiomeData
				{
					biome = (BiomeType)914,
					count = 1,
					probability = 0.05f
				}
			}, dnaModelGameObject);
		}
	}

	internal static class BloodCrawlerDnaPrefab
	{
		internal static PrefabInfo Info;

		private const string TextureAssetName = "BloodCrawlerDnaStrandTexture.png";

		private const string ClassId = "BloodCrawlerPetDna";

		private const int FindCount = 1;

		private const float FindProbability = 0.08f;

		internal static void Register(GameObject dnaModelGameObject)
		{
			Info = RegisterDnaPrefab("BloodCrawlerPetDna", null, null, "BloodCrawlerDnaStrandTexture.png", Color.red, (BiomeData[])(object)new BiomeData[19]
			{
				new BiomeData
				{
					biome = (BiomeType)1507,
					count = 1,
					probability = 0.08f
				},
				new BiomeData
				{
					biome = (BiomeType)1503,
					count = 1,
					probability = 0.08f
				},
				new BiomeData
				{
					biome = (BiomeType)2007,
					count = 1,
					probability = 0.08f
				},
				new BiomeData
				{
					biome = (BiomeType)2006,
					count = 1,
					probability = 0.08f
				},
				new BiomeData
				{
					biome = (BiomeType)2305,
					count = 1,
					probability = 0.08f
				},
				new BiomeData
				{
					biome = (BiomeType)1705,
					count = 1,
					probability = 0.08f
				},
				new BiomeData
				{
					biome = (BiomeType)1310,
					count = 1,
					probability = 0.08f
				},
				new BiomeData
				{
					biome = (BiomeType)1316,
					count = 1,
					probability = 0.08f
				},
				new BiomeData
				{
					biome = (BiomeType)1317,
					count = 1,
					probability = 0.08f
				},
				new BiomeData
				{
					biome = (BiomeType)514,
					count = 1,
					probability = 0.08f
				},
				new BiomeData
				{
					biome = (BiomeType)2904,
					count = 1,
					probability = 0.08f
				},
				new BiomeData
				{
					biome = (BiomeType)1603,
					count = 1,
					probability = 0.08f
				},
				new BiomeData
				{
					biome = (BiomeType)1609,
					count = 1,
					probability = 0.08f
				},
				new BiomeData
				{
					biome = (BiomeType)1614,
					count = 1,
					probability = 0.08f
				},
				new BiomeData
				{
					biome = (BiomeType)410,
					count = 1,
					probability = 0.08f
				},
				new BiomeData
				{
					biome = (BiomeType)416,
					count = 1,
					probability = 0.08f
				},
				new BiomeData
				{
					biome = (BiomeType)128,
					count = 1,
					probability = 0.08f
				},
				new BiomeData
				{
					biome = (BiomeType)2405,
					count = 1,
					probability = 0.08f
				},
				new BiomeData
				{
					biome = (BiomeType)915,
					count = 1,
					probability = 0.08f
				}
			}, dnaModelGameObject);
		}
	}

	internal static class CaveCrawlerDnaPrefab
	{
		internal static PrefabInfo Info;

		private const string TextureAssetName = "CaveCrawlerDnaStrandTexture.png";

		private const string ClassId = "CaveCrawlerPetDna";

		private const int FindCount = 1;

		private const float FindProbability = 0.1f;

		internal static void Register(GameObject dnaModelGameObject)
		{
			Info = RegisterDnaPrefab("CaveCrawlerPetDna", null, null, "CaveCrawlerDnaStrandTexture.png", Color.cyan, (BiomeData[])(object)new BiomeData[20]
			{
				new BiomeData
				{
					biome = (BiomeType)1705,
					count = 1,
					probability = 0.1f
				},
				new BiomeData
				{
					biome = (BiomeType)1503,
					count = 1,
					probability = 0.1f
				},
				new BiomeData
				{
					biome = (BiomeType)2107,
					count = 1,
					probability = 0.1f
				},
				new BiomeData
				{
					biome = (BiomeType)2106,
					count = 1,
					probability = 0.1f
				},
				new BiomeData
				{
					biome = (BiomeType)1310,
					count = 1,
					probability = 0.1f
				},
				new BiomeData
				{
					biome = (BiomeType)315,
					count = 1,
					probability = 0.1f
				},
				new BiomeData
				{
					biome = (BiomeType)324,
					count = 1,
					probability = 0.1f
				},
				new BiomeData
				{
					biome = (BiomeType)222,
					count = 1,
					probability = 0.1f
				},
				new BiomeData
				{
					biome = (BiomeType)508,
					count = 1,
					probability = 0.1f
				},
				new BiomeData
				{
					biome = (BiomeType)1609,
					count = 1,
					probability = 0.1f
				},
				new BiomeData
				{
					biome = (BiomeType)428,
					count = 1,
					probability = 0.1f
				},
				new BiomeData
				{
					biome = (BiomeType)2606,
					count = 1,
					probability = 0.1f
				},
				new BiomeData
				{
					biome = (BiomeType)112,
					count = 1,
					probability = 0.1f
				},
				new BiomeData
				{
					biome = (BiomeType)123,
					count = 1,
					probability = 0.1f
				},
				new BiomeData
				{
					biome = (BiomeType)1805,
					count = 1,
					probability = 0.1f
				},
				new BiomeData
				{
					biome = (BiomeType)1812,
					count = 1,
					probability = 0.1f
				},
				new BiomeData
				{
					biome = (BiomeType)2405,
					count = 1,
					probability = 0.1f
				},
				new BiomeData
				{
					biome = (BiomeType)1209,
					count = 1,
					probability = 0.1f
				},
				new BiomeData
				{
					biome = (BiomeType)914,
					count = 1,
					probability = 0.1f
				},
				new BiomeData
				{
					biome = (BiomeType)916,
					count = 1,
					probability = 0.1f
				}
			}, dnaModelGameObject);
		}
	}

	internal static class CrabSquidDnaPrefab
	{
		internal static PrefabInfo Info;

		private const string TextureAssetName = "CrabSquidDnaStrandTexture.png";

		private const string ClassId = "CrabSquidPetDna";

		private const int FindCount = 1;

		private const float FindProbability = 0.06f;

		internal static void Register(GameObject dnaModelGameObject)
		{
			Info = RegisterDnaPrefab("CrabSquidPetDna", null, null, "CrabSquidDnaStrandTexture.png", Color.blue, (BiomeData[])(object)new BiomeData[20]
			{
				new BiomeData
				{
					biome = (BiomeType)805,
					count = 1,
					probability = 0.06f
				},
				new BiomeData
				{
					biome = (BiomeType)801,
					count = 1,
					probability = 0.06f
				},
				new BiomeData
				{
					biome = (BiomeType)820,
					count = 1,
					probability = 0.06f
				},
				new BiomeData
				{
					biome = (BiomeType)832,
					count = 1,
					probability = 0.06f
				},
				new BiomeData
				{
					biome = (BiomeType)1503,
					count = 1,
					probability = 0.06f
				},
				new BiomeData
				{
					biome = (BiomeType)2006,
					count = 1,
					probability = 0.06f
				},
				new BiomeData
				{
					biome = (BiomeType)1310,
					count = 1,
					probability = 0.06f
				},
				new BiomeData
				{
					biome = (BiomeType)1316,
					count = 1,
					probability = 0.06f
				},
				new BiomeData
				{
					biome = (BiomeType)518,
					count = 1,
					probability = 0.06f
				},
				new BiomeData
				{
					biome = (BiomeType)1617,
					count = 1,
					probability = 0.06f
				},
				new BiomeData
				{
					biome = (BiomeType)2904,
					count = 1,
					probability = 0.06f
				},
				new BiomeData
				{
					biome = (BiomeType)2204,
					count = 1,
					probability = 0.06f
				},
				new BiomeData
				{
					biome = (BiomeType)1807,
					count = 1,
					probability = 0.06f
				},
				new BiomeData
				{
					biome = (BiomeType)1022,
					count = 1,
					probability = 0.06f
				},
				new BiomeData
				{
					biome = (BiomeType)1020,
					count = 1,
					probability = 0.06f
				},
				new BiomeData
				{
					biome = (BiomeType)1015,
					count = 1,
					probability = 0.06f
				},
				new BiomeData
				{
					biome = (BiomeType)1017,
					count = 1,
					probability = 0.06f
				},
				new BiomeData
				{
					biome = (BiomeType)1905,
					count = 1,
					probability = 0.06f
				},
				new BiomeData
				{
					biome = (BiomeType)1209,
					count = 1,
					probability = 0.06f
				},
				new BiomeData
				{
					biome = (BiomeType)917,
					count = 1,
					probability = 0.06f
				}
			}, dnaModelGameObject);
		}
	}

	private struct FixedSpawnCluster
	{
		internal readonly Vector3 Center;

		internal readonly int Count;

		internal readonly int FirstOffsetIndex;

		internal FixedSpawnCluster(Vector3 center, int count, int firstOffsetIndex)
		{
			Center = center;
			Count = count;
			FirstOffsetIndex = firstOffsetIndex;
		}
	}

	private const string PrefabAssetName = "DNASampleTube.prefab";

	private const string EncKey = "PetDna";

	private const string EncPath = "Lifeforms/Fauna";

	private const string DatabankPopupImageAssetName = "PetDnaDataBankPopupImageTexture.png";

	private const string DatabankMainImageAssetName = "PetDnaDataBankMainImageTexture.png";

	private static readonly SpawnLocation[] NoFixedSpawns = (SpawnLocation[])(object)new SpawnLocation[0];

	private static readonly SpawnLocation[] AlienRobotFixedSpawns = CreateFixedSpawnClusters(Cluster(292.63f, -103.24f, 414.9f, 2), Cluster(-381.88f, -122.79f, 623.95f, 3), Cluster(-503.13f, -96.74f, -56.38f, 4), Cluster(16.01f, -26.85f, -243.06f, 5));

	private static readonly SpawnLocation[] BloodCrawlerFixedSpawns = CreateFixedSpawnClusters(Cluster(78.52f, -46.4f, 389.12f, 3), Cluster(-1599.49f, -353.97f, 79.63f, 4), Cluster(-628.11f, -109.64f, -37.28f, 2, 2));

	private static readonly SpawnLocation[] CaveCrawlerFixedSpawns = CreateFixedSpawnClusters(Cluster(-394.39f, -138.44f, 666.46f, 2), Cluster(-769.64f, -222.83f, -729.66f, 3), Cluster(-1448.19f, -346.24f, 768.21f, 4));

	private static readonly SpawnLocation[] CrabSquidFixedSpawns = CreateFixedSpawnClusters(Cluster(85.92f, -33.9f, 128.91f, 2), Cluster(-27.72f, -30.77f, -418.56f, 3), Cluster(396.7f, -26.9f, -175.9f, 4), Cluster(380.36f, -24.6f, -209.09f, 4));

	internal static void RegisterAll()
	{
		Object objectFromAssetBundle = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<GameObject>("DNASampleTube.prefab", activeState: true);
		GameObject obj = (GameObject)((objectFromAssetBundle is GameObject) ? objectFromAssetBundle : null);
		if ((object)obj == null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogError("PetDnaPrefabs: DNASampleTube.prefab not found in asset bundle!");
			return;
		}
		MaterialUtils.ApplySNShaders(obj, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
		AlienRobotDnaPrefab.Register(obj);
		BloodCrawlerDnaPrefab.Register(obj);
		CaveCrawlerDnaPrefab.Register(obj);
		CrabSquidDnaPrefab.Register(obj);
		ConfigureDataBank();
	}

	private static PrefabInfo RegisterDnaPrefab(string classId, string displayName, string description, string textureName, Color color, BiomeData[] lootBiome, GameObject dnaModelPrefab)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetDnaPrefab: Register Prefab for " + classId + "...");
		PrefabInfo val = PrefabInfo.WithTechType(classId, displayName, description, "English", true, (Assembly)null);
		Object objectFromAssetBundle = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Sprite>(textureName, activeState: true);
		PrefabInfo val2 = val.WithIcon((Sprite)(object)((objectFromAssetBundle is Sprite) ? objectFromAssetBundle : null));
		CustomPrefab clonePrefab = new CustomPrefab(val2);
		CloneTemplate gameObject = new CloneTemplate(clonePrefab.Info, TechType.Quartz)
		{
			ModifyPrefab = delegate(GameObject obj)
			{
				obj.SetActive(false);
				((Component)obj.GetComponentInChildren<MeshRenderer>(true)).gameObject.SetActive(false);
				GameObject obj2 = Object.Instantiate<GameObject>(dnaModelPrefab);
				((Object)obj2).name = "newmodel";
				obj2.transform.SetParent(obj.transform);
				obj2.transform.localPosition = new Vector3(0f, 0f, 0f);
				obj2.transform.localRotation = Quaternion.identity;
				MaterialUtils.ApplySNShaders(obj2, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
				PrefabInfo info = clonePrefab.Info;
				string classID = info.ClassID;
				info = clonePrefab.Info;
				PrefabUtils.AddBasicComponents(obj, classID, info.TechType, CellLevel.VeryFar);
				PrefabUtils.AddResourceTracker(obj, (TechType)0);
				PetPrefabConfigUtils.SetMeshRenderersColor(obj2, "Ends", color);
				PetPrefabConfigUtils.AddRotateModel(obj2, "DNA");
				PetPrefabConfigUtils.AddScaleOnStart(obj, 0.4f);
				obj.AddComponent<PetDna>();
			}
		};
		clonePrefab.SetGameObject(gameObject);
		GadgetExtensions.SetSpawns((ICustomPrefab)(object)clonePrefab, lootBiome);
		SpawnLocation[] fixedSpawns = GetFixedSpawns(classId);
		if (fixedSpawns.Length != 0)
		{
			GadgetExtensions.SetSpawns((ICustomPrefab)(object)clonePrefab, fixedSpawns);
		}
		clonePrefab.Register();
		return val2;
	}

	private static SpawnLocation[] GetFixedSpawns(string classId)
	{
		return classId switch
		{
			"AlienRobotPetDna" => AlienRobotFixedSpawns, 
			"BloodCrawlerPetDna" => BloodCrawlerFixedSpawns, 
			"CaveCrawlerPetDna" => CaveCrawlerFixedSpawns, 
			"CrabSquidPetDna" => CrabSquidFixedSpawns, 
			_ => NoFixedSpawns, 
		};
	}

	private static FixedSpawnCluster Cluster(float x, float y, float z, int count)
	{
		return Cluster(x, y, z, count, 0);
	}

	private static FixedSpawnCluster Cluster(float x, float y, float z, int count, int firstOffsetIndex)
	{
		return new FixedSpawnCluster(new Vector3(x, y, z), count, firstOffsetIndex);
	}

	private static SpawnLocation[] CreateFixedSpawnClusters(params FixedSpawnCluster[] clusters)
	{
		Vector3[] array = (Vector3[])(object)new Vector3[5]
		{
			Vector3.zero,
			new Vector3(3f, 0f, 0f),
			new Vector3(-1.5f, 0f, 2.6f),
			new Vector3(-1.5f, 0f, -2.6f),
			new Vector3(0f, 0f, 4.5f)
		};
		int num = 0;
		FixedSpawnCluster[] array2 = clusters;
		for (int i = 0; i < array2.Length; i++)
		{
			FixedSpawnCluster fixedSpawnCluster = array2[i];
			num += fixedSpawnCluster.Count;
		}
		SpawnLocation[] array3 = (SpawnLocation[])(object)new SpawnLocation[num];
		int num2 = 0;
		array2 = clusters;
		for (int i = 0; i < array2.Length; i++)
		{
			FixedSpawnCluster fixedSpawnCluster2 = array2[i];
			for (int j = 0; j < fixedSpawnCluster2.Count; j++)
			{
				array3[num2++] = new SpawnLocation(fixedSpawnCluster2.Center + array[fixedSpawnCluster2.FirstOffsetIndex + j], default(Vector3));
			}
		}
		return array3;
	}

	private static void ConfigureDataBank()
	{
		PetPrefabConfigUtils.ConfigureDatabankEntry("PetDna", "Lifeforms/Fauna", "PetDnaDataBankMainImageTexture.png", "PetDnaDataBankPopupImageTexture.png");
		StoryGoalHandler.RegisterItemGoal("PetDna", Story.GoalType.Encyclopedia, AlienRobotDnaPrefab.Info.TechType, 0f);
		StoryGoalHandler.RegisterItemGoal("PetDna", Story.GoalType.Encyclopedia, BloodCrawlerDnaPrefab.Info.TechType, 0f);
		StoryGoalHandler.RegisterItemGoal("PetDna", Story.GoalType.Encyclopedia, CaveCrawlerDnaPrefab.Info.TechType, 0f);
		StoryGoalHandler.RegisterItemGoal("PetDna", Story.GoalType.Encyclopedia, CrabSquidDnaPrefab.Info.TechType, 0f);
	}
}
