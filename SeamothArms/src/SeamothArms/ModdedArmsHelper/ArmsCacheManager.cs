using System.Collections;
using System.Collections.Generic;
using Common;
using Common.Helpers;
using ModdedArmsHelper.API;
using ModdedArmsHelper.API.Interfaces;
using Nautilus.Assets;
using UWE;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper;

[DisallowMultipleComponent]
internal sealed class ArmsCacheManager : MonoBehaviour
{
	public GameObject exosuitResource;

	private GameObject InactiveCache;

	private GameObject Templates;

	internal readonly Dictionary<TechType, GameObject> ModdedArmPrefabs = new Dictionary<TechType, GameObject>();

	internal readonly Dictionary<ArmTemplate, GameObject> ArmsTemplateCache = new Dictionary<ArmTemplate, GameObject>();

	private TaskResult<bool> exosuitResult = new TaskResult<bool>();

	private TaskResult<bool> cacheResult = new TaskResult<bool>();

	public GameObject HookPrefab { get; private set; }

	internal void Awake()
	{
		InactiveCache = ArmServices.main.objectHelper.CreateGameObject("InactiveCache", ((Component)this).transform, active: false);
		Templates = ArmServices.main.objectHelper.CreateGameObject("Templates", InactiveCache.transform, active: false);
		CoroutineHost.StartCoroutine(LoadExosuitResourceAsync((IOut<bool>)(object)exosuitResult));
		CoroutineHost.StartCoroutine(InitArmPrefabsCacheAsync((IOut<bool>)(object)cacheResult));
	}

	internal IEnumerator RegisterArmAsync()
	{
		while (!cacheResult.Get())
		{
			yield return null;
		}
		foreach (KeyValuePair<CraftableModdedArm, IArmModdingRequest> item in ArmServices.main.waitForRegistration)
		{
			TaskResult<bool> registerResult = new TaskResult<bool>();
			yield return new CoroutineTask<bool>(ProcessNewArmAsync(item.Key, item.Value, (IOut<bool>)(object)registerResult), registerResult);
			if (!registerResult.Get())
			{
			}
		}
		SNLogger.Log("Processing of modded arms applied for registration has completed.");
	}

	internal IEnumerator ProcessNewArmAsync(CraftableModdedArm armPrefab, IArmModdingRequest armModdingRequest, IOut<bool> taskResult)
	{
		object arg = armPrefab.ArmType;
		PrefabInfo info = ((CustomPrefab)armPrefab).Info;
		SNLogger.Log($"Processing data for new [{arg}], TechType: {(info).TechType}, Request: {armModdingRequest}");
		Dictionary<TechType, GameObject> moddedArmPrefabs = ModdedArmPrefabs;
		info = ((CustomPrefab)armPrefab).Info;
		if (moddedArmPrefabs.ContainsKey((info).TechType))
		{
			yield break;
		}
		info = ((CustomPrefab)armPrefab).Info;
		string techName = TechTypeExtensions.AsString((info).TechType, false);
		GameObject clonedArm = ApiShims.InstantiateDeactivated(ArmsTemplateCache[armPrefab.ArmTemplate], InactiveCache.transform, Vector3.zero, Quaternion.identity);
		((Object)clonedArm).name = techName;
		LowerArmHelper graphicsHelper = clonedArm.AddComponent<LowerArmHelper>();
		ArmTag armTag = clonedArm.AddComponent<ArmTag>();
		armTag.armType = armPrefab.ArmType;
		armTag.armTemplate = armPrefab.ArmTemplate;
		info = ((CustomPrefab)armPrefab).Info;
		armTag.techType = (info).TechType;
		TaskResult<bool> setupResult = new TaskResult<bool>();
		yield return new CoroutineTask<bool>(armModdingRequest.SetUpArmAsync(clonedArm, graphicsHelper, (IOut<bool>)(object)setupResult), setupResult);
		if (!setupResult.Get())
		{
			SNLogger.Error("SetUpArmAsync failed for TechType: [" + techName + "]!");
			taskResult.Set(false);
			yield break;
		}
		if (armPrefab.ArmType == ArmType.ExosuitArm)
		{
			armModdingRequest.GetExosuitArmHandler(clonedArm);
		}
		else
		{
			armModdingRequest.GetSeamothArmHandler(clonedArm);
		}
		Dictionary<TechType, GameObject> moddedArmPrefabs2 = ModdedArmPrefabs;
		info = ((CustomPrefab)armPrefab).Info;
		moddedArmPrefabs2.Add((info).TechType, clonedArm);
		object arg2 = armPrefab.ArmType;
		info = ((CustomPrefab)armPrefab).Info;
		SNLogger.Log($"Processing complete for new [{arg2}], TechType ID: [{(int)(info).TechType}], TechType: [{techName}]");
		taskResult.Set(true);
	}

