using System.Collections.Generic;
using DaftAppleGames.ModTools;
using UnityEngine;

namespace DaftAppleGames.MoreAquariums;

public abstract class AquariumConfigurator : MonoBehaviour
{
	private const string MovementColliderContainerName = "MovementColliders";

	private const string ExclusionColliderContainerName = "ExclusionColliders";

	[SerializeField]
	protected int storageHeight;

	[SerializeField]
	protected int storageWidth;

	[SerializeField]
	protected bool useCustomMovement;

	[SerializeField]
	protected float waveScale;

	[SerializeField]
	protected bool addBubbleAudio;

	[SerializeField]
	protected GameObject newAquariumModel;

	[SerializeField]
	protected Transform bubbles1Transform;

	[SerializeField]
	protected Transform bubbles2Transform;

	[SerializeField]
	protected Transform coral1Transform;

	[SerializeField]
	protected Transform coral2Transform;

	[SerializeField]
	protected Transform[] existingCoralTransforms;

	[SerializeField]
	protected Transform[] newCoralTransforms;

	[SerializeField]
	protected GameObject rocksObject;

	[SerializeField]
	protected FishSettings fishSettings;

	[SerializeField]
	protected GameObject[] movementColliderObjects;

	[SerializeField]
	protected GameObject[] exclusionColliderObjects;

	[SerializeField]
	protected GameObject[] existingTrackObjects;

	[SerializeField]
	protected GameObject[] existingAttachObjects;

	[SerializeField]
	protected GameObject[] newTrackObjects;

	[SerializeField]
	protected GameObject[] newAttachObjects;

	[SerializeField]
	protected GameObject[] newNonGlassGameObjects;

	[SerializeField]
	protected GameObject[] newGlassGameObjects;

	private static readonly int ScaleParam = Shader.PropertyToID("_Scale");

	private static readonly int FrequencyParam = Shader.PropertyToID("_Frequency");

	private static readonly int SpeedParam = Shader.PropertyToID("_Speed");

	protected static void AddAquariumComponent(GameObject aquariumGameObject)
	{
		aquariumGameObject.AddComponent<CustomAquarium>();
	}

