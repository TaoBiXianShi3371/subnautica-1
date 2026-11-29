using CellLevel = LargeWorldEntity.CellLevel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using ECCLibrary.Data;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ECCLibrary;

/// <summary>
/// Manages the creation of cooked and cured creatures.
/// </summary>
public static class CookedCreatureHandler
{
	/// <summary>
	/// Holds both the cooked and cured version of the creature.
	/// </summary>
	public record struct CookedAndCuredPrefabs(PrefabInfo Cooked, PrefabInfo Cured)
	{
		[CompilerGenerated]
		private readonly bool PrintMembers(StringBuilder builder)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			builder.Append("Cooked = ");
			PrefabInfo val = Cooked;
			builder.Append(((object)val).ToString());
			builder.Append(", Cured = ");
			val = Cured;
			builder.Append(((object)val).ToString());
			return true;
		}
	}

	private class CookedCreatureTemplate : PrefabTemplate
	{
		// The iterator class generated for GetPrefabAsync cannot reach the protected field directly.
		internal PrefabInfo Info => info;

		[CompilerGenerated]
		private sealed class _003CGetPrefabAsync_003Ed__4 : IEnumerator<object>, IDisposable, IEnumerator
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TaskResult<GameObject> gameObject;

			public CookedCreatureTemplate _003C_003E4__this;

			private GameObject _003Cprefab_003E5__1;

			private Rigidbody _003Crb_003E5__2;

			private Animator _003Canimator_003E5__3;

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
			public _003CGetPrefabAsync_003Ed__4(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				_003Cprefab_003E5__1 = null;
				_003Crb_003E5__2 = null;
				_003Canimator_003E5__3 = null;
				_003C_003E1__state = -2;
			}

			private bool MoveNext()
			{
				//IL_005c: Unknown result type (might be due to invalid IL or missing references)
				//IL_010c: Unknown result type (might be due to invalid IL or missing references)
				if (_003C_003E1__state != 0)
				{
					return false;
				}
				_003C_003E1__state = -1;
				_003Cprefab_003E5__1 = Object.Instantiate<GameObject>(_003C_003E4__this._model);
				_003Cprefab_003E5__1.SetActive(false);
				PrefabUtils.AddBasicComponents(_003Cprefab_003E5__1, _003C_003E4__this.Info.ClassID, _003C_003E4__this.Info.TechType, (CellLevel)0);
				CreaturePrefabUtils.AddEatable(_003Cprefab_003E5__1, _003C_003E4__this._edible);
				CreaturePrefabUtils.AddVFXFabricating(_003Cprefab_003E5__1, _003C_003E4__this._vfxFabricatingData);
				Radical.EnsureComponent<Pickupable>(_003Cprefab_003E5__1);
				_003Crb_003E5__2 = Radical.EnsureComponent<Rigidbody>(_003Cprefab_003E5__1);
				_003Crb_003E5__2.interpolation = (RigidbodyInterpolation)1;
				_003Crb_003E5__2.useGravity = false;
				_003Crb_003E5__2.mass = 3f;
				Radical.EnsureComponent<WorldForces>(_003Cprefab_003E5__1).useRigidbody = _003Crb_003E5__2;
				Radical.EnsureComponent<SkyApplier>(_003Cprefab_003E5__1);
				Radical.EnsureComponent<EcoTarget>(_003Cprefab_003E5__1).type = (EcoTargetType)2;
				MaterialUtils.ApplySNShaders(_003Cprefab_003E5__1, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
				_003Canimator_003E5__3 = _003Cprefab_003E5__1.GetComponentInChildren<Animator>();
				if (_003Canimator_003E5__3 != null)
				{
					((Behaviour)_003Canimator_003E5__3).enabled = false;
				}
				gameObject.Set(_003Cprefab_003E5__1);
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

		private readonly GameObject _model;

		private readonly EdibleData _edible;

		private readonly VFXFabricatingData _vfxFabricatingData;

		public CookedCreatureTemplate(PrefabInfo info, GameObject creatureModel, EdibleData edibleData, VFXFabricatingData vfxFabricatingData)
			: base(info)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			_model = creatureModel;
			_edible = edibleData;
			_vfxFabricatingData = vfxFabricatingData;
		}

		[IteratorStateMachine(typeof(_003CGetPrefabAsync_003Ed__4))]
		public override IEnumerator GetPrefabAsync(TaskResult<GameObject> gameObject)
		{
			//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
			return new _003CGetPrefabAsync_003Ed__4(0)
			{
				_003C_003E4__this = this,
				gameObject = gameObject
			};
		}
	}

	/// <summary>
	/// Advanced method to create a cooked/cured creature.
	/// </summary>
	public static void RegisterEdibleVariant(PrefabInfo prefabInfo, GameObject creatureModel, EdibleData edibleData, RecipeData recipe, string[] fabricatorSteps, TechCategory category, VFXFabricatingData vfxFabricatingSettings = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		CustomPrefab val = new CustomPrefab(prefabInfo);
		GadgetExtensions.SetRecipe((ICustomPrefab)(object)val, recipe).WithFabricatorType(CraftTree.Type.Fabricator).WithStepsToFabricatorTab(fabricatorSteps);
		GadgetExtensions.SetPdaGroupCategory((ICustomPrefab)(object)val, (TechGroup)1, category);
		val.SetGameObject((PrefabTemplate)(object)new CookedCreatureTemplate(prefabInfo, creatureModel, edibleData, vfxFabricatingSettings));
		val.Register();
		GravSphereHandler.AddAffectedTechType(prefabInfo.TechType);
	}

	/// <summary>
	/// The fastest way to create a cooked AND cured variant of the given creature. Automatically assigns the Analysis Tech so it is unlocked with the creature.
	/// </summary>
	/// <param name="creature">The original uncooked creature. MUST have been registered already.</param>
	/// <param name="cookedName">Name of the cooked fish item.</param>
	/// <param name="cookedDescription">Description of the cooked fish item.</param>
	/// <param name="cookedSprite">Icon of the cooked fish item.</param>
	/// <param name="curedName">Name of the cured fish item.</param>
	/// <param name="curedDescription">Description of the cured fish item.</param>
	/// <param name="curedSprite">Icon of the cured fish item.</param>
	/// <param name="cookedData">Food values of the cooked, which will automatically determine the cured values.</param>
	/// <param name="vfxFabricatingSettings">Fabricator settings. If not assigned, automatic values will be determined. Do NOT rely on those being perfect.</param>
	/// <param name="sourceAssembly">The <see cref="T:System.Reflection.Assembly" /> that adds these prefabs to the game. If null, will resolve to whichever Assembly this method was called by.</param>
	public static CookedAndCuredPrefabs RegisterAllCreatureFood(CreatureAsset creature, string cookedName, string cookedDescription, Sprite cookedSprite, string curedName, string curedDescription, Sprite curedSprite, EdibleData cookedData, VFXFabricatingData vfxFabricatingSettings = null, Assembly sourceAssembly = null)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected I4, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected I4, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		Assembly ownerAssembly = ((sourceAssembly != null) ? sourceAssembly : Assembly.GetCallingAssembly());
		PrefabInfo val = RegisterCookedFish(creature, cookedName, cookedDescription, cookedData, vfxFabricatingSettings, ownerAssembly);
		PrefabInfo cooked = val.WithIcon(cookedSprite);
		val = RegisterCuredFish(creature, curedName, curedDescription, cookedData.foodAmount, vfxFabricatingSettings, ownerAssembly);
		PrefabInfo cured = val.WithIcon(curedSprite);
		KnownTechHandler.SetAnalysisTechEntry(creature.TechType, (IEnumerable<TechType>)(object)new TechType[2]
		{
			(TechType)(int)cooked.TechType,
			(TechType)(int)cured.TechType
		}, "NotificationCreatureDiscovered", KnownTechHandler.DefaultUnlockData.NewCreatureDiscoveredSound);
		return new CookedAndCuredPrefabs(cooked, cured);
	}

	/// <summary>
	/// Simple method to create a cooked variant of the given creature.
	/// </summary>
	/// <param name="creature">The original uncooked creature. MUST have been registered already.</param>
	/// <param name="name">Name of the cooked fish item.</param>
	/// <param name="description">Description of the cooked fish item.</param>
	/// <param name="cookedData">Food values.</param>
	/// <param name="vfxFabricatingSettings">Fabricator settings. If not assigned, automatic values will be determined. Do NOT rely on those being perfect.</param>
	/// <param name="ownerAssembly">The <see cref="T:System.Reflection.Assembly" /> that adds these prefabs to the game. If null, will resolve to whichever Assembly this method was called by.</param>
	public static PrefabInfo RegisterCookedFish(CreatureAsset creature, string name, string description, EdibleData cookedData, VFXFabricatingData vfxFabricatingSettings = null, Assembly ownerAssembly = null)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		Assembly assembly = ((ownerAssembly != null) ? ownerAssembly : Assembly.GetCallingAssembly());
		if (creature.Template == null)
		{
			ECCPlugin.logger.LogError((object)"Attempting to call RegisterCookedFish with a creature that has not been registered yet.");
			return default(PrefabInfo);
		}
		PrefabInfo val = PrefabInfo.WithTechType("Cooked" + creature.ClassID, name, description, "English", false, assembly);
		RegisterEdibleVariant(val, creature.Template.Model, cookedData, new RecipeData((Ingredient[])(object)new Ingredient[1]
		{
			new Ingredient(creature.TechType, 1)
		}), new string[2] { "Survival", "CookedFood" }, (TechCategory)4, vfxFabricatingSettings);
		CraftDataHandler.SetCookedVariant(creature.TechType, val.TechType);
		return val;
	}

	/// <summary>
	/// Simple method to create a cured variant of the given creature.
	/// </summary>
	/// <param name="creature">The original uncooked creature. MUST have been registered already.</param>
	/// <param name="name">Name of the cured fish item.</param>
	/// <param name="description">Description of the cured fish item.</param>
	/// <param name="foodValue">Food value of the food.</param>
	/// <param name="vfxFabricatingSettings">Fabricator settings. If not assigned, automatic values will be determined. Do NOT rely on those being perfect.</param>
	/// <param name="ownerAssembly">The <see cref="T:System.Reflection.Assembly" /> that adds these prefabs to the game. If null, will resolve to whichever Assembly this method was called by.</param>
	public static PrefabInfo RegisterCuredFish(CreatureAsset creature, string name, string description, float foodValue, VFXFabricatingData vfxFabricatingSettings = null, Assembly ownerAssembly = null)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		Assembly assembly = ((ownerAssembly != null) ? ownerAssembly : Assembly.GetCallingAssembly());
		if (creature.Template == null)
		{
			ECCPlugin.logger.LogError((object)"Attempting to call RegisterCuredFish with a creature that has not been registered yet.");
			return default(PrefabInfo);
		}
		PrefabInfo val = PrefabInfo.WithTechType("Cured" + creature.ClassID, name, description, "English", false, assembly);
		RegisterEdibleVariant(val, creature.Template.Model, new EdibleData(foodValue, -2f, decomposes: false), new RecipeData((Ingredient[])(object)new Ingredient[2]
		{
			new Ingredient(creature.TechType, 1),
			new Ingredient((TechType)9, 1)
		}), new string[2] { "Survival", "CuredFood" }, (TechCategory)5, vfxFabricatingSettings);
		return val;
	}
}
