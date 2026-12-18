using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using BepInEx.Logging;
using KallieʼsPropPack.MonoBehaviours;
using KallieʼsPropPack.PrefabLoading;
using Nautilus.Extensions;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UWE;
using UnityEngine;

using MaterialType = Nautilus.Utility.MaterialUtils.MaterialType;

using Object = UnityEngine.Object;

namespace KallieʼsPropPack.Prefabs.Lab;

public class StaticLabProp : IEpicPrefabFactory
{
	private class LabPropMaterialModifier : MaterialModifier
	{
		public override void EditMaterial(Material material, Renderer renderer, int materialIndex, MaterialType materialType)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I4
			if ((int)materialType == 1 && ((Object)((Component)renderer).gameObject).name.Contains("Glass"))
			{
				material.SetFloat(Fresnel, 0f);
				material.SetFloat(Shininess, 7f);
				material.SetFloat(IblReductionAtNight, 0.9f);
			}
			else if (((Object)material).name.Contains("Frame"))
			{
				material.SetFloat(Shininess, 6.5f);
				material.SetFloat(IblReductionAtNight, 0.97f);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003CApplyBaseGameMaterials_003Ed__6 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject prefab;

		public StaticLabProp _003C_003E4__this;

		private string _003Cname_003E5__1;

		private IPrefabRequest _003CdoorFrameTask_003E5__2;

		private GameObject _003CdoorFrame_003E5__3;

		private Renderer _003Crenderer_003E5__4;

		private Material[] _003Cmaterials_003E5__5;

		private IPrefabRequest _003CventTask_003E5__6;

		private GameObject _003CwreckRoom01_003E5__7;

		private Renderer _003CinteriorRenderer_003E5__8;

		private Renderer _003Crenderer_003E5__9;

		private Material[] _003Cmaterials_003E5__10;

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
		public _003CApplyBaseGameMaterials_003Ed__6(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Cname_003E5__1 = null;
			_003CdoorFrameTask_003E5__2 = null;
			_003CdoorFrame_003E5__3 = null;
			_003Crenderer_003E5__4 = null;
			_003Cmaterials_003E5__5 = null;
			_003CventTask_003E5__6 = null;
			_003CwreckRoom01_003E5__7 = null;
			_003CinteriorRenderer_003E5__8 = null;
			_003Crenderer_003E5__9 = null;
			_003Cmaterials_003E5__10 = null;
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
				_003Cname_003E5__1 = ((Object)prefab).name.ToLower();
				if (_003Cname_003E5__1.Contains("wall"))
				{
					if (_003Cname_003E5__1.Contains("door") && _003Cname_003E5__1.Contains("withframe"))
					{
						_003CdoorFrameTask_003E5__2 = PrefabDatabase.GetPrefabAsync("055b3160-f57b-46ba-80f5-b708d0c8180e");
						_003C_003E2__current = _003CdoorFrameTask_003E5__2;
						_003C_003E1__state = 1;
						return true;
					}
					if (_003Cname_003E5__1.Contains("vent"))
					{
						_003CventTask_003E5__6 = PrefabDatabase.GetPrefabAsync("23a63afb-dbdd-4b34-b2f8-b423eb8d6f45");
						_003C_003E2__current = _003CventTask_003E5__6;
						_003C_003E1__state = 2;
						return true;
					}
				}
				break;
			case 1:
				_003C_003E1__state = -1;
				if (!_003CdoorFrameTask_003E5__2.TryGetPrefab(out _003CdoorFrame_003E5__3))
				{
					Plugin.Logger.LogError((object)"Failed to find door frame prefab!");
					return false;
				}
				_003Crenderer_003E5__4 = prefab.GetComponentInChildren<Renderer>();
				_003Cmaterials_003E5__5 = _003Crenderer_003E5__4.sharedMaterials;
				_003Cmaterials_003E5__5[1] = FixDarkMaterial(_003CdoorFrame_003E5__3.GetComponentInChildren<Renderer>().materials[0]);
				_003Crenderer_003E5__4.materials = _003Cmaterials_003E5__5;
				_003CdoorFrameTask_003E5__2 = null;
				_003CdoorFrame_003E5__3 = null;
				_003Crenderer_003E5__4 = null;
				_003Cmaterials_003E5__5 = null;
				break;
			case 2:
				_003C_003E1__state = -1;
				if (!_003CventTask_003E5__6.TryGetPrefab(out _003CwreckRoom01_003E5__7))
				{
					Plugin.Logger.LogError((object)"Failed to find ExplorableWreckRoom01 prefab!");
					return false;
				}
				_003CinteriorRenderer_003E5__8 = ((Component)_003CwreckRoom01_003E5__7.transform.Find("explorable_wreckage_modular_room_01/room_01_interior")).GetComponent<Renderer>();
				_003Crenderer_003E5__9 = prefab.GetComponentInChildren<Renderer>();
				_003Cmaterials_003E5__10 = _003Crenderer_003E5__9.materials;
				_003Cmaterials_003E5__10[1] = FixDarkMaterial(_003CinteriorRenderer_003E5__8.sharedMaterials[3]);
				_003Cmaterials_003E5__10[2] = FixDarkMaterial(_003CinteriorRenderer_003E5__8.sharedMaterials[5]);
				_003Cmaterials_003E5__10[3] = FixDarkMaterial(_003CinteriorRenderer_003E5__8.sharedMaterials[4]);
				_003Crenderer_003E5__9.materials = _003Cmaterials_003E5__10;
				_003CventTask_003E5__6 = null;
				_003CwreckRoom01_003E5__7 = null;
				_003CinteriorRenderer_003E5__8 = null;
				_003Crenderer_003E5__9 = null;
				_003Cmaterials_003E5__10 = null;
				break;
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
	private sealed class _003CBuildVariant_003Ed__5 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject prefab;

		public LoadedPrefabRegistrationData.Parameter[] parameters;

		public StaticLabProp _003C_003E4__this;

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
		public _003CBuildVariant_003Ed__5(int _003C_003E1__state)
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
				if (parameters == null)
				{
					return false;
				}
				_003C_003E2__current = _003C_003E4__this.ApplyBaseGameMaterials(prefab);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = _003C_003E4__this.SetUpLights(prefab, parameters);
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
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
	private sealed class _003CSetUpLights_003Ed__8 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject prefab;

		public LoadedPrefabRegistrationData.Parameter[] parameters;

		public StaticLabProp _003C_003E4__this;

		private bool _003ChasFlicker_003E5__1;

		private bool _003CisVolumetric_003E5__2;

		private bool _003CisOff_003E5__3;

		private LoadedPrefabRegistrationData.Parameter[] _003C_003Es__4;

		private int _003C_003Es__5;

		private LoadedPrefabRegistrationData.Parameter _003Cparam_003E5__6;

		private Renderer[] _003C_003Es__7;

		private int _003C_003Es__8;

		private Renderer _003Crenderer_003E5__9;

		private Material[] _003Cmaterials_003E5__10;

		private Material[] _003C_003Es__11;

		private int _003C_003Es__12;

		private Material _003Cmaterial_003E5__13;

		private Light[] _003C_003Es__14;

		private int _003C_003Es__15;

		private Light _003Clight_003E5__16;

		private Light[] _003Clights_003E5__17;

		private bool _003ChasPointLights_003E5__18;

		private bool _003ChasSpotLights_003E5__19;

		private VFXVolumetricLight _003CvolumetricSpotLight_003E5__20;

		private VFXVolumetricLight _003CvolumetricPointLight_003E5__21;

		private Light[] _003C_003Es__22;

		private int _003C_003Es__23;

		private Light _003Clight_003E5__24;

		private IPrefabRequest _003CspotlightTask_003E5__25;

		private GameObject _003CspotlightPrefab_003E5__26;

		private IPrefabRequest _003CpointLightTask_003E5__27;

		private GameObject _003CpointLightPrefab_003E5__28;

		private Light[] _003C_003Es__29;

		private int _003C_003Es__30;

		private Light _003Clight_003E5__31;

		private VFXVolumetricLight _003CreferenceLight_003E5__32;

		private VFXVolumetricLight _003Cvfx_003E5__33;

		private LabLightFlicker _003Cflicker_003E5__34;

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
		public _003CSetUpLights_003Ed__8(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003Es__4 = null;
			_003Cparam_003E5__6 = null;
			_003C_003Es__7 = null;
			_003Crenderer_003E5__9 = null;
			_003Cmaterials_003E5__10 = null;
			_003C_003Es__11 = null;
			_003Cmaterial_003E5__13 = null;
			_003C_003Es__14 = null;
			_003Clight_003E5__16 = null;
			_003Clights_003E5__17 = null;
			_003CvolumetricSpotLight_003E5__20 = null;
			_003CvolumetricPointLight_003E5__21 = null;
			_003C_003Es__22 = null;
			_003Clight_003E5__24 = null;
			_003CspotlightTask_003E5__25 = null;
			_003CspotlightPrefab_003E5__26 = null;
			_003CpointLightTask_003E5__27 = null;
			_003CpointLightPrefab_003E5__28 = null;
			_003C_003Es__29 = null;
			_003Clight_003E5__31 = null;
			_003CreferenceLight_003E5__32 = null;
			_003Cvfx_003E5__33 = null;
			_003Cflicker_003E5__34 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bb: Invalid comparison between Unknown and I4
			//IL_0308: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Invalid comparison between Unknown and I4
			//IL_0325: Unknown result type (might be due to invalid IL or missing references)
			//IL_032b: Invalid comparison between Unknown and I4
			//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003ChasFlicker_003E5__1 = false;
				_003CisVolumetric_003E5__2 = true;
				_003CisOff_003E5__3 = false;
				_003C_003Es__4 = parameters;
				for (_003C_003Es__5 = 0; _003C_003Es__5 < _003C_003Es__4.Length; _003C_003Es__5++)
				{
					_003Cparam_003E5__6 = _003C_003Es__4[_003C_003Es__5];
					if (_003Cparam_003E5__6.parameterName == "nonvolumetric")
					{
						_003CisVolumetric_003E5__2 = !_003Cparam_003E5__6.GetValue<bool>();
					}
					if (_003Cparam_003E5__6.parameterName == "flickering")
					{
						_003ChasFlicker_003E5__1 = _003Cparam_003E5__6.GetValue<bool>();
					}
					if (_003Cparam_003E5__6.parameterName == "off")
					{
						_003CisOff_003E5__3 = _003Cparam_003E5__6.GetValue<bool>();
					}
					_003Cparam_003E5__6 = null;
				}
				_003C_003Es__4 = null;
				if (_003CisOff_003E5__3)
				{
					_003C_003Es__7 = prefab.GetComponentsInChildren<Renderer>(true);
					for (_003C_003Es__8 = 0; _003C_003Es__8 < _003C_003Es__7.Length; _003C_003Es__8++)
					{
						_003Crenderer_003E5__9 = _003C_003Es__7[_003C_003Es__8];
						_003Cmaterials_003E5__10 = _003Crenderer_003E5__9.materials;
						_003C_003Es__11 = _003Cmaterials_003E5__10;
						for (_003C_003Es__12 = 0; _003C_003Es__12 < _003C_003Es__11.Length; _003C_003Es__12++)
						{
							_003Cmaterial_003E5__13 = _003C_003Es__11[_003C_003Es__12];
							_003Cmaterial_003E5__13.SetFloat(GlowStrength, 0f);
							_003Cmaterial_003E5__13.SetFloat(GlowStrengthNight, 0f);
							_003Cmaterial_003E5__13 = null;
						}
						_003C_003Es__11 = null;
						_003Cmaterials_003E5__10 = null;
						_003Crenderer_003E5__9 = null;
					}
					_003C_003Es__7 = null;
					_003C_003Es__14 = prefab.GetComponentsInChildren<Light>(true);
					for (_003C_003Es__15 = 0; _003C_003Es__15 < _003C_003Es__14.Length; _003C_003Es__15++)
					{
						_003Clight_003E5__16 = _003C_003Es__14[_003C_003Es__15];
						((Behaviour)_003Clight_003E5__16).enabled = false;
						_003Clight_003E5__16 = null;
					}
					_003C_003Es__14 = null;
					break;
				}
				if (!_003CisVolumetric_003E5__2)
				{
					break;
				}
				_003Clights_003E5__17 = prefab.GetComponentsInChildren<Light>(true);
				_003ChasPointLights_003E5__18 = false;
				_003ChasSpotLights_003E5__19 = false;
				_003C_003Es__22 = _003Clights_003E5__17;
				for (_003C_003Es__23 = 0; _003C_003Es__23 < _003C_003Es__22.Length; _003C_003Es__23++)
				{
					_003Clight_003E5__24 = _003C_003Es__22[_003C_003Es__23];
					if ((int)_003Clight_003E5__24.type == 2)
					{
						_003ChasPointLights_003E5__18 = true;
					}
					else if ((int)_003Clight_003E5__24.type == 0)
					{
						_003ChasSpotLights_003E5__19 = true;
					}
					_003Clight_003E5__24 = null;
				}
				_003C_003Es__22 = null;
				_003CvolumetricSpotLight_003E5__20 = null;
				_003CvolumetricPointLight_003E5__21 = null;
				if (_003ChasSpotLights_003E5__19)
				{
					_003CspotlightTask_003E5__25 = PrefabDatabase.GetPrefabAsync("9912d6c1-f0fa-4a66-a827-4469539f5eb3");
					_003C_003E2__current = _003CspotlightTask_003E5__25;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_03fb;
			case 1:
				_003C_003E1__state = -1;
				if (_003CspotlightTask_003E5__25.TryGetPrefab(out _003CspotlightPrefab_003E5__26))
				{
					_003CvolumetricSpotLight_003E5__20 = _003CspotlightPrefab_003E5__26.GetComponent<VFXVolumetricLight>();
				}
				else
				{
					Plugin.Logger.LogError((object)"Failed to load volumetric spotlight prefab");
				}
				_003CspotlightTask_003E5__25 = null;
				_003CspotlightPrefab_003E5__26 = null;
				goto IL_03fb;
			case 2:
				{
					_003C_003E1__state = -1;
					if (_003CpointLightTask_003E5__27.TryGetPrefab(out _003CpointLightPrefab_003E5__28))
					{
						_003CvolumetricPointLight_003E5__21 = _003CpointLightPrefab_003E5__28.GetComponentInChildren<VFXVolumetricLight>();
					}
					else
					{
						Plugin.Logger.LogError((object)"Failed to load volumetric point light prefab");
					}
					_003CpointLightTask_003E5__27 = null;
					_003CpointLightPrefab_003E5__28 = null;
					goto IL_0481;
				}
				IL_03fb:
				if (_003ChasPointLights_003E5__18)
				{
					_003CpointLightTask_003E5__27 = PrefabDatabase.GetPrefabAsync("c40b819e-3a2f-4fa3-a0c5-47f2191f5652");
					_003C_003E2__current = _003CpointLightTask_003E5__27;
					_003C_003E1__state = 2;
					return true;
				}
				goto IL_0481;
				IL_0481:
				_003C_003Es__29 = _003Clights_003E5__17;
				for (_003C_003Es__30 = 0; _003C_003Es__30 < _003C_003Es__29.Length; _003C_003Es__30++)
				{
					_003Clight_003E5__31 = _003C_003Es__29[_003C_003Es__30];
					_003CreferenceLight_003E5__32 = (((int)_003Clight_003E5__31.type == 2) ? _003CvolumetricPointLight_003E5__21 : _003CvolumetricSpotLight_003E5__20);
					if ((Object)(object)_003CreferenceLight_003E5__32 == (Object)null)
					{
						ManualLogSource logger = Plugin.Logger;
						LightType type = _003Clight_003E5__31.type;
						logger.LogWarning((object)("Failed to load volumetric light for LightType: " + type.ToString()));
					}
					else
					{
						_003Cvfx_003E5__33 = ((Component)_003Clight_003E5__31).gameObject.AddComponent<VFXVolumetricLight>();
						_003Cvfx_003E5__33.volumGO = Object.Instantiate<GameObject>(((Component)GameObjectExtensions.SearchChild(((Component)_003CreferenceLight_003E5__32).transform, "x_FakeVolumletricLight")).gameObject, ((Component)_003Clight_003E5__31).transform);
						_003Cvfx_003E5__33.coneMat = _003CreferenceLight_003E5__32.coneMat;
						_003Cvfx_003E5__33.sphereMat = _003CreferenceLight_003E5__32.sphereMat;
						_003Cvfx_003E5__33.lightSource = _003Clight_003E5__31;
						_003Cvfx_003E5__33.lightType = _003Clight_003E5__31.type;
						_003Cvfx_003E5__33.syncMeshWithLight = true;
						_003CreferenceLight_003E5__32 = null;
						_003Cvfx_003E5__33 = null;
						_003Clight_003E5__31 = null;
					}
				}
				_003C_003Es__29 = null;
				_003Clights_003E5__17 = null;
				_003CvolumetricSpotLight_003E5__20 = null;
				_003CvolumetricPointLight_003E5__21 = null;
				break;
			}
			if (_003ChasFlicker_003E5__1 && !_003CisOff_003E5__3)
			{
				_003Cflicker_003E5__34 = prefab.AddComponent<LabLightFlicker>();
				_003Cflicker_003E5__34.renderers = prefab.GetComponentsInChildren<Renderer>();
				_003Cflicker_003E5__34.lights = prefab.GetComponentsInChildren<Light>(true);
				_003Cflicker_003E5__34 = null;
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

	private static readonly int GlowStrengthNight = Shader.PropertyToID("_GlowStrengthNight");

	private static readonly int GlowStrength = Shader.PropertyToID("_GlowStrength");

	private static readonly int Fresnel = Shader.PropertyToID("_Fresnel");

	private static readonly int IblReductionAtNight = Shader.PropertyToID("_IBLreductionAtNight");

	private static readonly int Shininess = Shader.PropertyToID("_Shininess");

	public MaterialModifier[] MaterialModifiers { get; } = (MaterialModifier[])(object)new MaterialModifier[2]
	{
		(MaterialModifier)new DoubleSidedModifier((MaterialType[])(object)new MaterialType[1] { (MaterialType)2 }),
		new LabPropMaterialModifier()
	};


	[IteratorStateMachine(typeof(_003CBuildVariant_003Ed__5))]
	public IEnumerator BuildVariant(GameObject prefab, LoadedPrefabRegistrationData.Parameter[] parameters)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CBuildVariant_003Ed__5(0)
		{
			_003C_003E4__this = this,
			prefab = prefab,
			parameters = parameters
		};
	}

	[IteratorStateMachine(typeof(_003CApplyBaseGameMaterials_003Ed__6))]
	private IEnumerator ApplyBaseGameMaterials(GameObject prefab)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CApplyBaseGameMaterials_003Ed__6(0)
		{
			_003C_003E4__this = this,
			prefab = prefab
		};
	}

	private static Material FixDarkMaterial(Material original)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Material val = new Material(original);
		val.SetFloat("_EmissionLM", 0f);
		val.SetFloat("_EmissionLMNight", 0f);
		val.SetFloat("_LightmapStrength", 0f);
		val.color = Color.white;
		return val;
	}

	[IteratorStateMachine(typeof(_003CSetUpLights_003Ed__8))]
	private IEnumerator SetUpLights(GameObject prefab, LoadedPrefabRegistrationData.Parameter[] parameters)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CSetUpLights_003Ed__8(0)
		{
			_003C_003E4__this = this,
			prefab = prefab,
			parameters = parameters
		};
	}
}
