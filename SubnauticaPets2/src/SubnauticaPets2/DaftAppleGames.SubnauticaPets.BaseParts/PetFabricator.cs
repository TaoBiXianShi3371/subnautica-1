using System;
using System.Collections;
using DaftAppleGames.SubnauticaPets.Pets;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.BaseParts;

internal class PetFabricator : MonoBehaviour
{
	private const float PowerInitializationTimeout = 5f;

	private static readonly AccessTools.FieldRef<GhostCrafter, PowerRelay> PowerRelayField = AccessTools.FieldRefAccess<GhostCrafter, PowerRelay>("powerRelay");

	private Vector3 _spawnPoint;

	private GameObject _baseParentGameObject;

	public Base Base { get; set; }

	public string BaseId
	{
		get
		{
			if ((Object)(object)Base != (Object)null)
			{
				return ((UniqueIdentifier)((Component)Base).GetComponent<PrefabIdentifier>()).Id;
			}
			return "NO BASE!";
		}
	}

	private void Start()
	{
		if (!((Object)(object)((Component)this).transform.parent == (Object)null))
		{
			CrafterGhostModel component = ((Component)this).GetComponent<CrafterGhostModel>();
			if ((Object)(object)component != (Object)null)
			{
				_spawnPoint = component.itemSpawnPoint.position;
			}
			SetParentBaseObject();
			_baseParentGameObject = ((Component)((Component)this).gameObject.transform.parent).gameObject;
			((MonoBehaviour)this).StartCoroutine(InitializeCrafterPowerAsync());
		}
	}

	private void SetParentBaseObject()
	{
		Base = ((Component)this).GetComponentInParent<Base>();
		if ((Base) != null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetFabriactor Start in Base: " + ((Object)((Component)Base).gameObject).name);
		}
		else
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetFabriactor Start: Base not found in parent!");
		}
	}

	private IEnumerator InitializeCrafterPowerAsync()
	{
		GhostCrafter ghostCrafter = ((Component)this).GetComponent<GhostCrafter>();
		if ((ghostCrafter) == null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogError("PetFabricator has no GhostCrafter component!");
			yield break;
		}
		float elapsedTime = 0f;
		PowerRelay powerRelay = null;
		while ((powerRelay) == null && elapsedTime < 5f)
		{
			powerRelay = ((Component)this).GetComponentInParent<PowerRelay>();
			if ((powerRelay) != null)
			{
				break;
			}
			elapsedTime += Time.deltaTime;
			yield return null;
		}
		if ((powerRelay) == null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogError("PetFabricator could not find its base PowerRelay after 5 seconds!");
			yield break;
		}
		if ((Base) == null)
		{
			Base = ((Component)this).GetComponentInParent<Base>();
		}
		PowerRelayField.Invoke(ghostCrafter) = powerRelay;
	}

	public void SpawnPet(TechType techType, Action<GameObject> callBack = null)
	{
		((MonoBehaviour)this).StartCoroutine(SpawnPetAsync(techType, callBack));
	}

	private IEnumerator SpawnPetAsync(TechType techType, Action<GameObject> callback = null)
	{
		CoroutineTask<GameObject> task = CraftData.GetPrefabForTechTypeAsync(techType, true);
		yield return task;
		GameObject result = task.GetResult();
		if ((result) == null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogError($"PetFabricator: Could not load prefab for {techType}!");
			callback?.Invoke(null);
			yield break;
		}
		if ((Base) == null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogError($"PetFabricator: Cannot spawn {techType} without a parent Base!");
			callback?.Invoke(null);
			yield break;
		}
		if ((Player.main) == null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogError($"PetFabricator: Cannot spawn {techType} because the Player is unavailable!");
			callback?.Invoke(null);
			yield break;
		}
		result.SetActive(false);
		SubnauticaPetsPlugin.ModDebugLog.LogDebug($"PetFabricator: Instantiating Pet {techType}");
		GameObject val = Object.Instantiate<GameObject>(result, _spawnPoint, Quaternion.identity);
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetFabricator: Instantiating Pet done!");
		Pet component = val.GetComponent<Pet>();
		if ((component) != null)
		{
			PetPrefabConfigUtils.ConfigureCreature(val);
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetFabricator: Setting Pet Name...");
			component.PetName = $"Test Subject {SubnauticaPetsPlugin.PetSaver.PetList.Count + 1}";
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetFabricator: Setting Pet Name... Done.");
			component.Base = Base;
			((Component)component).transform.SetParent(((Component)Base).transform);
			PetPrefabConfigUtils.ConfigureSkyApplier(val);
			val.transform.LookAt(((Component)Player.main).transform.position);
			val.SetActive(true);
			SimpleMovement component2 = val.GetComponent<SimpleMovement>();
			if ((component2) != null)
			{
				component2.BeginSpawnSettlement(((Component)Player.main).transform.position - val.transform.position);
			}
			component.LoadPetData();
			callback?.Invoke(val);
		}
		else
		{
			SubnauticaPetsPlugin.ModDebugLog.LogError("PetFabricator: Spawned Pet has no Pet component!");
			Object.Destroy(val);
			callback?.Invoke(null);
		}
	}
}
