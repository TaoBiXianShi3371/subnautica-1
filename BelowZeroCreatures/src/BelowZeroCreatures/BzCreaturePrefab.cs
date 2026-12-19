using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using BZtoSNLoader;
using BelowZeroCreatures.CreatureModifiers.System;
using BepInEx.Logging;
using ComponentPortFramework;
using Nautilus.Assets;
using Nautilus.Handlers;
using Nautilus.Utility;
using UWE;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Object = UnityEngine.Object;
using AssetKey = BZtoSNLoader.BZAssetLoader.AssetKey;
using CellLevel = LargeWorldEntity.CellLevel;

namespace BelowZeroCreatures;

public class BzCreaturePrefab
{
	[CompilerGenerated]
	private sealed class _003CGetPrefabAsync_003Ed__15 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IOut<GameObject> result;

		public BzCreaturePrefab _003C_003E4__this;

		private TaskResult<GameObject> _003CinitialLoadResult_003E5__1;

		private GameObject _003CoriginalPrefab_003E5__2;

		private GameObject _003Cprefab_003E5__3;

		private CellLevel _003CcellLevel_003E5__4;

		private CreatureDeath _003CcreatureDeath_003E5__5;

		private BzCreatureModifier _003Cmodifier_003E5__6;

		private LiveMixin _003Clm_003E5__7;

		private ModData.CreatureDataEntry _003Cdata_003E5__8;

		private WaterParkCreature _003CwaterParkCreature_003E5__9;

		private TaskResult<GameObject> _003CrespawnerPrefabResult_003E5__10;

		private SoundOnDamage[] _003C_003Es__11;

		private int _003C_003Es__12;

		private SoundOnDamage _003CsoundOnDamage_003E5__13;

		private LiveMixinData _003ClmData_003E5__14;

		private ModData.CreatureDataEntry _003CcreatureData_003E5__15;

		private TaskResult<GameObject> _003CdamageEffectResult_003E5__16;

		private Renderer[] _003CinfectableRenderers_003E5__17;

