using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using Common;
using CustomBatteries.API;
using Nautilus.Assets;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CustomBatteries.Items;

internal abstract class CbCore
{
	[CompilerGenerated]
	private sealed class _003CGetGameObjectAsync_003Ed__72 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IOut<GameObject> gameObject;

		public CbCore _003C_003E4__this;

		private TaskResult<GameObject> _003CtaskResult_003E5__1;

		private GameObject _003Cobj_003E5__2;

		private Battery _003Cbattery_003E5__3;

		private SkyApplier _003CskyApplier_003E5__4;

		private Renderer[] _003C_003Es__5;

		private int _003C_003Es__6;

		private Renderer _003Crenderer_003E5__7;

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
		public _003CGetGameObjectAsync_003Ed__72(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CtaskResult_003E5__1 = null;
			_003Cobj_003E5__2 = null;
			_003Cbattery_003E5__3 = null;
			_003CskyApplier_003E5__4 = null;
			_003C_003Es__5 = null;
			_003Crenderer_003E5__7 = null;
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
				_003CtaskResult_003E5__1 = new TaskResult<GameObject>();
				_003C_003E2__current = CraftData.InstantiateFromPrefabAsync(_003C_003E4__this.PrefabType, (IOut<GameObject>)(object)_003CtaskResult_003E5__1, false);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003Cobj_003E5__2 = _003CtaskResult_003E5__1.Get();
				_003Cbattery_003E5__3 = _003Cobj_003E5__2.GetComponent<Battery>();
				_003Cbattery_003E5__3._capacity = _003C_003E4__this.PowerCapacity;
				((Object)_003Cbattery_003E5__3).name = _003C_003E4__this.ClassID + "BatteryCell";
				if (CbDatabase.PlaceBatteriesFeatureEnabled)
				{
					PrefabInfo info = _003C_003E4__this.Info;
					if (TechData.GetEquipmentType(info.TechType) != EquipmentType.Hand)
					{
						info = _003C_003E4__this.Info;
						CraftDataHandler.SetEquipmentType(info.TechType, EquipmentType.Hand);
						info = _003C_003E4__this.Info;
						CraftDataHandler.SetQuickSlotType(info.TechType, QuickSlotType.Selectable);
					}
				}
				_003CskyApplier_003E5__4 = Radical.EnsureComponent<SkyApplier>(_003Cobj_003E5__2);
				_003CskyApplier_003E5__4.renderers = _003Cobj_003E5__2.GetComponentsInChildren<Renderer>(true);
				_003CskyApplier_003E5__4.anchorSky = (Skies)0;
				if (_003C_003E4__this.CustomModelData != null)
				{
					_003C_003Es__5 = _003Cobj_003E5__2.GetComponentsInChildren<Renderer>(true);
					for (_003C_003Es__6 = 0; _003C_003Es__6 < _003C_003Es__5.Length; _003C_003Es__6++)
					{
						_003Crenderer_003E5__7 = _003C_003Es__5[_003C_003Es__6];
						if ((Object)(object)((CustomModelData)_003C_003E4__this.CustomModelData).CustomTexture != (Object)null)
						{
							_003Crenderer_003E5__7.material.SetTexture(ShaderPropertyID._MainTex, (Texture)(object)((CustomModelData)_003C_003E4__this.CustomModelData).CustomTexture);
						}
						if ((Object)(object)((CustomModelData)_003C_003E4__this.CustomModelData).CustomNormalMap != (Object)null)
						{
							_003Crenderer_003E5__7.material.SetTexture(ShaderPropertyID._BumpMap, (Texture)(object)((CustomModelData)_003C_003E4__this.CustomModelData).CustomNormalMap);
						}
						if ((Object)(object)((CustomModelData)_003C_003E4__this.CustomModelData).CustomSpecMap != (Object)null)
						{
							_003Crenderer_003E5__7.material.SetTexture(ShaderPropertyID._SpecTex, (Texture)(object)((CustomModelData)_003C_003E4__this.CustomModelData).CustomSpecMap);
						}
						if ((Object)(object)((CustomModelData)_003C_003E4__this.CustomModelData).CustomIllumMap != (Object)null)
						{
							_003Crenderer_003E5__7.material.SetTexture(ShaderPropertyID._Illum, (Texture)(object)((CustomModelData)_003C_003E4__this.CustomModelData).CustomIllumMap);
							_003Crenderer_003E5__7.material.SetFloat(ShaderPropertyID._GlowStrength, ((CustomModelData)_003C_003E4__this.CustomModelData).CustomIllumStrength);
							_003Crenderer_003E5__7.material.SetFloat(ShaderPropertyID._GlowStrengthNight, ((CustomModelData)_003C_003E4__this.CustomModelData).CustomIllumStrength);
						}
						_003Crenderer_003E5__7 = null;
					}
					_003C_003Es__5 = null;
				}
				_003C_003E4__this.EnhanceGameObject?.Invoke(_003Cobj_003E5__2);
				gameObject.Set(_003Cobj_003E5__2);
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private static readonly AccessTools.FieldRef<Ingredient, int> IngredientAmount =
		AccessTools.FieldRefAccess<Ingredient, int>("_amount");

	protected abstract TechType PrefabType { get; }

	protected abstract EquipmentType ChargerType { get; }

	public TechType RequiredForUnlock { get; set; } = (TechType)0;


	public bool UnlocksAtStart => (int)RequiredForUnlock == 0;

	public float PowerCapacity { get; set; }

	public string FriendlyName { get; set; }

	public string Description { get; set; }

	public string IconFileName { get; set; }

	public string PluginPackName { get; set; }

	public string PluginFolder { get; set; }

	public Sprite Sprite { get; set; }

	public IList<TechType> Parts { get; set; }

	public bool IsPatched { get; private set; }

	public bool UsingIonCellSkins { get; }

	public CBModelData CustomModelData { get; set; }

	protected Action<GameObject> EnhanceGameObject { get; set; }

	public bool AddToFabricator { get; set; } = true;


	public required PrefabInfo Info { get; set; }

	private CustomPrefab CustomPrefab { get; set; }

	protected abstract string[] StepsToFabricatorTab { get; }

	public string ClassID { get; init; }

	public virtual RecipeData GetBlueprintRecipe()
	{
		List<Ingredient> list = new List<Ingredient>();
		CreateIngredients(Parts, list);
		if (list.Count == 0)
		{
			list.Add(new Ingredient((TechType)16, 1));
		}
		return new RecipeData
		{
			craftAmount = 1,
			Ingredients = list
		};
	}

	protected CbCore(string classId, bool ionCellSkins)
	{
		ClassID = classId;
		UsingIonCellSkins = ionCellSkins;
	}

	protected CbCore(CbItem packItem)
		: this(packItem.ID, packItem.CBModelData?.UseIonModelsAsBase ?? false)
	{
		CustomModelData = packItem.CBModelData;
		Sprite = packItem.CustomIcon;
		EnhanceGameObject = packItem.EnhanceGameObject;
		AddToFabricator = packItem.AddToFabricator;
	}

	[IteratorStateMachine(typeof(_003CGetGameObjectAsync_003Ed__72))]
	public IEnumerator GetGameObjectAsync(IOut<GameObject> gameObject)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CGetGameObjectAsync_003Ed__72(0)
		{
			_003C_003E4__this = this,
			gameObject = gameObject
		};
	}

