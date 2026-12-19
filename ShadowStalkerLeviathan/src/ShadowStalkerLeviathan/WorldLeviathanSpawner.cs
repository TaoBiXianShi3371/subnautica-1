using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using BepInEx.Logging;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace ShadowStalkerLeviathanMod;

public class WorldLeviathanSpawner : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CSpawnNaturalLeviathanCoroutine_003Ed__59 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WorldLeviathanSpawner _003C_003E4__this;

		public string biomeCategory;

		public Vector3 initialPlayerPos;

		public Vector3 spawnPos;

		public string rawBiomeName;

		private bool _003CisVoid_003E5__2;

		private TechType _003CtechType_003E5__3;

		private CoroutineTask<GameObject> _003Ctask_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CSpawnNaturalLeviathanCoroutine_003Ed__59(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
			_003Ctask_003E5__4 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			bool result;
			try
			{
				int num = _003C_003E1__state;
				WorldLeviathanSpawner worldLeviathanSpawner = _003C_003E4__this;
				switch (num)
				{
				default:
					result = false;
					goto end_IL_0000;
				case 0:
					_003C_003E1__state = -1;
					worldLeviathanSpawner.isSpawning = true;
					_003C_003E1__state = -3;
					_003CisVoid_003E5__2 = biomeCategory == "Void";
					_ = _003CisVoid_003E5__2;
					_003CtechType_003E5__3 = ShadowStalkerPrefab.TechType;
					if ((int)_003CtechType_003E5__3 == 0)
					{
						if (Plugin.ModLogger != null)
						{
							Plugin.ModLogger.LogWarning((object)("[NaturalSpawner] Aborting spawn (" + biomeCategory + "): ShadowStalkerPrefab.TechType is TechType.None."));
						}
						result = false;
						break;
					}
					_003Ctask_003E5__4 = CraftData.GetPrefabForTechTypeAsync(_003CtechType_003E5__3, false);
					_003C_003E2__current = _003Ctask_003E5__4;
					_003C_003E1__state = 1;
					result = true;
					goto end_IL_0000;
				case 1:
				{
					_003C_003E1__state = -3;
					GameObject val = null;
					try
					{
						val = _003Ctask_003E5__4.GetResult();
					}
					catch (Exception ex)
					{
						if (Plugin.ModLogger != null)
						{
							Plugin.ModLogger.LogError((object)("[NaturalSpawner] Exception retrieving prefab for " + biomeCategory + ": " + ex));
						}
						result = false;
						break;
					}
					if ((Object)(object)val == (Object)null)
					{
						if (Plugin.ModLogger != null)
						{
							Plugin.ModLogger.LogWarning((object)("[NaturalSpawner] Aborting spawn (" + biomeCategory + "): CraftData.GetPrefabForTechTypeAsync returned null."));
						}
						result = false;
						break;
					}
					try
					{
						if ((Object)(object)Player.main == (Object)null)
						{
							result = false;
							break;
						}
						Vector3 position = ((Component)Player.main).transform.position;
						string biomeString = Player.main.GetBiomeString();
						if (_003CisVoid_003E5__2 && !IsPlayerInDeadZone())
						{
							result = false;
							break;
						}
						if (!_003CisVoid_003E5__2)
						{
							string text = GetBiomeCategory(biomeString, position);
							if (!string.Equals(text, biomeCategory, StringComparison.OrdinalIgnoreCase))
							{
								result = false;
								break;
							}
						}
						if (!CanSpawnForBiome(position, biomeCategory, out var blockReason))
						{
							result = false;
							break;
						}
						if (Vector3.Distance(position, initialPlayerPos) > 40f)
						{
							Vector3 val2;
							if (_003CisVoid_003E5__2)
							{
								spawnPos = ComputeVoidSpawnPosition(position);
							}
							else if (TryComputeSafeStandardSpawnPosition(position, biomeCategory, out val2))
							{
								spawnPos = val2;
							}
						}
						Vector3 val3;
						if (_003CisVoid_003E5__2 && !IsPositionInDeadZone(spawnPos))
						{
							if (Plugin.ModLogger != null)
							{
								ManualLogSource modLogger = Plugin.ModLogger;
								val3 = spawnPos;
								modLogger.LogWarning((object)("[NaturalSpawner] Aborting Void Titan spawn: refreshed position " + val3.ToString() + " is not in Dead Zone water."));
							}
							result = false;
							break;
						}
						Quaternion val4 = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
						Vector3 val5 = position - spawnPos;
						val5.y = 0f;
						if ((val5).sqrMagnitude > 1f)
						{
							if (_003CisVoid_003E5__2)
							{
								val4 = Quaternion.LookRotation((val5).normalized, Vector3.up);
							}
							else
							{
								float num2 = ((Random.value < 0.5f) ? 55f : (-55f));
								val4 = Quaternion.LookRotation(Quaternion.Euler(0f, num2, 0f) * (val5).normalized, Vector3.up);
							}
						}
						GameObject val6 = null;
						bool activeSelf = val.activeSelf;
						try
						{
							if (activeSelf)
							{
								val.SetActive(false);
							}
							val6 = Object.Instantiate<GameObject>(val, spawnPos, val4);
						}
						finally
						{
							if (activeSelf && (Object)(object)val != (Object)null)
							{
								val.SetActive(true);
							}
						}
						if ((Object)(object)val6 == (Object)null)
						{
							if (Plugin.ModLogger != null)
							{
								Plugin.ModLogger.LogWarning((object)("[NaturalSpawner] Aborting spawn (" + biomeCategory + "): Instantiate returned null."));
							}
							result = false;
							break;
						}
						if (_003CisVoid_003E5__2)
						{
							LargeWorldEntity component = val6.GetComponent<LargeWorldEntity>();
							if ((Object)(object)component != (Object)null)
							{
								Object.DestroyImmediate((Object)(object)component);
							}
						}
						ShadowStalkerAI component2 = val6.GetComponent<ShadowStalkerAI>();
						if ((Object)(object)component2 != (Object)null)
						{
							component2.isNaturalSpawn = true;
							component2.assignedBiomeCategory = biomeCategory;
							if (_003CisVoid_003E5__2)
							{
								component2.ApplyVoidTitanProperties();
							}
						}
						val6.SetActive(true);
						if (!_003CisVoid_003E5__2)
						{
							LargeWorldEntity.Register(val6);
						}
						CrafterLogic.NotifyCraftEnd(val6, _003CtechType_003E5__3);
						val6.SendMessage("StartConstruction", (SendMessageOptions)1);
						if (_003CisVoid_003E5__2 && (Object)(object)component2 != (Object)null)
						{
							component2.BeginVoidAbyssalStare();
						}
						ShadowStalkerAudioController component3 = val6.GetComponent<ShadowStalkerAudioController>();
						if ((Object)(object)component3 != (Object)null)
						{
							if (_003CisVoid_003E5__2)
							{
								component3.ApplyVoidTitanAudioProfile();
							}
							else
							{
								component3.PlayDistantRoar();
							}
						}
						string text2 = ((!string.IsNullOrEmpty(biomeString)) ? biomeString : (string.IsNullOrEmpty(rawBiomeName) ? "unknown" : rawBiomeName));
						float num3 = Vector3.Distance(position, val6.transform.position);
					}
					catch (Exception ex2)
					{
						if (Plugin.ModLogger != null)
						{
							Plugin.ModLogger.LogError((object)("[NaturalSpawner] Exception instantiating " + biomeCategory + ": " + ex2));
						}
					}
					_003Ctask_003E5__4 = null;
					_003C_003Em__Finally1();
					result = false;
					goto end_IL_0000;
				}
				}
				_003C_003Em__Finally1();
				end_IL_0000:;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
			return result;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			_003C_003E4__this.isSpawning = false;
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private float nextCheckTime;

	private float nextVoidCheckTime;

	private float nextBiomePollTime;

	private float playerActiveStartTime = -1f;

	private float voidEntryTime = -1f;

	private bool wasPlayerInVoid;

	private bool isSpawning;

	private string trackedBiomeCategory;

	private float trackedBiomeEntryTime = -1f;

	private const float WorldSettleDelay = 2f;

	private const float BiomeEntrySpawnDelay = 3.5f;

	private const float CheckInterval = 4f;

	private const float VoidFirstSpawnDelay = 4f;

	private const float VoidCheckInterval = 5f;

	private const float OpenBiomeMinSpawnDistance = 75f;

	private const float OpenBiomeMaxSpawnDistance = 130f;

	private const float LavaMinSpawnDistance = 55f;

	private const float LavaMaxSpawnDistance = 110f;

	private const float VoidMinSpawnDistance = 135f;

	private const float VoidMaxSpawnDistance = 185f;

	private const float BiomeMapSafeBound = 2040f;

	public const int MaxStandardSpecimens = 3;

	public const int MaxGlobalSpecimens = 3;

	private const float SameBiomePresenceRadius = 450f;

	private const float MinDistanceToAnyExisting = 200f;

	private const float VoidPresenceRadius = 480f;

	public static WorldLeviathanSpawner Instance { get; private set; }

	public static WorldLeviathanSpawner EnsureAttachedToPlugin()
	{
		if ((Object)(object)Instance != (Object)null)
		{
			return Instance;
		}
		if ((Object)(object)Plugin.Instance != (Object)null && (Object)(object)((Component)Plugin.Instance).gameObject != (Object)null)
		{
			GameObject gameObject = ((Component)Plugin.Instance).gameObject;
			if ((Object)(object)gameObject.GetComponent<SceneCleanerPreserve>() == (Object)null)
			{
				gameObject.AddComponent<SceneCleanerPreserve>();
			}
			WorldLeviathanSpawner component = gameObject.GetComponent<WorldLeviathanSpawner>();
			Instance = (((Object)(object)component != (Object)null) ? component : gameObject.AddComponent<WorldLeviathanSpawner>());
			return Instance;
		}
		GameObject val = new GameObject("ShadowStalker_WorldSpawner")
		{
			hideFlags = (HideFlags)61
		};
		val.AddComponent<SceneCleanerPreserve>();
		Object.DontDestroyOnLoad((Object)val);
		Instance = val.AddComponent<WorldLeviathanSpawner>();
		return Instance;
	}

	public static void EnsureActiveForWorld()
	{
		WorldLeviathanSpawner worldLeviathanSpawner = EnsureAttachedToPlugin();
		if ((Object)(object)worldLeviathanSpawner != (Object)null)
		{
			worldLeviathanSpawner.ResetWorldSessionState(stopRunningCoroutines: true);
		}
	}

	public void ResetWorldSessionState(bool stopRunningCoroutines)
	{
		if (stopRunningCoroutines)
		{
			((MonoBehaviour)this).StopAllCoroutines();
			isSpawning = false;
		}
		playerActiveStartTime = -1f;
		voidEntryTime = -1f;
		wasPlayerInVoid = false;
		trackedBiomeCategory = null;
		trackedBiomeEntryTime = -1f;
		nextVoidCheckTime = 0f;
		nextBiomePollTime = 0f;
		nextCheckTime = Time.time + 3f;
		ShadowStalkerAI.ClearStaticRuntimeCaches();
	}

	public static bool IsCreatureAlive(ShadowStalkerAI creature)
	{
		if ((Object)(object)creature == (Object)null || (Object)(object)((Component)creature).gameObject == (Object)null || !((Component)creature).gameObject.activeInHierarchy)
		{
			return false;
		}
		if (creature.currentState == ShadowStalkerAI.AIState.DeadSinking)
		{
			return false;
		}
		LiveMixin val = ((Creature)creature).liveMixin ?? ((Component)creature).GetComponent<LiveMixin>();
		if ((Object)(object)val != (Object)null && !val.IsAlive())
		{
			return false;
		}
		return true;
	}

	public static bool IsVoidTitanCreature(ShadowStalkerAI creature)
	{
		if ((Object)(object)creature == (Object)null)
		{
			return false;
		}
		if (!creature.isVoidTitan)
		{
			return string.Equals(creature.assignedBiomeCategory, "Void", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	public static bool IsDeadZoneBiomeName(string biomeName)
	{
		if (string.IsNullOrEmpty(biomeName))
		{
			return false;
		}
		string text = biomeName.Trim();
		if (string.Equals(text, "void", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		string text2 = text.ToLowerInvariant();
		if (!text2.Contains("void") && !text2.Contains("crateredge"))
		{
			return text2.Contains("deadzone");
		}
		return true;
	}

	public static bool IsPositionInDeadZone(Vector3 pos)
	{
		if (Mathf.Abs(pos.x) >= 2040f || Mathf.Abs(pos.z) >= 2040f)
		{
			return true;
		}
		if ((Object)(object)LargeWorld.main != (Object)null && LargeWorld.main.IsMounted())
		{
			string biome = LargeWorld.main.GetBiome(pos);
			if (IsDeadZoneBiomeName(biome))
			{
				return true;
			}
			if (!string.IsNullOrEmpty(biome))
			{
				string.Equals(biome, "<unknown>", StringComparison.OrdinalIgnoreCase);
				return false;
			}
		}
		return false;
	}

	public static bool IsPlayerInDeadZone()
	{
		if ((Object)(object)Player.main == (Object)null)
		{
			return false;
		}
		return IsPlayerInDeadZone(Player.main.GetBiomeString(), ((Component)Player.main).transform.position);
	}

	public static bool IsPlayerInDeadZone(string biomeName, Vector3 playerPos)
	{
		if ((Object)(object)Player.main == (Object)null)
		{
			return false;
		}
		if (ObservatoryAmbientSound.IsPlayerInObservatory())
		{
			return false;
		}
		if (Mathf.Abs(playerPos.x) >= 2040f || Mathf.Abs(playerPos.z) >= 2040f)
		{
			return true;
		}
		if (IsDeadZoneBiomeName(biomeName))
		{
			return true;
		}
		if ((Object)(object)LargeWorld.main != (Object)null && LargeWorld.main.IsMounted())
		{
			string biome = LargeWorld.main.GetBiome(playerPos);
			if (IsDeadZoneBiomeName(biome))
			{
				return true;
			}
			if (!string.IsNullOrEmpty(biome) && !string.Equals(biome, "<unknown>", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
		}
		if ((Object)(object)VoidGhostLeviathansSpawner.main != (Object)null && VoidGhostLeviathansSpawner.main.IsPlayerInVoid())
		{
			return true;
		}
		return false;
	}

	private static bool IsIndoorOrExcludedBiome(string lowerBiome)
	{
		if (string.IsNullOrEmpty(lowerBiome))
		{
			return false;
		}
		if (!lowerBiome.Contains("prison") && !lowerBiome.Contains("precursor") && !lowerBiome.Contains("crashedship") && !lowerBiome.Contains("generatorroom"))
		{
			return lowerBiome.Contains("observatory");
		}
		return true;
	}

	private static string ClassifyStandardBiomeName(string biomeName, Vector3 pos)
	{
		string text = biomeName;
		if ((string.IsNullOrEmpty(text) || string.Equals(text, "<unknown>", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "unassigned", StringComparison.OrdinalIgnoreCase)) && (Object)(object)LargeWorld.main != (Object)null && LargeWorld.main.IsMounted())
		{
			text = LargeWorld.main.GetBiome(pos);
		}
		string text2 = (string.IsNullOrEmpty(text) ? "" : text.ToLowerInvariant());
		if (IsIndoorOrExcludedBiome(text2))
		{
			return null;
		}
		if (text2.Contains("lava") || text2.Contains("ilz") || text2.Contains("alz"))
		{
			return "LavaZone";
		}
		if (pos.y < -980f && !text2.Contains("lostriver") && !IsPositionInDeadZone(pos))
		{
			return "LavaZone";
		}
		if (text2.Contains("grandreef") || text2.Contains("grand_reef"))
		{
			return "GrandReef";
		}
		if (text2.Contains("koosh") || text2.Contains("bulb"))
		{
			return "KooshZone";
		}
		return null;
	}

	public static string GetBiomeCategoryAtPosition(Vector3 pos)
	{
		if (IsPositionInDeadZone(pos))
		{
			return "Void";
		}
		string biomeName = null;
		if ((Object)(object)LargeWorld.main != (Object)null && LargeWorld.main.IsMounted())
		{
			biomeName = LargeWorld.main.GetBiome(pos);
		}
		return ClassifyStandardBiomeName(biomeName, pos);
	}

	public static string GetBiomeCategory(string biomeName, Vector3 playerPos)
	{
		if (ObservatoryAmbientSound.IsPlayerInObservatory())
		{
			return null;
		}
		if (IsPlayerInDeadZone(biomeName, playerPos))
		{
			return "Void";
		}
		return ClassifyStandardBiomeName(biomeName, playerPos);
	}

	private void Awake()
	{
		if ((Object)(object)Instance != (Object)null && (Object)(object)Instance != (Object)(object)this)
		{
			Object.Destroy((Object)(object)this);
		}
		else
		{
			Instance = this;
		}
	}

	private void Update()
	{
		if (!((Object)(object)Player.main != (Object)null) || !((Object)(object)LargeWorld.main != (Object)null) || !LargeWorld.main.IsMounted() || !((Object)(object)LargeWorldStreamer.main != (Object)null) || !LargeWorldStreamer.main.IsReady())
		{
			if (playerActiveStartTime >= 0f || wasPlayerInVoid || isSpawning || trackedBiomeCategory != null)
			{
				ResetWorldSessionState(stopRunningCoroutines: true);
			}
		}
		else
		{
			if (WaitScreen.IsWaiting)
			{
				return;
			}
			if (playerActiveStartTime < 0f)
			{
				playerActiveStartTime = Time.time;
				nextCheckTime = Time.time + 2.5f;
			}
			if (Time.time - playerActiveStartTime < 2f || isSpawning || Time.time < nextBiomePollTime)
			{
				return;
			}
			nextBiomePollTime = Time.time + 0.25f;
			Vector3 position = ((Component)Player.main).transform.position;
			string biomeString = Player.main.GetBiomeString();
			if (IsPlayerInDeadZone(biomeString, position))
			{
				trackedBiomeCategory = null;
				trackedBiomeEntryTime = -1f;
				if (!wasPlayerInVoid)
				{
					wasPlayerInVoid = true;
					voidEntryTime = Time.time;
					nextVoidCheckTime = Time.time + 4f;
				}
				else if (Time.time >= nextVoidCheckTime)
				{
					nextVoidCheckTime = Time.time + 5f;
					TrySpawnVoidTitan(position, biomeString);
				}
				return;
			}
			if (wasPlayerInVoid)
			{
				wasPlayerInVoid = false;
				voidEntryTime = -1f;
			}
			string biomeCategory = GetBiomeCategory(biomeString, position);
			if (biomeCategory != trackedBiomeCategory)
			{
				trackedBiomeCategory = biomeCategory;
				if (!string.IsNullOrEmpty(biomeCategory) && biomeCategory != "Void")
				{
					trackedBiomeEntryTime = Time.time;
					nextCheckTime = Time.time + 3.5f;
					return;
				}
				trackedBiomeEntryTime = -1f;
			}
			if (!string.IsNullOrEmpty(biomeCategory) && !(biomeCategory == "Void") && !(Time.time < nextCheckTime))
			{
				nextCheckTime = Time.time + 4f;
				CheckAndSpawnNaturalLeviathan(position, biomeString, biomeCategory);
			}
		}
	}

	private static List<ShadowStalkerAI> CollectActiveCreatures()
	{
		if (ShadowStalkerAI.allCreatures != null)
		{
			ShadowStalkerAI.allCreatures.RemoveAll((ShadowStalkerAI c) => (Object)(object)c == (Object)null || (Object)(object)((Component)c).gameObject == (Object)null);
		}
		List<ShadowStalkerAI> list = new List<ShadowStalkerAI>((ShadowStalkerAI.allCreatures != null) ? ShadowStalkerAI.allCreatures.Count : 4);
		if (ShadowStalkerAI.allCreatures != null)
		{
			for (int i = 0; i < ShadowStalkerAI.allCreatures.Count; i++)
			{
				ShadowStalkerAI shadowStalkerAI = ShadowStalkerAI.allCreatures[i];
				if ((Object)(object)shadowStalkerAI != (Object)null && !list.Contains(shadowStalkerAI))
				{
					list.Add(shadowStalkerAI);
				}
			}
		}
		return list;
	}

	private static string ResolveCreatureBiomeCategory(ShadowStalkerAI creature)
	{
		if ((Object)(object)creature == (Object)null)
		{
			return null;
		}
		if (!string.IsNullOrEmpty(creature.assignedBiomeCategory))
		{
			return creature.assignedBiomeCategory;
		}
		return GetBiomeCategoryAtPosition(((Component)creature).transform.position);
	}

	private static bool CanSpawnForBiome(Vector3 playerPos, string biomeCategory, out string blockReason)
	{
		blockReason = null;
		List<ShadowStalkerAI> list = CollectActiveCreatures();
		if (biomeCategory == "Void")
		{
			for (int i = 0; i < list.Count; i++)
			{
				ShadowStalkerAI shadowStalkerAI = list[i];
				if (IsCreatureAlive(shadowStalkerAI) && IsVoidTitanCreature(shadowStalkerAI) && Vector3.Distance(((Component)shadowStalkerAI).transform.position, playerPos) < 480f)
				{
					blockReason = "Active Void Titan already within " + 480f + "m";
					return false;
				}
			}
			return true;
		}
		int num = 0;
		for (int j = 0; j < list.Count; j++)
		{
			ShadowStalkerAI shadowStalkerAI2 = list[j];
			if (!IsCreatureAlive(shadowStalkerAI2) || IsVoidTitanCreature(shadowStalkerAI2))
			{
				continue;
			}
			float num2 = Vector3.Distance(((Component)shadowStalkerAI2).transform.position, playerPos);
			if (num2 < 200f)
			{
				blockReason = "Existing Shadow Stalker already nearby (" + num2.ToString("F0") + "m)";
				return false;
			}
			string text = ResolveCreatureBiomeCategory(shadowStalkerAI2);
			if (shadowStalkerAI2.isNaturalSpawn || !string.IsNullOrEmpty(text))
			{
				if (string.Equals(text, biomeCategory, StringComparison.OrdinalIgnoreCase) && (shadowStalkerAI2.isNaturalSpawn || num2 < 450f))
				{
					string[] obj = new string[7] { "Habitat [", biomeCategory, "] already has an alive Shadow Stalker at ", null, null, null, null };
					Vector3 position = ((Component)shadowStalkerAI2).transform.position;
					obj[3] = position.ToString();
					obj[4] = " (dist=";
					obj[5] = num2.ToString("F0");
					obj[6] = "m)";
					blockReason = string.Concat(obj);
					return false;
				}
				if (shadowStalkerAI2.isNaturalSpawn)
				{
					num++;
				}
			}
		}
		if (num >= 3)
		{
			blockReason = "Max standard natural specimens reached (" + num + "/" + 3 + ")";
			return false;
		}
		return true;
	}

	private static bool IsTerrainObstructingSpawn(Vector3 pos, float radius)
	{
		Collider[] array = Physics.OverlapSphere(pos, radius, -1, (QueryTriggerInteraction)1);
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (ShadowStalkerAI.IsActualTerrain(array[i]))
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool IsVoxelOpenWater(Vector3 pos)
	{
		try
		{
			if ((Object)(object)LargeWorldStreamer.main != (Object)null && LargeWorldStreamer.main.IsReady())
			{
				return LargeWorldStreamer.main.GetBlockType(pos) == 0;
			}
		}
		catch
		{
		}
		return true;
	}

	private static bool IsOpenWaterVolumeClear(Vector3 center, float physicsRadius)
	{
		if (!IsVoxelOpenWater(center))
		{
			return false;
		}
		if (!IsVoxelOpenWater(center + Vector3.up * 6f))
		{
			return false;
		}
		if (!IsVoxelOpenWater(center + Vector3.down * 6f))
		{
			return false;
		}
		if (!IsVoxelOpenWater(center + Vector3.right * 8f))
		{
			return false;
		}
		if (!IsVoxelOpenWater(center + Vector3.left * 8f))
		{
			return false;
		}
		if (!IsVoxelOpenWater(center + Vector3.forward * 8f))
		{
			return false;
		}
		if (!IsVoxelOpenWater(center + Vector3.back * 8f))
		{
			return false;
		}
		if (IsTerrainObstructingSpawn(center, physicsRadius))
		{
			return false;
		}
		return true;
	}

	private static bool HasClearTerrainLine(Vector3 fromPos, Vector3 toPos)
	{
		Vector3 val = toPos - fromPos;
		float magnitude = (val).magnitude;
		if (magnitude < 1f)
		{
			return true;
		}
		RaycastHit[] array = Physics.RaycastAll(fromPos, val / magnitude, magnitude, -1, (QueryTriggerInteraction)1);
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (ShadowStalkerAI.IsActualTerrain((array[i]).collider))
				{
					return false;
				}
			}
		}
		return true;
	}

	private static void ProbeLocalWaterColumn(Vector3 probePos, out bool hasFloor, out float floorY, out bool hasCeiling, out float ceilingY)
	{
		hasFloor = false;
		floorY = -9999f;
		hasCeiling = false;
		ceilingY = 0f;
		RaycastHit val = default(RaycastHit);
		if (Physics.Raycast(probePos, Vector3.down, out val, 180f, -1, (QueryTriggerInteraction)1) && ShadowStalkerAI.IsActualTerrain((val).collider))
		{
			hasFloor = true;
			floorY = (val).point.y;
		}
		RaycastHit val2 = default(RaycastHit);
		if (Physics.Raycast(probePos, Vector3.up, out val2, 180f, -1, (QueryTriggerInteraction)1) && ShadowStalkerAI.IsActualTerrain((val2).collider))
		{
			hasCeiling = true;
			ceilingY = (val2).point.y;
		}
	}

	private static Vector3 ComputeVoidSpawnPosition(Vector3 playerPos)
	{
		Vector2 val = default(Vector2);
		val = new Vector2(playerPos.x, playerPos.z);
		Vector3 val2;
		if (!((val).sqrMagnitude > 1f))
		{
			val2 = Vector3.forward;
		}
		else
		{
			Vector3 val3 = new Vector3(val.x, 0f, val.y);
			val2 = (val3).normalized;
		}
		Vector3 val4 = val2;
		Vector3 val5 = default(Vector3);
		Vector3 val6 = default(Vector3);
		for (int i = 0; i < 12; i++)
		{
			float num = Random.Range(135f, 185f);
			if (i < 6)
			{
				float num2 = Random.Range(-85f, 85f);
				val5 = Quaternion.Euler(0f, num2, 0f) * val4;
			}
			else
			{
				float num3 = Random.Range(0f, (float)Math.PI * 2f);
				val5 = new Vector3(Mathf.Cos(num3), 0f, Mathf.Sin(num3));
			}
			float num4 = Mathf.Clamp(playerPos.y - Random.Range(15f, 35f), -7500f, -45f);
			val6 = new Vector3(playerPos.x + val5.x * num, num4, playerPos.z + val5.z * num);
			if (IsPositionInDeadZone(val6) && !IsTerrainObstructingSpawn(val6, 18f))
			{
				return val6;
			}
		}
		float[] array = new float[3] { 140f, 165f, 190f };
		Vector3 val7 = default(Vector3);
		RaycastHit val8 = default(RaycastHit);
		for (int j = 0; j < array.Length; j++)
		{
			val7 = new Vector3(playerPos.x + val4.x * array[j], Mathf.Clamp(playerPos.y - 25f, -7500f, -45f), playerPos.z + val4.z * array[j]);
			if (Physics.Raycast(val7 + Vector3.up * 60f, Vector3.down, out val8, 160f, -1, (QueryTriggerInteraction)1) && ShadowStalkerAI.IsActualTerrain((val8).collider) && val7.y < (val8).point.y + 30f)
			{
				val7.y = (val8).point.y + 35f;
			}
			if (IsPositionInDeadZone(val7) && !IsTerrainObstructingSpawn(val7, 14f))
			{
				return val7;
			}
		}
		return new Vector3(playerPos.x + val4.x * 155f, Mathf.Clamp(playerPos.y - 25f, -7500f, -45f), playerPos.z + val4.z * 155f);
	}

	private static bool TryComputeSafeStandardSpawnPosition(Vector3 playerPos, string biomeCategory, out Vector3 spawnPos)
	{
		spawnPos = Vector3.zero;
		bool flag = string.Equals(biomeCategory, "LavaZone", StringComparison.OrdinalIgnoreCase);
		Vector3 val = Vector3.forward;
		if ((Object)(object)MainCamera.camera != (Object)null)
		{
			Vector3 forward = ((Component)MainCamera.camera).transform.forward;
			forward.y = 0f;
			if ((forward).sqrMagnitude > 0.01f)
			{
				val = (forward).normalized;
			}
		}
		else if ((Object)(object)Player.main != (Object)null)
		{
			Vector3 forward2 = ((Component)Player.main).transform.forward;
			forward2.y = 0f;
			if ((forward2).sqrMagnitude > 0.01f)
			{
				val = (forward2).normalized;
			}
		}
		Vector3 val2 = default(Vector3);
		Vector3 val3 = default(Vector3);
		Vector3 val4 = default(Vector3);
		for (int i = 0; i < 28; i++)
		{
			float num;
			float num2;
			if (flag)
			{
				num = ((i < 18) ? 55f : 42f);
				num2 = ((i < 18) ? 110f : 70f);
			}
			else
			{
				num = ((i < 18) ? 75f : 55f);
				num2 = ((i < 18) ? 130f : 90f);
			}
			float num3 = Random.Range(num, num2);
			if (i < 12)
			{
				float num4 = Random.Range(-105f, 105f);
				val2 = Quaternion.Euler(0f, num4, 0f) * val;
			}
			else
			{
				float num5 = Random.Range(0f, (float)Math.PI * 2f);
				val2 = new Vector3(Mathf.Cos(num5), 0f, Mathf.Sin(num5));
			}
			float num6 = playerPos.x + val2.x * num3;
			float num7 = playerPos.z + val2.z * num3;
			float num8 = (flag ? playerPos.y : Mathf.Min(playerPos.y - 12f, -40f));
			val3 = new Vector3(num6, num8, num7);
			if (!IsVoxelOpenWater(val3))
			{
				if (IsVoxelOpenWater(val3 + Vector3.up * 22f))
				{
					val3.y += 22f;
				}
				else
				{
					if (!IsVoxelOpenWater(val3 + Vector3.down * 22f))
					{
						continue;
					}
					val3.y -= 22f;
				}
			}
			ProbeLocalWaterColumn(val3, out var hasFloor, out var floorY, out var hasCeiling, out var ceilingY);
			float num11;
			if (flag)
			{
				float num9 = (hasFloor ? (floorY + 18f) : (val3.y - 25f));
				float num10 = (hasCeiling ? (ceilingY - 14f) : (val3.y + 25f));
				if (num9 > num10)
				{
					if (!(hasFloor && hasCeiling) || !(ceilingY - floorY >= 20f))
					{
						continue;
					}
					num11 = (floorY + ceilingY) * 0.5f;
				}
				else
				{
					num11 = Mathf.Clamp(playerPos.y + Random.Range(-15f, 20f), num9, num10);
				}
				if (num11 > -680f)
				{
					continue;
				}
			}
			else
			{
				float num12 = -30f;
				float num13 = (hasCeiling ? Mathf.Min(ceilingY - 14f, num12) : num12);
				float num14 = (hasFloor ? (floorY + 22f) : Mathf.Max(val3.y - 45f, -550f));
				if (num14 > num13)
				{
					if (hasFloor && hasCeiling && ceilingY - floorY >= 20f)
					{
						num11 = Mathf.Min((floorY + ceilingY) * 0.5f, -24f);
					}
					else
					{
						if (!(!hasCeiling && hasFloor) || !(-22f - floorY >= 18f))
						{
							continue;
						}
						num11 = Mathf.Clamp(floorY + 18f, floorY + 14f, -24f);
					}
				}
				else
				{
					num11 = Mathf.Clamp(Mathf.Min(playerPos.y + Random.Range(-25f, 10f), -42f), num14, num13);
				}
			}
			val4 = new Vector3(num6, num11, num7);
			if (IsPositionInDeadZone(val4))
			{
				continue;
			}
			if (!flag && (Object)(object)LargeWorld.main != (Object)null && LargeWorld.main.IsMounted())
			{
				string biome = LargeWorld.main.GetBiome(val4);
				if (!string.IsNullOrEmpty(biome) && !string.Equals(biome, "<unknown>", StringComparison.OrdinalIgnoreCase) && !string.Equals(ClassifyStandardBiomeName(biome, val4), biomeCategory, StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
			}
			float physicsRadius = (flag ? 9.5f : 11.5f);
			if (IsOpenWaterVolumeClear(val4, physicsRadius) && (!flag || i >= 18 || HasClearTerrainLine(playerPos + Vector3.up * 2f, val4)))
			{
				spawnPos = val4;
				return true;
			}
		}
		return false;
	}

	private void TrySpawnVoidTitan(Vector3 playerPos, string currentBiome)
	{
		if (!CanSpawnForBiome(playerPos, "Void", out var _))
		{
			return;
		}
		Vector3 val = ComputeVoidSpawnPosition(playerPos);
		Vector3 val2;
		if (!IsPositionInDeadZone(val))
		{
			if (Plugin.ModLogger != null)
			{
				ManualLogSource modLogger = Plugin.ModLogger;
				val2 = val;
				modLogger.LogWarning((object)("[NaturalSpawner] Aborting Void Titan spawn: computed position " + val2.ToString() + " is not in Dead Zone water."));
			}
			return;
		}
		((MonoBehaviour)this).StartCoroutine(SpawnNaturalLeviathanCoroutine(val, playerPos, currentBiome, "Void"));
	}

	private void CheckAndSpawnNaturalLeviathan(Vector3 playerPos, string currentBiome, string biomeCategory)
	{
		if (string.IsNullOrEmpty(biomeCategory) || biomeCategory == "Void")
		{
			return;
		}
		float num = -15f;
		switch (biomeCategory)
		{
		case "LavaZone":
			num = -700f;
			break;
		case "GrandReef":
			num = -15f;
			break;
		case "KooshZone":
			num = -15f;
			break;
		}
		if (playerPos.y > num)
		{
			return;
		}
		if (!CanSpawnForBiome(playerPos, biomeCategory, out _))
		{
			return;
		}
		if (!TryComputeSafeStandardSpawnPosition(playerPos, biomeCategory, out var spawnPos))
		{
			return;
		}
		((MonoBehaviour)this).StartCoroutine(SpawnNaturalLeviathanCoroutine(spawnPos, playerPos, currentBiome, biomeCategory));
	}

	[IteratorStateMachine(typeof(_003CSpawnNaturalLeviathanCoroutine_003Ed__59))]
	private IEnumerator SpawnNaturalLeviathanCoroutine(Vector3 spawnPos, Vector3 initialPlayerPos, string rawBiomeName, string biomeCategory)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CSpawnNaturalLeviathanCoroutine_003Ed__59(0)
		{
			_003C_003E4__this = this,
			spawnPos = spawnPos,
			initialPlayerPos = initialPlayerPos,
			rawBiomeName = rawBiomeName,
			biomeCategory = biomeCategory
		};
	}

	public static string BuildDiagnosticStatusReport()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("VoidTitan=").Append("ON");
		if ((Object)(object)Player.main != (Object)null)
		{
			Vector3 position = ((Component)Player.main).transform.position;
			string biomeString = Player.main.GetBiomeString();
			string text = (((Object)(object)LargeWorld.main != (Object)null && LargeWorld.main.IsMounted()) ? LargeWorld.main.GetBiome(position) : "<unmounted>");
			string value = GetBiomeCategory(biomeString, position) ?? "none";
			bool value2 = IsPlayerInDeadZone(biomeString, position);
			stringBuilder.Append(" | Player=(").Append(position.x.ToString("F0")).Append(",")
				.Append(position.y.ToString("F0"))
				.Append(",")
				.Append(position.z.ToString("F0"))
				.Append(")")
				.Append(" raw='")
				.Append(biomeString ?? "")
				.Append("' lw='")
				.Append(text ?? "")
				.Append("'")
				.Append(" cat=")
				.Append(value)
				.Append(" void=")
				.Append(value2);
		}
		List<ShadowStalkerAI> list = CollectActiveCreatures();
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (IsCreatureAlive(list[i]))
			{
				num++;
			}
		}
		stringBuilder.Append(" | AliveStalkers=").Append(num);
		for (int j = 0; j < list.Count; j++)
		{
			ShadowStalkerAI shadowStalkerAI = list[j];
			if (IsCreatureAlive(shadowStalkerAI))
			{
				float num2 = (((Object)(object)Player.main != (Object)null) ? Vector3.Distance(((Component)Player.main).transform.position, ((Component)shadowStalkerAI).transform.position) : (-1f));
				stringBuilder.Append(" [").Append(j).Append(":")
					.Append(string.IsNullOrEmpty(shadowStalkerAI.assignedBiomeCategory) ? "manual" : shadowStalkerAI.assignedBiomeCategory)
					.Append(shadowStalkerAI.isVoidTitan ? ",VOID" : "")
					.Append(",nat=")
					.Append(shadowStalkerAI.isNaturalSpawn ? "1" : "0")
					.Append(",d=")
					.Append(num2.ToString("F0"))
					.Append("m")
					.Append(",y=")
					.Append(((Component)shadowStalkerAI).transform.position.y.ToString("F0"))
					.Append(",st=")
					.Append(shadowStalkerAI.currentState)
					.Append("]");
			}
		}
		return stringBuilder.ToString();
	}
}
