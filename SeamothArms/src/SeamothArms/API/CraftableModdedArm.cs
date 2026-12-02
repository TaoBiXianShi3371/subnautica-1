using System;
using System.Diagnostics.CodeAnalysis;
using System.Collections;
using System.Collections.Generic;
using Common;
using Nautilus.Assets;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using NautilusExpander;
using UWE;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.API;

/// <summary>
/// The abstract class to inherit when you want to add new Exosuit and/or Seamoth arm into the game.    
/// </summary>
public abstract class CraftableModdedArm : CustomPrefab
{
	private readonly Dictionary<ArmTemplate, TechType> ArmTypes = new Dictionary<ArmTemplate, TechType>
	{
		{
			ArmTemplate.ClawArm,
			(TechType)2116
		},
		{
			ArmTemplate.DrillArm,
			(TechType)2116
		},
		{
			ArmTemplate.GrapplingArm,
			(TechType)2121
		},
		{
			ArmTemplate.PropulsionArm,
			(TechType)2120
		},
		{
			ArmTemplate.TorpedoArm,
			(TechType)2122
		}
	};

	protected readonly string FriendlyName;

	protected readonly string Description;

	public readonly ArmType ArmType;

	protected readonly TechType PrefabForClone;

	protected readonly TechType RequiredForUnlock;

	protected readonly ModPrefab_Fragment _Fragment;

	private bool isEncyExists;

	private FMODAsset new_blueprint;

	private bool isInternalPatchComplete;

	/// <summary>
	/// The cloned arm gameobject.<br />Initialized internally.        
	/// </summary>
	public GameObject PrefabClone { get; private set; }

	/// <summary>
	/// The arm clone template.<br />Initialized internally.       
	/// </summary>
	public ArmTemplate ArmTemplate { get; private set; }

