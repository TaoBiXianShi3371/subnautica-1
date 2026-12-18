using System;
using System.Collections.Generic;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.MoreAquariums;

public class RoomAquariumConfigurator : AquariumConfigurator
{
	private const int VanillaTrackCount = 8;

	private const int MaximumTrackCount = 16;

	[SerializeField]
	private bool allowConstructionOnConstructables;

	[SerializeField]
	private bool replaceExistingModel;

	[SerializeField]
	private MeshFilter aquariumMesh;

	[SerializeField]
	private MeshFilter aquariumGlassMesh;

	[SerializeField]
	private GameObject colliderObject;

	[SerializeField]
	private GameObject constructableBoundsObject;

	[SerializeField]
	private Animator animator1;

	[SerializeField]
	private Animator animator2;

	internal void ConfigureAquariumPrefab(GameObject vanillaAquariumGo, Action<GameObject> postConfigAction)
	{
		if (!ValidateTrackConfiguration(8, 16, "Room aquarium") || !ValidateCustomMovementConfiguration())
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Aquarium configuration is invalid. Aborting prefab configuration.");
			return;
		}
		Dictionary<GameObject, GameObject> instantiatedObjects = new Dictionary<GameObject, GameObject>();
		Constructable component = ((Component)vanillaAquariumGo.GetComponent<Aquarium>()).GetComponent<Constructable>();
		GameObject model = component.model;
		ConfigureStorageContainer(vanillaAquariumGo, storageWidth, storageHeight);
		ConfigureMeshes(vanillaAquariumGo, model, instantiatedObjects);
		ConfigureCoral(model);
		ConfigureRocks(vanillaAquariumGo, instantiatedObjects);
		ConfigureBubbles(vanillaAquariumGo);
		ConfigureCollider(vanillaAquariumGo);
		component.allowedOnConstructables = allowConstructionOnConstructables;
		ConfigureConstructable(vanillaAquariumGo);
		ConfigureTracks(vanillaAquariumGo);
		AquariumConfigurator.AddAquariumComponent(vanillaAquariumGo);
		postConfigAction?.Invoke(vanillaAquariumGo);
		ConfigureSkyAppliers(vanillaAquariumGo, instantiatedObjects);
	}

	private void ConfigureConstructable(GameObject vanillaAquariumGo)
	{
		vanillaAquariumGo.GetComponent<Constructable>().allowedOnConstructables = allowConstructionOnConstructables;
		ConstructableBounds componentInChildren = vanillaAquariumGo.GetComponentInChildren<ConstructableBounds>();
		if (!(componentInChildren != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("ConstructableBounds not found!");
		}
		Object.Destroy(componentInChildren);
		GameObject obj = Object.Instantiate<GameObject>(constructableBoundsObject, vanillaAquariumGo.transform, true);
		obj.name = "ConstructableBounds";
		obj.transform.localPosition = Vector3.zero;
		obj.transform.localRotation = Quaternion.identity;
		obj.transform.localScale = constructableBoundsObject.transform.localScale;
	}

	private void ConfigureStorageContainer(GameObject vanillaAquariumGo, int newStorageWidth, int newStorageHeight)
	{
		StorageContainer componentInChildren = vanillaAquariumGo.GetComponentInChildren<StorageContainer>(true);
		componentInChildren.height = newStorageHeight;
		componentInChildren.width = newStorageWidth;
	}

	private void ConfigureMeshes(GameObject vanillaAquariumGo, GameObject aquariumModel, Dictionary<GameObject, GameObject> instantiatedObjects)
	{
		if (replaceExistingModel)
		{
			GameObject val = ReplaceModel(vanillaAquariumGo, aquariumModel);
			if ((val != null))
			{
				instantiatedObjects.Add(newAquariumModel, val);
			}
		}
		else
		{
			ReplaceMeshes(aquariumModel);
		}
	}

	private void ReplaceMeshes(GameObject aquariumModel)
	{
		MeshFilter[] componentsInChildren = aquariumModel.GetComponentsInChildren<MeshFilter>(true);
		foreach (MeshFilter val in componentsInChildren)
		{
			if (val.gameObject.name == "Aquarium")
			{
				val.mesh = aquariumMesh.sharedMesh;
			}
			else if (val.gameObject.name == "Aquarium_glass" || val.gameObject.name == "Aquarium_glass_1")
			{
				val.mesh = aquariumGlassMesh.sharedMesh;
			}
		}
	}

	private GameObject ReplaceModel(GameObject vanillaAquariumGo, GameObject aquariumModel)
	{
		Transform val = FindRequiredTransform(aquariumModel.transform, "Aquarium_animation2");
		Transform val2 = FindRequiredTransform(aquariumModel.transform, "Aquarium_animation");
		if (!(val != null) || !(val2 != null))
		{
			return null;
		}
		GameObject gameObject = val.gameObject;
		GameObject gameObject2 = val2.gameObject;
		Transform val3 = FindRequiredTransform(gameObject.transform, "Aquarium_geo");
		Transform val4 = FindRequiredTransform(gameObject2.transform, "Aquarium_geo");
		if (!(val3 != null) || !(val4 != null))
		{
			return null;
		}
		GameObject gameObject3 = val3.gameObject;
		GameObject gameObject4 = val4.gameObject;
		gameObject3.SetActive(false);
		gameObject4.SetActive(false);
		GameObject val5 = Object.Instantiate<GameObject>(newAquariumModel, aquariumModel.transform.parent, false);
		val5.transform.localPosition = Vector3.zero;
		val5.transform.localRotation = Quaternion.identity;
		val5.transform.localScale = newAquariumModel.transform.localScale;
		MaterialUtils.ApplySNShaders(val5, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
		vanillaAquariumGo.GetComponent<Constructable>().model = val5;
		return val5;
	}

	private void ConfigureCollider(GameObject vanillaAquariumGo)
	{
		Transform val = vanillaAquariumGo.transform.Find("Collider");
		if (!(val != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Could not find collider 'Collider'. Aborting!");
			return;
		}
		GameObject gameObject = val.gameObject;
		gameObject.SetActive(false);
		GameObject obj = Object.Instantiate<GameObject>(colliderObject, gameObject.transform.parent, true);
		obj.transform.localPosition = gameObject.transform.localPosition;
		obj.transform.localRotation = gameObject.transform.localRotation;
		obj.transform.localScale = gameObject.transform.localScale;
	}

	private void ConfigureTracks(GameObject vanillaAquariumGo)
	{
		int num = storageWidth * storageHeight;
		GameObject[] array = (GameObject[])new GameObject[num];
		Aquarium component = vanillaAquariumGo.GetComponent<Aquarium>();
		Transform val = FindRequiredTransform(vanillaAquariumGo.transform, "model/Aquarium_animation2");
		Transform val2 = FindRequiredTransform(vanillaAquariumGo.transform, "model/Aquarium_animation");
		if (!(val != null) || !(val2 != null))
		{
			return;
		}
		GameObject gameObject = val.gameObject;
		GameObject gameObject2 = val2.gameObject;
		Transform val3 = FindRequiredTransform(gameObject.transform, "root");
		Transform val4 = FindRequiredTransform(gameObject2.transform, "root");
		if (!(val3 != null) || !(val4 != null))
		{
			return;
		}
		GameObject gameObject3 = val3.gameObject;
		GameObject gameObject4 = val4.gameObject;
		Transform val5 = FindRequiredTransform(gameObject.transform, "Aquarium_geo");
		Transform val6 = FindRequiredTransform(gameObject2.transform, "Aquarium_geo");
		if (!(val5 != null) || !(val6 != null))
		{
			return;
		}
		GameObject gameObject5 = val5.gameObject;
		GameObject gameObject6 = val6.gameObject;
		gameObject5.transform.SetParent((Transform)null);
		gameObject6.transform.SetParent((Transform)null);
		gameObject.transform.localPosition = animator1.transform.localPosition;
		gameObject.transform.localRotation = animator1.transform.localRotation;
		gameObject2.transform.localPosition = animator2.transform.localPosition;
		gameObject2.transform.localRotation = animator2.transform.localRotation;
		gameObject5.transform.SetParent(gameObject.transform, true);
		gameObject6.transform.SetParent(gameObject2.transform, true);
		int num2 = 0;
		GameObject[] array2 = existingTrackObjects;
		foreach (GameObject val7 in array2)
		{
			GameObject val8 = existingAttachObjects[num2];
			GameObject obj = ((num2 < 4) ? gameObject3 : gameObject4);
			Transform val9 = FindRequiredTransform(obj.transform, val7.name);
			if (!(val9 != null))
			{
				return;
			}
			GameObject gameObject7 = val9.gameObject;
			gameObject7.transform.localPosition = val7.transform.localPosition;
			gameObject7.transform.localRotation = (useCustomMovement ? Quaternion.identity : val7.transform.localRotation);
			gameObject7.transform.localScale = val7.transform.localScale;
			Transform val10 = FindRequiredTransform(gameObject7.transform, val8.name);
			if (!(val10 != null))
			{
				return;
			}
			GameObject gameObject8 = val10.gameObject;
			gameObject8.transform.localPosition = val8.transform.localPosition;
			gameObject8.transform.localRotation = val8.transform.localRotation;
			array[num2] = gameObject8;
			num2++;
		}
		if (newTrackObjects == null || newTrackObjects.Length == 0)
		{
		}
		else
		{
			int num3 = existingTrackObjects.Length;
			num2 = 0;
			array2 = newTrackObjects;
			foreach (GameObject val11 in array2)
			{
				GameObject val12 = newAttachObjects[num2];
				GameObject val13 = ((num2 < 4) ? gameObject3 : gameObject4);
				GameObject val14 = new GameObject(val11.name);
				val14.transform.SetParent(val13.transform);
				GameObject val15 = new GameObject(val12.name);
				val14.transform.localPosition = val11.transform.localPosition;
				val14.transform.localRotation = val11.transform.localRotation;
				val14.transform.localScale = val11.transform.localScale;
				val15.transform.SetParent(val14.transform);
				val15.transform.localPosition = val12.transform.localPosition;
				val15.transform.localRotation = val12.transform.localRotation;
				val15.transform.localScale = val12.transform.localScale;
				array[num3 + num2] = val15;
				num2++;
			}
		}
		if (useCustomMovement)
		{
			ConfigureCustomMovement(vanillaAquariumGo);
		}
		component.trackObjects = array;
		Animator component2 = gameObject.GetComponent<Animator>();
		Animator component3 = gameObject2.GetComponent<Animator>();
		component2.runtimeAnimatorController = animator1.runtimeAnimatorController;
		component3.runtimeAnimatorController = animator2.runtimeAnimatorController;
		if (useCustomMovement)
		{
			component2.enabled = false;
			component3.enabled = false;
		}
	}

	private static Transform FindRequiredTransform(Transform parent, string path)
	{
		if (!(parent != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Cannot find required transform '" + path + "' because its parent is null.");
			return null;
		}
		Transform val = parent.Find(path);
		if (!(val != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Could not find required transform '" + parent.name + "/" + path + "'.");
		}
		return val;
	}
}
