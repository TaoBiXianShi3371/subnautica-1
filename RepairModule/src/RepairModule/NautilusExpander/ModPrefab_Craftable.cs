using System;
using System.Collections;
using System.Collections.Generic;
using Common;
using Nautilus.Assets;
using Nautilus.Crafting;
using Nautilus.Handlers;
using System.Diagnostics.CodeAnalysis;
using UWE;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using Object = UnityEngine.Object;

namespace NautilusExpander;

internal abstract class ModPrefab_Craftable : CustomPrefab
{
	protected readonly string FriendlyName;

	protected readonly TechType PrefabTemplate;

	protected readonly string GameResourceFileName;

	protected readonly TechType RequiredForUnlock;

	protected readonly TechGroup GroupForPDA;

	protected readonly TechCategory CategoryForPDA;

	protected readonly EquipmentType TypeForEquipment;

	protected readonly QuickSlotType TypeForQuickslot;

	protected readonly CraftData.BackgroundType BackgroundType;

	protected readonly Vector2int ItemSize;

	protected readonly ModPrefab_Fragment _Fragment;

	private bool isEncyExists;

	private bool isInternalPatchComplete;

	public GameObject GameObjectClone { get; set; }

	public Sprite ItemSprite { get; private set; }

	/// <summary>Notification shown when the analysed item unlocks this blueprint.</summary>
	protected virtual string UnlockMessage => FriendlyName + " blueprint discovered!";