	/// <summary>
	/// Initializes a new instance of the <see cref="T:ModdedArmsHelper.API.CraftableModdedArm" /> class, the basic class for any arm that can be crafted at a Vehicle Upgrade Console.        
	/// </summary>        
	/// <param name="techTypeName">The main internal identifier for this item. Your item's <see cref="T:TechType" /> will be created using this name.</param>
	/// <param name="friendlyName">The name displayed in-game for this item whether in the open world or in the inventory.</param>
	/// <param name="description">The description for this item; Typically seen in the PDA, inventory, or crafting screens.</param>
	/// <param name="armType">The <see cref="F:ModdedArmsHelper.API.CraftableModdedArm.ArmType" /> parameter (Exosuit or Seamoth).</param>
	/// <param name="armTemplate">The base <see cref="P:ModdedArmsHelper.API.CraftableModdedArm.ArmTemplate" /> for cloning.</param>
	/// <param name="requiredForUnlock">The required <see cref="T:TechType" /> that must first be scanned or picked up to unlock the blueprint for this item. If you use fragment set this one to TechType.None</param>
	/// <param name="fragment">The <see cref="T:ModdedArmsHelper.API.SpawnableArmFragment" /> parameter. If you not used fragment set this one to null.</param>
[SetsRequiredMembers]
	protected CraftableModdedArm(string techTypeName, string friendlyName, string description, ArmType armType, ArmTemplate armTemplate, TechType requiredForUnlock, SpawnableArmFragment fragment)
		: base(techTypeName, friendlyName, description)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		FriendlyName = friendlyName;
		Description = description;
		ArmType = armType;
		PrefabForClone = ArmTypes[armTemplate];
		RequiredForUnlock = requiredForUnlock;
		_Fragment = fragment;
		ArmTemplate = armTemplate;
		SaveUtils.RegisterOnQuitEvent((Action)OnQuitEvent);
	}

	private void OnQuitEvent()
	{
		SendArmRequest();
	}

	private void SendArmRequest()
	{
		RegisterArmRequest registerArmRequest = RegisterArm();
		ArmServices.main.RegisterArm(registerArmRequest.craftableModdedArm, registerArmRequest.armModdingRequest);
	}

	/// <summary>
	/// Call this from the MOD main class to execute the patch.        
	/// </summary>
	public void Patch()
	{
		CoroutineHost.StartCoroutine(InitAsync());
	}

	private IEnumerator InitAsync()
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
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected O, but got Unknown
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Expected I4, but got Unknown
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Expected O, but got Unknown
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Expected I4, but got Unknown
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		Sprite itemSprite = GetItemSprite();
		SetCustomLanguageText();
		PrefabInfo info = ((CustomPrefab)this).Info;
		CraftDataHandler.SetRecipeData((info).TechType, GetRecipe());
		info = ((CustomPrefab)this).Info;
		SpriteHandler.RegisterSprite((info).TechType, itemSprite);
		info = ((CustomPrefab)this).Info;
		CraftDataHandler.SetItemSize((info).TechType, new Vector2int(1, 1));
		info = ((CustomPrefab)this).Info;
		CraftDataHandler.AddToGroup((TechGroup)6, (TechCategory)11, (info).TechType);
		info = ((CustomPrefab)this).Info;
		CraftDataHandler.SetEquipmentType((info).TechType, (EquipmentType)((ArmType == ArmType.ExosuitArm) ? 15 : 100));
		info = ((CustomPrefab)this).Info;
		CraftDataHandler.SetQuickSlotType((info).TechType, (QuickSlotType)3);
		info = ((CustomPrefab)this).Info;
		CraftDataHandler.SetBackgroundType((info).TechType, (CraftData.BackgroundType)6);
		new_blueprint = ScriptableObject.CreateInstance<FMODAsset>();
		((Object)new_blueprint).name = "new_blueprint";
		new_blueprint.path = "event:/tools/scanner/new_blueprint";
		EncyData encyclopediaData = GetEncyclopediaData();
		if (encyclopediaData != null)
		{
			isEncyExists = true;
			PDAEncyclopedia.EntryData val = new PDAEncyclopedia.EntryData();
			info = ((CustomPrefab)this).Info;
			val.key = (info).ClassID;
			val.path = EncyHelper.GetEncyPath(encyclopediaData.node);
			val.nodes = EncyHelper.GetEncyNodes(encyclopediaData.node);
			val.unlocked = false;
			val.popup = null;
			val.image = encyclopediaData.image;
			val.audio = null;
			PDAHandler.AddEncyclopediaEntry(val);
			info = ((CustomPrefab)this).Info;
			LanguageHandler.SetLanguageLine("Ency_" + (info).ClassID, encyclopediaData.title, "English");
			info = ((CustomPrefab)this).Info;
			LanguageHandler.SetLanguageLine("EncyDesc_" + (info).ClassID, encyclopediaData.description, "English");
		}
		if (_Fragment != null)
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
			KnownTechHandler.SetAnalysisTechEntry(techType, (IEnumerable<TechType>)(object)array, new_blueprint);
		}
		else
		{
			TechType requiredForUnlock = RequiredForUnlock;
			TechType[] array2 = new TechType[1];
			info = ((CustomPrefab)this).Info;
			array2[0] = (TechType)(int)(info).TechType;
			KnownTechHandler.SetAnalysisTechEntry(requiredForUnlock, (IEnumerable<TechType>)(object)array2, FriendlyName + " blueprint discovered!", new_blueprint);
			// Nautilus registers every new TechType as "unlocked at start" by default. A scan-gated
			// blueprint must be removed from that list, otherwise it is craftable before the scan.
			KnownTechHandler.RemoveDefaultUnlock((info).TechType);
		}
		if (ArmType == ArmType.ExosuitArm)
		{
			info = ((CustomPrefab)this).Info;
			CraftTreeHandler.AddCraftingNode((CraftTree.Type)6, (info).TechType, new string[1] { "ExosuitModules" });
		}
		else
		{
			info = ((CustomPrefab)this).Info;
			CraftTreeHandler.AddCraftingNode((CraftTree.Type)6, (info).TechType, new string[1] { "SeamothModules" });
		}
		SendArmRequest();
		((CustomPrefab)this).SetGameObject((Func<IOut<GameObject>, IEnumerator>)GetGameObjectAsync);
		((CustomPrefab)this).Register();
		info = ((CustomPrefab)this).Info;
		SNLogger.Log((info).ClassID + ": Internal Patch completed.");
	}

	/// <summary>
	/// Initializes the cloned arm for the inventory item.
	/// </summary>
	/// <remarks>
	/// If you want to set the visual appearance of the arm in the open world or in the inventory,<br />then you can implement it in this <see cref="M:ModdedArmsHelper.API.CraftableModdedArm.ModifyGameObjectAsync(IOut{System.Boolean})" /> method.
	/// </remarks>
	public IEnumerator GetGameObjectAsync(IOut<GameObject> gameObject)
	{
		CoroutineTask<GameObject> prefabRequest = CraftData.GetPrefabForTechTypeAsync(PrefabForClone, true);
		yield return prefabRequest;
		GameObject result = prefabRequest.GetResult();
		if ((Object)(object)result == (Object)null)
		{
			yield break;
		}
		PrefabClone = ApiShims.InstantiateDeactivated(result, (Transform)null, Vector3.zero, Quaternion.identity);
		GameObject prefabClone = PrefabClone;
		PrefabInfo info = ((CustomPrefab)this).Info;
		((Object)prefabClone).name = (info).ClassID;
		if (ArmTemplate == ArmTemplate.ClawArm)
		{
			TaskResult<bool> overrideResult = new TaskResult<bool>();
			yield return new CoroutineTask<bool>(OverrideClawArmAsync((IOut<bool>)(object)overrideResult), overrideResult);
			if (!overrideResult.Get())
			{
				info = ((CustomPrefab)this).Info;
				SNLogger.Error("OverrideClawArmAsync failed for TechType: [" + (info).ClassID + "]");
				yield break;
			}
		}
		PrefabClone.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
		TaskResult<bool> modifyResult = new TaskResult<bool>();
		yield return new CoroutineTask<bool>(ModifyGameObjectAsync((IOut<bool>)(object)modifyResult), modifyResult);
		if (!modifyResult.Get())
		{
			info = ((CustomPrefab)this).Info;
			SNLogger.Error("ModifyGameObjectAsync failed for TechType: [" + (info).ClassID + "]");
		}
		else
		{
			gameObject.Set(PrefabClone);
		}
	}

	private IEnumerator OverrideClawArmAsync(IOut<bool> success)
	{
		Main.armsGraphics.ArmsTemplateCache.TryGetValue(ArmTemplate.ClawArm, out var value);
		SkinnedMeshRenderer componentInChildren = value.GetComponentInChildren<SkinnedMeshRenderer>();
		Mesh sharedMesh = componentInChildren.sharedMesh;
		PrefabClone.GetComponentInChildren<MeshFilter>().sharedMesh = Object.Instantiate<Mesh>(sharedMesh);
		((Renderer)PrefabClone.GetComponentInChildren<MeshRenderer>()).materials = (Material[])((Renderer)componentInChildren).materials.Clone();
		Object.Destroy((Object)(object)PrefabClone.GetComponentInChildren<CapsuleCollider>());
		BoxCollider obj = Radical.FindChild(PrefabClone, "collider").AddComponent<BoxCollider>();
		obj.size = new Vector3(1.29f, 0.33f, 0.42f);
		obj.center = new Vector3(-0.53f, 0f, 0.04f);
		GameObject val = new GameObject("collider2");
		val.transform.SetParent(PrefabClone.transform, false);
		val.transform.localPosition = new Vector3(-1.88f, 0.07f, 0.5f);
		val.transform.localRotation = Quaternion.Euler(0f, 34f, 0f);
		BoxCollider obj2 = val.AddComponent<BoxCollider>();
		obj2.size = new Vector3(1.06f, 0.23f, 0.31f);
		obj2.center = new Vector3(0f, -0.08f, 0f);
		success.Set(true);
		yield break;
	}

	/// <summary>
	/// This provides the <see cref="T:Nautilus.Crafting.RecipeData" /> instance used to designate how this arm is crafted.
	/// </summary>
	protected abstract RecipeData GetRecipe();

	/// <summary>
	/// If you want to set up an encyclopedia data, you can do it here.<br />If not, simply return null.<br />See also <see cref="T:NautilusExpander.EncyData" /> class.
	/// </summary>
	protected abstract EncyData GetEncyclopediaData();

	/// <summary>
	/// In this method, you must set up and return the <see cref="T:ModdedArmsHelper.API.RegisterArmRequest" /> <see cref="T:ModdedArmsHelper.API.CraftableModdedArm" /> and the <see cref="T:ModdedArmsHelper.API.Interfaces.IArmModdingRequest" /> interface.
	/// </summary>
	protected abstract RegisterArmRequest RegisterArm();

	/// <summary>
	/// Use this if You want to add custom language lines.<br />See also <see cref="T:Nautilus.Handlers.LanguageHandler" />.
	/// </summary>
	protected abstract void SetCustomLanguageText();

	/// <summary>
	/// Use this if You want modify the visual appearance of the arm in the open world.<br />Use the <see cref="P:ModdedArmsHelper.API.CraftableModdedArm.PrefabClone" /> parameter to access the cloned arm.
	/// </summary>
	protected abstract IEnumerator ModifyGameObjectAsync(IOut<bool> success);

	/// <summary>
	/// Use this to set up the sprite of the arm.
	/// </summary>
	protected abstract Sprite GetItemSprite();
}