		private InfectedMixin _003CinfectedMixin_003E5__18;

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
		public _003CGetPrefabAsync_003Ed__15(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CinitialLoadResult_003E5__1 = null;
			_003CoriginalPrefab_003E5__2 = null;
			_003Cprefab_003E5__3 = null;
			_003CcreatureDeath_003E5__5 = null;
			_003Cmodifier_003E5__6 = null;
			_003Clm_003E5__7 = null;
			_003Cdata_003E5__8 = null;
			_003CwaterParkCreature_003E5__9 = null;
			_003CrespawnerPrefabResult_003E5__10 = null;
			_003C_003Es__11 = null;
			_003CsoundOnDamage_003E5__13 = null;
			_003ClmData_003E5__14 = null;
			_003CcreatureData_003E5__15 = null;
			_003CdamageEffectResult_003E5__16 = null;
			_003CinfectableRenderers_003E5__17 = null;
			_003CinfectedMixin_003E5__18 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			PrefabInfo info;
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CinitialLoadResult_003E5__1 = new TaskResult<GameObject>();
				_003C_003E2__current = BZAssetLoader.LoadAssetAsync<GameObject>(_003C_003E4__this.Key, (IOut<GameObject>)(object)_003CinitialLoadResult_003E5__1);
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				_003CoriginalPrefab_003E5__2 = _003CinitialLoadResult_003E5__1.Get();
				_003Cprefab_003E5__3 = InstantiateUtils.InstantiateDeactivated(_003CoriginalPrefab_003E5__2);
				Plugin.ComponentSerializer.ReconstructComponentsOnGameObject(_003Cprefab_003E5__3, _003C_003E4__this.ComponentData);
				_003CcellLevel_003E5__4 = _003C_003E4__this.GetCellLevel(_003Cprefab_003E5__3);
				GameObject obj = _003Cprefab_003E5__3;
				info = _003C_003E4__this.Info;
				string classID = (info).ClassID;
				info = _003C_003E4__this.Info;
				PrefabUtils.AddBasicComponents(obj, classID, (info).TechType, _003CcellLevel_003E5__4);
				BzCreaturePrefab bzCreaturePrefab = _003C_003E4__this;
				GameObject prefab = _003Cprefab_003E5__3;
				info = _003C_003E4__this.Info;
				bzCreaturePrefab.ApplyMaterials(prefab, (info).ClassID.EndsWith("_School"));
				_003CcreatureDeath_003E5__5 = _003Cprefab_003E5__3.GetComponent<CreatureDeath>();
				if ((Object)(object)_003CcreatureDeath_003E5__5 != (Object)null)
				{
					_003CrespawnerPrefabResult_003E5__10 = new TaskResult<GameObject>();
					_003C_003E2__current = CreatureDependencyUtils.GetCreatureRespawnerPrefab((IOut<GameObject>)(object)_003CrespawnerPrefabResult_003E5__10);
					_003C_003E1__state = 2;
					return true;
				}
				goto IL_0196;
			}
			case 2:
				_003C_003E1__state = -1;
				GameAccess.SetRespawnerPrefab(_003CcreatureDeath_003E5__5, _003CrespawnerPrefabResult_003E5__10.Get());
				_003CrespawnerPrefabResult_003E5__10 = null;
				goto IL_0196;
			case 3:
				{
					_003C_003E1__state = -1;
					_003Clm_003E5__7.data.damageEffect = _003CdamageEffectResult_003E5__16.Get();
					_003ClmData_003E5__14 = null;
					_003CcreatureData_003E5__15 = null;
					_003CdamageEffectResult_003E5__16 = null;
					break;
				}
				IL_0196:
				_003C_003Es__11 = _003Cprefab_003E5__3.GetComponentsInChildren<SoundOnDamage>(true);
				for (_003C_003Es__12 = 0; _003C_003Es__12 < _003C_003Es__11.Length; _003C_003Es__12++)
				{
					_003CsoundOnDamage_003E5__13 = _003C_003Es__11[_003C_003Es__12];
					Object.DestroyImmediate(_003CsoundOnDamage_003E5__13);
					_003CsoundOnDamage_003E5__13 = null;
				}
				_003C_003Es__11 = null;
				info = _003C_003E4__this.Info;
				if (CreatureModifiersManager.TryGetCreatureEdit((info).ClassID, out _003Cmodifier_003E5__6))
				{
					_003Cmodifier_003E5__6.ApplyModifications(_003Cprefab_003E5__3);
				}
				_003Clm_003E5__7 = _003Cprefab_003E5__3.GetComponent<LiveMixin>();
				if ((Object)(object)_003Clm_003E5__7 != (Object)null)
				{
					_003ClmData_003E5__14 = ScriptableObject.CreateInstance<LiveMixinData>();
					info = _003C_003E4__this.Info;
					if (ModData.TryGetCreatureData(info, out _003CcreatureData_003E5__15))
					{
						_003ClmData_003E5__14.maxHealth = _003CcreatureData_003E5__15.MaxHealth;
					}
					else
					{
						_003ClmData_003E5__14.maxHealth = 100f;
						ManualLogSource logger = Plugin.Logger;
						info = _003C_003E4__this.Info;
						logger.LogWarning((object)("Couldn't find max health for creature: " + (info).ClassID));
					}
					_003Clm_003E5__7.data = _003ClmData_003E5__14;
					_003Clm_003E5__7.health = _003ClmData_003E5__14.maxHealth;
					GameAccess.SetDefaultHealth(_003Clm_003E5__7, _003ClmData_003E5__14.maxHealth);
					_003CdamageEffectResult_003E5__16 = new TaskResult<GameObject>();
					_003C_003E2__current = CreatureDependencyUtils.GetBloodParticlePrefab((IOut<GameObject>)(object)_003CdamageEffectResult_003E5__16);
					_003C_003E1__state = 3;
					return true;
				}
				break;
			}
			info = _003C_003E4__this.Info;
			if (ModData.TryGetCreatureData(info, out _003Cdata_003E5__8) && (int)_003Cdata_003E5__8.BehaviourType != 6)
			{
				info = _003C_003E4__this.Info;
				if ((info).ClassID != "GlowWhale")
				{
					info = _003C_003E4__this.Info;
					if (!(info).ClassID.EndsWith("School"))
					{
						_003CinfectableRenderers_003E5__17 = (from r in _003Cprefab_003E5__3.GetComponentsInChildren<Renderer>(true)
							where r.sharedMaterials.All((Material m) => (Object)(object)m.shader != (Object)null && ((Object)m.shader).name.Equals("MarmosetUBER"))
							select r).ToArray();
						if (_003CinfectableRenderers_003E5__17.Length != 0)
						{
							_003CinfectedMixin_003E5__18 = _003Cprefab_003E5__3.AddComponent<InfectedMixin>();
							_003CinfectedMixin_003E5__18.renderers = _003CinfectableRenderers_003E5__17;
							_003CinfectedMixin_003E5__18 = null;
						}
						_003CinfectableRenderers_003E5__17 = null;
					}
				}
			}
			if (_003Cprefab_003E5__3.TryGetComponent<WaterParkCreature>(out _003CwaterParkCreature_003E5__9))
			{
				GameAccess.SetWaterParkData(_003CwaterParkCreature_003E5__9, _003C_003E4__this.WaterParkData);
			}
			result.Set(_003Cprefab_003E5__3);
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public PrefabInfo Info { get; }

	private AssetKey Key { get; }

	private JsonPrefab ComponentData { get; }

	private WaterParkCreatureData WaterParkData { get; set; }

	public BzCreaturePrefab(PrefabInfo info, AssetKey assetKey, JsonPrefab componentData)
	{
		Info = info;
		Key = assetKey;
		ComponentData = componentData;
	}

	public void Register()
	{
		CustomPrefab val = new CustomPrefab(Info);
		val.SetGameObject((Func<IOut<GameObject>, IEnumerator>)GetPrefabAsync);
		val.Register();
		PrefabInfo info = Info;
		TechType techType = (info).TechType;
		GameAccess.SetBioReactorCharge(techType, 300f);
		HashSet<string> holdableCreatures = ModData.HoldableCreatures;
		info = Info;
		if (holdableCreatures.Contains((info).ClassID))
		{
			GravSphereHandler.AddAffectedTechType(techType);
		}
		CraftDataHandler.SetPickupSound(techType, "event:/loot/pickup_fish");
		if (ModData.CreatureData.TryGetValue(techType.ToString(), out var value))
		{
			GameAccess.SetBehaviourType(techType, value.BehaviourType);
		}
		else
		{
			Plugin.Logger.LogWarning((object)("Did not find BehaviourType for creature: " + techType.ToString()));
		}
		HashSet<string> holdableCreatures2 = ModData.HoldableCreatures;
		info = Info;
		if (!holdableCreatures2.Contains((info).ClassID))
		{
			info = Info;
			(info).WithSizeInInventory(new Vector2int(2, 2));
		}
		RegisterWaterParkData();
	}

	[IteratorStateMachine(typeof(_003CGetPrefabAsync_003Ed__15))]
	private IEnumerator GetPrefabAsync(IOut<GameObject> result)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CGetPrefabAsync_003Ed__15(0)
		{
			_003C_003E4__this = this,
			result = result
		};
	}

	private CellLevel GetCellLevel(GameObject prefab)
	{
		CellLevel result = CellLevel.Far;
		if ((Object)(object)prefab.GetComponent<Pickupable>() != (Object)null)
		{
			result = CellLevel.Medium;
		}
		LargeWorldEntity val = default(LargeWorldEntity);
		if (prefab.TryGetComponent<LargeWorldEntity>(out val))
		{
			result = val.cellLevel;
		}
		else
		{
			Plugin.Logger.LogWarning((object)$"Couldn't find correct CellLevel for {prefab}");
		}
		PrefabInfo info = Info;
		if (!((info).ClassID == "Pinnacarid"))
		{
			info = Info;
			if (!((info).ClassID == "RockPuncher"))
			{
				goto IL_007f;
			}
		}
		result = CellLevel.Near;
		goto IL_007f;
		IL_007f:
		return result;
	}

	private void ApplyMaterials(GameObject prefab, bool isSchool)
	{
		Renderer[] componentsInChildren = prefab.GetComponentsInChildren<Renderer>();
		foreach (Renderer val in componentsInChildren)
		{
			Material[] materials = val.materials;
			Material[] array = materials;
			foreach (Material val2 in array)
			{
				if (!((Object)(object)val2 == (Object)null) && ((Object)val2.shader).name.Contains("MarmosetUBER") && val2.GetInt("_ZWrite") != 0)
				{
					val2.shader = Nautilus.Utility.MaterialUtils.Shaders.MarmosetUBER;
					if (!isSchool)
					{
						val2.SetFloat("_SpecInt", val2.GetFloat("_SpecInt") * 2f);
					}
					val2.SetFloat("_InfectionHeightStrength", 0f);
				}
			}
			val.materials = materials;
		}
	}

	private void RegisterWaterParkData()
	{
		WaterParkData = ScriptableObject.CreateInstance<WaterParkCreatureData>();
		WaterParkData.daysToGrow = 2f;
		WaterParkCreatureData waterParkData = WaterParkData;
		PrefabInfo info = Info;
		waterParkData.eggOrChildPrefab = (AssetReferenceGameObject)(object)new CustomGameObjectReference((info).ClassID);
		bool flag = false;
		info = Info;
		if ((info).ClassID == "SeaMonkeyBaby")
		{
			WaterParkData.adultPrefab = (AssetReferenceGameObject)(object)new CustomGameObjectReference("SeaMonkey");
			flag = true;
			WaterParkData.initialSize = 1f;
		}
		else
		{
			info = Info;
			if ((info).ClassID == "PenguinBaby")
			{
				WaterParkData.adultPrefab = (AssetReferenceGameObject)(object)new CustomGameObjectReference("Penguin");
				flag = true;
				WaterParkData.initialSize = 0.5f;
			}
			else
			{
				info = Info;
				if ((info).ClassID == "SeaMonkey")
				{
					WaterParkData.eggOrChildPrefab = (AssetReferenceGameObject)(object)new CustomGameObjectReference("SeaMonkeyBaby");
				}
				else
				{
					info = Info;
					if ((info).ClassID == "Penguin")
					{
						WaterParkData.eggOrChildPrefab = (AssetReferenceGameObject)(object)new CustomGameObjectReference("PenguinBaby");
					}
				}
			}
		}
		if (!flag)
		{
			WaterParkData.initialSize = 0.35f;
		}
		WaterParkData.canBreed = !flag;
		WaterParkCreatureData waterParkData2 = WaterParkData;
		HashSet<string> holdableCreatures = ModData.HoldableCreatures;
		info = Info;
		waterParkData2.isPickupableOutside = holdableCreatures.Contains((info).ClassID);
		WaterParkData.outsideSize = 1f;
	}
}
