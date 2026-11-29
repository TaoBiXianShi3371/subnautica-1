using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using BepInEx.Logging;
using ECCLibrary.Data;
using ECCLibrary.Mono;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Handlers;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UWE;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ECCLibrary;

/// <summary>
/// Override this class to define a new creature. Call the <see cref="M:ECCLibrary.CreatureAsset.Register" /> method on an instance to add it to the game.
/// </summary>
public abstract class CreatureAsset
{
	[CompilerGenerated]
	private sealed class _003CGetGameObject_003Ed__28 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IOut<GameObject> gameObject;

		public CreatureAsset _003C_003E4__this;

		private GameObject _003Cprefab_003E5__1;

		private CreatureComponents _003Ccomponents_003E5__2;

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
		public _003CGetGameObject_003Ed__28(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Cprefab_003E5__1 = null;
			_003Ccomponents_003E5__2 = default(CreatureComponents);
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Expected O, but got Unknown
			GameObject obj;
			PrefabInfo prefabInfo;
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (!ObjectReferences.Done)
				{
					if (!ObjectReferences.StartedLoadingReferences)
					{
						_003C_003E2__current = ObjectReferences.SetReferences();
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003E2__current = (object)new WaitUntil((Func<bool>)(() => ObjectReferences.Done));
					_003C_003E1__state = 2;
					return true;
				}
				goto IL_00a9;
			case 1:
				_003C_003E1__state = -1;
				goto IL_00a9;
			case 2:
				_003C_003E1__state = -1;
				goto IL_00a9;
			case 3:
				{
					_003C_003E1__state = -1;
					_003C_003E4__this.ApplyMaterials(_003Cprefab_003E5__1);
					gameObject.Set(_003Cprefab_003E5__1);
					return false;
				}
				IL_00a9:
				_003Cprefab_003E5__1 = Object.Instantiate<GameObject>(_003C_003E4__this.Template.Model);
				obj = _003Cprefab_003E5__1;
				prefabInfo = _003C_003E4__this.PrefabInfo;
				((Object)obj).name = prefabInfo.ClassID;
				_003Cprefab_003E5__1.tag = "Creature";
				_003Cprefab_003E5__1.SetActive(false);
				_003Ccomponents_003E5__2 = _003C_003E4__this.AddComponents(_003Cprefab_003E5__1);
				_003C_003E2__current = _003C_003E4__this.ModifyPrefab(_003Cprefab_003E5__1, _003Ccomponents_003E5__2);
				_003C_003E1__state = 3;
				return true;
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
	private sealed class _003CModifyPrefabAsync_003Ed__29 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject prefab;

		public CreatureAsset _003C_003E4__this;

		private CreatureComponents _003Ccomponents_003E5__1;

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
		public _003CModifyPrefabAsync_003Ed__29(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Ccomponents_003E5__1 = default(CreatureComponents);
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
				if (!ObjectReferences.Done)
				{
					_003C_003E2__current = ObjectReferences.SetReferences();
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_0054;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0054;
			case 2:
				{
					_003C_003E1__state = -1;
					_003C_003E4__this.ApplyMaterials(prefab);
					return false;
				}
				IL_0054:
				_003Ccomponents_003E5__1 = _003C_003E4__this.AddComponents(prefab);
				_003C_003E2__current = _003C_003E4__this.ModifyPrefab(prefab, _003Ccomponents_003E5__1);
				_003C_003E1__state = 2;
				return true;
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

	private bool _registered;

	internal CreatureTemplate Template { get; set; }

	/// <summary>
	/// Essential information for registering the prefab.
	/// </summary>
	public PrefabInfo PrefabInfo { get; }

	/// <summary>
	/// A reference to the custom prefab instance for this creature. Note that this custom prefab is registered once the <see cref="M:ECCLibrary.CreatureAsset.Register" /> method is called.
	/// </summary>
	public ICustomPrefab CustomPrefab => (ICustomPrefab)(object)CustomPrefabInstance;

	private CustomPrefab CustomPrefabInstance { get; }

	/// <summary>
	/// The ClassID of this creature, sourced from the PrefabInfo property.
	/// </summary>
	public string ClassID
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			PrefabInfo prefabInfo = PrefabInfo;
			return prefabInfo.ClassID;
		}
	}

	/// <summary>
	/// The TechType of this creature, sourced from the PrefabInfo property.
	/// </summary>
	public TechType TechType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			PrefabInfo prefabInfo = PrefabInfo;
			return prefabInfo.TechType;
		}
	}

