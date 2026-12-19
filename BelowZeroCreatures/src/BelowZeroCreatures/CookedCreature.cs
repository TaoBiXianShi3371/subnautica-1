using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using BZtoSNLoader;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using AssetKey = BZtoSNLoader.BZAssetLoader.AssetKey;
using CellLevel = LargeWorldEntity.CellLevel;
using Paths = Nautilus.Handlers.CraftTreeHandler.Paths;
using UWE;
using UnityEngine;

namespace BelowZeroCreatures;

public class CookedCreature
{
	[CompilerGenerated]
	private sealed class _003CGetPrefab_003Ed__15 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IOut<GameObject> result;

		public CookedCreature _003C_003E4__this;

		private string _003CassetPath_003E5__1;

		private TaskResult<GameObject> _003CinitialLoadResult_003E5__2;

		private GameObject _003CoriginalPrefab_003E5__3;

		private GameObject _003Cprefab_003E5__4;

		private Eatable _003Ceatable_003E5__5;

		private ModData.EdibleData _003CeatableData_003E5__6;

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
		public _003CGetPrefab_003Ed__15(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CassetPath_003E5__1 = null;
			_003CinitialLoadResult_003E5__2 = null;
			_003CoriginalPrefab_003E5__3 = null;
			_003Cprefab_003E5__4 = null;
			_003Ceatable_003E5__5 = null;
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
				_003CassetPath_003E5__1 = "WorldEntities/Food/" + _003C_003E4__this.AssetName + ".prefab";
				_003CinitialLoadResult_003E5__2 = new TaskResult<GameObject>();
				_003C_003E2__current = BZAssetLoader.LoadAssetAsync<GameObject>(new AssetKey(_003CassetPath_003E5__1), (IOut<GameObject>)(object)_003CinitialLoadResult_003E5__2);
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				_003CoriginalPrefab_003E5__3 = _003CinitialLoadResult_003E5__2.Get();
				_003Cprefab_003E5__4 = InstantiateUtils.InstantiateDeactivated(_003CoriginalPrefab_003E5__3);
				GameObject obj = _003Cprefab_003E5__4;
				PrefabInfo val = _003C_003E4__this.Info;
				string classID = (val).ClassID;
				val = _003C_003E4__this.Info;
				PrefabUtils.AddBasicComponents(obj, classID, (val).TechType, CellLevel.Near);
				_003Cprefab_003E5__4.AddComponent<Pickupable>();
				_003Ceatable_003E5__5 = _003Cprefab_003E5__4.AddComponent<Eatable>();
				val = _003C_003E4__this.CreatureInfo;
				_003CeatableData_003E5__6 = ModData.GetEdibleDataForCookedFish((val).ClassID, _003C_003E4__this.IsCured);
				_003Ceatable_003E5__5.foodValue = _003CeatableData_003E5__6.Food;
				_003Ceatable_003E5__5.waterValue = _003CeatableData_003E5__6.Water;
				_003Ceatable_003E5__5.decomposes = !_003C_003E4__this.IsCured;
				_003Ceatable_003E5__5.kDecayRate = 0.015f;
				_003Ceatable_003E5__5.despawnDelay = 300f;
				_003Ceatable_003E5__5.despawns = !_003C_003E4__this.IsCured;
				result.Set(_003Cprefab_003E5__4);
				return false;
			}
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

	public PrefabInfo CreatureInfo { get; }

	public PrefabInfo Info { get; }

	private bool IsCured { get; }

	private string AssetName { get; }

	public CookedCreature(PrefabInfo creatureInfo, bool cured)
	{
		CreatureInfo = creatureInfo;
		IsCured = cured;
		AssetName = (cured ? "Cured" : "Cooked") + ModData.FixCookedCreatureAssetPath((creatureInfo).ClassID);
		Info = PrefabInfo.WithTechType((cured ? "Cured" : "Cooked") + ModData.FixCookedCreatureTechTypeName((creatureInfo).ClassID), false, (Assembly)null).WithFolderPath("Below Zero Creatures/Food");
	}

	public void Register()
	{
		CustomPrefab val = new CustomPrefab(Info);
		val.SetGameObject((Func<IOut<GameObject>, IEnumerator>)GetPrefab);
		GadgetExtensions.SetRecipe((ICustomPrefab)(object)val, GetRecipe()).WithFabricatorType(CraftTree.Type.Fabricator).WithStepsToFabricatorTab(IsCured ? Paths.FabricatorCuredFood : Paths.FabricatorCookedFood);
		PrefabInfo val2 = CreatureInfo;
		GadgetExtensions.SetUnlock((ICustomPrefab)(object)val, (val2).TechType, 1).WithPdaGroupCategory(TechGroup.Survival, IsCured ? TechCategory.CuredFood : TechCategory.CookedFood);
		val.Register();
		if (!IsCured)
		{
			val2 = CreatureInfo;
			TechType techType = (val2).TechType;
			val2 = Info;
			CraftDataHandler.SetCookedVariant(techType, (val2).TechType);
		}
	}

	private RecipeData GetRecipe()
	{
		PrefabInfo creatureInfo;
		if (IsCured)
		{
			Ingredient[] array = new Ingredient[2];
			creatureInfo = CreatureInfo;
			array[0] = new Ingredient((creatureInfo).TechType, 1);
			array[1] = new Ingredient(TechType.Salt, 1);
			return new RecipeData((Ingredient[])(object)array);
		}
		Ingredient[] array2 = new Ingredient[1];
		creatureInfo = CreatureInfo;
		array2[0] = new Ingredient((creatureInfo).TechType, 1);
		return new RecipeData((Ingredient[])(object)array2);
	}

	[IteratorStateMachine(typeof(_003CGetPrefab_003Ed__15))]
	private IEnumerator GetPrefab(IOut<GameObject> result)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CGetPrefab_003Ed__15(0)
		{
			_003C_003E4__this = this,
			result = result
		};
	}
}
