using System;
using UWE;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using FMOD;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;
using Object = UnityEngine.Object;
using VanillaExpandedLoreFriendly.Buildables;
using VanillaExpandedLoreFriendly.UI;
using CellLevel = LargeWorldEntity.CellLevel;
using BiomeData = LootDistributionData.BiomeData;

namespace VanillaExpandedLoreFriendly;

public static class Registries
{
	[CompilerGenerated]
	private sealed class _003CRegisterAll_003Ed__31 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private Dictionary<TechType, ResourceInfo>.Enumerator _003C_003Es__1;

		private KeyValuePair<TechType, ResourceInfo> _003C_keyValue_003E5__2;

		private TechType _003Ckey_003E5__3;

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
		public _003CRegisterAll_003Ed__31(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003Es__1 = default(Dictionary<TechType, ResourceInfo>.Enumerator);
			_003C_keyValue_003E5__2 = default(KeyValuePair<TechType, ResourceInfo>);
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = (object)new WaitUntil((Func<bool>)(() => (SaveLoadManager.main) != null));
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				Localization.Apply(Vars.lang);
				_003C_003Es__1 = Vars.config.resourcesInfo.GetEnumerator();
				try
				{
					while (_003C_003Es__1.MoveNext())
					{
						_003C_keyValue_003E5__2 = _003C_003Es__1.Current;
						_003Ckey_003E5__3 = _003C_keyValue_003E5__2.Key;
						LoadResourcePrefab(_003Ckey_003E5__3);
						Plugin.Get.StartCoroutine(_ILoadResourceDrillablePrefab(_003Ckey_003E5__3));
						_003C_keyValue_003E5__2 = default(KeyValuePair<TechType, ResourceInfo>);
					}
				}
				finally
				{
					_003C_003Es__1.Dispose();
				}
				_003C_003Es__1 = default(Dictionary<TechType, ResourceInfo>.Enumerator);
				RegisterSounds();
				RegisterPoolObjects();
				RegisterBuildables();
				RegisterItems();
				RegisterUIs();
				RegisterIndicators();
				return false;
			}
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

	[CompilerGenerated]
	private sealed class _003C_ILoadResourceDrillablePrefab_003Ed__34 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TechType techType;

		private TechType _003CdrillableTechType_003E5__1;

		private CoroutineTask<GameObject> _003CcurrentResult_003E5__2;