	protected void CreateIngredients(IEnumerable<TechType> parts, List<Ingredient> partsList)
	{
		if (parts == null)
		{
			return;
		}
		foreach (TechType part in parts)
		{
			if ((int)part == 0)
			{
				QuickLogger.Warning("Parts list for '" + ClassID + "' contained an unidentified TechType");
				continue;
			}
			Ingredient val = partsList.Find((Ingredient i) => i.techType == part);
			if (val != null)
			{
				IngredientAmount(val)++;
			}
			else
			{
				partsList.Add(new Ingredient(part, 1));
			}
		}
	}

	protected abstract void AddToList();

	public void Patch()
	{
		if (IsPatched)
		{
			return;
		}
		CustomPrefab = new CustomPrefab(Info);
		CustomPrefab.SetGameObject((Func<IOut<GameObject>, IEnumerator>)GetGameObjectAsync);
		PrefabInfo info;
		if (CustomModelData != null)
		{
			if (ChargerType == EquipmentType.BatteryCharger)
			{
				Dictionary<TechType, CBModelData> batteryModels = CbDatabase.BatteryModels;
				info = Info;
				if (!batteryModels.ContainsKey(info.TechType))
				{
					Dictionary<TechType, CBModelData> batteryModels2 = CbDatabase.BatteryModels;
					info = Info;
					batteryModels2.Add(info.TechType, CustomModelData);
					goto IL_00ea;
				}
			}
			if (ChargerType == EquipmentType.PowerCellCharger)
			{
				Dictionary<TechType, CBModelData> powerCellModels = CbDatabase.PowerCellModels;
				info = Info;
				if (!powerCellModels.ContainsKey(info.TechType))
				{
					Dictionary<TechType, CBModelData> powerCellModels2 = CbDatabase.PowerCellModels;
					info = Info;
					powerCellModels2.Add(info.TechType, CustomModelData);
				}
			}
		}
		goto IL_00ea;
		IL_00ea:
		if (!UnlocksAtStart)
		{
			TechType requiredForUnlock = RequiredForUnlock;
			TechType[] array = new TechType[1];
			info = Info;
			array[0] = (TechType)(int)info.TechType;
			KnownTechHandler.SetAnalysisTechEntry(requiredForUnlock, (IEnumerable<TechType>)(object)array);
		}
		if ((Object)(object)Sprite == (Object)null)
		{
			string text = null;
			if (PluginFolder != null && IconFileName != null)
			{
				text = Path.Combine(CbDatabase.ExecutingFolder, PluginFolder, IconFileName);
			}
			if (text != null && File.Exists(text))
			{
				Sprite = ImageUtils.LoadSpriteFromFile(text, TextureFormat.RGBA32);
			}
			else
			{
				QuickLogger.Warning("Did not find a matching image file at " + text + " or in CustomIcon." + Environment.NewLine + "Using default sprite instead.");
				Sprite = SpriteManager.Get(PrefabType);
			}
		}
		info = Info;
		SpriteHandler.RegisterSprite(info.TechType, Sprite);
		info = Info;
		CraftDataHandler.SetRecipeData(info.TechType, GetBlueprintRecipe());
		info = Info;
		CraftDataHandler.AddToGroup(TechGroup.Resources, TechCategory.Electronics, info.TechType);
		info = Info;
		CraftDataHandler.SetEquipmentType(info.TechType, ChargerType);
		if (AddToFabricator)
		{
			info = Info;
			CraftTreeHandler.AddCraftingNode(CraftTree.Type.Fabricator, info.TechType, StepsToFabricatorTab);
		}
		CustomPrefab.Register();
		AddToList();
		IsPatched = true;
	}
}
