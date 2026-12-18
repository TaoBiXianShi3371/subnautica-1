using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.Pets;

internal class PetSaver : MonoBehaviour
{
	internal class OnPetRegisteredEvent : UnityEvent<Pet>
	{
	}

	internal class OnPetUnregisteredEvent : UnityEvent<Pet>
	{
	}

	public class PetDetails
	{
		public string PrefabId { get; }

		public string PetName { get; set; }

		public string PetType { get; set; }

		[JsonConstructor]
		public PetDetails(string prefabId, string petName, string petType)
		{
			PrefabId = prefabId;
			PetName = petName;
			PetType = petType;
		}
	}

	internal List<Pet> PetList = new List<Pet>();

	internal UnityEvent<Pet> PetRegisteredEvent = new OnPetRegisteredEvent();

	internal UnityEvent<Pet> PetUnregisteredEvent = new OnPetUnregisteredEvent();

	internal UnityEvent PetListUpdatedEvent = new UnityEvent();

	private void OnEnable()
	{
		Init();
		SceneManager.sceneLoaded += SceneLoadedHandler;
	}

	private void OnDisable()
	{
		SceneManager.sceneLoaded -= SceneLoadedHandler;
	}

	private void SceneLoadedHandler(Scene scene, LoadSceneMode loadSceneMode)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("Scene Loaded: " + scene.name);
		if (scene.name == "MenuEnvironment")
		{
			ClearPetList();
		}
	}

	internal void Init()
	{
		PetList = new List<Pet>();
	}

	internal void RegisterPet(Pet pet)
	{
		if (PetList == null)
		{
			PetList = new List<Pet>();
		}
		if (!PetList.Contains(pet) && !string.IsNullOrEmpty(pet.PetName))
		{
			PetList.Add(pet);
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetSaver: Added Pet: " + pet.PetName);
			PetRegisteredEvent?.Invoke(pet);
			PetListUpdatedEvent.Invoke();
		}
	}

	internal void UnregisterPet(Pet pet, bool removeSavedDetails = false)
	{
		if (PetList.Contains(pet))
		{
			PetList.Remove(pet);
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetSaver: Removed Pet: " + pet.PetName);
			PetUnregisteredEvent.Invoke(pet);
			PetListUpdatedEvent.Invoke();
		}
		if (SubnauticaPetsPlugin.LoadedPetDetailsHashSet == null)
		{
			SubnauticaPetsPlugin.LoadedPetDetailsHashSet = new HashSet<PetDetails>();
		}
		if (removeSavedDetails || ((pet) != null && !string.IsNullOrEmpty(pet.PetName)))
		{
			SubnauticaPetsPlugin.LoadedPetDetailsHashSet.RemoveWhere((PetDetails details) => details.PrefabId == pet.PrefabId);
			if (!removeSavedDetails)
			{
				SubnauticaPetsPlugin.LoadedPetDetailsHashSet.Add(new PetDetails(pet.PrefabId, pet.PetName, pet.PetTypeString));
			}
		}
	}

	internal void KillAllPets()
	{
		Pet[] array = PetList.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Kill();
		}
		PetListUpdatedEvent.Invoke();
	}

	internal void ForceRefresh()
	{
		PetListUpdatedEvent.Invoke();
	}

	internal HashSet<PetDetails> GetPetListAsHashSet()
	{
		HashSet<PetDetails> hashSet = new HashSet<PetDetails>();
		if (SubnauticaPetsPlugin.LoadedPetDetailsHashSet != null)
		{
			foreach (PetDetails item2 in SubnauticaPetsPlugin.LoadedPetDetailsHashSet)
			{
				hashSet.Add(item2);
			}
		}
		if (PetList == null)
		{
			PetList = new List<Pet>();
		}
		foreach (Pet pet in PetList)
		{
			if ((pet) != null)
			{
				hashSet.RemoveWhere((PetDetails details) => details.PrefabId == pet.PrefabId);
				PetDetails item = new PetDetails(pet.PrefabId, pet.PetName, pet.PetTypeString);
				hashSet.Add(item);
			}
		}
		return hashSet;
	}

	internal void LoadData()
	{
		((MonoBehaviour)this).StartCoroutine(WaitForDataLoad());
	}

	private IEnumerator WaitForDataLoad()
	{
		LargeWorldStreamer streamer = null;
		while ((Object)(object)streamer == (Object)null)
		{
			streamer = Object.FindObjectOfType<LargeWorldStreamer>();
			yield return (object)new WaitForEndOfFrame();
		}
		while (!streamer.IsWorldSettled())
		{
			yield return (object)new WaitForEndOfFrame();
		}
		FixPetLoadData();
	}

	private void FixPetLoadData()
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("Loading Pet Data...");
		Pet[] array = Object.FindObjectsOfType<Pet>();
		Pet[] array2 = array;
		foreach (Pet pet in array2)
		{
			pet.LoadPetData();
			RegisterPet(pet);
		}
		SubnauticaPetsPlugin.ModDebugLog.LogDebug($"Loading Pet Data... Reconciled {array.Length} loaded pets.");
	}

	private void ClearPetList()
	{
		if (PetList != null)
		{
			PetList.Clear();
		}
	}
}