	protected void ConfigureCoral(GameObject aquariumModelGameObject)
	{
		Transform val = aquariumModelGameObject.transform.Find("Coral");
		if (!(val != null) || !(coral1Transform != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Could not configure coral because its vanilla object or primary marker is missing.");
			return;
		}
		GameObject gameObject = val.gameObject;
		CopyLocalTransform(coral1Transform, gameObject.transform);
		gameObject.SetActive(coral1Transform.gameObject.activeSelf);
		ConfigureIndividualCoral(existingCoralTransforms, gameObject, waveScale);
		if ((coral2Transform != null))
		{
			GameObject val2 = Object.Instantiate<GameObject>(gameObject, gameObject.transform.parent, true);
			CopyLocalTransform(coral2Transform, val2.transform);
			ConfigureIndividualCoral(newCoralTransforms, val2, waveScale);
		}
	}

	protected void ConfigureRocks(GameObject aquariumGameObject, Dictionary<GameObject, GameObject> instantiatedObjects)
	{
		if (!(rocksObject != null))
		{
			return;
		}
		GameObject val = Object.Instantiate<GameObject>(rocksObject, aquariumGameObject.transform, true);
		CopyLocalTransform(rocksObject.transform, val.transform);
		instantiatedObjects.Add(rocksObject, val);
	}

	protected void ConfigureBubbles(GameObject aquariumGameObject)
	{
		Transform val = aquariumGameObject.transform.Find("Bubbles");
		if (!(val != null) || !(bubbles1Transform != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Could not configure bubbles because their vanilla object or primary marker is missing.");
			return;
		}
		GameObject gameObject = val.gameObject;
		CopyLocalTransform(bubbles1Transform, gameObject.transform);
		gameObject.SetActive(bubbles1Transform.gameObject.activeSelf);
		if ((bubbles2Transform != null))
		{
			GameObject val2 = Object.Instantiate<GameObject>(gameObject, gameObject.transform.parent, true);
			CopyLocalTransform(bubbles2Transform, val2.transform);
		}
		if (addBubbleAudio)
		{
			AddCustomEmitter(aquariumGameObject);
		}
	}

	protected void ConfigureDecorationsFromVanillaSource(GameObject aquariumGameObject, GameObject vanillaAquariumPrefab, Dictionary<GameObject, GameObject> instantiatedObjects)
	{
		Constructable component = vanillaAquariumPrefab.GetComponent<Constructable>();
		if (!(component != null) || !(component.model != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("The vanilla Aquarium prefab has no model for decoration cloning.");
			return;
		}
		Transform vanillaDecoration = component.model.transform.Find("Coral");
		Transform vanillaDecoration2 = vanillaAquariumPrefab.transform.Find("Bubbles");
		ReplaceDecorationMarker(coral1Transform, vanillaDecoration, existingCoralTransforms, waveScale, instantiatedObjects);
		if ((coral2Transform != null))
		{
			ReplaceDecorationMarker(coral2Transform, vanillaDecoration, newCoralTransforms, waveScale, instantiatedObjects);
		}
		ReplaceDecorationMarker(bubbles1Transform, vanillaDecoration2, null, 1f, instantiatedObjects);
		if ((bubbles2Transform != null))
		{
			ReplaceDecorationMarker(bubbles2Transform, vanillaDecoration2, null, 1f, instantiatedObjects);
		}
		if (addBubbleAudio)
		{
			AddCustomEmitter(aquariumGameObject);
		}
	}

	internal static void AddCustomEmitter(GameObject parentGameObject)
	{
		if (MoreAquariumsPlugin.ConfigFile.BubbleAudioEnabled && MoreAquariumsPlugin.BubblesFMODAsset != null)
		{
			FMOD_CustomEmitter obj = Radical.EnsureComponent<FMOD_CustomEmitter>(parentGameObject);
			ModAudioUtils.ConfigureEmitter(obj, MoreAquariumsPlugin.BubblesFMODAsset, MoreAquariumsPlugin.ModDebugLog);
			obj.playOnAwake = true;
		}
	}

	private void ConfigureIndividualCoral(Transform[] sourceCoralTransforms, GameObject targetCoralGameObject, float newWaveScale)
	{
		if (sourceCoralTransforms != null)
		{
			foreach (Transform val in sourceCoralTransforms)
			{
				if ((val != null))
				{
					Transform val2 = targetCoralGameObject.transform.Find(val.gameObject.name);
					if (!(val2 != null))
					{
						MoreAquariumsPlugin.ModDebugLog.LogError("Could not find vanilla coral '" + val.name + "'.");
						continue;
					}
					CopyLocalTransform(val, val2);
					val2.gameObject.SetActive(val.gameObject.activeSelf);
				}
			}
		}
		if (newWaveScale < 1f)
		{
			ConfigureCoralMaterials(targetCoralGameObject, newWaveScale);
		}
	}

	private static void ConfigureCoralMaterials(GameObject coralGameObject, float newWaveScale)
	{
		Renderer[] componentsInChildren = coralGameObject.GetComponentsInChildren<Renderer>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Material[] materials = componentsInChildren[i].materials;
			foreach (Material val in materials)
			{
				val.EnableKeyword("UWE_WAVING");
				val.SetVector(ScaleParam, val.GetVector(ScaleParam) * newWaveScale);
				val.SetVector(FrequencyParam, val.GetVector(FrequencyParam) * newWaveScale);
				val.SetVector(SpeedParam, val.GetVector(SpeedParam) * newWaveScale);
			}
		}
	}

	private void ReplaceDecorationMarker(Transform authoredMarker, Transform vanillaDecoration, Transform[] authoredChildren, float decorationWaveScale, Dictionary<GameObject, GameObject> instantiatedObjects)
	{
		if (!(authoredMarker != null) || !(vanillaDecoration != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Could not replace an aquarium decoration because its marker or vanilla source is missing.");
			return;
		}
		GameObject val = FindInstantiatedObject(authoredMarker.gameObject, instantiatedObjects);
		if (!(val != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Could not map decoration marker '" + authoredMarker.name + "'.");
			return;
		}
		Transform transform = val.transform;
		GameObject val2 = Object.Instantiate<GameObject>(vanillaDecoration.gameObject, transform.parent, false);
		val2.name = vanillaDecoration.name;
		CopyLocalTransform(transform, val2.transform);
		val2.SetActive(val.activeSelf);
		if (authoredChildren != null)
		{
			foreach (Transform val3 in authoredChildren)
			{
				GameObject val4 = FindInstantiatedObject(val3.gameObject, instantiatedObjects);
				Transform val5 = val2.transform.Find(val3.name);
				if (!(val4 != null) || !(val5 != null))
				{
					MoreAquariumsPlugin.ModDebugLog.LogError("Could not map coral marker '" + val3.name + "'.");
					continue;
				}
				CopyLocalTransform(val4.transform, val5);
				val5.gameObject.SetActive(val4.activeSelf);
			}
			if (decorationWaveScale < 1f)
			{
				ConfigureCoralMaterials(val2, decorationWaveScale);
			}
		}
		Object.Destroy(val);
	}

	protected void ConfigureCustomMovement(GameObject aquariumGameObject)
	{
		if (useCustomMovement)
		{
			FishManager fishManager = aquariumGameObject.AddComponent<FishManager>();
			fishManager.SetFishSettings(fishSettings);
			fishManager.SetMovementColliders(ConfigureMovementColliders(aquariumGameObject));
			fishManager.SetExclusionColliders(ConfigureExclusionColliders(aquariumGameObject));
		}
	}

	protected List<Collider> ConfigureMovementColliders(GameObject aquariumGameObject)
	{
		GameObject val = new GameObject("MovementColliders");
		val.transform.SetParent(aquariumGameObject.transform);
		val.transform.localPosition = Vector3.zero;
		val.transform.localRotation = Quaternion.identity;
		val.transform.localScale = Vector3.one;
		List<Collider> list = new List<Collider>();
		GameObject[] array = movementColliderObjects;
		foreach (GameObject val2 in array)
		{
			GameObject val3 = Object.Instantiate<GameObject>(val2, val.transform);
			CopyLocalTransform(val2.transform, val3.transform);
			Collider[] components = val3.GetComponents<Collider>();
			foreach (Collider val4 in components)
			{
				if (val4 is BoxCollider || val4 is SphereCollider)
				{
					list.Add(val4);
				}
			}
		}
		return list;
	}

	private List<Collider> ConfigureExclusionColliders(GameObject aquariumGameObject)
	{
		List<Collider> list = new List<Collider>();
		if (exclusionColliderObjects == null || exclusionColliderObjects.Length == 0)
		{
			return list;
		}
		GameObject val = new GameObject("ExclusionColliders");
		val.transform.SetParent(aquariumGameObject.transform);
		val.transform.localPosition = Vector3.zero;
		val.transform.localRotation = Quaternion.identity;
		val.transform.localScale = Vector3.one;
		GameObject[] array = exclusionColliderObjects;
		foreach (GameObject val2 in array)
		{
			if (!(val2 != null))
			{
				continue;
			}
			GameObject val3 = Object.Instantiate<GameObject>(val2, val.transform);
			CopyLocalTransform(val2.transform, val3.transform);
			Collider[] components = val3.GetComponents<Collider>();
			foreach (Collider val4 in components)
			{
				if (val4 is BoxCollider || val4 is SphereCollider)
				{
					list.Add(val4);
				}
			}
		}
		return list;
	}

	protected bool ValidateCustomMovementConfiguration()
	{
		if (!useCustomMovement)
		{
			return true;
		}
		if (!(fishSettings != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Custom fish movement is enabled, but no FishSettings asset is configured.");
			return false;
		}
		if (movementColliderObjects == null || movementColliderObjects.Length == 0)
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Custom fish movement is enabled, but no movement collider objects are configured.");
			return false;
		}
		GameObject[] array = movementColliderObjects;
		foreach (GameObject val in array)
		{
			if (!(val != null))
			{
				MoreAquariumsPlugin.ModDebugLog.LogError("The movement collider array contains a missing GameObject reference.");
				return false;
			}
			Collider[] components = val.GetComponents<Collider>();
			bool flag = false;
			Collider[] array2 = components;
			foreach (Collider val2 in array2)
			{
				if (val2 is BoxCollider || val2 is SphereCollider)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				MoreAquariumsPlugin.ModDebugLog.LogError("Movement collider object '" + val.name + "' must have a BoxCollider or SphereCollider component.");
				return false;
			}
		}
		if (exclusionColliderObjects == null)
		{
			return true;
		}
		array = exclusionColliderObjects;
		foreach (GameObject val3 in array)
		{
			if (!(val3 != null))
			{
				MoreAquariumsPlugin.ModDebugLog.LogError("The exclusion collider array contains a missing GameObject reference.");
				return false;
			}
			Collider[] components2 = val3.GetComponents<Collider>();
			bool flag2 = false;
			Collider[] array2 = components2;
			foreach (Collider val4 in array2)
			{
				if (val4 is BoxCollider || val4 is SphereCollider)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				MoreAquariumsPlugin.ModDebugLog.LogError("Exclusion collider object '" + val3.name + "' must have a BoxCollider or SphereCollider component.");
				return false;
			}
		}
		return true;
	}

	protected bool ValidateTrackConfiguration(int maximumExistingTrackCount, int maximumTrackCount, string aquariumDescription)
	{
		if (storageWidth <= 0 || storageHeight <= 0)
		{
			MoreAquariumsPlugin.ModDebugLog.LogError(aquariumDescription + " storage dimensions must be positive. " + $"Configured dimensions: {storageWidth}x{storageHeight}.");
			return false;
		}
		long num = (long)storageWidth * (long)storageHeight;
		if (num > maximumTrackCount)
		{
			MoreAquariumsPlugin.ModDebugLog.LogError($"{aquariumDescription} requires {num} tracks, " + $"but supports at most {maximumTrackCount}.");
			return false;
		}
		int num2 = ((existingTrackObjects != null) ? existingTrackObjects.Length : 0);
		int num3 = ((existingAttachObjects != null) ? existingAttachObjects.Length : 0);
		int num4 = ((newTrackObjects != null) ? newTrackObjects.Length : 0);
		int num5 = ((newAttachObjects != null) ? newAttachObjects.Length : 0);
		if (num2 > maximumExistingTrackCount)
		{
			MoreAquariumsPlugin.ModDebugLog.LogError(aquariumDescription + " supports at most " + $"{maximumExistingTrackCount} existing tracks, but " + $"{num2} were configured.");
			return false;
		}
		if (num2 != num3 || num4 != num5)
		{
			MoreAquariumsPlugin.ModDebugLog.LogError(aquariumDescription + " track and attachment arrays must have matching lengths.");
			return false;
		}
		if (num2 + num4 != num)
		{
			MoreAquariumsPlugin.ModDebugLog.LogError($"{aquariumDescription} storage requires {num} " + $"tracks, but {num2 + num4} were configured.");
			return false;
		}
		if (!ContainsMissingReference(existingTrackObjects, aquariumDescription, "existing track") && !ContainsMissingReference(existingAttachObjects, aquariumDescription, "existing attachment") && !ContainsMissingReference(newTrackObjects, aquariumDescription, "new track"))
		{
			return !ContainsMissingReference(newAttachObjects, aquariumDescription, "new attachment");
		}
		return false;
	}

	private static bool ContainsMissingReference(GameObject[] gameObjects, string aquariumDescription, string referenceDescription)
	{
		if (gameObjects == null)
		{
			return false;
		}
		for (int i = 0; i < gameObjects.Length; i++)
		{
			if (!(gameObjects[i] != null))
			{
				MoreAquariumsPlugin.ModDebugLog.LogError(aquariumDescription + " contains a missing " + referenceDescription + " reference.");
				return true;
			}
		}
		return false;
	}

	protected Collider FindFirstMovementCollider()
	{
		if (movementColliderObjects == null)
		{
			return null;
		}
		GameObject[] array = movementColliderObjects;
		foreach (GameObject val in array)
		{
			if (!(val != null))
			{
				continue;
			}
			Collider[] components = val.GetComponents<Collider>();
			foreach (Collider val2 in components)
			{
				if (val2 is BoxCollider || val2 is SphereCollider)
				{
					return val2;
				}
			}
		}
		return null;
	}

	protected void ConfigureSkyAppliers(GameObject aquariumGameObject, Dictionary<GameObject, GameObject> instantiatedObjects)
	{
		SkyApplier[] componentsInChildren = aquariumGameObject.GetComponentsInChildren<SkyApplier>(true);
		SkyApplier val = null;
		SkyApplier val2 = null;
		SkyApplier[] array = componentsInChildren;
		foreach (SkyApplier val3 in array)
		{
			if (val3.anchorSky == Skies.BaseGlass)
			{
				val = val3;
			}
			else if (val3.anchorSky == Skies.Auto)
			{
				val2 = val3;
			}
		}
		if (!(val != null) || !(val2 != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Could not find both glass and non-glass Aquarium SkyAppliers.");
			return;
		}
		HashSet<Renderer> hashSet = new HashSet<Renderer>();
		AddRenderers(hashSet, val.renderers);
		AddMappedRenderers(hashSet, newGlassGameObjects, instantiatedObjects);
		HashSet<Renderer> hashSet2 = new HashSet<Renderer>();
		AddMappedRenderers(hashSet2, newNonGlassGameObjects, instantiatedObjects);
		foreach (Renderer item in hashSet2)
		{
			hashSet.Remove(item);
		}
		List<Renderer> list = new List<Renderer>();
		Renderer[] componentsInChildren2 = aquariumGameObject.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer val4 in componentsInChildren2)
		{
			if ((val4 != null) && !hashSet.Contains(val4))
			{
				list.Add(val4);
			}
		}
		val.renderers = ToRendererArray(hashSet);
		val2.renderers = list.ToArray();
		val.DebugRefreshSky();
		val2.DebugRefreshSky();
	}

	protected void ConfigureBaseSkyAppliers(GameObject basePieceGameObject, Dictionary<GameObject, GameObject> instantiatedObjects)
	{
		SkyApplier val = null;
		SkyApplier val2 = null;
		SkyApplier val3 = null;
		SkyApplier[] components = basePieceGameObject.GetComponents<SkyApplier>();
		foreach (SkyApplier val4 in components)
		{
			Skies anchorSky = val4.anchorSky;
			switch (anchorSky)
			{
			case Skies.Auto:
				val = val4;
				break;
			case Skies.BaseGlass:
				val2 = val4;
				break;
			case Skies.BaseInterior:
				val3 = val4;
				break;
			}
		}
		if (!(val != null) || !(val2 != null) || !(val3 != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Could not find the Observatory Auto, BaseGlass, and BaseInterior SkyAppliers on the generated base-piece root.");
			return;
		}
		HashSet<Renderer> hashSet = new HashSet<Renderer>();
		AddRenderers(hashSet, val2.renderers);
		AddMappedRenderers(hashSet, newGlassGameObjects, instantiatedObjects);
		HashSet<Renderer> hashSet2 = new HashSet<Renderer>();
		AddMappedRenderers(hashSet2, newNonGlassGameObjects, instantiatedObjects);
		foreach (Renderer item in hashSet2)
		{
			hashSet.Remove(item);
		}
		HashSet<Renderer> hashSet3 = new HashSet<Renderer>();
		AddRenderers(hashSet3, val3.renderers);
		List<Renderer> list = new List<Renderer>();
		Renderer[] componentsInChildren = basePieceGameObject.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer val5 in componentsInChildren)
		{
			if ((val5 != null) && !hashSet.Contains(val5) && !hashSet3.Contains(val5))
			{
				list.Add(val5);
			}
		}
		val.renderers = list.ToArray();
		val2.renderers = ToRendererArray(hashSet);
		val3.renderers = ToRendererArray(hashSet3);
		val.DebugRefreshSky();
		val2.DebugRefreshSky();
		val3.DebugRefreshSky();
	}

	private static void AddMappedRenderers(HashSet<Renderer> renderers, GameObject[] sourceObjects, Dictionary<GameObject, GameObject> instantiatedObjects)
	{
		if (sourceObjects == null)
		{
			return;
		}
		foreach (GameObject val in sourceObjects)
		{
			GameObject val2 = FindInstantiatedObject(val, instantiatedObjects);
			if (!(val2 != null))
			{
				string text = ((val != null) ? val.name : "null");
				MoreAquariumsPlugin.ModDebugLog.LogError("Could not map SkyApplier object '" + text + "'.");
			}
			else
			{
				AddRenderers(renderers, val2.GetComponentsInChildren<Renderer>(true));
			}
		}
	}

	private static GameObject FindInstantiatedObject(GameObject sourceObject, Dictionary<GameObject, GameObject> instantiatedObjects)
	{
		if (!(sourceObject != null))
		{
			return null;
		}
		foreach (KeyValuePair<GameObject, GameObject> instantiatedObject in instantiatedObjects)
		{
			GameObject key = instantiatedObject.Key;
			if ((Object)sourceObject == (Object)key)
			{
				return instantiatedObject.Value;
			}
			if (sourceObject.transform.IsChildOf(key.transform))
			{
				string relativePath = GetRelativePath(key.transform, sourceObject.transform);
				Transform val = instantiatedObject.Value.transform.Find(relativePath);
				return (val != null) ? val.gameObject : null;
			}
		}
		return null;
	}

	protected static string GetRelativePath(Transform root, Transform child)
	{
		List<string> list = new List<string>();
		Transform val = child;
		while ((val != null) && (Object)val != (Object)root)
		{
			list.Add(val.name);
			val = val.parent;
		}
		list.Reverse();
		return string.Join("/", list.ToArray());
	}

	private static void AddRenderers(HashSet<Renderer> target, Renderer[] renderers)
	{
		if (renderers == null)
		{
			return;
		}
		foreach (Renderer val in renderers)
		{
			if ((val != null))
			{
				target.Add(val);
			}
		}
	}

	private static Renderer[] ToRendererArray(HashSet<Renderer> renderers)
	{
		Renderer[] array = (Renderer[])new Renderer[renderers.Count];
		renderers.CopyTo(array);
		return array;
	}

	protected static void CopyLocalTransform(Transform source, Transform target)
	{
		target.localPosition = source.localPosition;
		target.localRotation = source.localRotation;
		target.localScale = source.localScale;
	}
}
