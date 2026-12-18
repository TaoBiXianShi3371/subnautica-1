using System.Collections;
using System.Collections.Generic;
using UWE;
using UnityEngine;

namespace DaftAppleGames.MoreAquariums;

public class BaseAquariumConfigurator : AquariumConfigurator
{
	private const string FishTrackContainerName = "FishTracks";

	private const string FloodVisualObjectName = "Flood_BaseObservatory";

	private const string StorageObjectName = "AquariumStorage";

	private const string StorageRootName = "StorageRoot";

	private const int AquariumCapacity = 20;

	[SerializeField]
	private GameObject interactionObject;

	internal static void ConfigureFromAssetBundle(GameObject basePieceGameObject, string configurationPrefabAssetName)
	{
		if ((basePieceGameObject.GetComponent<Aquarium>() != null))
		{
			return;
		}
		GameObject prefabInstanceFromAssetBundle = MoreAquariumsPlugin.ModAssetUtils.GetPrefabInstanceFromAssetBundle(configurationPrefabAssetName, activeState: false);
		if (!(prefabInstanceFromAssetBundle != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Could not load base aquarium configuration prefab '" + configurationPrefabAssetName + "'.");
			return;
		}
		BaseAquariumConfigurator component = prefabInstanceFromAssetBundle.GetComponent<BaseAquariumConfigurator>();
		GameObject runtimeModel;
		Dictionary<GameObject, GameObject> instantiatedObjects;
		if (!(component != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Configuration prefab '" + configurationPrefabAssetName + "' has no BaseAquariumConfigurator component.");
			Object.Destroy(prefabInstanceFromAssetBundle);
		}
		else if (!component.ConfigureAquariumPrefab(basePieceGameObject, out runtimeModel, out instantiatedObjects))
		{
			Object.Destroy(prefabInstanceFromAssetBundle);
		}
		else
		{
			CoroutineHost.StartCoroutine(component.ConfigureDecorationsAsync(basePieceGameObject, runtimeModel, instantiatedObjects, prefabInstanceFromAssetBundle));
		}
	}

	internal bool ConfigureAquariumPrefab(GameObject basePieceGameObject, out GameObject runtimeModel, out Dictionary<GameObject, GameObject> instantiatedObjects)
	{
		runtimeModel = null;
		instantiatedObjects = null;
		if (!(basePieceGameObject != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Cannot configure the Observatory Aquarium because its prefab is missing.");
			return false;
		}
		Transform val = ((interactionObject != null) ? interactionObject.transform : null);
		Collider val2 = FindEnabledSupportedCollider(val);
		Collider val3 = FindFirstMovementCollider();
		if (!(val != null) || !(val2 != null) || !(val3 != null) || !(newAquariumModel != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("The base aquarium configuration prefab is missing its interaction collider, movement collider, or model.");
			return false;
		}
		if (!ValidateCustomMovementConfiguration())
		{
			return false;
		}
		if (!ValidateTrackConfiguration(20, 20, "Observatory Aquarium"))
		{
			return false;
		}
		StorageContainer val4 = ConfigureStorage(basePieceGameObject, val, val2);
		runtimeModel = ConfigureModel(basePieceGameObject, newAquariumModel.transform);
		if (MoreAquariumsPlugin.ConfigFile.UseObservatoryFloodWater)
		{
			ConfigurePermanentWaterVisual(basePieceGameObject);
		}
		instantiatedObjects = new Dictionary<GameObject, GameObject>();
		instantiatedObjects.Add(newAquariumModel, runtimeModel);
		Aquarium obj = basePieceGameObject.AddComponent<Aquarium>();
		obj.storageContainer = val4;
		obj.fishRoot = ConfigureFishTracks(basePieceGameObject, out var trackObjects);
		obj.trackObjects = trackObjects;
		AquariumAccess.Subscribe(obj, true);
		ConfigureCustomMovement(basePieceGameObject);
		basePieceGameObject.AddComponent<BaseAquariumHandTarget>().Initialize(val4);
		basePieceGameObject.AddComponent<BaseAquariumInventory>().Initialize(val4);
		AquariumConfigurator.AddAquariumComponent(basePieceGameObject);
		return true;
	}

	private IEnumerator ConfigureDecorationsAsync(GameObject basePieceGameObject, GameObject runtimeModel, Dictionary<GameObject, GameObject> instantiatedObjects, GameObject configurationInstance)
	{
		CoroutineTask<GameObject> prefabTask = CraftData.GetPrefabForTechTypeAsync(TechType.Aquarium, true);
		yield return prefabTask;
		GameObject result = prefabTask.GetResult();
		if (!(result != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Could not load the vanilla Aquarium prefab for base aquarium decorations.");
		}
		else if ((basePieceGameObject != null) && (runtimeModel != null))
		{
			ConfigureDecorationsFromVanillaSource(basePieceGameObject, result, instantiatedObjects);
			yield return null;
		}
		if ((basePieceGameObject != null) && (runtimeModel != null))
		{
			ConfigureBaseSkyAppliers(basePieceGameObject, instantiatedObjects);
		}
		Object.Destroy(configurationInstance);
	}

	private static GameObject ConfigureModel(GameObject basePieceGameObject, Transform newModelMarker)
	{
		Transform val = basePieceGameObject.transform.Find("Flood_BaseObservatory");
		Renderer[] componentsInChildren = basePieceGameObject.GetComponentsInChildren<Renderer>(true);
		GameObject val2 = Object.Instantiate<GameObject>(newModelMarker.gameObject, basePieceGameObject.transform, false);
		val2.name = newModelMarker.name;
		AquariumConfigurator.CopyLocalTransform(newModelMarker, val2.transform);
		ApplyNativeObservatoryMaterials(componentsInChildren, val2);
		RemoveDeferredMaterialApplicators(val2);
		Renderer[] array = componentsInChildren;
		foreach (Renderer val3 in array)
		{
			if (!(val != null) || !val3.transform.IsChildOf(val))
			{
				val3.enabled = false;
			}
		}
		return val2;
	}

	private static void ApplyNativeObservatoryMaterials(Renderer[] observatoryRenderers, GameObject newModel)
	{
		Dictionary<string, Material> dictionary = new Dictionary<string, Material>();
		Renderer[] array = observatoryRenderers;
		for (int i = 0; i < array.Length; i++)
		{
			Material[] sharedMaterials = array[i].sharedMaterials;
			foreach (Material val in sharedMaterials)
			{
				if ((val != null))
				{
					string key = NormalizeMaterialName(val.name);
					if (!dictionary.ContainsKey(key))
					{
						dictionary.Add(key, val);
					}
				}
			}
		}
		int num = 0;
		array = newModel.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer val2 in array)
		{
			Material[] sharedMaterials2 = val2.sharedMaterials;
			bool flag = false;
			for (int k = 0; k < sharedMaterials2.Length; k++)
			{
				Material val3 = sharedMaterials2[k];
				if ((val3 != null))
				{
					string key2 = NormalizeMaterialName(val3.name);
					if (dictionary.TryGetValue(key2, out var value))
					{
						sharedMaterials2[k] = value;
						flag = true;
						num++;
					}
				}
			}
			if (flag)
			{
				val2.sharedMaterials = sharedMaterials2;
			}
		}
	}

	private static void RemoveDeferredMaterialApplicators(GameObject newModel)
	{
		ApplyAquariumMaterial[] componentsInChildren = newModel.GetComponentsInChildren<ApplyAquariumMaterial>(true);
		ApplyAquariumMaterial[] array = componentsInChildren;
		foreach (ApplyAquariumMaterial obj in array)
		{
			obj.enabled = false;
			Object.Destroy(obj);
		}
	}

	private static string NormalizeMaterialName(string materialName)
	{
		if (materialName.EndsWith(" (Instance)"))
		{
			materialName = materialName.Substring(0, materialName.Length - " (Instance)".Length);
		}
		int num = materialName.LastIndexOf('.');
		int num2 = materialName.Length - num - 1;
		if (num >= 0 && num2 == 3 && char.IsDigit(materialName[num + 1]) && char.IsDigit(materialName[num + 2]) && char.IsDigit(materialName[num + 3]))
		{
			materialName = materialName.Substring(0, num);
		}
		return materialName;
	}

	private static void ConfigurePermanentWaterVisual(GameObject basePieceGameObject)
	{
		Transform val = basePieceGameObject.transform.Find("Flood_BaseObservatory");
		if (!(val != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Could not find 'Flood_BaseObservatory' on the Observatory Aquarium.");
		}
		else
		{
			basePieceGameObject.AddComponent<PermanentBaseWaterVisual>().Initialize(val);
		}
	}

	private StorageContainer ConfigureStorage(GameObject basePieceGameObject, Transform interactionMarker, Collider interactionBounds)
	{
		GameObject val = new GameObject("AquariumStorage");
		val.SetActive(false);
		int num = LayerMask.NameToLayer("Useable");
		if (num >= 0)
		{
			val.layer = num;
		}
		val.transform.SetParent(basePieceGameObject.transform, false);
		AquariumConfigurator.CopyLocalTransform(interactionMarker, val.transform);
		CopySupportedCollider(interactionBounds, val);
		GameObject val2 = new GameObject("StorageRoot");
		val2.transform.SetParent(val.transform, false);
		val2.SetActive(false);
		ChildObjectIdentifier storageRoot = val2.AddComponent<ChildObjectIdentifier>();
		StorageContainer val3 = val.AddComponent<StorageContainer>();
		val3.onUse = new StorageContainer.UseEvent();
		val3.prefabRoot = basePieceGameObject;
		val3.width = storageWidth;
		val3.height = storageHeight;
		val3.hoverText = "Aquarium";
		val3.storageLabel = "Aquarium";
		val3.storageRoot = storageRoot;
		val3.preventDeconstructionIfNotEmpty = true;
		val.AddComponent<StorageObstacle>().storageContainer = val3;
		val.SetActive(true);
		return val3;
	}

	private GameObject ConfigureFishTracks(GameObject basePieceGameObject, out GameObject[] trackObjects)
	{
		GameObject val = new GameObject("FishTracks");
		val.transform.SetParent(basePieceGameObject.transform, false);
		trackObjects = (GameObject[])new GameObject[20];
		int trackIndex = 0;
		AddConfiguredTracks(val.transform, existingTrackObjects, existingAttachObjects, trackObjects, ref trackIndex);
		AddConfiguredTracks(val.transform, newTrackObjects, newAttachObjects, trackObjects, ref trackIndex);
		return val;
	}

	private static void AddConfiguredTracks(Transform fishRoot, GameObject[] configuredTracks, GameObject[] configuredAttachments, GameObject[] runtimeAttachments, ref int trackIndex)
	{
		int num = 0;
		foreach (GameObject obj in configuredTracks)
		{
			GameObject val = configuredAttachments[num];
			GameObject val2 = new GameObject(obj.name);
			val2.transform.SetParent(fishRoot, false);
			AquariumConfigurator.CopyLocalTransform(obj.transform, val2.transform);
			GameObject val3 = new GameObject(val.name);
			val3.transform.SetParent(val2.transform, false);
			AquariumConfigurator.CopyLocalTransform(val.transform, val3.transform);
			runtimeAttachments[trackIndex] = val3;
			trackIndex++;
			num++;
		}
	}

	private static Collider FindEnabledSupportedCollider(Transform marker)
	{
		if (!(marker != null))
		{
			return null;
		}
		Collider[] components = marker.GetComponents<Collider>();
		foreach (Collider val in components)
		{
			if (val.enabled && (val is BoxCollider || val is SphereCollider))
			{
				return val;
			}
		}
		return null;
	}

	private static Collider CopySupportedCollider(Collider source, GameObject destination)
	{
		BoxCollider val = (BoxCollider)((source is BoxCollider) ? source : null);
		if ((val != null))
		{
			BoxCollider obj = destination.AddComponent<BoxCollider>();
			obj.center = val.center;
			obj.size = val.size;
			obj.isTrigger = val.isTrigger;
			return (Collider)obj;
		}
		SphereCollider val2 = (SphereCollider)((source is SphereCollider) ? source : null);
		SphereCollider obj2 = destination.AddComponent<SphereCollider>();
		obj2.center = val2.center;
		obj2.radius = val2.radius;
		obj2.isTrigger = val2.isTrigger;
		return (Collider)obj2;
	}
}
