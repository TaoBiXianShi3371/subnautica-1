using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Common;
using Nautilus.Assets;
using Nautilus.Handlers;
using System.Diagnostics.CodeAnalysis;
using UWE;
using UnityEngine;
using Object = UnityEngine.Object;

namespace NautilusExpander;

public abstract class ModPrefab_Fragment : CustomPrefab
{
	public readonly string VirtualPrefabFilename;

	protected readonly string FriendlyName;

	protected readonly TechType FragmentTemplate;

	protected readonly string PrefabFilePath;

	protected readonly EntitySlot.Type SlotType;

	protected readonly bool PrefabZUp;

	protected readonly LargeWorldEntity.CellLevel CellLevel;

	protected readonly Vector3 LocalScale;

	public readonly float ScanTime;

	public readonly int TotalFragments;

	public readonly bool DestroyAfterScan;

	public GameObject GameObjectClone { get; set; }

	public Sprite UnlockSprite { get; private set; }

	[SetsRequiredMembers]
	protected ModPrefab_Fragment(string techTypeName, string friendlyName, TechType template, string prefabFilePath, EntitySlot.Type slotType, bool prefabZUp, LargeWorldEntity.CellLevel cellLevel, Vector3 localScale, float scanTime = 2f, int totalFragments = 2, bool destroyAfterScan = true)
		: base(techTypeName, friendlyName, "")
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		FriendlyName = friendlyName;
		FragmentTemplate = template;
		PrefabFilePath = prefabFilePath;
		SlotType = slotType;
		PrefabZUp = prefabZUp;
		CellLevel = cellLevel;
		LocalScale = localScale;
		ScanTime = scanTime;
		TotalFragments = totalFragments;
		DestroyAfterScan = destroyAfterScan;
		VirtualPrefabFilename = techTypeName + ".prefab";
	}

	public void Patch()
	{
		CoroutineHost.StartCoroutine(PatchAsync());
	}

	private IEnumerator PatchAsync()
	{
		while (!uGUI.isInitialized)
		{
			yield return null;
		}
		InternalPatch();
		PrefabInfo info = ((CustomPrefab)this).Info;
		SNLogger.Log((info).ClassID + ": Async Patch completed.");
	}

	private void InternalPatch()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		UnlockSprite = GetUnlockSprite();
		PrefabInfo info = ((CustomPrefab)this).Info;
		SpriteHandler.RegisterSprite((info).TechType, UnlockSprite);
		LootDistributionData.SrcData val = new LootDistributionData.SrcData
		{
			prefabPath = VirtualPrefabFilename,
			distribution = GetBiomeDatas()
		};
		info = ((CustomPrefab)this).Info;
		LootDistributionHandler.AddLootDistributionData((info).ClassID, val);
		WorldEntityInfo val2 = new WorldEntityInfo();
		info = ((CustomPrefab)this).Info;
		val2.classId = (info).ClassID;
		info = ((CustomPrefab)this).Info;
		val2.techType = (info).TechType;
		val2.slotType = SlotType;
		val2.prefabZUp = PrefabZUp;
		val2.cellLevel = CellLevel;
		val2.localScale = LocalScale;
		WorldEntityInfo val3 = val2;
		info = ((CustomPrefab)this).Info;
		WorldEntityDatabaseHandler.AddCustomInfo((info).ClassID, val3);
		((CustomPrefab)this).SetGameObject((Func<IOut<GameObject>, IEnumerator>)GetGameObjectAsync);
		((CustomPrefab)this).Register();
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
		if (!string.IsNullOrEmpty(PrefabFilePath))
		{
			IPrefabRequest prefabRequest = PrefabDatabase.GetPrefabForFilenameAsync(PrefabFilePath);
			yield return prefabRequest;
			GameObject val = default(GameObject);
			if (!prefabRequest.TryGetPrefab(out val))
			{
				SNLogger.Error("Cannot find prefab in PrefabDatabase at path: [" + PrefabFilePath + "]");
				yield break;
			}
			GameObjectClone = PrefabUtils.InstantiateDeactivated(val);
		}
		else if ((int)FragmentTemplate != 0)
		{
			CoroutineTask<GameObject> request = CraftData.GetPrefabForTechTypeAsync(FragmentTemplate, true);
			yield return request;
			GameObject val = request.GetResult();
			if ((Object)(object)val == (Object)null)
			{
				SNLogger.Error($"Cannot instantiate prefab from TechType: [{FragmentTemplate}]");
				yield break;
			}
			GameObjectClone = PrefabUtils.InstantiateDeactivated(val);
		}
		GameObject gameObjectClone = GameObjectClone;
		PrefabInfo info = ((CustomPrefab)this).Info;
		((Object)gameObjectClone).name = (info).ClassID;
		PrefabIdentifier component = GameObjectClone.GetComponent<PrefabIdentifier>();
		info = ((CustomPrefab)this).Info;
		((UniqueIdentifier)component).ClassId = (info).ClassID;
		TechTag obj = Radical.EnsureComponent<TechTag>(GameObjectClone);
		info = ((CustomPrefab)this).Info;
		obj.type = (info).TechType;
		GameObjectClone.GetComponent<ResourceTracker>().overrideTechType = (TechType)10001;
		TaskResult<bool> val2 = new TaskResult<bool>();
		CoroutineTask<bool> modifyrequest = new CoroutineTask<bool>(ModifyGameObjectAsync((IOut<bool>)(object)val2), val2);
		yield return modifyrequest;
		if (!modifyrequest.GetResult())
		{
			info = ((CustomPrefab)this).Info;
			SNLogger.Error("ModifyGameObjectAsync failed for fragment: [" + (info).ClassID + "]");
		}
		else
		{
			gameObject.Set(GameObjectClone);
		}
	}

	[Conditional("DEBUG")]
	private static void AddFragmentTracker(GameObject gameObject)
	{
		gameObject.AddComponent<FragmentTracker>();
	}

	protected abstract IEnumerator ModifyGameObjectAsync(IOut<bool> success);

	protected abstract List<LootDistributionData.BiomeData> GetBiomeDatas();

	protected abstract Sprite GetUnlockSprite();
}