	private void SyncArmTag(GameObject clonedPrefab, TechType techType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		ArmTag component = GetSeamothArmPrefab(techType).GetComponent<ArmTag>();
		ArmTag component2 = clonedPrefab.GetComponent<ArmTag>();
		component2.armType = component.armType;
		component2.armTemplate = component.armTemplate;
		component2.techType = component.techType;
	}

	internal ISeamothArm SpawnArm(TechType techType, Transform parent)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = Object.Instantiate<GameObject>(GetSeamothArmPrefab(techType), parent);
		SyncArmTag(val, techType);
		val.SetActive(true);
		return val.GetComponent<ISeamothArm>();
	}

	private GameObject GetSeamothArmPrefab(TechType techType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (ModdedArmPrefabs.TryGetValue(techType, out var value))
		{
			return value;
		}
		return null;
	}

	private IEnumerator LoadExosuitResourceAsync(IOut<bool> result)
	{
		IPrefabRequest request = PrefabDatabase.GetPrefabForFilenameAsync("WorldEntities/Tools/Exosuit.prefab");
		yield return request;
		GameObject val = default(GameObject);
		if (!request.TryGetPrefab(out val))
		{
			SNLogger.Error("API message: Cannot load [Exosuit] prefab!");
			result.Set(false);
			yield break;
		}
		exosuitResource = ApiShims.InstantiateDeactivated(val, ((Component)this).transform, Vector3.zero, Quaternion.identity);
		((Behaviour)exosuitResource.GetComponent<Exosuit>()).enabled = false;
		exosuitResource.GetComponent<Rigidbody>().isKinematic = true;
		((Behaviour)exosuitResource.GetComponent<WorldForces>()).enabled = false;
		Utils.ZeroTransform(exosuitResource.transform);
		result.Set(true);
	}

	private IEnumerator InitArmPrefabsCacheAsync(IOut<bool> result)
	{
		while (!exosuitResult.Get())
		{
			yield return null;
		}
		Exosuit.ExosuitArmPrefab[] armPrefabs = exosuitResource.GetComponent<Exosuit>().armPrefabs;
		foreach (Exosuit.ExosuitArmPrefab val in armPrefabs)
		{
			GameObject val2 = ApiShims.InstantiateDeactivated(val.prefab, Templates.transform, Vector3.zero, Quaternion.Euler(0f, 0f, 0f));
			Transform val3 = val2.transform.Find("exosuit_01_armRight/ArmRig");
			Transform val4 = val3.Find("clavicle/shoulder/bicepPivot/elbow/");
			ArmServices.main.objectHelper.CreateGameObject("ModdedLowerArmContainer", val4, Vector3.zero, Vector3.zero, Vector3.one);
			TechType techType = val.techType;
			switch ((int)techType - 2116)
			{
			case 2:
				((Object)val2).name = "ClawArmTemplate";
				Object.DestroyImmediate((Object)(object)val2.GetComponent<ExosuitClawArm>());
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("exosuit_arm_torpedoLauncher_geo")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("exosuit_drill_geo")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("exosuit_grapplingHook_geo")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("exosuit_grapplingHook_hand_geo")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("exosuit_propulsion_geo")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("grapplingHook")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("drill")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("grapplingBase")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("object")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("propulsion")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("torpedoLauncher")).gameObject);
				((Object)((Component)val3.Find("exosuit_hand_geo")).gameObject).name = "ArmModel";
				ArmsTemplateCache.Add(ArmTemplate.ClawArm, val2);
				break;
			case 0:
				((Object)val2).name = "DrillArmTemplate";
				Object.DestroyImmediate((Object)(object)val2.GetComponent<ExosuitDrillArm>());
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("exosuit_arm_torpedoLauncher_geo")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("exosuit_grapplingHook_geo")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("exosuit_grapplingHook_hand_geo")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("exosuit_hand_geo")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("exosuit_propulsion_geo")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("grapplingHook")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("grapplingBase")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("object")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("propulsion")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("torpedoLauncher")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("wrist")).gameObject);
				((Object)((Component)val3.Find("exosuit_drill_geo")).gameObject).name = "ArmModel";
				ArmsTemplateCache.Add(ArmTemplate.DrillArm, val2);
				break;
			case 5:
			{
				((Object)val2).name = "GrapplingArmTemplate";
				ExosuitGrapplingArm component = val2.GetComponent<ExosuitGrapplingArm>();
				HookPrefab = Object.Instantiate<GameObject>(component.hookPrefab, Templates.transform);
				((Object)HookPrefab).name = "Hook";
				Object.DestroyImmediate(component);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("drill")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("object")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("propulsion")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("torpedoLauncher")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("wrist")).gameObject);
				((Object)((Component)val3.Find("exosuit_grapplingHook_geo")).gameObject).name = "ArmModel";
				ArmsTemplateCache.Add(ArmTemplate.GrapplingArm, val2);
				break;
			}
			case 4:
				((Object)val2).name = "PropulsionArmTemplate";
				Object.DestroyImmediate((Object)(object)val2.GetComponent<ExosuitPropulsionArm>());
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("exosuit_arm_torpedoLauncher_geo")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("exosuit_drill_geo")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("exosuit_grapplingHook_geo")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("exosuit_grapplingHook_hand_geo")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("exosuit_hand_geo")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("grapplingHook")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("drill")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("grapplingBase")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("object")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("torpedoLauncher")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("wrist")).gameObject);
				((Object)((Component)val3.Find("exosuit_propulsion_geo")).gameObject).name = "ArmModel";
				ArmsTemplateCache.Add(ArmTemplate.PropulsionArm, val2);
				break;
			case 6:
				((Object)val2).name = "TorpedoArmTemplate";
				Object.DestroyImmediate((Object)(object)val2.GetComponent<ExosuitTorpedoArm>());
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("exosuit_drill_geo")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("exosuit_grapplingHook_geo")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("exosuit_grapplingHook_hand_geo")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("exosuit_hand_geo")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("exosuit_propulsion_geo")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val3.Find("grapplingHook")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("drill")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("grapplingBase")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("object")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("propulsion")).gameObject);
				Object.DestroyImmediate((Object)(object)((Component)val4.Find("wrist")).gameObject);
				((Object)((Component)val3.Find("exosuit_arm_torpedoLauncher_geo")).gameObject).name = "ArmModel";
				ArmsTemplateCache.Add(ArmTemplate.TorpedoArm, val2);
				break;
			}
		}
		SNLogger.Log($"Cache initialization completed. GameObject: {((Object)this).name}, path: {((Component)this).name}, ID: {((Object)this).GetInstanceID()}");
		Main.armsGraphics = this;
		SNLogger.Log("Processing of modded arms applied for registration has started...");
		CoroutineHost.StartCoroutine(RegisterArmAsync());
		result.Set(true);
	}
}