		private TechType _003C_003Es__3;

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
		public _003C_ILoadResourceDrillablePrefab_003Ed__34(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CcurrentResult_003E5__2 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003CdrillableTechType_003E5__1 = (TechType)0;
				TechType val = techType;
				_003C_003Es__3 = val;
				TechType val2 = _003C_003Es__3;
				if ((int)val2 <= 28)
				{
					if ((int)val2 <= 16)
					{
						if ((int)val2 != 1)
						{
							switch ((int)val2 - 7)
							{
							case 0:
								goto IL_00e0;
							case 1:
								goto IL_010a;
							case 2:
								goto IL_0144;
							}
							if ((int)val2 != 16)
							{
								goto IL_0191;
							}
							_003CdrillableTechType_003E5__1 = (TechType)73;
						}
						else
						{
							_003CdrillableTechType_003E5__1 = (TechType)71;
						}
					}
					else if ((int)val2 != 21)
					{
						if ((int)val2 != 23)
						{
							if ((int)val2 != 28)
							{
								goto IL_0191;
							}
							_003CdrillableTechType_003E5__1 = (TechType)75;
						}
						else
						{
							_003CdrillableTechType_003E5__1 = (TechType)84;
						}
					}
					else
					{
						_003CdrillableTechType_003E5__1 = (TechType)77;
					}
				}
				else if ((int)val2 <= 52)
				{
					if ((int)val2 != 36)
					{
						if ((int)val2 != 40)
						{
							if ((int)val2 != 52)
							{
								goto IL_0191;
							}
							_003CdrillableTechType_003E5__1 = (TechType)82;
						}
						else
						{
							_003CdrillableTechType_003E5__1 = (TechType)79;
						}
					}
					else
					{
						_003CdrillableTechType_003E5__1 = (TechType)76;
					}
				}
				else if ((int)val2 <= 63)
				{
					if ((int)val2 != 54)
					{
						if ((int)val2 != 63)
						{
							goto IL_0191;
						}
						_003CdrillableTechType_003E5__1 = (TechType)81;
					}
					else
					{
						_003CdrillableTechType_003E5__1 = (TechType)78;
					}
				}
				else if ((int)val2 != 68)
				{
					if ((int)val2 != 69)
					{
						goto IL_0191;
					}
					_003CdrillableTechType_003E5__1 = (TechType)83;
				}
				else
				{
					_003CdrillableTechType_003E5__1 = (TechType)85;
				}
				goto IL_019c;
			}
			case 1:
				{
					_003C_003E1__state = -1;
					resourceDrillable_prefabs.Add(techType, _003CcurrentResult_003E5__2.GetResult());
					return false;
				}
				IL_0191:
				_003CdrillableTechType_003E5__1 = (TechType)73;
				goto IL_019c;
				IL_019c:
				_003CcurrentResult_003E5__2 = CraftData.GetPrefabForTechTypeAsync(_003CdrillableTechType_003E5__1, false);
				_003C_003E2__current = _003CcurrentResult_003E5__2;
				_003C_003E1__state = 1;
				return true;
				IL_0144:
				_003CdrillableTechType_003E5__1 = (TechType)70;
				goto IL_019c;
				IL_010a:
				_003CdrillableTechType_003E5__1 = (TechType)74;
				goto IL_019c;
				IL_00e0:
				_003CdrillableTechType_003E5__1 = (TechType)72;
				goto IL_019c;
			}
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

	[CompilerGenerated]
	private sealed class _003C_ILoadResourcePrefab_003Ed__35 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TechType techType;

		private CoroutineTask<GameObject> _003CcurrentResult_003E5__1;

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
		public _003C_ILoadResourcePrefab_003Ed__35(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CcurrentResult_003E5__1 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CcurrentResult_003E5__1 = CraftData.GetPrefabForTechTypeAsync(techType, false);
				_003C_003E2__current = _003CcurrentResult_003E5__1;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				resource_prefabs.Add(techType, _003CcurrentResult_003E5__1.GetResult());
				return false;
			}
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

	public const MODE k3DSoundModes = (MODE)4210704u;

	public const MODE k2DSoundModes = (MODE)16392u;

	public const MODE kStreamSoundModes = (MODE)16520u;

	public static string sound_scificrate_open;

	public static string sound_scificrate_close;

	public static string sound_locker_open;

	public static string sound_locker_close;

	public static string sound_cabinet_open;

	public static string sound_cabinet_close;

	public static string sound_alarmSirenSound;

	public static string sound_turretFire_rifleMK1;

	public static string sound_turretFire_plasma;

	public static string sound_explo1;

	public static string sound_explo2;

	public static string sound_torpedoLaunch;

	public static string sound_torpedoMissile;

	public static string sound_drilling;

	public static FMODAsset soundTeleport;

	public static string sound_teleport;

	public static FMODAsset[] sounds_torpedoExplosion;

	public static GameObject prefab_ui_turretConfiguration;

	public static GameObject prefab_ui_teleporterUI;

	public static GameObject prefab_ui_teleporterItem;

	public static GameObject prefab_ui_onlineHUD;

	public static GameObject prefab_indicatorSphere;

	public static Dictionary<TechType, GameObject> resource_prefabs = new Dictionary<TechType, GameObject>();

	public static Dictionary<TechType, GameObject> resourceDrillable_prefabs = new Dictionary<TechType, GameObject>();

	public static TechType turret_blaster;

	public static TechType turret_plasmaTurret;

	public static TechType turret_torpedoTurret;

	public static TechType telepad;

	public static AudioClip alarmSirenAudioClip;

	[IteratorStateMachine(typeof(_003CRegisterAll_003Ed__31))]
	public static IEnumerator RegisterAll()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CRegisterAll_003Ed__31(0);
	}

	private static void RegisterFragment(TechType techType, string[] fragmentPrefabs, BiomeData[] lootDistributionData, float scanTime, int fragmentsToScan)
	{
		AssetBundle assetBundle = Vars.assetBundle;
		foreach (string text in fragmentPrefabs)
		{
			string text2 = "ve_" + text;
			CustomPrefab val = new CustomPrefab(text2, techType.ToString(), "");
			GameObject val2 = assetBundle.LoadAsset<GameObject>(text);
			PrefabUtils.AddBasicComponents(val2, text2, (TechType)0, (CellLevel)1);
			val.SetGameObject(val2);
			ScanningGadget val3 = GadgetExtensions.CreateFragment((ICustomPrefab)(object)val, techType, scanTime, fragmentsToScan, text.ToLower(), true, true);
			GadgetExtensions.SetSpawns((ICustomPrefab)(object)val, WorldEntityInfoUtils.Create(val.Info, (CellLevel)1, (EntitySlot.Type)1, false, default(Vector3)), lootDistributionData);
			val.Register();
		}
	}

	private static void LoadResourcePrefab(TechType techType)
	{
		if (!resource_prefabs.ContainsKey(techType))
		{
			Plugin.Get.StartCoroutine(_ILoadResourcePrefab(techType));
		}
	}

	[IteratorStateMachine(typeof(_003C_ILoadResourceDrillablePrefab_003Ed__34))]
	private static IEnumerator _ILoadResourceDrillablePrefab(TechType techType)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003C_ILoadResourceDrillablePrefab_003Ed__34(0)
		{
			techType = techType
		};
	}

	[IteratorStateMachine(typeof(_003C_ILoadResourcePrefab_003Ed__35))]
	private static IEnumerator _ILoadResourcePrefab(TechType techType)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003C_ILoadResourcePrefab_003Ed__35(0)
		{
			techType = techType
		};
	}

	private static void RegisterIndicators()
	{
		AssetBundle assetBundle = Vars.assetBundle;
		prefab_indicatorSphere = assetBundle.LoadAsset<GameObject>("VEIndicatorSphere");
	}

	private static void RegisterUIs()
	{
		AssetBundle assetBundle = Vars.assetBundle;
		prefab_ui_turretConfiguration = assetBundle.LoadAsset<GameObject>("CanvasTurretConfiguration");
		prefab_ui_turretConfiguration.AddComponent<UITurretConfiguration>();
		prefab_ui_teleporterUI = assetBundle.LoadAsset<GameObject>("CanvasTelepad");
		prefab_ui_teleporterUI.AddComponent<UITeleporter>();
		prefab_ui_onlineHUD = assetBundle.LoadAsset<GameObject>("CanvasOnline");
		prefab_ui_onlineHUD.AddComponent<UIOnlineHUD>();
		prefab_ui_teleporterItem = assetBundle.LoadAsset<GameObject>("TelepadUIItem");
	}

	private static void RegisterItems()
	{
		AssetBundle assetBundle = Vars.assetBundle;
		CustomPrefab val = new CustomPrefab("turretblastermk1_ammo", Localization.EnglishLang.item_blasterturretmk1_ammo, "...", assetBundle.LoadAsset<Sprite>("icon_ammunitionCase"));
		VEMethods.RegisterItem(val, (PrefabTemplate)new CloneTemplate(val.Info, (TechType)504)
		{
			ModifyPrefab = delegate(GameObject prefab)
			{
				VEMethods.ModifyItemToAmmoBox(prefab, 500);
			}
		}, new Vector2int(1, 1), new RecipeData
		{
			Ingredients = Vars.recipes.blasterTurretMK1Ammo.ToList(),
			craftAmount = 4
		}, CraftTree.Type.Fabricator, CraftTreeHandler.Paths.FabricatorsBasicMaterials, (TechGroup)0, (TechCategory)0, (TechType)0, 0);
		CustomPrefab val2 = new CustomPrefab("turretplasma_ammo", Localization.EnglishLang.item_plasmaturret_ammo, "...", assetBundle.LoadAsset<Sprite>("icon_ammunitionCasePlasma"));
		VEMethods.RegisterItem(val2, (PrefabTemplate)new CloneTemplate(val2.Info, (TechType)504)
		{
			ModifyPrefab = delegate(GameObject prefab)
			{
				VEMethods.ModifyItemToAmmoBox(prefab, 1000);
			}
		}, new Vector2int(1, 1), new RecipeData
		{
			Ingredients = Vars.recipes.plasmaTurretMK1Ammo.ToList(),
			craftAmount = 4
		}, CraftTree.Type.Fabricator, CraftTreeHandler.Paths.FabricatorsBasicMaterials, (TechGroup)0, (TechCategory)0, (TechType)0, 0);
		CustomPrefab val3 = new CustomPrefab("turrettorpedo_ammo", Localization.EnglishLang.item_torpedoturret_ammo, "...", assetBundle.LoadAsset<Sprite>("icon_torpedo"));
		VEMethods.RegisterItem(val3, (PrefabTemplate)new CloneTemplate(val3.Info, (TechType)504)
		{
			ModifyPrefab = delegate(GameObject prefab)
			{
				VEMethods.ModifyItemToTorpedo(prefab, 50);
			}
		}, new Vector2int(1, 1), new RecipeData
		{
			Ingredients = Vars.recipes.torpedoTurretMK1Ammo.ToList(),
			craftAmount = 4
		}, CraftTree.Type.Fabricator, CraftTreeHandler.Paths.FabricatorsBasicMaterials, (TechGroup)0, (TechCategory)0, (TechType)0, 0);
		CustomPrefab val4 = new CustomPrefab("ve_reapermeat", Localization.EnglishLang.item_reaperMeat_displayName, Localization.EnglishLang.item_reaperMeat_desc, assetBundle.LoadAsset<Sprite>("icon_reapermeat"));
		CustomPrefab val5 = new CustomPrefab("ve_reapermeatcooked", Localization.EnglishLang.item_reaperMeatCooked_displayName, Localization.EnglishLang.item_reaperMeatCooked_desc, assetBundle.LoadAsset<Sprite>("icon_reapermeatcooked"));
		PrefabInfo info = val4.Info;
		TechType techType = info.TechType;
		info = val5.Info;
		TechType techType2 = info.TechType;
		CraftDataHandler.SetItemSize(techType, new Vector2int(4, 4));
		CraftDataHandler.SetItemSize(techType2, new Vector2int(4, 4));
		CraftDataHandler.SetHarvestType((TechType)2540, (HarvestType)4);
		CraftDataHandler.SetHarvestOutput((TechType)2540, techType);
		VEMethods.RegisterItem(val4, (PrefabTemplate)new CloneTemplate(val4.Info, (TechType)4513)
		{
			ModifyPrefab = delegate(GameObject prefab)
			{
				MeshRenderer componentInChildren = prefab.GetComponentInChildren<MeshRenderer>();
				componentInChildren.enabled = false;
				prefab.GetComponent<Collider>().enabled = false;
				GameObject val7 = Object.Instantiate<GameObject>(assetBundle.LoadAsset<GameObject>("prefab_reapermeat"));
				val7.transform.SetParent(componentInChildren.transform);
				val7.transform.localPosition = Vector3.zero;
				val7.transform.localScale = new Vector3(0.35f, 0.35f, 0.35f);
			}
		}, new Vector2int(2, 2), null, CraftTree.Type.Fabricator, CraftTreeHandler.Paths.FabricatorsBasicMaterials, (TechGroup)0, (TechCategory)0, (TechType)0, 0);
		VEMethods.RegisterItem(val5, (PrefabTemplate)new CloneTemplate(val5.Info, (TechType)4513)
		{
			ModifyPrefab = delegate(GameObject prefab)
			{
				(prefab.GetComponentInChildren<MeshRenderer>()).enabled = false;
				prefab.GetComponent<Collider>().enabled = false;
				prefab.GetComponent<Eatable>().foodValue = 300f;
				GameObject val6 = Object.Instantiate<GameObject>(assetBundle.LoadAsset<GameObject>("prefab_reapermeat"));
				val6.transform.SetParent(prefab.transform);
				val6.transform.localPosition = Vector3.zero;
				val6.transform.localScale = new Vector3(0.35f, 0.35f, 0.35f);
			}
		}, new Vector2int(2, 2), new RecipeData
		{
			Ingredients = new List<Ingredient>
			{
				new Ingredient(techType, 1)
			}
		}, CraftTree.Type.Fabricator, CraftTreeHandler.Paths.FabricatorCookedFood, (TechGroup)0, (TechCategory)0, techType, 0);
	}

	private static void RegisterPoolObjects()
	{
		AssetBundle assetBundle = Vars.assetBundle;
		PoolDefs.CreatePool("fx_muzzlesmoke", assetBundle.LoadAsset<GameObject>("FxMuzzleSmoke"), Vars.config.poolSize_fxMuzzleSmoke, 1.5f);
		PoolDefs.CreatePool("fx_plasmahit", assetBundle.LoadAsset<GameObject>("FxPlasmaHit"), Vars.config.poolSize_fxPlasmaHit, 0.5f);
		TorpedoExplosionDamage torpedoExplosionDamage = assetBundle.LoadAsset<GameObject>("FxTorpedoExplosion").AddComponent<TorpedoExplosionDamage>();
		torpedoExplosionDamage.damage = 50f;
		torpedoExplosionDamage.radius = 3.95f;
		PoolDefs.CreatePool("fx_torpedoExplosion", torpedoExplosionDamage.gameObject, 30, 6.1f);
		VETurretMethods.CreateBulletPool("bullet_blastermk1", assetBundle.LoadAsset<GameObject>("BlasterMK1Projectile"), Vars.config.poolSize_bullet_blastermk1, 5f, 10f, 8000f);
		VETurretMethods.CreateBulletPool("bullet_plasma", assetBundle.LoadAsset<GameObject>("PlasmaProjectile"), Vars.config.poolSize_bullet_plasma, 5f, 10f, 8000f);
		GameObject val = assetBundle.LoadAsset<GameObject>("Torpedo");
		RotateToTarget rotateToTarget = val.AddComponent<RotateToTarget>();
		VETurretMethods.CreateBulletPool("bullet_torpedo", val, Vars.config.poolSize_bullet_torpedo, 60f, 10f, 3000f);
		PoolContainer hitFxPool = PoolDefs.pools["fx_plasmahit"];
		foreach (PoolObject poolObject in PoolDefs.pools["bullet_plasma"].poolObjects)
		{
			poolObject.GetComponent<TurretBullet>().hitFxPool = hitFxPool;
		}
		foreach (PoolObject poolObject2 in PoolDefs.pools["bullet_torpedo"].poolObjects)
		{
			poolObject2.GetComponent<TurretBullet>().hitFxPool = PoolDefs.pools["fx_torpedoExplosion"];
		}
	}

	private static void RegisterSounds()
	{
		AssetBundle assetBundle = Vars.assetBundle;
		sound_scificrate_open = RegisterSoundEffect(assetBundle.LoadAsset<AudioClip>("sci-fi_crate_open"), "ve_crate_open");
		sound_scificrate_close = RegisterSoundEffect(assetBundle.LoadAsset<AudioClip>("sci-fi_crate_close"), "ve_crate_close");
		sound_locker_open = RegisterSoundEffect(assetBundle.LoadAsset<AudioClip>("locker_open"), "ve_locker_open");
		sound_locker_close = RegisterSoundEffect(assetBundle.LoadAsset<AudioClip>("locker_close"), "ve_locker_close");
		sound_cabinet_open = RegisterSoundEffect(assetBundle.LoadAsset<AudioClip>("cabinet_open"), "ve_cabinet_open");
		sound_cabinet_close = RegisterSoundEffect(assetBundle.LoadAsset<AudioClip>("cabinet_close"), "ve_cabinet_close");
		sound_turretFire_rifleMK1 = RegisterSoundEffect(assetBundle.LoadAsset<AudioClip>("rifleTurretFireSound"), "ve_rifleTurretFireSound");
		sound_turretFire_plasma = RegisterSoundEffect(assetBundle.LoadAsset<AudioClip>("fxsound_plasmaTurret"), "ve_plasmaTurretFireSound");
		sound_explo1 = RegisterSoundEffect(assetBundle.LoadAsset<AudioClip>("soundfx_explo1"), "ve_explo1", 1f, 300f);
		sound_explo2 = RegisterSoundEffect(assetBundle.LoadAsset<AudioClip>("soundfx_explo2"), "ve_explo2", 1f, 300f);
		sound_torpedoLaunch = RegisterSoundEffect(assetBundle.LoadAsset<AudioClip>("soundfx_torpedolaunch"), "ve_torpedolaunch");
		sound_torpedoMissile = RegisterSoundEffect(assetBundle.LoadAsset<AudioClip>("soundfx_torpedomissile"), "ve_torpedomissile");
		sound_teleport = RegisterSoundEffect(assetBundle.LoadAsset<AudioClip>("teleport_sound"), "ve_soundteleport");
		sound_drilling = RegisterSoundEffect(assetBundle.LoadAsset<AudioClip>("drilling"), "ve_drilling");
		alarmSirenAudioClip = assetBundle.LoadAsset<AudioClip>("alarm_siren_loop");
		RegisterAlarmSirenSound();
		sounds_torpedoExplosion = (FMODAsset[])(object)new FMODAsset[2]
		{
			AudioUtils.GetFmodAsset(sound_explo1, (string)null),
			AudioUtils.GetFmodAsset(sound_explo2, (string)null)
		};
	}

	private static void RegisterAlarmSirenSound()
	{
		sound_alarmSirenSound = RegisterSoundEffect(alarmSirenAudioClip, "ve_alarm_siren_loop", 1f, 500f, null, Plugin.ingameConfig.alarmSirenVolume);
	}

	private static void RegisterBuildables()
	{
		AssetBundle assetBundle = Vars.assetBundle;
		Plugin get = Plugin.Get;
		GameObject prefab = assetBundle.LoadAsset<GameObject>("Sci-fi_Crate");
		VEMethods.RegisterBuildableObject("ve_scificrate", Localization.EnglishLang.buildable_crate_displayName, Localization.EnglishLang.buildable_crate_desc, assetBundle.LoadAsset<Sprite>("icon_sci-fi_crate"), prefab, (TechGroup)12, (TechCategory)23, new RecipeData(Vars.recipes.scifiCrate), (TechType)16, 0, out var constructable, out var _, (CellLevel)0);
		prefab.RegisterStorage("scifi_crate", "scifi_crate", 7, 5, sound_scificrate_open, sound_scificrate_open);
		constructable.DefaultSettings();
		GameObject prefab2 = assetBundle.LoadAsset<GameObject>("Locker");
		VEMethods.RegisterBuildableObject("ve_locker", Localization.EnglishLang.buildable_locker_displayName, Localization.EnglishLang.buildable_locker_desc, assetBundle.LoadAsset<Sprite>("icon_locker"), prefab2, (TechGroup)12, (TechCategory)23, new RecipeData(Vars.recipes.locker), (TechType)16, 0, out var constructable2, out var _, (CellLevel)0);
		prefab2.RegisterStorage("locker", "locker", 5, 8, sound_locker_open, sound_locker_close);
		constructable2.DefaultSettings();
		GameObject prefab3 = assetBundle.LoadAsset<GameObject>("Cabinet");
		VEMethods.RegisterBuildableObject("ve_cabinet", Localization.EnglishLang.buildable_cabinet_displayName, Localization.EnglishLang.buildable_cabinet_desc, assetBundle.LoadAsset<Sprite>("icon_cabinet"), prefab3, (TechGroup)12, (TechCategory)23, new RecipeData(Vars.recipes.cabinet), (TechType)16, 0, out var constructable3, out var _, (CellLevel)0);
		prefab3.RegisterStorage("cabinet", "cabinet", 9, 9, sound_cabinet_open, sound_cabinet_close);
		constructable3.DefaultSettings();
		GameObject val = assetBundle.LoadAsset<GameObject>("PortableGen");
		VEMethods.RegisterBuildableObject("ve_portablegen", Localization.EnglishLang.buildable_portablegen_displayName, Localization.EnglishLang.buildable_portablegen_desc, assetBundle.LoadAsset<Sprite>("icon_powergen"), val, (TechGroup)12, (TechCategory)23, new RecipeData(Vars.recipes.portablegen), (TechType)7, 0, out var constructable4, out var _, (CellLevel)100);
		val.RegisterStorage("portablegen", "portablegen", 1, 2, "", "", animated: false);
		constructable4.DefaultSettings();
		constructable4.allowedInSub = false;
		val.AddComponent<PortableGen>();
		val.RegisterPowerThing(800f);
		GameObject val2 = assetBundle.LoadAsset<GameObject>("LargeSolarPanel");
		VEMethods.RegisterBuildableObject("ve_largesolarpanel", Localization.EnglishLang.buildable_largeSolarPanel_displayName, Localization.EnglishLang.buildable_largeSolarPanel_desc, assetBundle.LoadAsset<Sprite>("icon_largesolarpanel"), val2, (TechGroup)10, (TechCategory)18, new RecipeData(Vars.recipes.largesolarpanel), (TechType)7, 0, out var constructable5, out var _, (CellLevel)100);
		constructable5.DefaultSettings(inside: false);
		constructable5.placeMaxDistance = 20f;
		LargeSolarPanel largeSolarPanel = val2.AddComponent<LargeSolarPanel>();
		get.StartCoroutine(VEMethods.ISolarPanelSetDepthCurve(largeSolarPanel));
		val2.RegisterPowerThing(1275f);
		GameObject val3 = assetBundle.LoadAsset<GameObject>("AlarmSiren");
		VEMethods.RegisterBuildableObject("ve_alarmsiren", Localization.EnglishLang.buildable_alarmSiren_displayName, Localization.EnglishLang.buildable_alarmSiren_desc, assetBundle.LoadAsset<Sprite>("icon_alarmsiren"), val3, (TechGroup)12, (TechCategory)23, new RecipeData(Vars.recipes.alarmSiren), (TechType)7, 0, out var constructable6, out var _, (CellLevel)0);
		constructable6.DefaultSettings(inside: true, ceilingOnly: true);
		constructable6.placeMaxDistance = 10f;
		AlarmSiren alarmSiren = val3.AddComponent<AlarmSiren>();
		FMOD_CustomEmitter val4 = val3.AddComponent<FMOD_CustomEmitter>();
		val4.asset = AudioUtils.GetFmodAsset(sound_alarmSirenSound, (string)null);
		val4.restartOnPlay = true;
		BiomeData[] lootDistributionData = (BiomeData[])(object)new BiomeData[4]
		{
			new BiomeData
			{
				biome = (BiomeType)604,
				count = 1,
				probability = 0.6f
			},
			new BiomeData
			{
				biome = (BiomeType)603,
				count = 1,
				probability = 0.6f
			},
			new BiomeData
			{
				biome = (BiomeType)612,
				count = 1,
				probability = 0.6f
			},
			new BiomeData
			{
				biome = (BiomeType)601,
				count = 1,
				probability = 0.6f
			}
		};
		GameObject val5 = assetBundle.LoadAsset<GameObject>("BlasterMK1");
		Constructable constructable7;
		ScanningGadget scanningGadget7;
		CustomPrefab val6 = VEMethods.RegisterBuildableObject("ve_rifleturretmk1", Localization.EnglishLang.buildable_rifleturretmk1_displayName, Localization.EnglishLang.buildable_rifleturretmk1_desc, assetBundle.LoadAsset<Sprite>("icon_rifleturretmk1"), val5, (TechGroup)10, (TechCategory)18, new RecipeData(Vars.recipes.blasterTurretMK1), (TechType)0, 0, out constructable7, out scanningGadget7, (CellLevel)100);
		PrefabInfo info = val6.Info;
		turret_blaster = info.TechType;
		info = val6.Info;
		RegisterFragment(info.TechType, new string[1] { "RifleTurretMK1FragmentA" }, lootDistributionData, 5f, 3);
		TurretRifleMK1 turretRifleMK = val5.AddComponent<TurretRifleMK1>();
		turretRifleMK.fireDelay = 0.7f;
		Transform val7 = val5.transform.Find("Model/0/Armature.003/TurretHolder 1/TurretCore 1/turret");
		turretRifleMK.fire_soundName = sound_turretFire_rifleMK1;
		turretRifleMK.rotators = (GameObject[])(object)new GameObject[2]
		{
			(turretRifleMK.transform.Find("Model/0/Armature.003/TurretHolder 1/TurretCore 1")).gameObject,
			(turretRifleMK.transform.Find("Model/0/Armature.003/TurretHolder 1/TurretCore 1/turret")).gameObject
		};
		turretRifleMK.fire_fx_muzzles = (ParticleSystem[])(object)new ParticleSystem[2]
		{
			(val7.Find("fx_muzzle")).GetComponent<ParticleSystem>(),
			(val7.Find("fx_muzzle (1)")).GetComponent<ParticleSystem>()
		};
		VETurretMethods.RegisterTurret(val5, "blastermk1", turretRifleMK, 100f);
		val5.GetComponent<TargetingCore>().visionObject = (val5.transform.Find("Model/0/Armature.003/TurretHolder 1/TurretCore 1")).gameObject;
		constructable7.DefaultSettings(inside: false);
		constructable7.placeMaxDistance = 10f;
		GameObject val8 = assetBundle.LoadAsset<GameObject>("PlasmaTurret");
		Constructable constructable8;
		ScanningGadget scanningGadget8;
		CustomPrefab val9 = VEMethods.RegisterBuildableObject("ve_plasmaturret", Localization.EnglishLang.buildable_plasmaturret_displayName, Localization.EnglishLang.buildable_plasmaturret_desc, assetBundle.LoadAsset<Sprite>("icon_plasmaTurret"), val8, (TechGroup)10, (TechCategory)18, new RecipeData(Vars.recipes.plasmaTurretMK1), (TechType)0, 0, out constructable8, out scanningGadget8, (CellLevel)100);
		info = val9.Info;
		turret_plasmaTurret = info.TechType;
		info = val9.Info;
		RegisterFragment(info.TechType, new string[1] { "PlasmaTurretMK1FragmentA" }, lootDistributionData, 5f, 3);
		TurretPlasma turretPlasma = val8.AddComponent<TurretPlasma>();
		turretPlasma.fireDelay = 0.3f;
		Transform val10 = val8.transform.Find("Model/0/Armature.014/root/mainRotator/mainCannon");
		turretPlasma.fire_soundName = sound_turretFire_plasma;
		turretPlasma.rotators = (GameObject[])(object)new GameObject[2]
		{
			(turretPlasma.transform.Find("Model/0/Armature.014/root/mainRotator")).gameObject,
			(turretPlasma.transform.Find("Model/0/Armature.014/root/mainRotator/mainCannon")).gameObject
		};
		turretPlasma.fire_fx_muzzles = (ParticleSystem[])(object)new ParticleSystem[2]
		{
			(val10.Find("fx_muzzle")).GetComponent<ParticleSystem>(),
			(val10.Find("fx_muzzle (1)")).GetComponent<ParticleSystem>()
		};
		VETurretMethods.RegisterTurret(val8, "plasmaturret", turretPlasma, 100f);
		val8.GetComponent<TargetingCore>().visionObject = (val8.transform.Find("Model/0/Armature.014/root/mainRotator")).gameObject;
		constructable8.DefaultSettings(inside: false);
		constructable8.placeMaxDistance = 10f;
		GameObject val11 = assetBundle.LoadAsset<GameObject>("TorpedoTurret");
		Constructable constructable9;
		ScanningGadget scanningGadget9;
		CustomPrefab val12 = VEMethods.RegisterBuildableObject("ve_torpedoturret", Localization.EnglishLang.buildable_torpedoturret_displayName, Localization.EnglishLang.buildable_torpedoturret_desc, assetBundle.LoadAsset<Sprite>("icon_torpedoTurret"), val11, (TechGroup)10, (TechCategory)18, new RecipeData(Vars.recipes.torpedoTurretMK1), (TechType)0, 0, out constructable9, out scanningGadget9, (CellLevel)100);
		info = val12.Info;
		turret_torpedoTurret = info.TechType;
		info = val12.Info;
		RegisterFragment(info.TechType, new string[1] { "TorpedoTurretFragmentA" }, lootDistributionData, 5f, 3);
		TurretTorpedo turretTorpedo = val11.AddComponent<TurretTorpedo>();
		turretTorpedo.fireDelay = 0.5f;
		Transform val13 = val11.transform.Find("Model/0/Armature.005/root/mainRotator/cannon");
		turretTorpedo.fire_soundName = sound_torpedoLaunch;
		turretTorpedo.rotators = (GameObject[])(object)new GameObject[2]
		{
			(turretTorpedo.transform.Find("Model/0/Armature.005/root/mainRotator")).gameObject,
			(turretTorpedo.transform.Find("Model/0/Armature.005/root/mainRotator/cannon")).gameObject
		};
		turretTorpedo.fire_fx_muzzles = (ParticleSystem[])(object)new ParticleSystem[0];
		VETurretMethods.RegisterTurret(val11, "torpedoturret", turretTorpedo, 100f);
		val11.GetComponent<TargetingCore>().visionObject = (val11.transform.Find("Model/0/Armature.005/root/mainRotator")).gameObject;
		constructable9.DefaultSettings(inside: false);
		constructable9.placeMaxDistance = 10f;
		GameObject val14 = assetBundle.LoadAsset<GameObject>("Telepad");
		val14.AddComponent<Telepad>();
		Constructable constructable10;
		ScanningGadget scanningGadget10;
		CustomPrefab val15 = VEMethods.RegisterBuildableObject("ve_telepad", Localization.EnglishLang.buildable_telepad_displayName, Localization.EnglishLang.buildable_telepad_desc, assetBundle.LoadAsset<Sprite>("icon_telepad"), val14, (TechGroup)12, (TechCategory)23, new RecipeData(Vars.recipes.telepad), (TechType)0, 0, out constructable10, out scanningGadget10, (CellLevel)100);
		info = val15.Info;
		telepad = info.TechType;
		constructable10.DefaultSettings();
		GameObject val16 = assetBundle.LoadAsset<GameObject>("AmmunitionSupplier");
		Constructable constructable11;
		ScanningGadget scanningGadget11;
		CustomPrefab val17 = VEMethods.RegisterBuildableObject("ve_ammosupplier", Localization.EnglishLang.buildable_ammunitionSupplier_displayName, Localization.EnglishLang.buildable_ammunitionSupplier_desc, assetBundle.LoadAsset<Sprite>("icon_ammoSupplier"), val16, (TechGroup)12, (TechCategory)23, new RecipeData(Vars.recipes.ammunitionSupplier), (TechType)0, 0, out constructable11, out scanningGadget11, (CellLevel)100);
		val16.RegisterStorage("ammoSupplier", "ammoSupplier", 9, 9, "", "", animated: false);
		constructable11.DefaultSettings();
		val16.AddComponent<AmmunitionSupplier>();
		info = val17.Info;
		RegisterFragment(info.TechType, new string[1] { "AmmunitionSupplierFragmentA" }, lootDistributionData, 5f, 3);
		GameObject val18 = assetBundle.LoadAsset<GameObject>("DrillingStation");
		Constructable constructable12;
		ScanningGadget scanningGadget12;
		CustomPrefab val19 = VEMethods.RegisterBuildableObject("ve_drillingstation", Localization.EnglishLang.buildable_drillingStation_displayName, Localization.EnglishLang.buildable_drillingStation_desc, assetBundle.LoadAsset<Sprite>("icon_drillingStation"), val18, (TechGroup)10, (TechCategory)18, new RecipeData(Vars.recipes.drillingStation), (TechType)7, 0, out constructable12, out scanningGadget12, (CellLevel)100);
		info = val19.Info;
		RegisterFragment(info.TechType, new string[1] { "DrillingStationFragmentA" }, (BiomeData[])(object)new BiomeData[3]
		{
			new BiomeData
			{
				biome = (BiomeType)407,
				count = 1,
				probability = 0.5f
			},
			new BiomeData
			{
				biome = (BiomeType)423,
				count = 1,
				probability = 0.5f
			},
			new BiomeData
			{
				biome = (BiomeType)410,
				count = 1,
				probability = 0.5f
			}
		}, 5f, 3);
		val18.RegisterStorage("drillingstation", "drillingstation", 9, 9, "", "", animated: false, preventDeconstructionIfNotEmpty: false);
		constructable12.DefaultSettings(inside: false);
		constructable12.allowedInBase = false;
		constructable12.allowedInSub = false;
		constructable12.allowedOnConstructables = false;
		constructable12.placeMaxDistance = 20f;
		val18.AddComponent<DrillingStation>();
	}

	private static string RegisterSoundEffect(AudioClip clip, string soundPath, float minDistance = 1f, float maxDistance = 100f, string overrideBus = null, float volume = -1f)
	{
		Sound val = AudioUtils.CreateSound(clip, (MODE)4210704);
		if (maxDistance > 0f)
		{
			val.set3DMinMaxDistance(minDistance, maxDistance);
		}
		CustomSoundHandler.RegisterCustomSound(soundPath, val, string.IsNullOrEmpty(overrideBus) ? "bus:/master/SFX_for_pause/PDA_pause/all/SFX/reverbsend" : overrideBus);
		return soundPath;
	}
}