	/// <summary>
	/// The EntityInfo for this creature, only assigned <i>after</i> <see cref="M:ECCLibrary.CreatureAsset.Register" /> is called.
	/// </summary>
	public WorldEntityInfo EntityInfo { get; private set; }

	/// <summary>
	/// Instantiates a Creature Asset with the given PrefabInfo. Call the Register method to add the creature to the game.
	/// </summary>
	/// <param name="prefabInfo">
	/// <para>Information required for spawning. The ClassID must be unique.</para></param>
	public CreatureAsset(PrefabInfo prefabInfo)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		PrefabInfo = prefabInfo;
		CustomPrefabInstance = new CustomPrefab(prefabInfo);
	}

	/// <summary>
	/// Registers this creature's CustomPrefab into the game. This should only ever be called once, after everything else related to the creature has been finalized.
	/// </summary>
	public void Register()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected O, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Invalid comparison between Unknown and I4
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected O, but got Unknown
		if (_registered)
		{
			ECCPlugin.logger.LogError((object)$"Preventing double-registration of creature '{this}'. Only ever call Register once per CreatureAsset.");
			return;
		}
		_registered = true;
		Template = CreateTemplate();
		PrefabInfo prefabInfo = PrefabInfo;
		if ((int)prefabInfo.TechType == 0)
		{
			ECCPlugin.logger.LogError((object)$"Attempting to register creature '{this}' without a valid TechType! Exiting early.");
			return;
		}
		bool flag = SanityChecking.TryRegisterTechTypeForFirstTime(TechType);
		if (!flag)
		{
			ECCPlugin.logger.LogWarning((object)($"Registering multiple creatures with the same TechType ('{TechType}')! " + "The new creature of Class ID '" + ClassID + "' will NOT override any TechType-specific data."));
		}
		if (flag)
		{
			RegisterTechTypeData();
		}
		EntityInfo = new WorldEntityInfo
		{
			cellLevel = Template.CellLevel,
			classId = ClassID,
			localScale = Vector3.one,
			prefabZUp = false,
			slotType = EntitySlot.Type.Creature,
			techType = TechType
		};
		WorldEntityDatabaseHandler.AddCustomInfo(ClassID, EntityInfo);
		if ((int)Template.TechTypeToClone != 0)
		{
			CustomPrefabInstance.SetGameObject((PrefabTemplate)new CloneTemplate(PrefabInfo, Template.TechTypeToClone)
			{
				ModifyPrefabAsync = ModifyPrefabAsync
			});
		}
		else
		{
			CustomPrefabInstance.SetGameObject((Func<IOut<GameObject>, IEnumerator>)GetGameObject);
		}
		CustomPrefabInstance.Register();
		PostRegister();
	}

	private void RegisterTechTypeData()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if (Template.AcidImmune)
		{
			CreatureDataUtils.SetAcidImmune(TechType);
		}
		if (Template.BioReactorCharge > 0f)
		{
			CreatureDataUtils.SetBioreactorCharge(TechType, Template.BioReactorCharge);
		}
		if (Template.PickupableFishData != null)
		{
			if (Template.PickupableFishData.AffectedByGravTrap)
			{
				GravSphereHandler.AddAffectedTechType(TechType);
			}
			if (Template.PickupableFishData.CanBeHeld)
			{
				CraftDataHandler.SetEquipmentType(TechType, (EquipmentType)1);
			}
		}
		CreatureDataUtils.SetBehaviorType(TechType, Template.BehaviourType);
		CreatureDataUtils.SetItemSounds(TechType, Template.ItemSoundsType);
	}

	/// <summary>
	/// An empty method that can be overriden to insert code that runs directly after the prefab is registered (runs at patch time immediately after <see cref="M:ECCLibrary.CreatureAsset.Register" /> is called).
	/// </summary>
	protected virtual void PostRegister()
	{
	}

	/// <summary>
	/// This method expects a <see cref="T:ECCLibrary.Data.CreatureTemplate" /> instance. This class holds all the settings regarding the creature's automatic prefab initialization, alongside various patch-time factors.
	/// </summary>
	/// <returns></returns>
	protected abstract CreatureTemplate CreateTemplate();

	/// <summary>
	/// Changes to the prefab can be applied here.
	/// </summary>
	/// <param name="prefab"></param>
	/// <param name="components"></param>
	/// <returns></returns>
	protected abstract IEnumerator ModifyPrefab(GameObject prefab, CreatureComponents components);

	/// <summary>
	/// By default calls <see cref="M:Nautilus.Utility.MaterialUtils.ApplySNShaders(UnityEngine.GameObject,System.Single,System.Single,System.Single,Nautilus.Utility.MaterialModifiers.MaterialModifier[])" /> to convert the materials of the entire prefab. Can be overriden to have more control over the process.
	/// </summary>
	/// <param name="prefab"></param>
	protected virtual void ApplyMaterials(GameObject prefab)
	{
		MaterialUtils.ApplySNShaders(prefab, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
	}

	[IteratorStateMachine(typeof(_003CGetGameObject_003Ed__28))]
	private IEnumerator GetGameObject(IOut<GameObject> gameObject)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CGetGameObject_003Ed__28(0)
		{
			_003C_003E4__this = this,
			gameObject = gameObject
		};
	}

	[IteratorStateMachine(typeof(_003CModifyPrefabAsync_003Ed__29))]
	private IEnumerator ModifyPrefabAsync(GameObject prefab)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CModifyPrefabAsync_003Ed__29(0)
		{
			_003C_003E4__this = this,
			prefab = prefab
		};
	}

	private CreatureComponents AddComponents(GameObject prefab)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Invalid comparison between Unknown and I4
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Invalid comparison between Unknown and I4
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0716: Unknown result type (might be due to invalid IL or missing references)
		//IL_077a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0784: Expected O, but got Unknown
		//IL_07a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ab: Expected O, but got Unknown
		//IL_07c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d1: Expected O, but got Unknown
		//IL_0988: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc6: Unknown result type (might be due to invalid IL or missing references)
		CreatureComponents result = default(CreatureComponents);
		result.PrefabIdentifier = Radical.EnsureComponent<PrefabIdentifier>(prefab);
		PrefabIdentifier prefabIdentifier = result.PrefabIdentifier;
		PrefabInfo prefabInfo = PrefabInfo;
		((UniqueIdentifier)prefabIdentifier).ClassId = prefabInfo.ClassID;
		result.TechTag = Radical.EnsureComponent<TechTag>(prefab);
		result.TechTag.type = TechType;
		result.LargeWorldEntity = Radical.EnsureComponent<LargeWorldEntity>(prefab);
		result.LargeWorldEntity.cellLevel = Template.CellLevel;
		result.EntityTag = Radical.EnsureComponent<EntityTag>(prefab);
		result.EntityTag.slotType = EntitySlot.Type.Creature;
		if (Template.PickupableFishData == null)
		{
			result.SkyApplier = Radical.EnsureComponent<SkyApplier>(prefab);
			result.SkyApplier.renderers = prefab.GetComponentsInChildren<Renderer>(true);
			result.SkyApplier.dynamic = true;
		}
		else
		{
			GameObject val = null;
			if (!string.IsNullOrEmpty(Template.PickupableFishData.WorldModelName))
			{
				val = ((Component)prefab.transform.Find(Template.PickupableFishData.WorldModelName)).gameObject;
			}
			GameObject val2 = null;
			if (!string.IsNullOrEmpty(Template.PickupableFishData.ViewModelName))
			{
				val2 = ((Component)prefab.transform.Find(Template.PickupableFishData.ViewModelName)).gameObject;
			}
			bool flag = (Object)(object)val != (Object)null;
			bool flag2 = (Object)(object)val2 != (Object)null;
			if (flag)
			{
				result.SkyApplier = Radical.EnsureComponent<SkyApplier>(val);
				result.SkyApplier.renderers = val.GetComponentsInChildren<Renderer>(true);
				result.SkyApplier.dynamic = true;
			}
			if (flag2)
			{
				SkyApplier val3 = Radical.EnsureComponent<SkyApplier>(val2);
				val3.renderers = val2.GetComponentsInChildren<Renderer>(true);
				val3.dynamic = true;
			}
			if (!flag && !flag2)
			{
				result.SkyApplier = Radical.EnsureComponent<SkyApplier>(prefab);
				result.SkyApplier.renderers = prefab.GetComponentsInChildren<Renderer>(true);
				result.SkyApplier.dynamic = true;
			}
			if (flag2 && !flag)
			{
				ManualLogSource logger = ECCPlugin.logger;
				prefabInfo = PrefabInfo;
				logger.LogWarning((object)$"Creature '{prefabInfo.TechType}' has a view model assigned but no world model");
			}
		}
		if ((int)Template.EcoTargetType > 0)
		{
			result.EcoTarget = Radical.EnsureComponent<EcoTarget>(prefab);
			result.EcoTarget.type = Template.EcoTargetType;
		}
		if ((int)Template.SurfaceType > 0)
		{
			result.VfxSurface = Radical.EnsureComponent<VFXSurface>(prefab);
			result.VfxSurface.surfaceType = Template.SurfaceType;
		}
		result.BehaviourLOD = Radical.EnsureComponent<BehaviourLOD>(prefab);
		result.BehaviourLOD.veryCloseThreshold = Template.BehaviourLODData.VeryClose;
		result.BehaviourLOD.closeThreshold = Template.BehaviourLODData.Close;
		result.BehaviourLOD.farThreshold = Template.BehaviourLODData.Far;
		result.Animator = prefab.GetComponentInChildren<Animator>();
		if ((Object)(object)result.Animator == (Object)null)
		{
			ManualLogSource logger2 = ECCPlugin.logger;
			prefabInfo = PrefabInfo;
			logger2.LogError((object)("No Animator found on creature '" + prefabInfo.ClassID + "'. This WILL cause errors!"));
		}
		result.Rigidbody = Radical.EnsureComponent<Rigidbody>(prefab);
		result.Rigidbody.useGravity = false;
		result.Rigidbody.mass = Template.Mass;
		PhysicMaterial val4 = Template.PhysicMaterial;
		if ((Object)(object)val4 == (Object)null)
		{
			val4 = ECCUtility.FrictionlessPhysicMaterial;
		}
		Collider[] componentsInChildren = prefab.GetComponentsInChildren<Collider>(true);
		Collider[] array = componentsInChildren;
		foreach (Collider val5 in array)
		{
			val5.sharedMaterial = val4;
		}
		result.WorldForces = Radical.EnsureComponent<WorldForces>(prefab);
		result.WorldForces.useRigidbody = result.Rigidbody;
		result.WorldForces.handleGravity = true;
		result.WorldForces.underwaterGravity = 0f;
		result.WorldForces.aboveWaterGravity = 9.81f;
		result.WorldForces.aboveWaterDrag = 0f;
		result.WorldForces.underwaterDrag = 0.1f;
		if (Template.AnimateByVelocityData != null || Template.PickupableFishData != null)
		{
			GameObject modelRoot = prefab;
			if (Template.PickupableFishData != null && !string.IsNullOrEmpty(Template.PickupableFishData.WorldModelName))
			{
				Transform val6 = prefab.transform.Find(Template.PickupableFishData.WorldModelName);
				if ((Object)(object)val6 != (Object)null)
				{
					modelRoot = ((Component)val6).gameObject;
				}
			}
			result.AnimateByVelocity = CreaturePrefabUtils.AddAnimateByVelocity(prefab, modelRoot, Template.AnimateByVelocityData ?? new AnimateByVelocityData(3f), result.Animator, result.Rigidbody, result.BehaviourLOD);
		}
		LocomotionData locomotionData = Template.LocomotionData;
		if (locomotionData != null)
		{
			result.Locomotion = CreaturePrefabUtils.AddLocomotion(prefab, Template.LocomotionData, result.BehaviourLOD, result.Rigidbody);
			result.SplineFollowing = CreaturePrefabUtils.AddSplineFollowing(prefab, result.Rigidbody, result.Locomotion, result.BehaviourLOD);
			if (Template.SwimBehaviourData != null)
			{
				result.SwimBehaviour = CreaturePrefabUtils.AddSwimBehaviour(prefab, Template.SwimBehaviourData, result.SplineFollowing);
			}
		}
		if (Template.SwimRandomData != null)
		{
			result.SwimRandom = CreaturePrefabUtils.AddSwimRandom(prefab, Template.SwimRandomData);
		}
		if (Template.StayAtLeashData != null)
		{
			result.StayAtLeashPosition = CreaturePrefabUtils.AddStayAtLeashPosition(prefab, Template.StayAtLeashData);
		}
		LiveMixinData liveMixinData = Template.LiveMixinData;
		if ((Object)(object)liveMixinData.damageEffect == (Object)null)
		{
			liveMixinData.damageEffect = ObjectReferences.genericCreatureHit;
		}
		if ((Object)(object)liveMixinData.deathEffect == (Object)null)
		{
			liveMixinData.deathEffect = ObjectReferences.genericCreatureHit;
		}
		if ((Object)(object)liveMixinData.electricalDamageEffect == (Object)null)
		{
			liveMixinData.electricalDamageEffect = ObjectReferences.electrocutedEffect;
		}
		result.LiveMixin = CreaturePrefabUtils.AddLiveMixin(prefab, liveMixinData);
		if (Template.CanBeInfected)
		{
			result.InfectedMixin = prefab.AddComponent<InfectedMixin>();
			result.InfectedMixin.renderers = prefab.GetComponentsInChildren<Renderer>(true);
		}
		Creature creature = default(Creature);
		if ((int)Template.TechTypeToClone != 0 && prefab.TryGetComponent<Creature>(out creature))
		{
			result.Creature = creature;
		}
		else
		{
			Component obj = prefab.AddComponent(Template.CreatureComponentType);
			result.Creature = (Creature)(object)((obj is Creature) ? obj : null);
			result.Creature.Aggression = new CreatureTrait(0f, Template.TraitsData.aggressionDecreaseRate);
			result.Creature.Hunger = new CreatureTrait(0f, 0f - Template.TraitsData.hungerIncreaseRate);
			result.Creature.Scared = new CreatureTrait(0f, Template.TraitsData.scaredDecreaseRate);
			result.Creature.liveMixin = result.LiveMixin;
			PrivateAccess.CreatureTraitsAnimator(result.Creature) = result.Animator;
			result.Creature.sizeDistribution = Template.SizeDistribution;
			result.Creature.eyeFOV = Template.EyeFOV;
		}
		if (Template.EdibleData != null)
		{
			result.Eatable = CreaturePrefabUtils.AddEatable(prefab, Template.EdibleData);
		}
		result.CreatureDeath = Radical.EnsureComponent<CreatureDeath>(prefab);
		result.CreatureDeath.useRigidbody = result.Rigidbody;
		result.CreatureDeath.liveMixin = result.LiveMixin;
		PrivateAccess.CreatureDeathRespawnerPrefab(result.CreatureDeath) = ObjectReferences.respawnerPrefab;
		result.CreatureDeath.eatable = result.Eatable;
		result.CreatureDeath.respawn = Template.RespawnData.respawn;
		result.CreatureDeath.respawnOnlyIfKilledByCreature = Template.RespawnData.respawnOnlyIfKilledByCreature;
		result.CreatureDeath.respawnInterval = Template.RespawnData.respawnInterval;
		result.DeadAnimationOnEnable = Radical.EnsureComponent<DeadAnimationOnEnable>(prefab);
		((Behaviour)result.DeadAnimationOnEnable).enabled = false;
		result.DeadAnimationOnEnable.animator = result.Creature.GetAnimator();
		result.DeadAnimationOnEnable.liveMixin = result.LiveMixin;
		((Behaviour)result.DeadAnimationOnEnable).enabled = true;
		result.CreatureFlinch = CreaturePrefabUtils.AddCreatureFlinch(prefab, result.Animator);
		prefab.AddComponent<RemoveSoundsOnKill>();
		result.SoundOnDamage = prefab.AddComponent<SoundOnDamage>();
		result.SoundOnDamage.damageType = (DamageType)4;
		result.SoundOnDamage.sound = ECCSoundAssets.FishSplat;
		result.CreatureFear = prefab.AddComponent<CreatureFear>();
		if (Template.FleeWhenScaredData != null)
		{
			result.FleeWhenScared = CreaturePrefabUtils.AddFleeWhenScared(prefab, Template.FleeWhenScaredData, result.CreatureFear);
		}
		if (Template.FleeOnDamageData != null)
		{
			result.FleeOnDamage = CreaturePrefabUtils.AddFleeOnDamage(prefab, Template.FleeOnDamageData);
		}
		if (Template.ScareableData != null)
		{
			result.Scareable = CreaturePrefabUtils.AddScareable(prefab, Template.ScareableData, result.CreatureFear, result.Creature, result.FleeWhenScared);
		}
		result.LastTarget = prefab.AddComponent<LastTarget>();
		if (Template.AttackLastTargetData != null)
		{
			result.AttackLastTarget = CreaturePrefabUtils.AddAttackLastTargetData(prefab, Template.AttackLastTargetData, result.LastTarget);
		}
		if (Template.AggressiveWhenSeeTargetList != null)
		{
			foreach (AggressiveWhenSeeTargetData aggressiveWhenSeeTarget in Template.AggressiveWhenSeeTargetList)
			{
				CreaturePrefabUtils.AddAggressiveWhenSeeTarget(prefab, aggressiveWhenSeeTarget, result.LastTarget, result.Creature);
			}
		}
		if (Template.AttackCyclopsData != null)
		{
			result.AttackCyclops = CreaturePrefabUtils.AddAttackCyclops(prefab, Template.AttackCyclopsData, result.LastTarget);
		}
		if (Template.AggressiveToPilotingVehicleData != null)
		{
			result.AggressiveToPilotingVehicle = CreaturePrefabUtils.AddAggressiveToPilotingVehicle(prefab, Template.AggressiveToPilotingVehicleData, result.Creature, result.LastTarget);
		}
		PickupableFishData pickupableFishData = Template.PickupableFishData;
		if (pickupableFishData != null)
		{
			result.Pickupable = Radical.EnsureComponent<Pickupable>(prefab);
			if (pickupableFishData.CanBeHeld)
			{
				Object.DestroyImmediate((Object)(object)prefab.GetComponent<DropTool>());
				HeldFish heldFish = Radical.EnsureComponent<HeldFish>(prefab);
				heldFish.SetAnimationTechTypeReference(pickupableFishData.ReferenceHoldingAnimation);
				((PlayerTool)heldFish).mainCollider = prefab.GetComponent<Collider>();
				((PlayerTool)heldFish).pickupable = result.Pickupable;
				((PlayerTool)heldFish).drawTime = 0f;
				((PlayerTool)heldFish).holsterTime = 0.1f;
				((PlayerTool)heldFish).dropTime = 1.4f;
				((PlayerTool)heldFish).ikAimRightArm = true;
				if (!string.IsNullOrEmpty(pickupableFishData.ViewModelName))
				{
					FPModel val7 = Radical.EnsureComponent<FPModel>(prefab);
					val7.propModel = prefab.SearchChild(pickupableFishData.WorldModelName);
					if ((Object)(object)val7.propModel == (Object)null)
					{
						ECCPlugin.logger.LogError((object)("Error finding World model. No child of name " + pickupableFishData.WorldModelName + " exists in the hierarchy of item " + ClassID + "."));
					}
					else
					{
						Radical.EnsureComponent<AquariumFish>(prefab).model = val7.propModel;
					}
					val7.viewModel = prefab.SearchChild(pickupableFishData.ViewModelName);
					if ((Object)(object)val7.viewModel == (Object)null)
					{
						ECCPlugin.logger.LogError((object)("Error finding View model. No child of name " + pickupableFishData.ViewModelName + " exists in the hierarchy of item " + ClassID + "."));
					}
				}
			}
		}
		if (Template.AvoidObstaclesData != null)
		{
			CreaturePrefabUtils.AddAvoidObstacles(prefab, Template.AvoidObstaclesData, result.LastTarget);
		}
		if (Template.AvoidTerrainData != null)
		{
			CreaturePrefabUtils.AddAvoidTerrain(prefab, Template.AvoidTerrainData);
		}
		if (Template.SwimInSchoolData != null)
		{
			CreaturePrefabUtils.AddSwimInSchool(prefab, Template.SwimInSchoolData);
		}
		if ((Object)(object)Template.WaterParkCreatureData != (Object)null)
		{
			CreaturePrefabUtils.AddWaterParkCreature(prefab, Template.WaterParkCreatureData);
		}
		if (Template.ScannerRoomScannable)
		{
			CreaturePrefabUtils.MakeObjectScannerRoomScannable(prefab, updatePositionPeriodically: true);
		}
		return result;
	}
}
