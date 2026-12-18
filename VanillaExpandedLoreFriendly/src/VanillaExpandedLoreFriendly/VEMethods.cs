using System;
using UWE;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;
using Object = UnityEngine.Object;
using VanillaExpandedLoreFriendly.Buildables;
using mset;
using CellLevel = LargeWorldEntity.CellLevel;
using Status = PowerSystem.Status;

namespace VanillaExpandedLoreFriendly;

public static class VEMethods
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public float delay;

		public AmmunitionSupplier supplier;

		internal bool _003CIAmmoSupplier_003Eb__0()
		{
			return Time.time >= delay && (Player.main) != null;
		}

		internal bool _003CIAmmoSupplier_003Eb__1()
		{
			return (supplier.powerRelay) != null;
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetVanillaPrefabs_003Ed__12 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private CoroutineTask<GameObject> _003CcurrentResult_solarPanel_003E5__1;

		private CoroutineTask<GameObject> _003CcurrentResult_precursorTeleporter_003E5__2;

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
		public _003CGetVanillaPrefabs_003Ed__12(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CcurrentResult_solarPanel_003E5__1 = null;
			_003CcurrentResult_precursorTeleporter_003E5__2 = null;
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
				_003CcurrentResult_solarPanel_003E5__1 = CraftData.GetPrefabForTechTypeAsync((TechType)1517, false);
				_003C_003E2__current = _003CcurrentResult_solarPanel_003E5__1;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				Vars.vanillaSolarPanel = _003CcurrentResult_solarPanel_003E5__1.GetResult();
				_003CcurrentResult_precursorTeleporter_003E5__2 = CraftData.GetPrefabForTechTypeAsync((TechType)4207, false);
				_003C_003E2__current = _003CcurrentResult_precursorTeleporter_003E5__2;
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				Vars.precursorTeleporter = _003CcurrentResult_precursorTeleporter_003E5__2.GetResult();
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
	private sealed class _003CIAmmoSupplier_003Ed__5 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AmmunitionSupplier supplier;

		private _003C_003Ec__DisplayClass5_0 _003C_003E8__1;

		private WaitUntil _003CwaitUntil_003E5__2;

		private float _003CsupplierRangeDistance_003E5__3;

		private float _003CsupplierRangeSqrMag_003E5__4;

		private int _003CrefillAmount_003E5__5;

		private Status _003CcurrentPower_003E5__6;

		private Status _003ClastPower_003E5__7;

		private List<TurretBase> _003Cturrets_003E5__8;

		private Vector3 _003CsupplierPos_003E5__9;

		private List<TurretBase>.Enumerator _003C_003Es__10;

		private TurretBase _003C_turret_003E5__11;

		private string _003CturretAmmo_003E5__12;

		private int _003CsupplierAmmoCount_003E5__13;

		private int _003CturretAmmoCount_003E5__14;

		private int _003CfillCount_003E5__15;

		private int _003Ci_003E5__16;

		private int _003Ca_003E5__17;

		private List<Battery>.Enumerator _003C_003Es__18;

		private Battery _003C_ammoItem_003E5__19;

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
		public _003CIAmmoSupplier_003Ed__5(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003E8__1 = null;
			_003CwaitUntil_003E5__2 = null;
			_003Cturrets_003E5__8 = null;
			_003C_003Es__10 = default(List<TurretBase>.Enumerator);
			_003C_turret_003E5__11 = null;
			_003CturretAmmo_003E5__12 = null;
			_003C_003Es__18 = default(List<Battery>.Enumerator);
			_003C_ammoItem_003E5__19 = null;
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
				_003C_003E8__1 = new _003C_003Ec__DisplayClass5_0();
				_003C_003E8__1.supplier = supplier;
				_003C_003E8__1.delay = Time.time + 5f;
				_003CwaitUntil_003E5__2 = new WaitUntil((Func<bool>)(() => Time.time >= _003C_003E8__1.delay && (Player.main) != null));
				_003C_003E2__current = _003CwaitUntil_003E5__2;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003CsupplierRangeDistance_003E5__3 = Vars.config.ammunitionSupplierRange;
				_003CsupplierRangeSqrMag_003E5__4 = _003CsupplierRangeDistance_003E5__3 * _003CsupplierRangeDistance_003E5__3;
				_003CsupplierRangeDistance_003E5__3 = 0f;
				_003CrefillAmount_003E5__5 = Vars.config.ammunitionSupplierRefillAmount;
				_003C_003E2__current = (object)new WaitUntil((Func<bool>)(() => (_003C_003E8__1.supplier.powerRelay) != null));
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				break;
			case 3:
				_003C_003E1__state = -1;
				break;
			}
			if ((_003C_003E8__1.supplier) != null)
			{
				if (_003C_003E8__1.supplier.constructable.constructed)
				{
					_003CcurrentPower_003E5__6 = _003C_003E8__1.supplier.powerRelay.GetPowerStatus();
					_003ClastPower_003E5__7 = _003C_003E8__1.supplier.lastPower;
					if (_003ClastPower_003E5__7 != _003CcurrentPower_003E5__6)
					{
						_003C_003E8__1.supplier.lastPower = _003CcurrentPower_003E5__6;
						if ((int)_003CcurrentPower_003E5__6 > 0)
						{
							_003C_003E8__1.supplier.hg_ammoCase.gameObject.SetActive(true);
							_003C_003E8__1.supplier.hg_fx1.gameObject.SetActive(true);
							_003C_003E8__1.supplier.hg_fx2.gameObject.SetActive(true);
							_003C_003E8__1.supplier.hg_ammoCase.Play();
							_003C_003E8__1.supplier.hg_fx1.Play();
							_003C_003E8__1.supplier.hg_fx2.Play();
						}
						else
						{
							_003C_003E8__1.supplier.hg_ammoCase.gameObject.SetActive(false);
							_003C_003E8__1.supplier.hg_fx1.gameObject.SetActive(false);
							_003C_003E8__1.supplier.hg_fx2.gameObject.SetActive(false);
						}
					}
					if ((int)_003CcurrentPower_003E5__6 > 0 && _003C_003E8__1.supplier.container.storageRoot.transform.childCount > 0)
					{
						_003Cturrets_003E5__8 = VETurretMethods.turrets;
						if (_003Cturrets_003E5__8.Count > 0)
						{
							_003CsupplierPos_003E5__9 = _003C_003E8__1.supplier.transform.position;
							_003C_003Es__10 = _003Cturrets_003E5__8.GetEnumerator();
							try
							{
								while (_003C_003Es__10.MoveNext())
								{
									_003C_turret_003E5__11 = _003C_003Es__10.Current;
									if ((_003C_turret_003E5__11) != null && (_003C_turret_003E5__11.constructable) != null && _003C_turret_003E5__11.constructable.constructed)
									{
										Vector3 val = _003C_turret_003E5__11.transform.position - _003CsupplierPos_003E5__9;
										if (val.sqrMagnitude <= _003CsupplierRangeSqrMag_003E5__4)
										{
											_003CturretAmmo_003E5__12 = _003C_turret_003E5__11.ammunitionName;
											_003CsupplierAmmoCount_003E5__13 = _003C_003E8__1.supplier.ammunitions[_003CturretAmmo_003E5__12].Count((Battery x) => (x) != null);
											_003CturretAmmoCount_003E5__14 = _003C_turret_003E5__11.ammunitions.Count((Battery x) => (x) != null);
											if (_003CsupplierAmmoCount_003E5__13 > 0 && _003CturretAmmoCount_003E5__14 < _003CrefillAmount_003E5__5)
											{
												_003CfillCount_003E5__15 = _003CrefillAmount_003E5__5 - _003CturretAmmoCount_003E5__14;
												_003Ci_003E5__16 = 0;
												while (_003Ci_003E5__16 < _003CfillCount_003E5__15)
												{
													_003Ca_003E5__17 = 0;
													_003C_003Es__18 = _003C_003E8__1.supplier.ammunitions[_003CturretAmmo_003E5__12].GetEnumerator();
													try
													{
														while (_003C_003Es__18.MoveNext())
														{
															_003C_ammoItem_003E5__19 = _003C_003Es__18.Current;
															if ((_003C_ammoItem_003E5__19) != null)
															{
																_003C_ammoItem_003E5__19.transform.SetParent(_003C_turret_003E5__11.storageRoot.transform);
																_003C_turret_003E5__11.container.container.AddItem(_003C_ammoItem_003E5__19.GetComponent<Pickupable>());
																break;
															}
															_003Ca_003E5__17++;
															_003C_ammoItem_003E5__19 = null;
														}
													}
													finally
													{
														_003C_003Es__18.Dispose();
													}
													_003C_003Es__18 = default(List<Battery>.Enumerator);
													_003Ci_003E5__16++;
												}
											}
											_003CturretAmmo_003E5__12 = null;
										}
									}
									_003C_turret_003E5__11 = null;
								}
							}
							finally
							{
								_003C_003Es__10.Dispose();
							}
							_003C_003Es__10 = default(List<TurretBase>.Enumerator);
						}
						_003Cturrets_003E5__8 = null;
					}
				}
				_003C_003E2__current = delay_ammoSupplier;
				_003C_003E1__state = 3;
				return true;
			}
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

	[CompilerGenerated]
	private sealed class _003CIFixSkyApplier_003Ed__3 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public VEBuildable buildable;

		private SkyApplier _003CskyApplier_003E5__1;

		private Transform _003Ct_parent_003E5__2;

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
		public _003CIFixSkyApplier_003Ed__3(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CskyApplier_003E5__1 = null;
			_003Ct_parent_003E5__2 = null;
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
				break;
			case 1:
				_003C_003E1__state = -1;
				_003CskyApplier_003E5__1 = null;
				_003Ct_parent_003E5__2 = null;
				break;
			}
			if ((buildable) != null)
			{
				_003CskyApplier_003E5__1 = buildable.skyApplier;
				_003Ct_parent_003E5__2 = buildable.t_parent;
				if (_003CskyApplier_003E5__1.InspectorEnvironmentSky == null && (_003Ct_parent_003E5__2) != null)
				{
					buildable.FixBuildableSkyApplierBug(_003Ct_parent_003E5__2);
				}
				_003C_003E2__current = delay_skyApplier;
				_003C_003E1__state = 1;
				return true;
			}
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

	[CompilerGenerated]
	private sealed class _003CIRegisterPowerThing_003Ed__13 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject prefab;

		private GameObject _003CpowerFX_attachPoint_003E5__1;

		private GameObject _003CvanillaSolarPanel_003E5__2;

		private PowerFX _003CvanillaPowerFX_003E5__3;

		private PowerRelay _003CvanillaPowerRelay_003E5__4;

		private PowerFX _003CpowerFX_003E5__5;

		private PowerRelay _003CpowerRelay_003E5__6;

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
		public _003CIRegisterPowerThing_003Ed__13(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CpowerFX_attachPoint_003E5__1 = null;
			_003CvanillaSolarPanel_003E5__2 = null;
			_003CvanillaPowerFX_003E5__3 = null;
			_003CvanillaPowerRelay_003E5__4 = null;
			_003CpowerFX_003E5__5 = null;
			_003CpowerRelay_003E5__6 = null;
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
				_003C_003E2__current = (object)new WaitUntil((Func<bool>)(() => (Vars.vanillaSolarPanel) != null));
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003CpowerFX_attachPoint_003E5__1 = new GameObject("powerFX_AttachPoint");
				_003CpowerFX_attachPoint_003E5__1.transform.SetParent(prefab.transform);
				_003CpowerFX_attachPoint_003E5__1.transform.localPosition = Vector3.zero;
				_003CvanillaSolarPanel_003E5__2 = Vars.vanillaSolarPanel;
				_003CvanillaPowerFX_003E5__3 = _003CvanillaSolarPanel_003E5__2.GetComponent<PowerFX>();
				_003CvanillaPowerRelay_003E5__4 = _003CvanillaSolarPanel_003E5__2.GetComponent<PowerRelay>();
				_003CpowerFX_003E5__5 = Radical.EnsureComponent<PowerFX>(prefab);
				_003CpowerFX_003E5__5.attachPoint = _003CpowerFX_attachPoint_003E5__1.transform;
				_003CpowerFX_003E5__5.vfxPrefab = _003CvanillaPowerFX_003E5__3.vfxPrefab;
				_003CpowerRelay_003E5__6 = Radical.EnsureComponent<PowerRelay>(prefab);
				_003CpowerRelay_003E5__6.powerSystemPreviewPrefab = _003CvanillaPowerRelay_003E5__4.powerSystemPreviewPrefab;
				GameAccess.SetPowerRelayConstructable(_003CpowerRelay_003E5__6, prefab.GetComponent<Constructable>());
				_003CpowerRelay_003E5__6.internalPowerSource = prefab.GetComponent<PowerSource>();
				_003CpowerRelay_003E5__6.maxOutboundDistance = 15;
				GameAccess.SetPowerRelayLastCanConnect(_003CpowerRelay_003E5__6, true);
				_003CpowerRelay_003E5__6.powerFX = _003CpowerFX_003E5__5;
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
	private sealed class _003CISolarPanelSetDepthCurve_003Ed__11 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LargeSolarPanel largeSolarPanel;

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
		public _003CISolarPanelSetDepthCurve_003Ed__11(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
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
				_003C_003E2__current = (object)new WaitUntil((Func<bool>)(() => (Vars.vanillaSolarPanel) != null));
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				largeSolarPanel.depthCurve = Vars.vanillaSolarPanel.GetComponent<SolarPanel>().depthCurve;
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

	public static WaitForSeconds delay_teleporterPowerUpdate;

	public static WaitForSeconds delay_ammoSupplier = new WaitForSeconds(1f);

	public static WaitForSeconds delay_skyApplier = new WaitForSeconds(5f);

	[IteratorStateMachine(typeof(_003CIFixSkyApplier_003Ed__3))]
	public static IEnumerator IFixSkyApplier(VEBuildable buildable)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CIFixSkyApplier_003Ed__3(0)
		{
			buildable = buildable
		};
	}

	public static void FixBuildableSkyApplierBug(this VEBuildable gameObject, Transform playerBase)
	{
		gameObject.transform.SetParent(playerBase);
		Transform val = playerBase.Find("SkyBaseInterior");
		if (!((val) == null))
		{
			Sky component = val.GetComponent<Sky>();
			SkyApplier component2 = gameObject.GetComponent<SkyApplier>();
			component2.SetCustomSky(component);
		}
	}

	[IteratorStateMachine(typeof(_003CIAmmoSupplier_003Ed__5))]
	public static IEnumerator IAmmoSupplier(AmmunitionSupplier supplier)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CIAmmoSupplier_003Ed__5(0)
		{
			supplier = supplier
		};
	}

	public static void ModifyItemToTorpedo(GameObject prefab, int ammunitionCapacity)
	{
		AssetBundle assetBundle = Vars.assetBundle;
		Transform val = prefab.transform.Find("model");
		foreach (Transform item in val)
		{
			Transform val2 = item;
			val2.gameObject.SetActive(false);
		}
		GameObject val3 = assetBundle.LoadAsset<GameObject>("DisplayTorpedo");
		GameObject val4 = Object.Instantiate<GameObject>(val3);
		val4.name = "Torpedo";
		val4.transform.SetParent(val);
		val4.transform.localPosition = new Vector3(0f, 0.05f, 0f);
		val4.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
		MaterialUtils.ApplySNShaders(val4, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
		Battery component = prefab.GetComponent<Battery>();
		component._capacity = ammunitionCapacity;
		component.charge = ammunitionCapacity;
		VFXFabricating component2 = val.GetComponent<VFXFabricating>();
		component2.posOffset = new Vector3(0f, 0f, 0f);
	}

	public static void ModifyItemToAmmoBox(GameObject prefab, int ammunitionCapacity)
	{
		AssetBundle assetBundle = Vars.assetBundle;
		Transform val = prefab.transform.Find("model");
		foreach (Transform item in val)
		{
			Transform val2 = item;
			val2.gameObject.SetActive(false);
		}
		GameObject val3 = assetBundle.LoadAsset<GameObject>("AmmunitionCase");
		GameObject val4 = Object.Instantiate<GameObject>(val3);
		val4.name = "AmmunitionCase";
		val4.transform.SetParent(val);
		val4.transform.localPosition = Vector3.zero;
		val4.transform.localRotation = Quaternion.identity;
		MaterialUtils.ApplySNShaders(val4, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
		Battery component = prefab.GetComponent<Battery>();
		component._capacity = ammunitionCapacity;
		component.charge = ammunitionCapacity;
		VFXFabricating component2 = val.GetComponent<VFXFabricating>();
		component2.posOffset = new Vector3(0.0001f, 0.255f, 0.038f);
	}

	public static void RegisterItem(CustomPrefab customPrefab, PrefabTemplate prefabTemplate, Vector2int itemSize, RecipeData recipeData, CraftTree.Type craftTreeType, string[] stepsToFabricator, TechGroup techGroup, TechCategory techCategory, TechType unlockTechType, int unlockFragmentsRequired)
	{
		PrefabInfo info = customPrefab.Info;
		customPrefab.Info = info.WithSizeInInventory(itemSize);
		customPrefab.SetGameObject(prefabTemplate);
		if (recipeData != null)
		{
			GadgetExtensions.SetRecipe((ICustomPrefab)(object)customPrefab, recipeData).WithFabricatorType(CraftTree.Type.Fabricator).WithStepsToFabricatorTab(stepsToFabricator);
		}
		GadgetExtensions.SetPdaGroupCategory((ICustomPrefab)(object)customPrefab, techGroup, techCategory);
		ScanningGadget val = GadgetExtensions.SetUnlock((ICustomPrefab)(object)customPrefab, unlockTechType, unlockFragmentsRequired);
		info = customPrefab.Info;
		switch (info.ClassID)
		{
		case "turretblastermk1_ammo":
			val.RequiredForUnlock = Registries.turret_blaster;
			break;
		case "turretplasma_ammo":
			val.RequiredForUnlock = Registries.turret_plasmaTurret;
			break;
		case "turrettorpedo_ammo":
			val.RequiredForUnlock = Registries.turret_torpedoTurret;
			break;
		}
		customPrefab.Register();
	}

	public static float SignedAngle(this Quaternion rotationA, Quaternion rotationB)
	{
		Vector3 val = rotationA * Vector3.forward;
		Vector3 val2 = rotationB * Vector3.forward;
		float num = Mathf.Atan2(val.y, val.z) * 57.29578f;
		float num2 = Mathf.Atan2(val2.y, val2.z) * 57.29578f;
		return Mathf.DeltaAngle(num, num2);
	}

	public static Texture2D LoadTexture(string filePath, int resoWidth, int resoHeight)
	{
		byte[] array = File.ReadAllBytes(filePath);
		Texture2D val = new Texture2D(resoWidth, resoHeight);
		ImageConversion.LoadImage(val, array);
		return val;
	}

	[IteratorStateMachine(typeof(_003CISolarPanelSetDepthCurve_003Ed__11))]
	public static IEnumerator ISolarPanelSetDepthCurve(LargeSolarPanel largeSolarPanel)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CISolarPanelSetDepthCurve_003Ed__11(0)
		{
			largeSolarPanel = largeSolarPanel
		};
	}

	[IteratorStateMachine(typeof(_003CGetVanillaPrefabs_003Ed__12))]
	public static IEnumerator GetVanillaPrefabs()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CGetVanillaPrefabs_003Ed__12(0);
	}

	[IteratorStateMachine(typeof(_003CIRegisterPowerThing_003Ed__13))]
	public static IEnumerator IRegisterPowerThing(this GameObject prefab)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CIRegisterPowerThing_003Ed__13(0)
		{
			prefab = prefab
		};
	}

	public static void RegisterPowerThing(this GameObject prefab, float maxPower)
	{
		PowerSource val = Radical.EnsureComponent<PowerSource>(prefab);
		val.maxPower = maxPower;
		Plugin.Get.StartCoroutine(prefab.IRegisterPowerThing());
	}

	public static void PlayFMODSound(string soundName, Transform position, float soundRadiusObsolete = 20f)
	{
		FMODAsset fmodAsset = AudioUtils.GetFmodAsset(soundName, (string)null);
		Utils.PlayFMODAsset(fmodAsset, position, soundRadiusObsolete);
	}

	public static void RegisterStorage(this GameObject prefab, string rootName, string rootClassID, int width, int height, string openSound, string closeSound, bool animated = true, bool preventDeconstructionIfNotEmpty = true)
	{
		PrefabUtils.AddStorageContainer(prefab, rootName, rootClassID, width, height, preventDeconstructionIfNotEmpty);
		if (animated)
		{
			StorageAnimator storageAnimator = prefab.AddComponent<StorageAnimator>();
			storageAnimator.animator = prefab.GetComponentInChildren<Animator>();
			storageAnimator.sound_open = openSound;
			storageAnimator.sound_close = closeSound;
		}
	}

	public static void DefaultSettings(this Constructable constructable, bool inside = true, bool ceilingOnly = false)
	{
		if (inside)
		{
			constructable.allowedInBase = true;
			constructable.allowedInSub = true;
			constructable.allowedOutside = false;
			constructable.allowedOnWall = false;
			constructable.allowedOnGround = true;
			constructable.allowedOnCeiling = ceilingOnly;
		}
		else
		{
			constructable.allowedOnGround = true;
			constructable.allowedOutside = true;
			constructable.allowedOnWall = false;
			constructable.allowedInSub = false;
			constructable.allowedOnCeiling = false;
			constructable.allowedInBase = false;
		}
		constructable.rotationEnabled = true;
	}

	public static CustomPrefab RegisterBuildableObject(string className, string displayName, string desc, Sprite icon, GameObject prefab, TechGroup techGroup, TechCategory techCategory, RecipeData recipes, TechType unlockTechType, int fragmentsToScan, out Constructable constructable, out ScanningGadget scanningGadget, CellLevel cellLevel = 0)
	{
		PrefabUtils.AddBasicComponents(prefab, className, (TechType)0, cellLevel);
		Renderer[] componentsInChildren = prefab.GetComponentsInChildren<Renderer>();
		prefab.GetComponent<SkyApplier>().renderers = componentsInChildren;
		Shader shader = Shader.Find("MarmosetUBER");
		Renderer[] array = componentsInChildren;
		foreach (Renderer val in array)
		{
			if (!(val is ParticleSystemRenderer))
			{
				Material[] sharedMaterials = val.sharedMaterials;
				for (int j = 0; j < sharedMaterials.Length; j++)
				{
					sharedMaterials[j].shader = shader;
					sharedMaterials[j].EnableKeyword("MARMO_EMISSION");
					sharedMaterials[j].EnableKeyword("MARMO_SPECMAP");
				}
			}
		}
		constructable = prefab.AddComponent<Constructable>();
		constructable.model = (prefab.transform.GetChild(0)).gameObject;
		constructable.rotationEnabled = true;
		Rigidbody component = prefab.GetComponent<Rigidbody>();
		WorldForces component2 = prefab.GetComponent<WorldForces>();
		if ((component) != null)
		{
			Object.DestroyImmediate((component));
		}
		if ((component2) != null)
		{
			Object.DestroyImmediate((component2));
		}
		ConstructableBounds val2 = prefab.AddComponent<ConstructableBounds>();
		Transform transform = Radical.FindChild(prefab, "ConstructionBounds").transform;
		BoxCollider component3 = transform.GetComponent<BoxCollider>();
		val2.bounds.position = component3.center;
		val2.bounds.size = component3.size;
		Object.Destroy(transform.gameObject);
		TechTag val3 = Radical.EnsureComponent<TechTag>(prefab);
		CustomPrefab val4 = new CustomPrefab(className, displayName, desc, icon);
		GadgetExtensions.SetPdaGroupCategory((ICustomPrefab)(object)val4, techGroup, techCategory).SetBuildable(true);
		GadgetExtensions.SetRecipe((ICustomPrefab)(object)val4, recipes);
		scanningGadget = GadgetExtensions.SetUnlock((ICustomPrefab)(object)val4, unlockTechType, 1);
		if (className == "ve_telepad")
		{
			scanningGadget = GadgetExtensions.SetUnlock((ICustomPrefab)(object)val4, unlockTechType, 1);
			scanningGadget.RequiredForUnlock = (TechType)4207;
		}
		val4.SetGameObject(prefab);
		val4.Register();
		prefab.AddComponent<VEBuildable>();
		return val4;
	}
}