	[SetsRequiredMembers]
	protected ModPrefab_Craftable(string techTypeName, string friendlyName, string description, TechType template, string gamerResourceFileName, TechType requiredAnalysis, TechGroup groupForPDA, TechCategory categoryForPDA, EquipmentType equipmentType, QuickSlotType quickSlotType, CraftData.BackgroundType backgroundType, Vector2int itemSize, ModPrefab_Fragment fragment)
		: base(techTypeName, friendlyName, description)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		FriendlyName = friendlyName;
		PrefabTemplate = template;
		GameResourceFileName = gamerResourceFileName;
		RequiredForUnlock = requiredAnalysis;
		GroupForPDA = groupForPDA;
		CategoryForPDA = categoryForPDA;
		TypeForEquipment = equipmentType;
		TypeForQuickslot = quickSlotType;
		BackgroundType = backgroundType;
		ItemSize = itemSize;
		_Fragment = fragment;
	}

	public void Patch()
	{
		PrePatch();
		CoroutineHost.StartCoroutine(PatchAsync());
	}

	private IEnumerator PatchAsync()
	{
		InternalPatch();
		while (!isInternalPatchComplete)
		{
			yield return null;
		}
		PrefabInfo info = ((CustomPrefab)this).Info;
		SNLogger.Log((info).ClassID + ": Async Patch completed.");
	}

	private void InternalPatch()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Expected I4, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected O, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Expected O, but got Unknown
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Expected I4, but got Unknown
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		ItemSprite = GetItemSprite();
		PrefabInfo info = ((CustomPrefab)this).Info;
		SpriteHandler.RegisterSprite((info).TechType, ItemSprite);
		info = ((CustomPrefab)this).Info;
		CraftDataHandler.SetRecipeData((info).TechType, GetRecipe());
		info = ((CustomPrefab)this).Info;
		CraftDataHandler.SetItemSize((info).TechType, ItemSize);
		TechGroup groupForPDA = GroupForPDA;
		TechCategory categoryForPDA = CategoryForPDA;
		info = ((CustomPrefab)this).Info;
		CraftDataHandler.AddToGroup(groupForPDA, categoryForPDA, (info).TechType);
		info = ((CustomPrefab)this).Info;
		CraftDataHandler.SetEquipmentType((info).TechType, TypeForEquipment);
		info = ((CustomPrefab)this).Info;
		CraftDataHandler.SetQuickSlotType((info).TechType, TypeForQuickslot);
		info = ((CustomPrefab)this).Info;
		CraftDataHandler.SetBackgroundType((info).TechType, BackgroundType);
		EncyData encyclopediaData = GetEncyclopediaData();
		if (encyclopediaData != null)
		{
			isEncyExists = true;
			PDAEncyclopedia.EntryData val = new PDAEncyclopedia.EntryData();
			info = ((CustomPrefab)this).Info;
			val.key = (info).ClassID;
			val.path = EncyHelper.GetEncyPath(encyclopediaData.node);
			val.nodes = EncyHelper.GetEncyNodes(encyclopediaData.node);
			val.kind = (PDAEncyclopedia.EntryData.Kind)0;
			val.unlocked = false;
			val.popup = ((_Fragment != null) ? _Fragment.UnlockSprite : null);
			val.image = encyclopediaData.image;
			val.sound = null;
			val.audio = null;
			PDAHandler.AddEncyclopediaEntry(val);
			info = ((CustomPrefab)this).Info;
			LanguageHandler.SetLanguageLine("Ency_" + (info).ClassID, encyclopediaData.title, "English");
			info = ((CustomPrefab)this).Info;
			LanguageHandler.SetLanguageLine("EncyDesc_" + (info).ClassID, encyclopediaData.description, "English");
		}
		if ((int)RequiredForUnlock == 0 && _Fragment != null)
		{
			PDAScanner.EntryData val2 = new PDAScanner.EntryData();
			info = ((CustomPrefab)_Fragment).Info;
			val2.key = (info).TechType;
			info = ((CustomPrefab)this).Info;
			val2.blueprint = (info).TechType;
			val2.destroyAfterScan = _Fragment.DestroyAfterScan;
			object encyclopedia;
			if (!isEncyExists)
			{
				encyclopedia = null;
			}
			else
			{
				info = ((CustomPrefab)this).Info;
				encyclopedia = (info).ClassID;
			}
			val2.encyclopedia = (string)encyclopedia;
			val2.isFragment = true;
			val2.locked = false;
			val2.scanTime = _Fragment.ScanTime;
			val2.totalFragments = _Fragment.TotalFragments;
			PDAHandler.AddCustomScannerEntry(val2);
			info = ((CustomPrefab)this).Info;
			TechType techType = (info).TechType;
			TechType[] array = new TechType[1];
			info = ((CustomPrefab)this).Info;
			array[0] = (TechType)(int)(info).TechType;
			KnownTechHandler.SetAnalysisTechEntry(techType, (IEnumerable<TechType>)(object)array, _Fragment.UnlockSprite);
		}
		else if ((int)RequiredForUnlock != 0)
		{
			TechType requiredForUnlock = RequiredForUnlock;
			TechType[] array2 = new TechType[1];
			info = ((CustomPrefab)this).Info;
			array2[0] = (TechType)(int)(info).TechType;
			KnownTechHandler.SetAnalysisTechEntry(requiredForUnlock, (IEnumerable<TechType>)(object)array2, UnlockMessage);
		}
		else
		{
			info = ((CustomPrefab)this).Info;
			KnownTechHandler.UnlockOnStart((info).TechType);
		}
		TabNode tabNodeData = GetTabNodeData();
		if (tabNodeData != null)
		{
			CraftTreeHandler.AddTabNode(tabNodeData.craftTree, tabNodeData.uniqueName, tabNodeData.displayName, tabNodeData.sprite);
		}
		foreach (CraftTreeType treeType3 in GetCraftTreeTypesData().TreeTypes)
		{
			if (treeType3.StepsToTab == null)
			{
				CraftTree.Type treeType = treeType3.TreeType;
				info = ((CustomPrefab)this).Info;
				CraftTreeHandler.AddCraftingNode(treeType, (info).TechType);
			}
			else
			{
				CraftTree.Type treeType2 = treeType3.TreeType;
				info = ((CustomPrefab)this).Info;
				CraftTreeHandler.AddCraftingNode(treeType2, (info).TechType, treeType3.StepsToTab);
			}
		}
		((CustomPrefab)this).SetGameObject((Func<IOut<GameObject>, IEnumerator>)GetGameObjectAsync);
		((CustomPrefab)this).Register();
		PostPatch();
		isInternalPatchComplete = true;
		info = ((CustomPrefab)this).Info;
		SNLogger.Log((info).ClassID + ": Internal Patch completed.");
	}

	public IEnumerator GetGameObjectAsync(IOut<GameObject> gameObject)
	{
		if ((Object)(object)GameObjectClone != (Object)null)
		{
			gameObject.Set(GameObjectClone);
			yield break;
		}
		PrefabInfo info;
		if ((int)PrefabTemplate != 0)
		{
			CoroutineTask<GameObject> getPrefabrequest = CraftData.GetPrefabForTechTypeAsync(PrefabTemplate, true);
			yield return getPrefabrequest;
			GameObject result = getPrefabrequest.GetResult();
			if ((Object)(object)result == (Object)null)
			{
				info = ((CustomPrefab)this).Info;
				SNLogger.Error((info).ClassID + ": Cannot instantiate prefab from CraftData!");
				yield break;
			}
			GameObjectClone = PrefabUtils.InstantiateDeactivated(result);
		}
		else if (GameResourceFileName != null)
		{
			AsyncOperationHandle<GameObject> loadRequest = AddressablesUtility.LoadAsync<GameObject>((object)GameResourceFileName);
			yield return loadRequest;
			if ((int)loadRequest.Status == 2)
			{
				SNLogger.Error("GameObject cannot be loaded from this location: [" + GameResourceFileName + "]");
				yield break;
			}
			GameObject result2 = loadRequest.Result;
			GameObjectClone = PrefabUtils.InstantiateDeactivated(result2);
		}
		TaskResult<bool> val = new TaskResult<bool>();
		CoroutineTask<bool> modifyrequest = new CoroutineTask<bool>(ModifyGameObjectAsync((IOut<bool>)(object)val), val);
		yield return modifyrequest;
		if (!modifyrequest.GetResult())
		{
			info = ((CustomPrefab)this).Info;
			SNLogger.Error("ModifyGameObjectAsync failed for TechType: [" + (info).ClassID + "]");
			yield break;
		}
		GameObject gameObjectClone = GameObjectClone;
		info = ((CustomPrefab)this).Info;
		((Object)gameObjectClone).name = (info).ClassID;
		gameObject.Set(GameObjectClone);
	}

	protected abstract RecipeData GetRecipe();

	protected abstract EncyData GetEncyclopediaData();

	protected abstract CrafTreeTypesData GetCraftTreeTypesData();

	protected abstract TabNode GetTabNodeData();

	protected abstract IEnumerator ModifyGameObjectAsync(IOut<bool> success);

	protected abstract void PrePatch();

	protected abstract void PostPatch();

	protected abstract Sprite GetItemSprite();
}
